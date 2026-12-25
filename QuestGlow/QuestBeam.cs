using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.UI;

namespace QuestGlow
{
    /// <summary>
    /// A thin light that runs round the edge of a quest box: a bright head, a tail that thins and
    /// fades behind it, and a soft glow on the outside only. Sits as an extra child of the box,
    /// stretched over it, ignored by layout and raycasts, so the quest itself is left alone.
    /// </summary>
    /// <remarks>
    /// SPT 5.0 runs the game under IL2CPP, so this C# class is registered with the game at startup
    /// (Plugin.Load) and every call into Unity goes through a bridge. The drawing maths below is
    /// therefore done on plain C# structs (Box, Pt, Rgba) with the same rules as Unity's
    /// Rect, Vector2, Mathf and Color, and only the vertices themselves are handed to Unity.
    /// </remarks>
    public class QuestBeam : MaskableGraphic
    {
        private const string ObjectName = "QuestGlowBeam";

        // distance between points along a fading strip, in canvas pixels
        private const float Step = 3f;
        private const float GlowStrength = 0.35f;
        // the tail thins to this share of the line width
        private const float TailWidth = 0.25f;
        // how far the head lightens towards white
        private const float Shine = 0.5f;
        // share of a lap each row runs behind the one above, so the list ripples instead of moving in lockstep
        private const float RowStagger = 0.07f;
        // the resting outline is drawn thinner than the beam
        private const float OutlineWidth = 0.6f;

        // the top of the "Most lights per quest" setting
        private const int MostLights = 4;

        // How a strip looks at its start (t = 0) and its end (t = 1). Everything between is blended.
        private struct Look
        {
            public Rgba ColorFrom, ColorTo;
            public float AlphaFrom, AlphaTo;
            public float WidthFrom, WidthTo;
            public float Glow;
            public float Shine;

            public bool Varies => ColorFrom != ColorTo || AlphaFrom != AlphaTo || WidthFrom != WidthTo || Shine > 0f;
        }

        // A point on the canvas, in plain C#.
        private struct Pt
        {
            public float X, Y;

            public Pt(float x, float y)
            {
                X = x;
                Y = y;
            }
        }

        // The box's edges, in plain C#. Same layout as Unity's Rect: y grows upwards.
        private struct Box
        {
            public float XMin, YMin, XMax, YMax;

            public float Width => XMax - XMin;
            public float Height => YMax - YMin;

            public static Box From(Rect r)
            {
                float x = r.x, y = r.y;
                return new Box { XMin = x, YMin = y, XMax = x + r.width, YMax = y + r.height };
            }
        }

        public QuestBeam(IntPtr ptr) : base(ptr)
        {
        }

        private Need _need;
        // only Character > Tasks needs the outline fitted to the list, the trader screen draws on the box
        private bool _fitToList;
        private float _offset;
        private bool _drawing;
        // how often the masks above the box are looked up again, in seconds
        private const float ClipRefresh = 1f;
        // how far the line is kept inside a mask drawn from an image, in canvas pixels
        private const float EdgeMargin = 2f;

        private readonly List<RectTransform> _clips = new List<RectTransform>(4);
        private readonly List<Vector4> _clipPadding = new List<Vector4>(4);
        private readonly List<bool> _clipIsImage = new List<bool>(4);
        private float _clipsFoundAt = float.NegativeInfinity;
        // the parent the masks were looked up under, to look again straight away when it changes
        private Transform _clipsParent;
        private readonly Rgba[] _colors = new Rgba[MostLights];
        // a game-side array, so GetWorldCorners can fill it in
        private readonly Il2CppStructArray<Vector3> _corners = new Il2CppStructArray<Vector3>(4);
        private readonly List<float> _samples = new List<float>(256);

        internal static void Attach(Transform box, Need need, int row, bool fitToList)
        {
            if (box == null)
                return;

            Transform existing = box.Find(ObjectName);
            QuestBeam beam = existing != null ? existing.GetComponent<QuestBeam>() : null;

            // list items get reused for other quests, so a plain quest has to switch it back off
            if (need == Need.None)
            {
                if (beam != null)
                    beam.gameObject.SetActive(false);
                return;
            }

            if (beam == null)
                beam = Create(box);

            beam._need = need;
            beam._fitToList = fitToList;
            beam._offset = -row * RowStagger;
            beam._clipsFoundAt = float.NegativeInfinity;
            beam.transform.SetAsLastSibling();
            beam.gameObject.SetActive(true);
            beam.SetVerticesDirty();
        }

