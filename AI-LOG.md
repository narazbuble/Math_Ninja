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

## Entri Dhanishara

### 1. Hierarki Soal (Soal, SoalPecahan, SoalCerita)

- **Prompt:** "Bantu saya mengerjakan bagian saya: abstract class Soal, SoalPecahan, dan SoalCerita (K3). Apa yang harus dikerjakan dulu?"
- **Dipakai:** AI memberi struktur abstract class `Soal` dengan method abstract `CekJawaban()`, constructor chaining, dan pengecekan jawaban pecahan dengan perkalian silang di `SoalPecahan`.
- **Diubah:** Kode direvisi agar sesuai proposal (K3) dan namespace `MathNinja.Logika`.

### 2. Logika Slicing (ObjekPotong)

- **Prompt:** "Lanjutkan ke ObjekPotong: logika tebasan untuk membagi buah menjadi bagian sama besar."
- **Dipakai:** AI memberi logika `ObjekPotong`: sudut potongan dari `Math.Atan2`, validasi tebasan lewat titik tengah, pengecekan bagian sama besar dengan toleransi sudut, dan `CariIndeksBagian()` untuk memilih bagian yang diklik.
- **Diubah:** Draf awal ditulis ulang karena ada kesalahan. Logika dipisahkan dari `System.Windows.Forms` (K7) dan umpan balik diubah ke bahasa Inggris.

### 3. Soal dan Materi Pecahan

- **Prompt:** "Buatkan 10 soal pecahan beserta pembahasan dan materi pecahan."
- **Dipakai:** AI menyusun `DataSoalPecahan` (soal, pembahasan) dan `MateriPecahan` (kartu materi).
- **Diubah:** Soal disesuaikan menjadi sederhana dengan ilustrasi buah saja, tanpa kata selain "fruit", ditulis dalam bahasa Inggris gaya Cambridge, dan dibagi per level (Easy 4, Medium 3, Hard 3).

### 4. Struktur Level dan Soal Bangun Datar

- **Prompt:** "Menurutmu satu level bagusnya berapa soal dan pembagiannya bagaimana?" dan "Gunakan soal bangun datar yang sudah ada sebagai acuan, ubah seperlunya."
- **Dipakai:** AI mengusulkan 10 soal per level dan menyusun `DataSoalBangunDatar` (20 soal) dengan gaya soal langsung, cerita singkat, dan cerita panjang. Kunci jawaban A–D disebar merata.
- **Diubah:** Pembagian level (pecahan 4/3/3, bangun datar 6/7/7) dan definisi tingkat kesulitan ditentukan kelompok. Soal dari draf Rizqy dijadikan acuan, soal klasifikasi bangun dihapus, dan semua teks diterjemahkan ke bahasa Inggris.

### 5. Layar Permainan (GameForm / UILevel)

- **Prompt:** "Bagaimana UILevel? Saya sudah punya draf GameForm-nya."
- **Dipakai:** AI menjelaskan peran UILevel dan menyusun `GameForm`: input mouse untuk tebasan, penggambaran buah, alur soal Phase 1 ke Phase 2, dan penyimpanan skor.
- **Diubah:** `GameForm` digabung dengan soal bangun datar, gambar buah acak, dan musik gameplay yang sudah ada di project.

### 6. Perombakan Tampilan (Tema, MainForm, HighScoreForm, PetunjukForm, ClueGeometri)

- **Prompt:** "Bagaimana agar tampilannya bagus dan menarik, tidak seperti form template? Tombol clue muncul dari buah yang terpotong lalu pindah ke pojok. Penjelasan jawaban salah terpotong. Ubah semuanya ke bahasa Inggris."
- **Dipakai:** AI menyusun `Tema.cs` (palet warna, kontrol bulat), animasi clue, ilustrasi bangun datar Phase 2, kartu penjelasan jawaban yang bisa di-scroll, layar Home dengan penjelasan, How to Play, High Scores, dan `ClueGeometri` (clue berupa rumus dan tips, bukan jawaban).
- **Diubah:** Arah desain mengikuti gambar referensi dan permintaan saya: tombol Petunjuk di Home berisi cara bermain, sedangkan clue soal didapat setelah menyelesaikan Phase 1. Syarat mendapat clue adalah minimal separuh soal Phase 1 benar.

### 7. Debugging dan Perbaikan Build

- **Prompt:** Hasil `dotnet build` dan `dotnet run` yang error saya tempel, lalu saya tanya penyebabnya.
- **Dipakai:** AI membantu menemukan penyebab error: file `GameForm.cs` tertukar isi dengan `ObjekPotong.cs`, project Logic belum punya `.csproj`, enum `ControlStyles` yang salah nama, dan aturan WFO1000 pada properti kontrol.
- **Diubah:** Struktur folder, `.csproj` project Logic, referensi antarproject, dan properti kontrol diperbaiki, lalu diperiksa kembali dengan `dotnet build`.
