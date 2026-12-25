using System;
using System.Linq;
using System.Reflection;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace QuestGlow
{
    internal static class Patches
    {
        public static void Apply(Harmony harmony)
        {
            // trader screen -> Tasks list
            harmony.Patch(Find(typeof(QuestListItemView), "Init"),
                postfix: new HarmonyMethod(typeof(Patches), nameof(TraderListPostfix)));

            // character screen -> Tasks (and the same list in raid)
            harmony.Patch(Find(typeof(NotesTask), "Show"),
                postfix: new HarmonyMethod(typeof(Patches), nameof(NotesTaskPostfix)));

            // the pin on a Character > Tasks row, so its light follows a click straight away.
            // Not worth losing the rest over: without it the light changes when the list is next opened.
            var pin = AccessTools.DeclaredMethod(typeof(NotesTaskFavoriteButton), "ValidateFavorite");
            if (pin != null)
                harmony.Patch(pin, postfix: new HarmonyMethod(typeof(Patches), nameof(PinPostfix)));
            else
                Plugin.Log.LogWarning("The pin button has changed, pinned quests light up when the list is next opened.");
        }

        // Both methods are looked up by name and by taking a Quest first, so a game update that
        // changes them fails here at startup instead of quietly doing nothing.
        private static MethodInfo Find(Type type, string name)
        {
            var method = AccessTools.GetDeclaredMethods(type).FirstOrDefault(m =>
                m.Name == name
                && m.GetParameters().Length > 0
                && m.GetParameters()[0].ParameterType == typeof(Quest));

            if (method == null)
                throw new MissingMethodException(type.FullName, name);
            return method;
        }

        private static void TraderListPostfix(QuestListItemView __instance, Quest quest, QuestController questController)
        {
            Mark(__instance.transform, __instance.transform.GetSiblingIndex(), quest, Favorites(questController), fitToList: false);
        }

        private static void NotesTaskPostfix(NotesTask __instance, Quest quest, FavoriteQuestManager favoriteQuests)
        {
            MarkTask(__instance, quest, favoriteQuests);
        }

        private static void PinPostfix(NotesTaskFavoriteButton __instance)
        {
            var task = __instance.GetComponentInParent<NotesTask>();
            // the button is set up while the row is still being shown, NotesTaskPostfix does that one
            if (task != null && task._quest != null && task._quest.Template?.Id == __instance._questId)
                MarkTask(task, task._quest, __instance._favoriteQuests);
        }

        private static void MarkTask(NotesTask task, Quest quest, FavoriteQuestManager favorites)
        {
            // The task row is TaskShortInfo. The description that opens under it gets parented
            // to the NotesTask itself, so the root would grow when the task is opened.
            Transform row = task.transform.Find("TaskShortInfo");
            if (row == null && task._taskLabel != null)
                row = ChildContaining(task.transform, task._taskLabel.transform);

            Mark(row != null ? row : task.transform, task.transform.GetSiblingIndex(), quest, favorites, fitToList: true);
        }

        private static Transform ChildContaining(Transform root, Transform t)
        {
            while (t != null && t.parent != root)
                t = t.parent;
            return t;
        }

        // The trader screen has no pins of its own, so the player's are looked up here. One lookup does
        // for the whole list: every row is made in one go.
        private static FavoriteQuestManager Favorites(QuestController controller)
        {
            if (controller == null)
                return null;
            if (_favorites == null || _favoritesFrame != Time.frameCount)
            {
                _favorites = new FavoriteQuestManager(controller);
                _favoritesFrame = Time.frameCount;
            }
            return _favorites;
        }

        private static FavoriteQuestManager _favorites;
        private static int _favoritesFrame;

        private static void Mark(Transform box, int row, Quest quest, FavoriteQuestManager favorites, bool fitToList)
        {
            try
            {
                Need need = Need.None;
                string id = quest?.Template?.Id;
                if (id != null)
                {
                    need = QuestList.Get(id);
                    if (favorites != null && favorites.IsFavorite(id))
                        need |= Need.Pinned;
                    if (QuestMaps.IsHere(quest))
                        need |= Need.ThisMap;
                }
                QuestBeam.Attach(box, need, row, fitToList);
            }
            catch (Exception e)
            {
                // never let the outline break the quest screen
                Plugin.Log.LogError($"Could not mark quest {quest?.Template?.Id}: {e}");
            }
        }
    }
}