        private static QuestBeam Create(Transform box)
        {
            var go = new GameObject(ObjectName, new Il2CppReferenceArray<Il2CppSystem.Type>(new[] { Il2CppType.Of<RectTransform>() }));
            go.layer = box.gameObject.layer;
            go.AddComponent<LayoutElement>().ignoreLayout = true;

            var rt = go.transform.Cast<RectTransform>();
            rt.SetParent(box, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var beam = go.AddComponent<QuestBeam>();
            // Unity's old mesh path calls OnPopulateMesh(Mesh), and under IL2CPP that lands in our
            // OnPopulateMesh(VertexHelper) with a Mesh in hand. The new path calls the right one.
            beam.useLegacyMeshGeneration = false;
            beam.raycastTarget = false;
            return beam;
        }

        private void Update()
        {
            // scrolled out of the list, nothing to see
            if (canvasRenderer.cull)
                return;

            // redraw every frame while there is something to move, and once more after
            // the config turns it off so the last frame gets cleared
            if (_drawing || CollectColors() > 0)
                SetVerticesDirty();
        }

        private int CollectColors()
        {
            if (!Plugin.Enabled.Value)
                return 0;

            bool kappa = Is(Need.Collector) && Plugin.ShowKappa.Value;
            bool lightkeeper = Is(Need.Lightkeeper) && Plugin.ShowLightkeeper.Value;

            if (kappa && lightkeeper)
            {
                if (Plugin.Both.Value == BothMode.GoldOnly)
                    lightkeeper = false;
                else if (Plugin.Both.Value == BothMode.BlueOnly)
                    kappa = false;
            }

            // the ones to act on first, so they stay when a quest is more things than there are lights
            int n = 0, most = Math.Clamp(Plugin.MaxLights.Value, 1, MostLights);
            Add(Is(Need.Pinned) && Plugin.ShowPinned.Value, Plugin.Pinned);
            Add(Is(Need.Lockout) && Plugin.ShowLockout.Value, Plugin.Lockout);
            Add(Is(Need.ThisMap) && Plugin.ShowThisMap.Value, Plugin.ThisMap);
            Add(Is(Need.Event) && Plugin.ShowEvent.Value, Plugin.Event);
            Add(kappa, Plugin.Kappa);
            Add(lightkeeper, Plugin.Lightkeeper);
            Add(Is(Need.Modded) && Plugin.ShowModded.Value, Plugin.Modded);
            return n;

            void Add(bool show, Rgba color)
            {
                if (show && n < most)
                    _colors[n++] = color;
            }
        }

        private bool Is(Need need) => (_need & need) != 0;

        public override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            int count = CollectColors();
            _drawing = count > 0;

            float glow = Plugin.Glow.Value;
            Box r = _fitToList ? VisibleRect(glow) : Box.From(rectTransform.rect);
            if (count == 0 || r.Width < 2f || r.Height < 2f)
                return;

            float perimeter = 2f * (r.Width + r.Height);
            float lap = Math.Max(0.1f, Plugin.LapSeconds.Value);
            float phase = Repeat(Time.unscaledTime / lap + _offset, 1f);
            float resting = Plugin.OutlineOpacity.Value;
            float width = Plugin.Thickness.Value;
            // beams are spread evenly round the box, and a tail never runs into the beam behind it
            float gap = perimeter / count;
            float tail = Math.Min(Plugin.BeamLength.Value * perimeter, gap);

            // faint outline first so the beams sit on top of it. Between two beams it blends
            // from the colour in front to the colour behind.
            if (resting > 0f)
            {
                for (int i = 0; i < count; i++)
                {
                    float head = (phase + (float)i / count) * perimeter;
                    DrawStrip(vh, r, head - gap, head, new Look
                    {
                        ColorFrom = _colors[(i + count - 1) % count],
                        ColorTo = _colors[i],
                        AlphaFrom = resting,
                        AlphaTo = resting,
                        WidthFrom = width * OutlineWidth,
                        WidthTo = width * OutlineWidth
                    });
                }
            }

            for (int i = 0; i < count; i++)
            {
                float head = (phase + (float)i / count) * perimeter;
                DrawStrip(vh, r, head - tail, head, new Look
                {
                    ColorFrom = _colors[i],
                    ColorTo = _colors[i],
                    AlphaFrom = 0f,
                    AlphaTo = 1f,
                    WidthFrom = width * TailWidth,
                    WidthTo = width,
                    Glow = glow,
                    Shine = Shine
                });
            }
        }

