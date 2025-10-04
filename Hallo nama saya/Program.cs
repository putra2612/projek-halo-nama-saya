// See https://aka.ms/new-console-template for more information
Console.WriteLine("Halo,nama saya adalah Ramadhan putra!");
Console.WriteLine("Saya kuliah pada jurusan Teknik Infomatika di Universitas Pilita Bangsa");
Console.WriteLine("Saya memiliki hobi Lari");
        // Input data dari user
        Console.Write("Masukkan Nama: ");
        string nama = Console.ReadLine();

        Console.Write("Masukkan Program Studi: ");
        string prodi = Console.ReadLine();

        Console.Write("Masukkan Nama Kampus: ");
        string kampus = Console.ReadLine();

        Console.Write("Masukkan Hobi: ");
        string hobi = Console.ReadLine();

        // Output data
        Console.WriteLine("\n=== Data Mahasiswa ===");
        Console.WriteLine("Nama          : " + nama);
        Console.WriteLine("Program Studi : " + prodi);
        Console.WriteLine("Nama Kampus   : " + kampus);
        Console.WriteLine("Hobi          : " + hobi);
