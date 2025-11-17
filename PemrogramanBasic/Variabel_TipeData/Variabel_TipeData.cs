// =========================================================================================
// =========================================================================================
// TEORI VARIABEL DAN TIPE DATA DALAM C#
// =========================================================================================
// =========================================================================================





// =========================================================================================
// DEFINISI VARIABEL
// =========================================================================================
    // Variabel adalah wadah untuk menyimpan data. Dalam C#, setiap variabel harus memiliki tipe data tertentu.
    // Variabel digunakan untuk menyimpan informasi yang dapat digunakan dan dimanipulasi dalam program.
    // Variabel dapat menyimpan berbagai jenis data, seperti angka, teks, karakter, atau nilai boolean (true/false).
    // Variabel dapat diubah nilainya selama program berjalan, memungkinkan fleksibilitas dalam pengolahan data.





// =========================================================================================
// MACAM-MACAM TIPE DATA
// =========================================================================================
    // int ==> menyimpan bilangan bulat (bilangan bulat), tanpa desimal, seperti 123 atau -123
    // double ==> menyimpan angka floating point, dengan desimal, seperti 19,99 atau -19,99
    // char ==> menyimpan karakter tunggal, seperti 'a' atau 'B'. Nilai karakter diapit oleh tanda kutip tunggal.
    // string ==> menyimpan teks, seperti "Halo Dunia". Nilai string diapit tanda kutip ganda
    // bool ==> menyimpan nilai dengan dua status: True atau False

    // ---------- VARIABEL INT ----------
    int myInt = 10; // Integer (bilangan bulat positif)
    int myInt2 = -10; // Integer (bilangan bulat negatif)
    int myInt3 = 0; // Integer (nol)
            // PENJELASAN: Dalam contoh di atas, kita mendeklarasikan dua variabel dengan tipe data int (integer).
            // Variabel pertama, myInt, diinisialisasi dengan nilai 10, sedangkan variabel kedua, myInt2, diinisialisasi dengan nilai -10.
            // Variabel int dapat menyimpan bilangan bulat positif dan negatif, serta nol. 
            // Perhatikan bahwa nilai integer tidak memiliki desimal.
            // Variabel int digunakan ketika kita hanya membutuhkan bilangan bulat tanpa bagian desimal.

    // ---------- VARIABEL DOUBLE ----------
    double myDouble = 19.99; // Double (bilangan desimal positif)
    double myDouble2 = -19.99; // Double (bilangan desimal negatif)
    double myDouble3 = 0.0; // Double (nol)
            // PENJELASAN: Dalam contoh di atas, kita mendeklarasikan dua variabel dengan tipe data double (bilangan desimal).
            // Variabel pertama, myDouble, diinisialisasi dengan nilai 19.99, sedangkan variabel kedua, myDouble2, diinisialisasi dengan nilai -19.99.
            // Variabel double dapat menyimpan bilangan desimal positif dan negatif, serta nol.
            // Perhatikan bahwa nilai desimal diakhiri dengan titik (.) untuk memisahkan bagian bilangan bulat dan desimal.
            // Variabel double digunakan ketika kita membutuhkan presisi lebih tinggi dalam menyimpan angka desimal.
    
    // ---------- VARIABEL CHAR ----------
    char myChar = 'A'; // Char (karakter tunggal)
    char myChar2 = 'b'; // Char (karakter tunggal)
    char myChar3 = '1'; // Char (karakter angka)
    char myChar4 = '#'; // Char (karakter simbol)
            // PENJELASAN: Dalam contoh di atas, kita mendeklarasikan beberapa variabel dengan tipe data char (karakter tunggal).
            // Variabel pertama, myChar, diinisialisasi dengan karakter 'A', sedangkan variabel kedua, myChar2, diinisialisasi dengan karakter 'b'.
            // Variabel char dapat menyimpan karakter tunggal, termasuk huruf besar dan kecil, angka, serta simbol.
            // Perhatikan bahwa nilai karakter diapit oleh tanda kutip tunggal (' ').
            // Variabel char digunakan ketika kita hanya perlu menyimpan satu karakter saja.
    
    // ---------- VARIABEL STRING ----------
    string myString = "Hello, World!"; // String (teks)
    string myString2 = "12345"; // String (teks angka)
    string myString3 = "This is a string with spaces."; // String (teks dengan spasi)
            // PENJELASAN: Dalam contoh di atas, kita mendeklarasikan beberapa variabel dengan tipe data string (teks).
            // Variabel pertama, myString, diinisialisasi dengan teks "Hello, World!", sedangkan variabel kedua, myString2, diinisialisasi dengan teks "12345".
            // Variabel string dapat menyimpan teks yang terdiri dari satu atau lebih karakter, termasuk huruf, angka, spasi, dan simbol.
            // Perhatikan bahwa nilai string diapit oleh tanda kutip ganda (" ").
            // Variabel string digunakan ketika kita perlu menyimpan teks atau kalimat yang lebih panjang.
    
    // ---------- VARIABEL BOOL ----------
    bool myBool = true; // Boolean (true)
    bool myBool2 = false; // Boolean (false)
            // PENJELASAN: Dalam contoh di atas, kita mendeklarasikan dua variabel dengan tipe data bool (boolean).
            // Variabel pertama, myBool, diinisialisasi dengan nilai true, sedangkan variabel kedua, myBool2, diinisialisasi dengan nilai false.
            // Variabel bool hanya dapat menyimpan dua nilai: true (benar) atau false (salah).
            // Variabel bool sering digunakan dalam kondisi logika dan pengambilan keputusan dalam program.
            // Misalnya, kita dapat menggunakan variabel bool untuk menentukan apakah suatu kondisi terpenuhi atau tidak.





