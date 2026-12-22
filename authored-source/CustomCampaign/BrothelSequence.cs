using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;

namespace FantasyCalradia.CustomCampaign;

/// <summary>
/// After a brothel act is chosen, play three follow-up beats before Hot Butter's scene.
/// </summary>
internal static class BrothelSequence
{
    private static readonly string[][] Oral =
    {
        new[]
        {
            "Она опускается на колени между ваших ног, проводит языком от основания до головки и не отводит глаз. Руки лежат у вас на бёдрах, рот приоткрыт.",
            "Запустить руку ей в волосы и задать ритм."
        },
        new[]
        {
            "Она берёт глубже. Губы доходят до основания, дыхание горячее, и она не отстраняется, пока вы сами не ослабите хватку.",
            "Удержать её так ещё немного."
        },
        new[]
        {
            "Она отпускает вас ровно настолько, чтобы провести языком по мокрым губам, и снова открывает рот. Дальше это уже не разговор.",
            "Кончить ей в рот."
        },
    };

    private static readonly string[][] Sex =
    {
        new[]
        {
            "Она ложится на спину, разводит колени и притягивает вас за пояс. Входит легко: она уже мокрая и не даёт вам остаться наполовину.",
            "Войти до конца и не спешить."
        },
        new[]
        {
            "Она обхватывает вас ногами и меняет угол. Каждый толчок глубже предыдущего, ногти на спине, дыхание у самого уха.",
            "Взять её сильнее."
        },
        new[]
        {
            "Она выгибается, сжимается вокруг вас и просит не останавливаться. Кровать уже стучит о стену.",
            "Довести её так."
        },
    };

    private static readonly string[][] Anal =
    {
        new[]
        {
            "Она поворачивается к вам спиной, прогибается и сама направляет вас рукой. Сначала только головка, медленно, пока она не выдохнет и не подастся назад.",
            "Войти медленно."
        },
        new[]
        {
            "Она упирается руками в кровать и просит глубже. Вы берёте её за бёдра и задаёте ритм, от которого у неё срывается голос.",
            "Держать этот ритм."
        },
        new[]
        {
            "Она оглядывается через плечо, щёки горят, и говорит, что можно не сдерживаться. Дальше она встречает каждое движение сама.",
            "Закончить сзади."
        },
    };

    private static readonly string[][] Taste =
    {
        new[]
        {
            "Она садится вам на лицо, ладони на вашей груди, и опускается так, чтобы язык лёг куда нужно. Бёдра тёплые, и она не торопится слезть.",
            "Держать её за бёдра и лизать."
        },
        new[]
        {
            "Она начинает двигаться сама. Вы не можете отстраниться, только держать её и слышать, как дыхание становится короче.",
            "Не отпускать, пока она не дрогнет."
        },
        new[]
        {
            "Она замирает, прижимается сильнее и дрожит. Пальцы впиваются вам в грудь. Она ещё не слезает.",
            "Довести её языком."
        },
    };

    private static readonly string[][] Three =
    {
        new[]
        {
            "Вторая женщина закрывает дверь и встаёт рядом. Одна целует вас, другая уже спускается ниже, и они не спрашивают, кто начнёт.",
            "Отдать им обеим рот и руки."
        },
        new[]
        {
            "Они меняются без паузы. Пока одна берёт вас в рот, вторая садится так, чтобы вы могли лизать её, и обе смотрят друг на друга поверх вас.",
            "Не выбирать между ними."
        },
        new[]
        {
            "Они укладывают вас и занимают места сами: одна на бёдрах, другая у лица. Комната становится тесной от дыхания.",
            "Пусть закончат так, как решили."
        },
    };

    private static MethodInfo _single;
    private static MethodInfo _three;
    private static MethodInfo _menu;
    private static object _behavior;
    private static bool _bypass;
    private static int _beat;
    private static bool _threesome;
    private static string _choice;
    private static string _log;
    private static string _position;
    private static Hero _partner;
    private static Hero _first;
    private static Hero _second;

    internal static void Install(Harmony harmony)
    {
        var type = AccessTools.TypeByName("DontGetCaughtHarmony.Behaviors.CaptorDialogueCampaignBehavior");
        if (type == null)
            return;
        _single = AccessTools.Method(type, "StartSettlementBrothelHotScene");
        _three = AccessTools.Method(type, "StartSettlementBrothelThreesomeHotScene");
        _menu = AccessTools.Method(type, "ShowEventMenu");
        if (_single != null && Harmony.GetPatchInfo(_single)?.Owners.Contains(harmony.Id) != true)
            harmony.Patch(_single, prefix: new HarmonyMethod(typeof(BrothelSequence), nameof(PrefixSingle)));
        if (_three != null && Harmony.GetPatchInfo(_three)?.Owners.Contains(harmony.Id) != true)
            harmony.Patch(_three, prefix: new HarmonyMethod(typeof(BrothelSequence), nameof(PrefixThree)));
    }

    public static bool PrefixSingle(string choiceLabel, string logLabel, Hero partner, string preferredPosition)
    {
        if (_bypass || _menu == null)
            return true;
        _threesome = false;
        _choice = choiceLabel;
        _log = logLabel;
        _position = preferredPosition ?? "";
        _partner = partner;
        _beat = 0;
        try { Show(); }
        catch { Play(); }
        return false;
    }

    public static bool PrefixThree(string choiceLabel, Hero firstWoman, Hero secondWoman)
    {
        if (_bypass || _menu == null)
            return true;
        _threesome = true;
        _choice = choiceLabel;
        _first = firstWoman;
        _second = secondWoman;
        _beat = 0;
        try { Show(); }
        catch { Play(); }
        return false;
    }

    private static void Show()
    {
        var lines = Lines();
        if (_beat >= lines.Length)
        {
            Play();
            return;
        }
        var beat = lines[_beat];
        _menu.Invoke(Behavior(), new object[]
        {
            beat[0], beat[1], (Action)Advance,
            null, null, null, null, null, null, null,
            null, null, true,
            null, null, null,
            (GameMenuOption.LeaveType?)null, (GameMenuOption.LeaveType?)null,
            null, null, null, (GameMenuOption.LeaveType?)null,
            true, false, false, false, false
        });
    }

    private static void Advance()
    {
        _beat++;
        Show();
    }

    private static void Play()
    {
        _bypass = true;
        try
        {
            if (_threesome)
                _three.Invoke(Behavior(), new object[] { _choice, _first, _second });
            else
                _single.Invoke(Behavior(), new object[] { _choice, _log, _partner, _position });
        }
        finally
        {
            _bypass = false;
        }
    }

    private static object Behavior()
    {
        if (_behavior != null)
            return _behavior;
        var type = _single.DeclaringType;
        var getter = AccessTools.Method(typeof(Campaign), "GetCampaignBehavior");
        _behavior = getter.MakeGenericMethod(type).Invoke(Campaign.Current, null);
        return _behavior;
    }

    private static string[][] Lines()
    {
        if (_threesome)
            return Three;
        switch (_position)
        {
            case "blowjob": return Oral;
            case "doggy": return Anal;
            case "licking": return Taste;
            default: return Sex;
        }
    }
}
