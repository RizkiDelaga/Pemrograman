// =========================================================================================
// =========================================================================================
// TEORI ALGORITMA, LOGIKA, DAN OPERATOR
// =========================================================================================
// =========================================================================================





// =========================================================================================
// ALGORITMA
// =========================================================================================
    // Algoritma adalah langkah-langkah atau prosedur yang sistematis untuk menyelesaikan suatu masalah atau mencapai tujuan tertentu.
    // Dalam pemrograman, algoritma digunakan untuk merancang solusi yang efisien dan efektif.
    // Algoritma dapat diimplementasikan dalam berbagai bahasa pemrograman, termasuk C#.
    // Algoritma biasanya ditulis dalam bentuk pseudocode atau diagram alir (FLOWCHART) sebelum diubah menjadi kode program yang sebenarnya.
    // Algoritma yang baik harus jelas, terstruktur, dan mudah dipahami, sehingga dapat diikuti dan diimplementasikan dengan benar.
    
    // ---------- CONTOH PENGGUNAAN ALGORITMA PSEUDOCODE ----------
    // Contoh algoritma Pseudocode sederhana dari membuat secangkir teh:
        // deklarasi variabel: air, teh, gula, cangkir
        // langkah 1: didihkan air
        // langkah 2: masukkan teh ke dalam cangkir
        // langkah 3: tuangkan air panas ke dalam cangkir
        // langkah 4: tambahkan gula sesuai selera
        // langkah 5: aduk hingga gula larut
        // langkah 6: teh siap disajikan
        // akhir algoritma

        // PENJELASAN:
            // Dalam contoh di atas, kita mendefinisikan langkah-langkah yang diperlukan untuk membuat secangkir teh.
            // Setiap langkah dijelaskan secara rinci, mulai dari mendidihkan air hingga teh siap disajikan.


    // ---------- CONTOH PENGGUNAAN ALGORITMA FLOWCHART ----------
    // Contoh algoritma flowchart dalam pola teks dari membuat secangkir teh:
        // Mulai [Jenis pola : Terminal]
        //  |
        //  v
        // Didihkan air [Jenis pola : Process]
        //  |
        //  v
        // Masukkan teh ke dalam cangkir [Jenis pola : Process]
        //  |
        //  v
        // Tuangkan air panas ke dalam cangkir [Jenis pola : Process]
        //  |
        //  v
        // tambahkan gula sesuai selera [Jenis pola : Decision]
        //  |
        //  v
        // Tambahkan gula sesuai selera [Jenis pola : Process]
        //  |
        //  v
        // Aduk hingga gula larut [Jenis pola : Process]
        //  |
        //  v
        // Teh siap disajikan [Jenis pola : Process]
        //  |
        //  v
        // Selesai [Jenis pola : Terminal]

        // PENJELASAN:
            // Dalam contoh di atas, kita menggunakan pola teks untuk menggambarkan alur proses pembuatan secangkir teh.
            // Setiap langkah diwakili oleh jenis pola tertentu, seperti Terminal untuk awal dan akhir, Process untuk langkah-langkah proses, dan Decision untuk pengambilan keputusan.
            // Alur proses digambarkan dengan panah yang menunjukkan urutan langkah-langkah yang harus diikuti.
            // Flowchart membantu memvisualisasikan algoritma dengan cara yang lebih mudah dipahami dan diikuti.





// =========================================================================================
// LOGIKA
// =========================================================================================
    // Logika adalah cabang filsafat dan matematika yang mempelajari prinsip-prinsip penalaran yang benar.
    // Dalam konteks pemrograman, logika digunakan untuk membuat keputusan berdasarkan kondisi tertentu.
    // Logika dalam pemrograman sering kali diimplementasikan melalui struktur kontrol seperti if-else, switch-case, dan loop.
    // Logika juga melibatkan penggunaan operator logika seperti AND, OR, dan NOT untuk menggabungkan atau memodifikasi kondisi.
    // Pemahaman logika yang baik sangat penting dalam pengembangan perangkat lunak, karena membantu dalam merancang algoritma yang efektif dan efisien.





