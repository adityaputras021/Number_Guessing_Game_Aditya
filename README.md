# Number Guessing Game - CLI

Sebuah permainan tebak angka sederhana berbasis Command Line Interface (CLI) yang dibangun menggunakan **.NET 10**. Proyek ini merupakan implementasi dari tantangan proyek [roadmap.sh](https://roadmap.sh/projects/number-guessing-game).

## 🚀 Fitur

- **Tiga Tingkat Kesulitan**:
  - Easy: 10 kesempatan.
  - Medium: 5 kesempatan.
  - Hard: 3 kesempatan.
- **Validasi Input**: Menangani input non-angka agar program tidak *crash*.
- **Feedback Interaktif**: Memberikan petunjuk "Too High" (Terlalu Tinggi) atau "Too Low" (Terlalu Rendah).
- **Sistem Play Again**: Memungkinkan pemain untuk mengulang permainan tanpa harus menjalankan ulang aplikasi.
- **Warna Terminal**: Menggunakan styling khusus untuk mempermudah navigasi user (Info, Select, Error).

## 🛠️ Teknologi yang Digunakan

- **Bahasa Pemrograman**: C#
- **Framework**: .NET 10.0
- **IDE**: Visual Studio 2022

## 🎮 Cara Menjalankan

1. Pastikan kamu sudah menginstal [.NET SDK](https://dotnet.microsoft.com/download).
2. Clone repositori ini:
   ```bash
   git clone [https://github.com/username-kamu/number-guessing-game-aditya.git](https://github.com/username-kamu/number-guessing-game-aditya.git)
3. Masuk ke folder proyek: cd number-guessing-game-aditya
4. Jalankan aplikasi: dotnet run

## 📝 Contoh Output

Welcome to the Number Guessing Game!
Select levels : 2
You have selected Medium level, you have 5 chances
Enter your guess : 50
Too high! Try again.
