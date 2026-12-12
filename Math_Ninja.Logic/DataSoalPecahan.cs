using System.Linq;

namespace MathNinja.Logika;

/// <summary>
/// 10 fraction questions for Phase 1 (Fraction Challenge): 4 Easy, 3 Medium, 3 Hard.
/// IDs 1-10 (geometry questions use IDs 11-30). All questions use a fruit illustration only.
/// The number of parts the player must slice = Penyebut (used by SesiPermainan for ObjekPotong).
/// Answers are checked by cross-multiplication, so 2/6 and 1/3 are both accepted.
/// </summary>
public static class DataSoalPecahan
{
    private static readonly IReadOnlyList<SoalPecahan> _semua = new List<SoalPecahan>
    {
        // ---------- EASY ----------
        new SoalPecahan(1,
            "Slice this fruit into 2 equal parts. Select 1 part.",
            1, 2,
            "The fruit is sliced into 2 equal parts, so the denominator is 2. You select 1 part, so the numerator is 1. The fraction is 1/2 (one half).",
            Level.Easy),

        new SoalPecahan(2,
            "Slice this fruit into 4 equal parts. Select 1 part.",
            1, 4,
            "The fruit is sliced into 4 equal parts, so the denominator is 4. You select 1 part, so the numerator is 1. The fraction is 1/4 (one quarter).",
            Level.Easy),

        new SoalPecahan(3,
            "Slice this fruit into 3 equal parts. Select 1 part.",
            1, 3,
            "The fruit is sliced into 3 equal parts, so the denominator is 3. You select 1 part, so the numerator is 1. The fraction is 1/3 (one third).",
            Level.Easy),

        new SoalPecahan(4,
            "Slice this fruit into 4 equal parts. Select 3 parts.",
            3, 4,
            "The fruit is sliced into 4 equal parts, so the denominator is 4. You select 3 parts, so the numerator is 3. The fraction is 3/4 (three quarters).",
            Level.Easy),

        // ---------- MEDIUM ----------
        new SoalPecahan(5,
            "Slice this fruit into 8 equal parts. Select 5 parts.",
            5, 8,
            "The fruit is sliced into 8 equal parts, so the denominator is 8. You select 5 parts, so the numerator is 5. The fraction is 5/8 (five eighths).",
            Level.Medium),

        new SoalPecahan(6,
            "Slice this fruit into 6 equal parts. Select 2 parts.",
            2, 6,
            "The fruit is sliced into 6 equal parts, so the denominator is 6. You select 2 parts, so the numerator is 2. The fraction is 2/6. Did you know? 2/6 is equal to 1/3, so 1/3 is also correct.",
            Level.Medium),

        new SoalPecahan(7,
            "Slice this fruit into 5 equal parts. Select 2 parts.",
            2, 5,
            "The fruit is sliced into 5 equal parts, so the denominator is 5. You select 2 parts, so the numerator is 2. The fraction is 2/5 (two fifths). Tip: to make an odd number of equal parts, slice from the centre to the edge.",
            Level.Medium),

        // ---------- HARD ----------
        new SoalPecahan(8,
            "Slice this fruit into 8 equal parts. Select 3/8 of the fruit.",
            3, 8,
            "The denominator 8 tells you to slice the fruit into 8 equal parts. The numerator 3 tells you to select 3 of them. The fraction is 3/8 (three eighths).",
            Level.Hard),

        new SoalPecahan(9,
            "Slice this fruit into 6 equal parts. Select 3/6 of the fruit.",
            3, 6,
            "The denominator 6 tells you to slice the fruit into 6 equal parts. The numerator 3 tells you to select 3 of them. The fraction is 3/6. Did you know? 3/6 is equal to 1/2 (one half), so 1/2 is also correct.",
            Level.Hard),

        new SoalPecahan(10,
            "Slice this fruit into 7 equal parts. Select 4/7 of the fruit.",
            4, 7,
            "The denominator 7 tells you to slice the fruit into 7 equal parts. The numerator 4 tells you to select 4 of them. The fraction is 4/7 (four sevenths). Tip: slice from the centre to the edge so every part is equal.",
            Level.Hard),
    };

    public static IReadOnlyList<SoalPecahan> Semua => _semua;

    public static IReadOnlyList<SoalPecahan> AmbilPerLevel(Level level) =>
        _semua.Where(s => s.Level == level).ToList();
}