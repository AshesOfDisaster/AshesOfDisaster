using System;
using AmongUs.GameOptions;
using BepInEx.Configuration;

namespace AshesOfDisaster;

// Мини-игры режимов. Сейчас есть одна: «Туман» (обзор у всех равен нулю).
public static class MiniGames
{
    public static BoolOpt Fog;

    static bool fogOn;
    static float crewBefore = 1f, impBefore = 1f;

    public static void Define(ConfigFile c)
    {
        Fog = new BoolOpt("FogMode", OptTab.Mini, false, c);
        Fog.NameRu = "Туман: у всех обзор ноль"; Fog.NameEn = "Fog: everyone's vision is zero";
        Fog.GroupRu = "Мини-игры"; Fog.GroupEn = "Mini-games";
    }

    static void SetVision(float crew, float impostor)
    {
        var options = GameOptionsManager.Instance.CurrentGameOptions;
        options.SetFloat(FloatOptionNames.CrewLightMod, crew);
        options.SetFloat(FloatOptionNames.ImpostorLightMod, impostor);
        GameManager.Instance.LogicOptions.SyncOptions();
    }

    // Для автопроверки: можно ли поставить обзор в ноль и вернуть как было.
    public static void SelfTest(Action<string> ok, Action<string> bad)
    {
        try
        {
            var options = GameOptionsManager.Instance.CurrentGameOptions;
            float crew = options.GetFloat(FloatOptionNames.CrewLightMod), imp = options.GetFloat(FloatOptionNames.ImpostorLightMod);
            SetVision(0f, 0f);
            options = GameOptionsManager.Instance.CurrentGameOptions;
            bool zero = options.GetFloat(FloatOptionNames.CrewLightMod) == 0f && options.GetFloat(FloatOptionNames.ImpostorLightMod) == 0f;
            SetVision(crew, imp);
            options = GameOptionsManager.Instance.CurrentGameOptions;
            bool back = Math.Abs(options.GetFloat(FloatOptionNames.CrewLightMod) - crew) < 0.001f && Math.Abs(options.GetFloat(FloatOptionNames.ImpostorLightMod) - imp) < 0.001f;
            if (zero) ok("Fog: vision can be set to 0"); else bad("Fog: the game did not take vision 0, the Fog mini-game will not work");
            if (back) ok("Fog: the old vision is restored"); else bad("Fog: the old vision was NOT restored after the test");
        }
        catch (Exception e) { bad("Fog check crashed: " + e.GetBaseException().Message); }
    }

    // Вызывается у хоста, когда роли розданы и игра началась.
    public static void OnGameStart()
    {
        if (!Utils.AmHost || Fog == null || !Fog.Value || fogOn) return;
        try
        {
            var options = GameOptionsManager.Instance.CurrentGameOptions;
            crewBefore = options.GetFloat(FloatOptionNames.CrewLightMod);
            impBefore = options.GetFloat(FloatOptionNames.ImpostorLightMod);
            SetVision(0f, 0f);
            fogOn = true;
            Utils.Announce(Translator.IsRu(PlayerControl.LocalPlayer)
                ? "Мини-игра «Туман»: обзор у всех равен нулю. Не видно ни игроков, ни тел. Ищите друг друга на ощупь, а о телах узнавайте на собраниях."
                : "Fog mini-game: everyone's vision is zero. Players and bodies cannot be seen. Feel your way around and learn about bodies at meetings.");
        }
        catch (Exception e) { Plugin.Logger.LogError("Fog start: " + e.Message); }
    }

    // Возвращает прежний обзор, когда хост снова в лобби.
    public static void Tick()
    {
        if (!fogOn || !Utils.AmHost || !Utils.InLobby) return;
        fogOn = false;
        try { SetVision(crewBefore, impBefore); }
        catch (Exception e) { Plugin.Logger.LogError("Fog restore: " + e.Message); }
    }
}