        // The box, narrowed to what the list actually shows. On Character > Tasks the rows run
        // past the right edge of the scroll view, which cut off the right side of the outline.
        // Only the sides are fitted: a row scrolled half out at the top or bottom should look
        // cut off, not squashed.
        private Box VisibleRect(float glow)
        {
            Box r = Box.From(rectTransform.rect);
            float left = float.NegativeInfinity, right = float.PositiveInfinity;
            float imageLeft = float.NegativeInfinity, imageRight = float.PositiveInfinity;

            List<RectTransform> clips = Clips();
            for (int i = 0; i < clips.Count; i++)
            {
                RectTransform clip = clips[i];
                if (clip == null)
                    continue;
                clip.GetWorldCorners(_corners);
                // a RectMask2D can clip inside its own edges (padding x is left, z is right)
                Vector3 inLeft = clip.TransformVector(new Vector3(_clipPadding[i].x, 0f, 0f));
                Vector3 inRight = clip.TransformVector(new Vector3(_clipPadding[i].z, 0f, 0f));
                Vector3 bottomLeft = _corners[0], topRight = _corners[2];
                float l = rectTransform.InverseTransformPoint(new Vector3(bottomLeft.x + inLeft.x, bottomLeft.y + inLeft.y, bottomLeft.z + inLeft.z)).x;
                float rr = rectTransform.InverseTransformPoint(new Vector3(topRight.x - inRight.x, topRight.y - inRight.y, topRight.z - inRight.z)).x;
                if (_clipIsImage[i])
                {
                    imageLeft = Math.Max(imageLeft, l);
                    imageRight = Math.Min(imageRight, rr);
                }
                else
                {
                    left = Math.Max(left, l);
                    right = Math.Min(right, rr);
                }
            }

            // leave room for the glow, but only where the box actually runs over the edge
            float room = Math.Max(glow, 1f);
            if (r.XMax > right + 0.5f)
                r.XMax = Math.Max(right - room, r.XMin);
            if (r.XMin < left - 0.5f)
                r.XMin = Math.Min(left + room, r.XMax);

            // A mask drawn from an image hides its last couple of pixels. On Character > Tasks the
            // row ends exactly on one, so the line is pulled in to stay in the row's border and
            // the glow is left to be cut off there.
            if (r.XMax > imageRight - EdgeMargin)
                r.XMax = Math.Max(imageRight - EdgeMargin, r.XMin);
            if (r.XMin < imageLeft + EdgeMargin)
                r.XMin = Math.Min(imageLeft + EdgeMargin, r.XMax);
            return r;
        }

        // Everything above the box that can cut it off: each mask (the task row's own mask can be
        // as wide as the row, so the first one found isn't enough), each scroll view's viewport
        // (the scrollbar sits beside it), and the screen. Looked up again now and then: a task row
        // can be moved into the list, or a mask switched on, after the beam was first drawn.
        private List<RectTransform> Clips()
        {
            // moved to another parent: look again now rather than at the next refresh
            Transform parent = transform.parent;
            if (parent != _clipsParent)
            {
                _clipsParent = parent;
                _clipsFoundAt = float.NegativeInfinity;
            }

            if (Time.unscaledTime - _clipsFoundAt < ClipRefresh)
                return _clips;

            _clipsFoundAt = Time.unscaledTime;
            _clips.Clear();
            _clipPadding.Clear();
            _clipIsImage.Clear();
            for (Transform t = parent; t != null; t = t.parent)
            {
                var rectMask = t.GetComponent<RectMask2D>();
                var mask = t.GetComponent<Mask>();
                if (rectMask != null && rectMask.enabled)
                    AddClip(t.TryCast<RectTransform>(), rectMask.padding);
                else if (mask != null && mask.enabled)
                    AddClip(t.TryCast<RectTransform>(), Vector4.zero);

                var scroll = t.GetComponent<ScrollRect>();
                if (scroll != null && scroll.viewport != null)
                    AddClip(scroll.viewport, Vector4.zero);
            }

            if (canvas != null)
                AddClip(canvas.rootCanvas.transform.TryCast<RectTransform>(), Vector4.zero);
            return _clips;
        }

        private void AddClip(RectTransform clip, Vector4 padding)
        {
            var mask = clip != null ? clip.GetComponent<Mask>() : null;
            _clips.Add(clip);
            _clipPadding.Add(padding);
            _clipIsImage.Add(mask != null && mask.enabled);
        }

