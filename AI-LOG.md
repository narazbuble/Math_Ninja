# AI-LOG

## Entri Rizqy

### 1. Implementasi Interface Bangun Datar

- **Prompt:** "Bantu saya membuat interface IBangunDatar untuk menghitung luas, keliling, dan menampilkan rumus bangun datar pada proyek Math Ninja."
- **Dipakai:** AI membantu memberikan struktur interface `IBangunDatar` dengan method `HitungLuas()`, `HitungKeliling()`, dan `TampilkanRumus()`, serta menjelaskan cara mengimplementasikannya pada kelas bangun datar.
- **Diubah:** Struktur kode disesuaikan dengan namespace `MathNinja.Logika` dan kebutuhan proyek.

### 2. Implementasi Kelas Persegi

- **Prompt:** "Bantu saya mengimplementasikan kelas Persegi berdasarkan interface IBangunDatar, termasuk perhitungan luas, keliling, dan validasi nilai sisi."
- **Dipakai:** AI memberikan arahan dan contoh implementasi kelas `Persegi`, termasuk properti sisi, konstruktor, perhitungan luas dan keliling, serta validasi agar sisi bernilai positif.
- **Diubah:** Implementasi disesuaikan dengan struktur interface dan kebutuhan kelas pada proyek Math Ninja.

### 3. Implementasi Kelas Persegi Panjang

- **Prompt:** "Bantu saya membuat kelas PersegiPanjang yang mengimplementasikan IBangunDatar dengan perhitungan luas, keliling, dan validasi panjang serta lebar."
- **Dipakai:** AI membantu menyusun struktur konstruktor, properti, validasi dimensi, dan method perhitungan luas serta keliling.
- **Diubah:** Kode disesuaikan dengan pola implementasi kelas `Persegi` dan namespace proyek.

### 4. Implementasi Kelas Segitiga

- **Prompt:** "Bantu saya membuat kelas Segitiga yang mengimplementasikan IBangunDatar dan memvalidasi panjang ketiga sisinya."
- **Dipakai:** AI memberikan contoh implementasi perhitungan luas dan keliling segitiga serta validasi sisi positif dan ketaksamaan segitiga.
- **Diubah:** Implementasi disesuaikan dengan interface `IBangunDatar` dan kebutuhan proyek.

### 5. Implementasi Interface Penyimpanan

- **Prompt:** "Bantu saya membuat IPenyimpanan untuk sistem penyimpanan skor Math Ninja."
- **Dipakai:** AI membantu menyusun kontrak interface `IPenyimpanan` untuk menyimpan dan mengambil data skor.
- **Diubah:** Nama method dan tipe data disesuaikan dengan kelas `DataSkor` dan struktur proyek.

### 6. Implementasi Penyimpanan Memori

- **Prompt:** "Bantu saya membuat PenyimpananMemori sebagai implementasi IPenyimpanan untuk menyimpan data skor sementara."
- **Dipakai:** AI memberikan contoh kelas `PenyimpananMemori` yang menggunakan `List<DataSkor>` untuk menyimpan data sementara dan mengembalikan salinan daftar skor.
- **Diubah:** Implementasi disesuaikan dengan interface `IPenyimpanan` yang digunakan pada proyek.

### 7. Implementasi Penyimpanan JSON

- **Prompt:** "Bantu saya membuat PenyimpananJson untuk menyimpan dan membaca data skor menggunakan JSON, termasuk penanganan file yang belum tersedia dan JSON rusak."
- **Dipakai:** AI memberikan arahan penggunaan `System.Text.Json`, `File.ReadAllText`, `File.WriteAllText`, `Directory.CreateDirectory`, dan `JsonException` dalam kelas `PenyimpananJson`.
- **Diubah:** Lokasi penyimpanan dan struktur data disesuaikan dengan kebutuhan Math Ninja. Penanganan JSON rusak menggunakan `DataRusakException`.

### 8. Implementasi DataRusakException