// =========================================================================================
// OPERATOR
// =========================================================================================
    // Operator adalah simbol atau karakter khusus yang digunakan untuk melakukan operasi tertentu pada satu atau lebih operand (nilai atau variabel).
    // Dalam pemrograman, operator digunakan untuk melakukan berbagai jenis operasi, termasuk operasi matematika, logika, dan perbandingan.
    // Beberapa jenis operator yang umum digunakan dalam pemrograman meliputi:
        // 1. Operator Aritmatika: Digunakan untuk melakukan operasi matematika dasar seperti penjumlahan (+), pengurangan (-), perkalian (*), pembagian (/), dan modulus (%).
        // 2. Operator Perbandingan: Digunakan untuk membandingkan dua nilai, seperti sama dengan (==), tidak sama dengan (!=), lebih besar dari (>), lebih kecil dari (<), lebih besar atau sama dengan (>=), dan lebih kecil atau sama dengan (<=).
        // 3. Operator Logika: Digunakan untuk menggabungkan atau memodifikasi kondisi logika, seperti AND (&&), OR (||), dan NOT (!).
        // 4. Operator Penugasan: Digunakan untuk menetapkan nilai ke variabel, seperti sama dengan (=), tambah dan tetapkan (+=), kurangi dan tetapkan (-=), kalikan dan tetapkan (*=), bagi dan tetapkan (/=), dan modulus dan tetapkan (%=).
    // Pemahaman tentang operator sangat penting dalam pemrograman, karena mereka memungkinkan kita untuk melakukan berbagai operasi yang diperlukan dalam pengembangan perangkat lunak.

    // ---------- CONTOH PENGGUNAAN OPERATOR ----------
    // 1. Operator Aritmatika
        int a = 10;
        int b = 5;
        int penjumlahan = a + b; // Hasil: 15
        int pengurangan = a - b; // Hasil: 5
        int perkalian = a * b; // Hasil: 50
        int pembagian = a / b; // Hasil: 2
        int modulus = a % b; // Hasil: 0
        // PENJELASAN:
            // Maksud simbol + adalah penjumlahan, - adalah pengurangan, * adalah perkalian, / adalah pembagian, % adalah modulus (sisa bagi)
            // Operator aritmatika digunakan untuk melakukan operasi matematika dasar pada nilai numerik.
            // Dalam contoh di atas, kita mendeklarasikan dua variabel integer, a dan b, dengan nilai 10 dan 5.
            // Kemudian, kita menggunakan operator aritmatika untuk melakukan penjumlahan, pengurangan, perkalian, pembagian, dan modulus pada kedua variabel tersebut.
            // Hasil dari setiap operasi disimpan dalam variabel baru (penjumlahan, pengurangan, perkalian, pembagian, modulus) yang dapat digunakan atau ditampilkan sesuai kebutuhan.
            // Operator aritmatika ini sangat umum digunakan dalam berbagai aplikasi pemrograman yang melibatkan perhitungan matematika.
        
    // 2. Operator Perbandingan
        bool isEqual = (a == b); // Hasil: false
        bool isNotEqual = (a != b); // Hasil: true
        bool isGreater = (a > b); // Hasil: true
        bool isLess = (a < b); // Hasil: false
        bool isGreaterOrEqual = (a >= b); // Hasil: true
        bool isLessOrEqual = (a <= b); // Hasil: false
        // PENJELASAN:
            // Maksud simbol == adalah "sama dengan", != adalah "tidak sama dengan", > adalah "lebih besar dari", < adalah "lebih kecil dari", >= adalah "lebih besar atau sama dengan", <= adalah "lebih kecil atau sama dengan"
        
    // 3. Operator Logika
        bool condition1 = true;
        bool condition2 = false;
        bool andResult = condition1 && condition2; // Hasil: false
        bool orResult = condition1 || condition2; // Hasil: true
        bool notResult = !condition1; // Hasil: false
        // PENJELASAN:
            // Maksud simbol && adalah "AND", || adalah "OR", ! adalah "NOT"
            // Operator AND (&&) menghasilkan true hanya jika kedua kondisi bernilai true.
            // Operator OR (||) menghasilkan true jika salah satu atau kedua kondisi bernilai true.
            // Operator NOT (!) membalikkan nilai kondisi, sehingga true menjadi false dan sebaliknya.
        
    // 4. Operator Penugasan
        int c = 20;
        c += 5; // c sekarang bernilai 25 (setara dengan c = c + 5)
        c -= 10; // c sekarang bernilai 15 (setara dengan c = c - 10)
        c *= 2; // c sekarang bernilai 30 (setara dengan c = c * 2)
        c /= 3; // c sekarang bernilai 10 (setara dengan c = c / 3)
        c %= 4; // c sekarang bernilai 2 (setara dengan c = c % 4)
        // PENJELASAN:
            // Operator penugasan seperti +=, -=, *=, /=, dan %= digunakan untuk memodifikasi nilai variabel dengan cara yang lebih singkat.
            // Misalnya, c += 5 menambahkan 5 ke nilai saat ini dari c, sehingga c menjadi 25 jika awalnya 20.
            // Demikian pula, c -= 10 mengurangi 10 dari nilai saat ini, c *= 2 mengalikan nilai saat ini dengan 2, c /= 3 membagi nilai saat ini dengan 3, dan c %= 4 memberikan sisa pembagian nilai saat ini dengan 4.
            // Operator penugasan ini membantu membuat kode lebih ringkas dan mudah dibaca.
            // Note: Pastikan untuk memahami cara kerja setiap operator dan penggunaannya dalam konteks yang sesuai untuk menghindari kesalahan dalam logika program.
            // Selain itu, operator-operator ini dapat digunakan dalam berbagai tipe data, seperti integer dan double, tergantung pada konteks penggunaannya.
