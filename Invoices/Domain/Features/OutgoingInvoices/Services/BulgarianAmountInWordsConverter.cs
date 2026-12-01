namespace Domain.Features.OutgoingInvoices.Services;

// Spells out a euro amount in Bulgarian for the invoice's "Словом" line, e.g.
// 218.82 -> "Двеста и осемнадесет евро и осемдесет и два цента". Only
// 1 and 2 take gender-specific forms in Bulgarian numerals (3+ are
// invariant) — "евро" takes the neuter forms, "цент" the masculine ones.
// Robust for amounts up to a few hundred thousand, which comfortably covers
// any realistic invoice total.
public static class BulgarianAmountInWordsConverter
{
    private enum Gender { Masculine, Feminine, Neuter }

    private static readonly string[] Teens =
    {
        "десет", "единадесет", "дванадесет", "тринадесет", "четиринадесет",
        "петнадесет", "шестнадесет", "седемнадесет", "осемнадесет", "деветнадесет",
    };

    private static readonly string[] Tens =
    {
        "", "", "двадесет", "тридесет", "четиридесет",
        "петдесет", "шестдесет", "седемдесет", "осемдесет", "деветдесет",
    };

    private static readonly string[] Hundreds =
    {
        "", "сто", "двеста", "триста", "четиристотин",
        "петстотин", "шестстотин", "седемстотин", "осемстотин", "деветстотин",
    };

    public static string Convert(decimal eurAmount)
    {
        var whole = (long)Math.Floor(eurAmount);
        var cents = (int)Math.Round((eurAmount - whole) * 100, MidpointRounding.AwayFromZero);

        var wholeWords = ConvertNumber(whole, Gender.Neuter);
        var phrase = $"{wholeWords} евро";

        if (cents > 0)
        {
            var centsWords = ConvertNumber(cents, Gender.Masculine);
            var centWord = cents == 1 ? "цент" : "цента";
            phrase += $" и {centsWords} {centWord}";
        }

        return Capitalize(phrase);
    }

    private static string Capitalize(string text) =>
        text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];

    private static string GenderUnit(int digit, Gender gender) => digit switch
    {
        1 => gender switch { Gender.Masculine => "един", Gender.Feminine => "една", _ => "едно" },
        2 => gender == Gender.Masculine ? "два" : "две",
        3 => "три",
        4 => "четири",
        5 => "пет",
        6 => "шест",
        7 => "седем",
        8 => "осем",
        9 => "девет",
        _ => string.Empty,
    };

    private static string ConvertUnderThousand(int n, Gender gender)
    {
        var parts = new List<string>();
        var hundreds = n / 100;
        var remainder = n % 100;

        if (hundreds > 0)
        {
            parts.Add(Hundreds[hundreds]);
        }

        if (remainder > 0)
        {
            if (remainder < 10)
            {
                parts.Add(GenderUnit(remainder, gender));
            }
            else if (remainder < 20)
            {
                parts.Add(Teens[remainder - 10]);
            }
            else
            {
                var tens = remainder / 10;
                var unit = remainder % 10;
                parts.Add(unit == 0 ? Tens[tens] : $"{Tens[tens]} и {GenderUnit(unit, gender)}");
            }
        }

        return parts.Count switch
        {
            0 => string.Empty,
            1 => parts[0],
            _ => string.Join(" и ", parts),
        };
    }

    private static string ConvertNumber(long n, Gender gender)
    {
        if (n == 0)
        {
            return "нула";
        }

        var thousands = n / 1000;
        var rest = (int)(n % 1000);

        var words = new List<string>();
        if (thousands > 0)
        {
            words.Add(thousands == 1 ? "хиляда" : $"{ConvertUnderThousand((int)thousands, Gender.Feminine)} хиляди");
        }

        if (rest > 0)
        {
            var restWords = ConvertUnderThousand(rest, gender);
            // "и" links thousands directly into a trailing two-digit remainder
            // ("хиляда и осемнадесет"), but not into one that already starts
            // with its own hundreds word ("хиляда двеста и три").
            words.Add(thousands > 0 && rest < 100 ? $"и {restWords}" : restWords);
        }

        return string.Join(" ", words);
    }
}
