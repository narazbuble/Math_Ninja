namespace MathNinja.Logika;

/// <summary>One lesson card: a short title and a child-friendly explanation (grade 3-4).</summary>
public record KartuMateri(string Judul, string Isi);

/// <summary>
/// Simple fraction lessons (English, Cambridge style). Reference: Cambridge Primary Mathematics.
/// The content still has to be confirmed by a teacher (content validation, section G of the proposal).
/// </summary>
public static class MateriPecahan
{
    private static readonly IReadOnlyList<KartuMateri> _kartu = new List<KartuMateri>
    {
        new("What is a fraction?",
            "A fraction is a part of a whole thing that is split into equal parts. " +
            "Example: one apple is cut into 4 equal parts. One piece is one part of the apple."),

        new("Denominator: how many parts in all",
            "The number below the fraction line is the denominator. It tells us how many equal parts the whole is split into. " +
            "In 3/4 the denominator is 4, so the whole is split into 4 parts."),

        new("Numerator: the parts we take",
            "The number above the fraction line is the numerator. It tells us how many parts we take. " +
            "In 3/4 the numerator is 3, so we take 3 of the 4 parts."),

        new("The parts must be equal",
            "A fraction only works when all the parts are the same size. " +
            "If one piece is bigger than the others, the whole is not split into equal parts yet."),

        new("How to read fractions",
            "1/2 is one half. 1/3 is one third. 1/4 is one quarter. 3/4 is three quarters. " +
            "Other fractions are read with the top number first, for example 5/8 is five eighths."),

        new("Equivalent fractions",
            "Different fractions can show the same amount. " +
            "Example: 2/4 of an orange is the same as 1/2, and 3/6 is also the same as 1/2. " +
            "When a fruit is split into more parts the pieces are smaller, but we take more pieces."),

        new("How to play Math Ninja",
            "Slice the fruit into equal parts, as the question says. " +
            "Swipe in a straight line through the centre, or start from the centre and swipe to the edge. " +
            "Then select the parts the question asks for."),
    };

    public static IReadOnlyList<KartuMateri> Kartu => _kartu;
}