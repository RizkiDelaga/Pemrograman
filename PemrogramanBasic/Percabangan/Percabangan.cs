// =========================================================================================
// =========================================================================================
// TEORI PERCABANGAN
// =========================================================================================
// =========================================================================================





// =========================================================================================
// DEFINISI PERCABANGAN
// =========================================================================================
    // Percabangan adalah struktur kontrol dalam pemrograman yang memungkinkan program untuk mengambil keputusan berdasarkan kondisi tertentu.
    // Percabangan memungkinkan program untuk mengeksekusi blok kode yang berbeda tergantung pada hasil evaluasi kondisi.
    // Dalam C#, percabangan dapat diimplementasikan menggunakan pernyataan if, else if, else, dan switch.
    // Percabangan sangat penting dalam pemrograman karena memungkinkan program untuk beradaptasi dengan berbagai situasi dan menghasilkan output yang sesuai berdasarkan input atau kondisi yang diberikan.
    // Dengan menggunakan percabangan, kita dapat membuat program yang lebih dinamis dan responsif terhadap perubahan kondisi selama eksekusi.
    // Percabangan memungkinkan program untuk mengeksekusi blok kode yang berbeda berdasarkan kondisi tertentu, sehingga program dapat beradaptasi dengan berbagai situasi dan menghasilkan output yang sesuai.
    // Percabangan juga membantu dalam mengelola alur logika program, membuatnya lebih mudah dipahami dan dipelihara.



// =========================================================================================
// MACAM-MACAM PERCABANGAN
// =========================================================================================
    // 1. if else statement
        //   a. if statement ==> digunakan untuk mengeksekusi blok kode jika kondisi tertentu bernilai true.
        //   b. else if statement ==> digunakan untuk mengeksekusi blok kode alternatif jika kondisi sebelumnya bernilai false dan kondisi baru bernilai true.
        //   c. else statement ==> digunakan untuk mengeksekusi blok kode jika semua kondisi sebelumnya bernilai false.
    // 2. switch case statement
        // digunakan untuk mengeksekusi salah satu dari beberapa blok kode berdasarkan nilai dari sebuah variabel atau ekspresi. Setiap blok kode dalam switch disebut case, dan program akan mengeksekusi blok kode yang sesuai dengan nilai variabel atau ekspresi yang diberikan.
    // 3. Ternary Operator
        // adalah operator kondisional yang digunakan untuk mengeksekusi salah satu dari dua ekspresi berdasarkan kondisi tertentu. Operator ini sering digunakan sebagai alternatif singkat untuk pernyataan if-else sederhana.
        // Format umum dari operator ternary adalah: kondisi ? ekspresi1 : ekspresi2;
        // Jika kondisi bernilai true, maka ekspresi1 akan dieksekusi; jika kondisi bernilai false, maka ekspresi2 akan dieksekusi.
    // 4. try-catch statement
        // digunakan untuk menangani pengecualian (error) yang mungkin terjadi selama eksekusi program. Blok try berisi kode yang mungkin menghasilkan pengecualian, sedangkan blok catch berisi kode yang akan dieksekusi jika pengecualian terjadi. Ini memungkinkan program untuk tetap berjalan meskipun ada kesalahan, dan memberikan cara untuk mengelola kesalahan dengan lebih baik.



// =========================================================================================
// CONTOH PERCABANGAN
// =========================================================================================
// ----- CONTOH PERCABANGAN IF ELSE -----
    int nilai = 85; // Nilai yang akan diperiksa

    if (nilai >= 90) // Kondisi pertama
    {
        Console.WriteLine("Nilai Anda: A"); // Menampilkan hasil jika kondisi pertama terpenuhi
    }
    else if (nilai >= 80) // Kondisi kedua
    {
        Console.WriteLine("Nilai Anda: B"); // Menampilkan hasil jika kondisi kedua terpenuhi
    }
    else if (nilai >= 70) // Kondisi ketiga
    {
        Console.WriteLine("Nilai Anda: C"); // Menampilkan hasil jika kondisi ketiga terpenuhi
    }
    else if (nilai >= 60) // Kondisi keempat
    {
        Console.WriteLine("Nilai Anda: D"); // Menampilkan hasil jika kondisi keempat terpenuhi
    }
    else // Jika semua kondisi di atas bernilai false
    {
        Console.WriteLine("Nilai Anda: E"); // Menampilkan hasil jika tidak ada kondisi yang terpenuhi
    }
    // PENJELASAN:
        // Dalam contoh di atas, kita menggunakan percabangan if-else untuk menentukan nilai huruf berdasarkan nilai numerik.
        // Variabel nilai diatur ke 85, sehingga program akan mengeksekusi blok kode yang sesuai dengan kondisi kedua (nilai >= 80).
        // Program akan mencetak "Nilai Anda: B".
        // Jika nilai diubah menjadi 95, maka program akan mengeksekusi blok kode pertama dan mencetak "Nilai Anda: A".
        // Jika nilai diubah menjadi 50, maka program akan mengeksekusi blok kode terakhir (else) dan mencetak "Nilai Anda: E".
        // Percabangan if-else ini memungkinkan kita untuk menangani berbagai kondisi dan memberikan output yang sesuai berdasarkan nilai yang diberikan.

