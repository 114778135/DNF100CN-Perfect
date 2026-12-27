using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FreshRoot;

public sealed partial class GameServer
{
    // 裝扮預設櫥窗擴展券。櫥窗數量與預設內容的封包尚未確認，先明確拒絕並保留道具，
    // 同時記下請求內容。不得以扣一張券代替真正的解鎖。
    internal const long WardrobeWindowTicket = 490704493;

    private async Task RefuseWardrobeTicketAsync(Stream stream, GameSession s, ushort slot, byte[] body)
    {
        _log.Write($"DIAG wardrobe-ticket op=44 char={s.Selected?.Id} slot={slot} body={Convert.ToHexString(body)}");
        await SendAsync(stream, s, 1, 44, Packets.Fail(20), "wardrobe-ticket-unavailable44");
        await ActivityFeedbackAsync(stream, s, "装扮预设橱窗 · 该功能尚未开放，扩展券已保留。");
    }

    // 只在城鎮、持有該券且請求很短時記下未知請求的內容，用來找出開窗與切換預設的封包。
    private static bool HoldsWardrobeTicket(GameSession s, byte[] body) =>
        body.Length <= 64 && s.Phase == "Town" && s.Selected != null &&
        CharStore.GetInventory(s.Selected).Any(i => i.ItemId == WardrobeWindowTicket);
}
