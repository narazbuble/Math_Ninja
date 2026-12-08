namespace MathNinja.Logika;

public class LevelPermainan
{
    public Level Tingkat { get; }
    public string Nama { get; }
    public string Deskripsi { get; }

    public LevelPermainan(Level tingkat)
    {
        Tingkat = tingkat;

        switch (tingkat)
        {
            case Level.Easy:
                Nama = "Easy";
                Deskripsi = "Materi dan soal dasar";
                break;

            case Level.Medium:
                Nama = "Medium";
                Deskripsi = "Materi dan soal menengah";
                break;

            case Level.Hard:
                Nama = "Hard";
                Deskripsi = "Materi dan soal tingkat lanjut";
                break;

            default:
                throw new ArgumentException("Level tidak valid.", nameof(tingkat));
        }
    }
}
