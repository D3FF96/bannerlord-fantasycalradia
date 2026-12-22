using System;
using System.Text.RegularExpressions;

namespace FantasyCalradia.Battania;

internal static class IndependenceIntent
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private const string Cause = @"\b(?:независим\p{L}*|восста\p{L}*|отдел\p{L}*|заговор\p{L}*|independ\p{L}*|sece[ds]\p{L}*|rebell\p{L}*|uprising|conspiracy)\b";
    private const string Hesitation = @"\b(?:если|допустим|представим|пока\s+не|давай(?:те)?\s+не|не\s+(?:да\p{L}*|пода\p{L}*|подним\p{L}*|нач\p{L}*|отмен\p{L}*|оплач\p{L}*|финанс\p{L}*|выдел\p{L}*|буд\p{L}*|пора|стоит)|if|suppose|what\s+if|not\s+yet|don['’]t|do\s+not|let['’]s\s+not|hold\s+off)\b";
    private const string Plan = @"\b(?:организ\p{L}*|созда\p{L}*|осну\p{L}*|начн\p{L}*|начат\p{L}*|собер\p{L}*|готов\p{L}*|подготов\p{L}*|form|organize|organise|start|found|set\s+up|prepare|gather)\b";
    private const string Movement = @"\b(?:движени\p{L}*|совет\p{L}*|сторонник\p{L}*|заговор\p{L}*|(?:под)?готов\p{L}*\s+восстани\p{L}*|подготовк\p{L}*|movement|council|prepar\p{L}*|conspiracy|supporters)\b";
    private const string Support = @"\b(?:поддерж\p{L}*|встан\p{L}*|присоедин\p{L}*|сторонник\p{L}*|support\p{L}*|back|join|pledge)\b";
    private const string Fund = @"\b(?:даю|вот|оплач\p{L}*|заплачу|выдел\p{L}*|переда\p{L}*|вношу|внесу|берит\p{L}*|финанс\p{L}*|pay|fund|give|here\s+(?:are|is)|take|allocate)\b";
    private const string Amount = @"\b(?:750|семьсот\s+пятьдесят|seven\s+hundred\s+(?:and\s+)?fifty)\b";
    private const string Signal = @"\b(?:да(?:й|йте|ю|[её]м|дим)\s+(?:\p{L}+\s+){0,3}сигнал\p{L}*|пода(?:й|йте|ю|[её]м|дим)\s+(?:\p{L}+\s+){0,3}сигнал\p{L}*|подним(?:ай|айте|аем|ем)\s+(?:город|людей|восстание)|начина(?:й|йте|ем)\s+восстание|начн[её]м\s+восстание|пора\s+выступать|give\s+(?:the\s+)?signal|raise\s+(?:the\s+)?city|start\s+(?:the\s+)?(?:uprising|rebellion)|rise\s+now)\b";
    private const string Cancel = @"\b(?:отмен(?:яю|яй|яйте|яем)|отзываю|отзови(?:те)?|отбой|откажемся|отложи(?:м|те)?|cancel|call\s+(?:it|the\s+uprising)\s+off|stand\s+down|abandon|postpone)\b";

    internal static bool MentionsCause(string line) => Matches(line, Cause);

    internal static bool Allows(string step, string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return false;
        if (step == "status")
            return Matches(line, @"\b(?:как|сколько|что|готов\p{L}*|лояльност\p{L}*|отчёт\p{L}*|статус\p{L}*|how|what|ready|status|loyalty|report)\b");
        if (Matches(line, Hesitation) || (step != "support" && line.TrimEnd().EndsWith("?", StringComparison.Ordinal)))
            return false;

        return step switch
        {
            "plan" => Matches(line, Plan) && Matches(line, Movement) && !Matches(line, Signal),
            "support" => Matches(line, Support),
            "finance" => Matches(line, Fund) && Matches(line, Amount),
            "signal" => Matches(line, Signal),
            "cancel" => Matches(line, Cancel),
            "swear" => Matches(line, @"\b(?:присягаю|присягну|присягнуть|клянусь|становлюсь|стать\s+вашим|swear|pledge|become\s+your)\b") &&
                       Matches(line, @"\b(?:вассал\p{L}*|сюзерен\p{L}*|верност\p{L}*|fealty|allegiance|vassal)\b"),
            "back_council" => !Matches(line, CouncilNegation) && Matches(line,
                @"\b(?:поддерживаю|поддержу|обещаю\s+поддержать|вста(?:ю|ну)\s+на\s+вашу\s+сторону|мы\s+на\s+вашей\s+стороне|i\s+(?:will\s+)?support|i\s+pledge|our\s+clan\s+stands\s+with)\b"),
            "join_council" => !Matches(line, CouncilNegation) && Matches(line,
                @"\b(?:присягаю|приношу\s+присягу|клянусь\s+в\s+верност\p{L}*|примите\s+мой\s+клан|i\s+swear\s+fealty|accept\s+my\s+clan)\b"),
            "fight_council" => !Matches(line, CouncilNegation) && Matches(line,
                @"\b(?:вступ(?:аю|лю)\s+в\s+войну\s+на\s+(?:вашей\s+стороне|стороне\s+совета)|воюю\s+на\s+стороне\s+совета|i\s+(?:will\s+)?(?:enter|join)\s+the\s+war\s+on\s+your\s+side)\b"),
            _ => false,
        };
    }

    private const string CouncilNegation = @"\b(?:не\s+(?:поддерж\p{L}*|вста\p{L}*|вступ\p{L}*|воюю|присяг\p{L}*|клян\p{L}*|принош\p{L}*|обещаю|примите)|почему|зачем|заявил\p{L}*|неужели|будто|я\s+бы|would\s+you|why|as\s+if|i\s+would)\b";

    private static bool Matches(string line, string expression) => !string.IsNullOrWhiteSpace(line) && Regex.IsMatch(line, expression, Options);
}
