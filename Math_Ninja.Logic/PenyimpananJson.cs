using System.Text.Json;

namespace MathNinja.Logika
{
    public class PenyimpananJson : IPenyimpanan, IDisposable
    {
        private readonly string lokasiFile;
        public PenyimpananJson(string lokasiFile)
        {
            this.lokasiFile = lokasiFile;
        }

        public void Simpan(DataSkor data)
        {
            List<DataSkor> daftarSkor = AmbilSemua();
            daftarSkor.Add(data);
            string json = JsonSerializer.Serialize(daftarSkor, new JsonSerializerOptions { WriteIndented = true });
            string? folder = Path.GetDirectoryName(lokasiFile);

            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
            File.WriteAllText(lokasiFile, json);
        }
        
        public List<DataSkor> AmbilSemua()
        {
            if (!File.Exists(lokasiFile))
            {
                return new List<DataSkor>();
            }
            try
            {
                string json = File.ReadAllText(lokasiFile);
                return JsonSerializer.Deserialize<List<DataSkor>>(json) ?? new List<DataSkor>();
            }
            catch (JsonException ex)
            {   
                throw new DataRusakException("Data skor tidak dapat dibaca karena format JSON rusak.", ex);
            }
        }
        
        public void Dispose()
        {
        }
    }
}