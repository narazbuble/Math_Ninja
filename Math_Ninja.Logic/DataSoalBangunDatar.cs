using System.Collections.Generic;
using System.Linq;

namespace MathNinja.Logika;

/// <summary>
/// 20 geometry questions (IDs 11-30): 6 Easy, 7 Medium, 7 Hard. Square, rectangle and triangle only.
/// Easy = direct question, Medium = short story, Hard = long story.
/// Correct answers are spread evenly over A, B, C and D (5 each).
/// </summary>
public static class DataSoalBangunDatar
{
    private static readonly IReadOnlyList<SoalBangunDatar> _semua =
        new List<SoalBangunDatar>
        {
            // ================= EASY (direct question) =================
            new SoalBangunDatar(
                11,
                "A square has sides of 5 cm. What is its area?",
                new[] { "A. 10 cm²", "B. 20 cm²", "C. 25 cm²", "D. 30 cm²" },
                "C",
                "Area of a square = side × side = 5 × 5 = 25 cm².",
                Level.Easy
            ),

            new SoalBangunDatar(
                12,
                "A square has sides of 6 cm. What is its perimeter?",
                new[] { "A. 12 cm", "B. 24 cm", "C. 30 cm", "D. 36 cm" },
                "B",
                "Perimeter of a square = 4 × side = 4 × 6 = 24 cm.",
                Level.Easy
            ),

            new SoalBangunDatar(
                13,
                "A rectangle is 8 cm long and 4 cm wide. What is its area?",
                new[] { "A. 12 cm²", "B. 16 cm²", "C. 24 cm²", "D. 32 cm²" },
                "D",
                "Area of a rectangle = length × width = 8 × 4 = 32 cm².",
                Level.Easy
            ),

            new SoalBangunDatar(
                14,
                "A rectangle is 10 cm long and 5 cm wide. What is its perimeter?",
                new[] { "A. 30 cm", "B. 40 cm", "C. 50 cm", "D. 60 cm" },
                "A",
                "Perimeter of a rectangle = 2 × (length + width) = 2 × (10 + 5) = 30 cm.",
                Level.Easy
            ),

            new SoalBangunDatar(
                15,
                "A triangle has a base of 8 cm and a height of 6 cm. What is its area?",
                new[] { "A. 14 cm²", "B. 24 cm²", "C. 48 cm²", "D. 56 cm²" },
                "B",
                "Area of a triangle = ½ × base × height = ½ × 8 × 6 = 24 cm².",
                Level.Easy
            ),

            new SoalBangunDatar(
                16,
                "A triangle has sides of 5 cm, 5 cm and 6 cm. What is its perimeter?",
                new[] { "A. 10 cm", "B. 15 cm", "C. 16 cm", "D. 20 cm" },
                "C",
                "Perimeter = add all three sides = 5 + 5 + 6 = 16 cm.",
                Level.Easy
            ),

            // ================= MEDIUM (short story) =================
            new SoalBangunDatar(
                17,
                "A square garden has sides of 9 m. What is the perimeter of the garden?",
                new[] { "A. 18 m", "B. 27 m", "C. 36 m", "D. 81 m" },
                "C",
                "Perimeter of a square = 4 × side = 4 × 9 = 36 m.",
                Level.Medium
            ),

            new SoalBangunDatar(
                18,
                "A square photo has an area of 64 cm². How long is each side of the photo?",
                new[] { "A. 8 cm", "B. 9 cm", "C. 16 cm", "D. 32 cm" },
                "A",
                "Side × side = 64. Since 8 × 8 = 64, each side is 8 cm.",
                Level.Medium
            ),

            new SoalBangunDatar(
                19,
                "A square card has a perimeter of 40 cm. What is the area of the card?",
                new[] { "A. 40 cm²", "B. 64 cm²", "C. 81 cm²", "D. 100 cm²" },
                "D",
                "Step 1: Side = 40 ÷ 4 = 10 cm. Step 2: Area = 10 × 10 = 100 cm².",
                Level.Medium
            ),

            new SoalBangunDatar(
                20,
                "A rectangular yard is 15 m long and 7 m wide. What is the perimeter of the yard?",
                new[] { "A. 22 m", "B. 37 m", "C. 44 m", "D. 105 m" },
                "C",
                "Perimeter = 2 × (length + width) = 2 × (15 + 7) = 44 m.",
                Level.Medium
            ),

            new SoalBangunDatar(
                21,
                "A rectangular sticker has an area of 72 cm² and a width of 8 cm. What is the length of the sticker?",
                new[] { "A. 9 cm", "B. 10 cm", "C. 64 cm", "D. 80 cm" },
                "A",
                "Length = area ÷ width = 72 ÷ 8 = 9 cm.",
                Level.Medium
            ),

            new SoalBangunDatar(
                22,
                "A triangular flag has an area of 30 cm² and a base of 10 cm. What is the height of the flag?",
                new[] { "A. 3 cm", "B. 6 cm", "C. 20 cm", "D. 60 cm" },
                "B",
                "Height = (2 × area) ÷ base = 60 ÷ 10 = 6 cm.",
                Level.Medium
            ),

            new SoalBangunDatar(
                23,
                "A triangular sign has sides of 8 cm, 10 cm and 12 cm. What is the perimeter of the sign?",
                new[] { "A. 18 cm", "B. 20 cm", "C. 22 cm", "D. 30 cm" },
                "D",
                "Perimeter = add all three sides = 8 + 10 + 12 = 30 cm.",
                Level.Medium
            ),

            // ================= HARD (long story) =================
            new SoalBangunDatar(
                24,
                "Mr. Lee has a square field. The area of the field is 144 m². He wants to put a fence all the way around the field. How many metres of fence does he need?",
                new[] { "A. 24 m", "B. 48 m", "C. 72 m", "D. 144 m" },
                "B",
                "Step 1: Side × side = 144, so the side is 12 m. Step 2: Perimeter = 4 × 12 = 48 m.",
                Level.Hard
            ),

            new SoalBangunDatar(
                25,
                "Anna has a square sticker with sides of 12 cm. She makes a bigger sticker, and every side of the new sticker is 3 cm longer. What is the area of the new sticker?",
                new[] { "A. 144 cm²", "B. 169 cm²", "C. 196 cm²", "D. 225 cm²" },
                "D",
                "Step 1: New side = 12 + 3 = 15 cm. Step 2: Area = 15 × 15 = 225 cm².",
                Level.Hard
            ),

            new SoalBangunDatar(
                26,
                "Ben has a rectangular notebook that is 20 cm long and 12 cm wide. His sister has a bigger notebook. It has the same length, but its width is 3 cm more. What is the area of his sister's notebook?",
                new[] { "A. 260 cm²", "B. 300 cm²", "C. 320 cm²", "D. 360 cm²" },
                "B",
                "Step 1: New width = 12 + 3 = 15 cm. Step 2: Area = 20 × 15 = 300 cm².",
                Level.Hard
            ),

            new SoalBangunDatar(
                27,
                "A rectangular painting has an area of 120 cm² and is 15 cm long. Dad wants to put a ribbon all the way around the edge of the painting. How long is the ribbon?",
                new[] { "A. 40 cm", "B. 42 cm", "C. 46 cm", "D. 50 cm" },
                "C",
                "Step 1: Width = 120 ÷ 15 = 8 cm. Step 2: Perimeter = 2 × (15 + 8) = 46 cm.",
                Level.Hard
            ),

            new SoalBangunDatar(
                28,
                "Farmer Sam has a rectangular vegetable patch. When he walks all the way around the patch, he walks 64 m. The patch is 20 m long. What is the area of the patch?",
                new[] { "A. 240 m²", "B. 256 m²", "C. 320 m²", "D. 1280 m²" },
                "A",
                "Step 1: Length + width = 64 ÷ 2 = 32 m, so the width = 32 - 20 = 12 m. Step 2: Area = 20 × 12 = 240 m².",
                Level.Hard
            ),

            new SoalBangunDatar(
                29,
                "Tom makes a triangular kite from paper. The area of the kite is 84 cm² and its height is 12 cm. What is the length of the base of the kite?",
                new[] { "A. 7 cm", "B. 10 cm", "C. 12 cm", "D. 14 cm" },
                "D",
                "Base = (2 × area) ÷ height = 168 ÷ 12 = 14 cm.",
                Level.Hard
            ),

            new SoalBangunDatar(
                30,
                "Lina cuts a triangle from coloured paper. The base of the triangle is 16 cm and its height is 10 cm. Then she cuts a bigger triangle with the same height, but its base is 4 cm longer. What is the area of the bigger triangle?",
                new[] { "A. 100 cm²", "B. 120 cm²", "C. 160 cm²", "D. 200 cm²" },
                "A",
                "Step 1: New base = 16 + 4 = 20 cm. Step 2: Area = ½ × 20 × 10 = 100 cm².",
                Level.Hard
            )
        };

    public static IReadOnlyList<SoalBangunDatar> Semua => _semua;

    public static IReadOnlyList<SoalBangunDatar> AmbilPerLevel(Level level)
    {
        return _semua.Where(soal => soal.Level == level).ToList();
    }
}