- **Prompt:** "Bantu saya membuat exception khusus bernama DataRusakException untuk menangani data skor JSON yang rusak."
- **Dipakai:** AI memberikan contoh kelas turunan `Exception` dengan konstruktor untuk pesan kesalahan dan inner exception.
- **Diubah:** Nama kelas dan pesan kesalahan disesuaikan dengan kebutuhan penyimpanan skor.

### 9. Implementasi Pemutar Musik

- **Prompt:** "Bantu saya menambahkan musik MP3 pada menu dan gameplay Math Ninja. Musik harus bisa diputar berulang dan tidak bertumpuk."
- **Dipakai:** AI menjelaskan keterbatasan `SoundPlayer` untuk MP3 dan memberikan contoh implementasi kelas `PemutarMusik` menggunakan NAudio versi 2.2.1, termasuk `AudioFileReader`, `WaveOutEvent`, pengulangan musik, `Hentikan()`, dan `Dispose()`.
- **Diubah:** Lokasi file musik dan pengaturan perpindahan musik disesuaikan dengan struktur folder proyek.

### 10. Integrasi Musik pada MainForm

- **Prompt:** "Bantu saya mengatur musik menu agar berhenti saat permainan dimulai dan kembali diputar ketika GameForm ditutup."
- **Dipakai:** AI memberikan arahan integrasi `PemutarMusik` pada `MainForm`, termasuk pemanggilan `PutarMusikMenu()`, `Hentikan()`, dan event `FormClosed`.
- **Diubah:** Nama form, lokasi musik, dan alur navigasi disesuaikan dengan aplikasi.

### 11. Integrasi Musik pada GameForm

- **Prompt:** "Bantu saya mengintegrasikan musik gameplay ke GameForm dan menghentikannya ketika form permainan ditutup."
- **Dipakai:** AI memberikan arahan pemanggilan musik gameplay ketika form ditampilkan dan pelepasan resource ketika form ditutup.
- **Diubah:** Lokasi file `gameplay.mp3` dan pemanggilan `PemutarMusik` disesuaikan dengan struktur aplikasi.

### 12. Integrasi Gambar Buah Acak

- **Prompt:** "Bantu saya mengganti tampilan lingkaran pada permainan pecahan menjadi gambar buah PNG yang dipilih secara acak."
- **Dipakai:** AI memberikan contoh penggunaan `Random`, `Path.Combine`, `File.Exists`, `Image.FromFile`, `Bitmap`, dan `Graphics.DrawImage` untuk menampilkan buah secara acak.
- **Diubah:** Daftar nama file gambar disesuaikan dengan aset yang tersedia. Ukuran dan posisi gambar juga disesuaikan agar bagian buah terlihat di tengah area permainan.

### 13. Pengaturan Aset pada Project

- **Prompt:** "Bantu saya mengatur agar gambar buah dan file musik ikut disalin ke folder output ketika project WinForms di-build."
- **Dipakai:** AI memberikan arahan konfigurasi file `.csproj` menggunakan elemen `Content`, `Link`, dan `CopyToOutputDirectory`.
- **Diubah:** Path folder disesuaikan dengan lokasi aset `assets/images` dan `assets/audio/music` pada repository.

### 14. Debugging dan Perbaikan Kode

- **Prompt:** "Bantu saya menganalisis error ketika melakukan build project Math Ninja dan menjelaskan penyebabnya."
- **Dipakai:** AI membantu menganalisis pesan error terkait namespace, konfigurasi project, referensi package NAudio, dan konflik file hasil build.
- **Diubah:** Perbaikan dilakukan sesuai penyebab error yang ditemukan pada project, kemudian diperiksa kembali menggunakan `dotnet build`.

### 15. Pengujian dan Dokumentasi Kode

- **Prompt:** "Bantu saya memahami cara menguji fitur yang sudah dibuat dan menjelaskan kode agar bisa saya pahami untuk ujian lisan."
- **Dipakai:** AI membantu menyusun skenario pengujian, menjelaskan fungsi method dan kelas, serta memberikan arahan pemeriksaan hasil build dan aplikasi.
- **Diubah:** Hasil pengujian dicatat berdasarkan hasil yang benar-benar diperoleh ketika aplikasi dijalankan.
