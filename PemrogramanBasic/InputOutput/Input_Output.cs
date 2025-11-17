// =========================================================================================
// =========================================================================================
// TEORI INPUT DAN OUTPUT
// =========================================================================================
// =========================================================================================





// =========================================================================================
// INPUT
// =========================================================================================
    // Input adalah data atau informasi yang dimasukkan ke dalam sistem atau program untuk diproses.
    // Dalam konteks pemrograman, input biasanya berasal dari pengguna melalui berbagai metode, seperti keyboard, mouse, atau perangkat lainnya.
    // Input dapat berupa teks, angka, gambar, suara, atau jenis data lainnya.
    // Program akan menerima input ini dan menggunakannya untuk melakukan operasi atau menghasilkan output yang diinginkan.
    // Contoh umum dari input dalam pemrograman adalah membaca data dari file, menerima masukan dari pengguna melalui formulir web, atau menangkap data sensor dari perangkat keras.
    
    // ---------- CONTOH PENGGUNAAN INPUT DALAM C# ----------
    // Berikut adalah contoh sederhana penggunaan input dalam bahasa pemrograman C#:
    // ReadLine() digunakan untuk membaca input dari pengguna

        Console.Write("Masukkan nama Anda: "); // Menampilkan pesan kepada pengguna
        string nama = Console.ReadLine(); // Membaca input dari pengguna
        Console.WriteLine("Halo, " + nama + "! Selamat datang di dunia pemrograman C#."); // Menampilkan output

        // PENJELASAN:
            // Dalam contoh di atas, program meminta pengguna untuk memasukkan nama mereka.
            // Fungsi Console.ReadLine() digunakan untuk membaca input yang diberikan oleh pengguna melalui keyboard.
            // Input tersebut kemudian disimpan dalam variabel 'nama' dan digunakan untuk menampilkan pesan selamat datang.
            // Ini adalah contoh dasar bagaimana input dapat digunakan dalam pemrograman untuk berinteraksi dengan pengguna dan memproses data yang mereka berikan. 

// =========================================================================================
// OUTPUT
// =========================================================================================    
    // Output adalah data atau informasi yang dihasilkan oleh sistem atau program setelah memproses input.
    // Dalam konteks pemrograman, output biasanya ditampilkan kepada pengguna melalui berbagai metode, seperti layar monitor, printer, atau perangkat lainnya.
    // Output dapat berupa teks, angka, gambar, suara, atau jenis data lainnya.
    // Program akan menghasilkan output berdasarkan logika dan operasi yang telah diterapkan pada input yang diterima.
    // Contoh umum dari output dalam pemrograman adalah menampilkan hasil perhitungan di layar, mencetak laporan, atau menyimpan data ke file.
    
    // ---------- CONTOH PENGGUNAAN OUTPUT DALAM C# ----------
    // Berikut adalah contoh sederhana penggunaan output dalam bahasa pemrograman C#:
    // WriteLine() digunakan untuk menampilkan output ke layar
    
        // Mendefinisikan variabel
        string nama = "Alice";
        int umur = 25;
        // Menampilkan output ke layar
        Console.WriteLine("Nama: " + nama);
        Console.WriteLine("Umur: " + umur + " tahun"); 
        Console.WriteLine("Selamat datang di dunia pemrograman C#!");
        // PENJELASAN:
            // Dalam contoh di atas, program mendefinisikan dua variabel, 'nama' dan 'umur', dengan nilai "Alice" dan 25.
            // Fungsi Console.WriteLine() digunakan untuk menampilkan output ke layar monitor.
            // Output tersebut mencakup informasi tentang nama dan umur, serta pesan selamat datang.
            // Ini adalah contoh dasar bagaimana output dapat digunakan dalam pemrograman untuk menyampaikan informasi kepada pengguna berdasarkan data yang telah diproses.