        // Draws the outline between two distances along the edge (clockwise from the top left
        // corner). Each point gets four vertices across the line: glow outer edge, box edge
        // (twice, glow and line colour) and the line's inner edge.
        private void DrawStrip(VertexHelper vh, Box r, float from, float to, Look look)
        {
            float length = to - from;
            if (length < 0.5f)
                return;

            // a flat strip only needs its corners, a changing one needs points all along it
            BuildSamples(r, from, to, look.Varies);

            int start = vh.currentVertCount;

            for (int i = 0; i < _samples.Count; i++)
            {
                float d = _samples[i];
                float t = (d - from) / length;

                Rgba color = Rgba.Lerp(look.ColorFrom, look.ColorTo, t);
                float alpha = Lerp(look.AlphaFrom, look.AlphaTo, t * t) * color.A;
                float width = Lerp(look.WidthFrom, look.WidthTo, t);
                Rgba line = look.Shine > 0f ? Rgba.Lerp(color, Rgba.White, MathF.Pow(t, 8f) * look.Shine) : color;

                Pt p = PointAt(r, d);
                Pt o = Outward(r, p);
                Pt inner = Inset(r, p, width);
                AddVert(vh, p.X + o.X * look.Glow, p.Y + o.Y * look.Glow, color, 0f);
                AddVert(vh, p.X, p.Y, color, alpha * GlowStrength);
                AddVert(vh, p.X, p.Y, line, alpha);
                AddVert(vh, inner.X, inner.Y, line, alpha);
            }

            for (int i = 0; i < _samples.Count - 1; i++)
            {
                int a = start + i * 4;
                int b = a + 4;
                if (look.Glow > 0f)
                    Quad(vh, a, b, 0);
                Quad(vh, a, b, 2);
            }
        }

        private static void AddVert(VertexHelper vh, float x, float y, Rgba color, float alpha)
        {
            Vector3 position = default;
            position.x = x;
            position.y = y;
            vh.AddVert(position, ToColor32(color, alpha), default(Vector4));
        }

        private static void Quad(VertexHelper vh, int a, int b, int offset)
        {
            vh.AddTriangle(a + offset, a + offset + 1, b + offset + 1);
            vh.AddTriangle(b + offset + 1, b + offset, a + offset);
        }

        // Points along the strip every Step pixels, plus every corner it passes, so corners stay sharp.
        private void BuildSamples(Box r, float from, float to, bool dense)
        {
            _samples.Clear();

            float step = dense ? Step : to - from;
            for (float d = from; d < to; d += step)
                _samples.Add(d);
            _samples.Add(to);

            float w = r.Width, h = r.Height, perimeter = 2f * (w + h);
            for (float lapStart = MathF.Floor(from / perimeter) * perimeter; lapStart < to; lapStart += perimeter)
            {
                AddCorner(lapStart, from, to);
                AddCorner(lapStart + w, from, to);
                AddCorner(lapStart + w + h, from, to);
                AddCorner(lapStart + w + h + w, from, to);
            }

            _samples.Sort();
        }

        private void AddCorner(float d, float from, float to)
        {
            if (d > from && d < to)
                _samples.Add(d);
        }

        private static Pt PointAt(Box r, float d)
        {
            float w = r.Width, h = r.Height;
            d = Repeat(d, 2f * (w + h));

            if (d < w)
                return new Pt(r.XMin + d, r.YMax);
            d -= w;
            if (d < h)
                return new Pt(r.XMax, r.YMax - d);
            d -= h;
            if (d < w)
                return new Pt(r.XMax - d, r.YMin);
            d -= w;
            return new Pt(r.XMin, r.YMin + d);
        }

        // Pulls a point on the edge into the box. Clamping into a smaller rect gives
        // mitred corners for free.
        private static Pt Inset(Box r, Pt p, float by)
        {
            float x = Math.Min(by, r.Width * 0.5f);
            float y = Math.Min(by, r.Height * 0.5f);
            return new Pt(
                Clamp(p.X, r.XMin + x, r.XMax - x),
                Clamp(p.Y, r.YMin + y, r.YMax - y));
        }

        // Straight out from the edge. Normalised so the glow is cut off at the corners
        // instead of poking out square.
        private static Pt Outward(Box r, Pt p)
        {
            const float eps = 0.01f;
            float x = p.X <= r.XMin + eps ? -1f : p.X >= r.XMax - eps ? 1f : 0f;
            float y = p.Y <= r.YMin + eps ? -1f : p.Y >= r.YMax - eps ? 1f : 0f;
            // as Vector2.normalized: zero stays zero
            float length = MathF.Sqrt(x * x + y * y);
            return length > 1e-5f ? new Pt(x / length, y / length) : default;
        }

        // as Color -> Color32: each channel clamped to 0..1, then rounded to 0..255
        private static Color32 ToColor32(Rgba c, float alpha)
        {
            Color32 result = default;
            result.r = ToByte(c.R);
            result.g = ToByte(c.G);
            result.b = ToByte(c.B);
            result.a = ToByte(alpha);
            return result;
        }

        private static byte ToByte(float v) => (byte)MathF.Round(Math.Clamp(v, 0f, 1f) * 255f);

        // as Mathf.Lerp: t is clamped to 0..1
        private static float Lerp(float a, float b, float t) => a + (b - a) * Math.Clamp(t, 0f, 1f);

        // as Mathf.Clamp: min wins if min > max, where Math.Clamp would throw
        private static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;

        // as Mathf.Repeat
        private static float Repeat(float t, float length) => Clamp(t - MathF.Floor(t / length) * length, 0f, length);
    }
}