// ----- CONTOH PERCABANGAN SWITCH CASE -----
    int hari = 3; // Misalnya, 1 = Senin, 2 = Selasa, ..., 7 = Minggu
    string namaHari; // Variabel untuk menyimpan nama hari
    switch (hari) // Percabangan switch berdasarkan nilai hari
    {
        case 1: // Jika hari = 1
            namaHari = "Senin"; // Memasukkan nama hari Senin ke variabel namaHari
            break; // Mengakhiri blok switch
        case 2: // Jika hari = 2
            namaHari = "Selasa"; // Memasukkan nama hari Selasa ke variabel namaHari
            break; // Mengakhiri blok switch
        case 3: // Jika hari = 3
            namaHari = "Rabu"; // Memasukkan nama hari Rabu ke variabel namaHari
            break; // Mengakhiri blok switch
        case 4: // Jika hari = 4
            namaHari = "Kamis"; // Memasukkan nama hari Kamis ke variabel namaHari
            break; // Mengakhiri blok switch
        case 5: // Jika hari = 5
            namaHari = "Jumat"; // Memasukkan nama hari Jumat ke variabel namaHari
            break; // Mengakhiri blok switch
        case 6: // Jika hari = 6
            namaHari = "Sabtu"; // Memasukkan nama hari Sabtu ke variabel namaHari
            break; // Mengakhiri blok switch
        case 7: // Jika hari = 7
            namaHari = "Minggu"; // Memasukkan nama hari Minggu ke variabel namaHari
            break; // Mengakhiri blok switch
        default: // Jika nilai hari tidak sesuai dengan case di atas
            namaHari = "Hari tidak valid"; // Memasukkan pesan hari tidak valid ke variabel namaHari
            break; // Mengakhiri blok switch
    }
    Console.WriteLine("Hari ke-" + hari + " adalah " + namaHari); // Menampilkan hasil
    // PENJELASAN:
        // Dalam contoh di atas, kita menggunakan percabangan switch-case untuk menentukan nama hari berdasarkan nomor hari (1-7).
        // Variabel hari diatur ke 3, sehingga program akan mengeksekusi blok kode yang sesuai dengan case 3.
        // Program akan mencetak "Hari ke-3 adalah Rabu".
        // Jika nilai hari tidak sesuai dengan salah satu case (misalnya 8), maka blok kode dalam default akan dieksekusi, mencetak "Hari tidak valid".
        // Percabangan switch-case ini memudahkan pengelolaan banyak kondisi berdasarkan nilai variabel tertentu.

// ----- CONTOH PERCABANGAN TERNARY OPERATOR -----
    int age = 20; // Usia yang akan diperiksa
    string eligibility = (age >= 18) ? "Dewasa" : "Anak-anak"; // Menggunakan operator ternary untuk menentukan status berdasarkan usia, jika age >= 18 maka "Dewasa", jika tidak maka "Anak-anak". Lalu hasilnya disimpan di variabel eligibility
    Console.WriteLine("Status: " + eligibility); // Menampilkan hasil
    // PENJELASAN:
        // Dalam contoh di atas, kita menggunakan operator ternary untuk menentukan status berdasarkan usia.
        // Kondisi yang diperiksa adalah apakah age (usia) lebih besar atau sama dengan 18.
        // Jika kondisi tersebut bernilai true, maka variabel eligibility akan diisi dengan string "Dewasa".
        // Jika kondisi tersebut bernilai false, maka variabel eligibility akan diisi dengan string "Anak-anak".
        // Program kemudian mencetak status berdasarkan nilai dari variabel eligibility.

// ----- CONTOH PERCABANGAN TRY CATCH -----
    try // Blok try untuk mencoba menjalankan kode yang mungkin menyebabkan pengecualian
    {
        int[] numbers = { 1, 2, 3 }; // Deklarasi array dengan 3 elemen
        Console.WriteLine(numbers[5]); // Ini akan menyebabkan IndexOutOfRangeException karena indeks 5 tidak ada dalam array (numbers hanya memiliki indeks 0, 1, dan 2)
    }
    catch (IndexOutOfRangeException ex) // Blok catch untuk menangani pengecualian IndexOutOfRangeException yang mungkin terjadi di blok try di atas
    {
        Console.WriteLine("Terjadi kesalahan: " + ex.Message); // Menampilkan pesan kesalahan yang terjadi
    }
    // PENJELASAN:
        // Dalam contoh di atas, kita menggunakan blok try-catch untuk menangani pengecualian yang mungkin terjadi selama eksekusi program.
        // Blok try berisi kode yang mencoba mengakses elemen ke-5 dari array numbers, yang hanya memiliki 3 elemen (indeks 0, 1, dan 2).
        // Karena indeks 5 tidak ada dalam array, ini akan menyebabkan pengecualian IndexOutOfRangeException.
        // Blok catch menangkap pengecualian tersebut dan mencetak pesan kesalahan yang menjelaskan apa yang terjadi.
        // Dengan menggunakan try-catch, program dapat tetap berjalan meskipun terjadi kesalahan, dan memberikan cara untuk mengelola kesalahan dengan lebih baik.