// =========================================================================================
// CARA PENGGUNAAN VARIABEL
// =========================================================================================
    // Dalam C#, variabel harus dideklarasikan sebelum digunakan. Deklarasi variabel melibatkan penentuan tipe data dan nama variabel.
    // Setelah deklarasi, variabel dapat diisi dengan nilai dan digunakan dalam operasi atau perhitungan.
    // Penamaan variabel bebas, tetapi sebaiknya menggunakan nama yang deskriptif dan mudah dimengerti.
    // Namun harus mengikuti aturan tertentu, seperti tidak boleh menggunakan spasi atau karakter khusus, dan harus dimulai dengan huruf atau garis bawah (_).

    // ---------- ATURAN PENAMAAN VARIABEL ----------
        //  1. Nama variabel harus dimulai dengan huruf (A-Z, a-z) atau garis bawah (_).
        //  2. Setelah karakter pertama, nama variabel dapat berisi huruf, angka (0-9), atau garis bawah (_).
        //  3. Nama variabel tidak boleh mengandung spasi atau karakter khusus seperti !, @, #, $, %, ^, &, *, (, ), -, +, =, {, }, [, ], |, \, :, ;, ", ', <, >, ,, ., ?, /.
        //  4. Nama variabel bersifat case-sensitive, artinya "umur" dan "Umur" dianggap sebagai variabel yang berbeda.
        //  5. Hindari menggunakan kata kunci (keywords) yang sudah ada dalam bahasa C# sebagai nama variabel, seperti "int", "string", "if", "else", dll.

        //  Contoh penamaan variabel yang benar: "umur", "tinggiBadan", "namaDepan", "isStudent", "grade"
        //  Contoh penamaan variabel yang salah: "2umur", "tinggi-badan", "nama depan", "is Student", "grade!"

    // Note:
        // Variabel dapat dideklarasikan dengan atau tanpa memberikan nilai awal (inisialisasi).
        // Jika variabel dideklarasikan tanpa nilai awal, nilainya akan menjadi default sesuai dengan tipe data.
        // Misalnya, variabel int akan memiliki nilai default 0, double akan memiliki nilai default 0.0, bool akan memiliki nilai default false, dan string akan memiliki nilai default null.
        // Namun, sebaiknya selalu memberikan nilai awal pada variabel untuk menghindari penggunaan nilai yang tidak terdefinisi.

    // ----- CONTOH DEKLARASI VARIABEL TANPA NILAI AWAL-----
    string namaSekolah; // String (teks)
    int umurSekolah; // Integer (bilangan bulat)
    double nilaiRerataSekolah; // Double (bilangan desimal)
    char inisial; // Char (karakter)
    bool status; // Boolean (true/false)

        // Setelah deklarasi, kita dapat memberikan nilai atau memanipulasi nilai pada variabel:
        namaSekolah = "SMA Negeri 1"; // Memberikan nilai pada variabel namaSekolah
        umurSekolah = 50; // Memberikan nilai pada variabel umurSekolah
        nilaiRerataSekolah = 85.5; // Memberikan nilai pada variabel nilaiRerataSekolah
        inisial = 'S'; // Memberikan nilai pada variabel inisial
        status = true; // Memberikan nilai pada variabel status
            // Variabel di atas sekarang memiliki nilai yang telah ditetapkan.
            // Variabel dapat digunakan dalam operasi matematika, penggabungan string, atau kondisi logika.

    // ----- CONTOH DEKLARASI VARIABEL DENGAN NILAI AWAL -----
    string nama = "John"; // String (teks)
    int umur = 30; // Integer (bilangan bulat)
    double tinggi = 170.5; // Double (bilangan desimal)
    char grade = 'A'; // Char (karakter)
    bool statusPelajar = true; // Boolean (true/false)
        // Variabel di atas langsung diinisialisasi dengan nilai saat deklarasi.
        // Variabel sekarang memiliki nilai yang telah ditetapkan sejak awal deklarasi.
        // Variabel dapat digunakan dalam operasi matematika, penggabungan string, atau kondisi logika.