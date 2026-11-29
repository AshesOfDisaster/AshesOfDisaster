using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AshesOfDisaster;

// Итоги игры: когда хост возвращается в лобби, в чат уходит список
// «игрок - роль, жив или погиб, сколько убийств». Включается в настройках игры.
public static class GameSummary
{
    static readonly Dictionary<byte, int> kills = new();

    public static void Clear() => kills.Clear();

    public static void OnKill(PlayerControl killer, PlayerControl target)
    {
        if (killer == null || target == null || killer.PlayerId == target.PlayerId) return;
        kills[killer.PlayerId] = (kills.TryGetValue(killer.PlayerId, out var n) ? n : 0) + 1;
    }

    // Собирает текст итогов, ничего не отправляя и не сбрасывая. Пусто, если роли не выдавались.
    public static string Build()
    {
        if (RoleState.Assigned.Count == 0) return null;
        bool ru = Translator.IsRu(PlayerControl.LocalPlayer);
        var text = new StringBuilder(ru ? "Итоги игры:" : "Game summary:");
        foreach (var kv in RoleState.Assigned.OrderBy(k => k.Key))
        {
            var p = Utils.GetPlayer(kv.Key);
            if (p == null || p.Data == null) continue;
            kills.TryGetValue(kv.Key, out int count);
            string status = p.Data.IsDead ? (ru ? "погиб" : "dead") : (ru ? "жив" : "alive");
            text.Append('\n').Append(p.Data.PlayerName).Append(" - ").Append(ru ? kv.Value.Ru : kv.Value.En).Append(", ").Append(status);
            if (count > 0) text.Append(ru ? ", убийств: " : ", kills: ").Append(count);
        }
        return text.ToString();
    }

    public static void Announce()
    {
        try
        {
            if (Opts.GameSummary == null || !Opts.GameSummary.Value) return;
            var text = Build();
            if (text != null) Utils.Announce(text);
        }
        catch (Exception e) { Plugin.Logger.LogError("GameSummary: " + e.Message); }
        finally { kills.Clear(); }
    }
}
