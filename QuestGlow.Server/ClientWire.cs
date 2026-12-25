using System.IO.Compression;
using System.Text;
using Microsoft.AspNetCore.Http;
using SPTarkov.Server.Core.Utils;

namespace QuestGlow.Server;

// The game client unshuffles every reply it gets. SPT shuffles its own routes' replies but not a mod's own
// IHttpListener, so this frames ours the same way: zlib JSON behind a 4-byte length, padded, then shuffled.
// A request with "responsecompressed: 0" (curl) gets plain JSON, as SPT's own routes do.
internal static class ClientWire
{
    public static async Task WriteJsonAsync(HttpContext context, RequestEncryptionUtil encryption, string json, CancellationToken cancellationToken)
    {
        var text = Encoding.UTF8.GetBytes(json);
        context.Response.ContentType = "application/json";
        if (context.Request.Headers.TryGetValue("responsecompressed", out var compressed) && compressed == "0")
        {
            await context.Response.Body.WriteAsync(text, cancellationToken);
            return;
        }

        using var body = new MemoryStream();
        using (var zlib = new ZLibStream(body, CompressionLevel.Optimal, leaveOpen: true))
        {
            zlib.Write(text);
        }

        var payload = body.ToArray();
        var frame = new byte[4 + payload.Length + encryption.NextPadding()];
        payload.CopyTo(frame, 4);
        encryption.ShuffleInPlace(frame, payload.Length);
        await context.Response.Body.WriteAsync(frame, cancellationToken);
    }
}
