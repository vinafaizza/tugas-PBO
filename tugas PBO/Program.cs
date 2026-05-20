using System;
using System.Collections.Generic;

namespace SistemPerpustakaan
{
    class Item
    {
        public string Judul { get; set; }
        public int Tahun { get; set; }
        public Item(string judul, int tahun) { Judul = judul; Tahun = tahun; }
        public virtual void Deskripsi() => Console.WriteLine($"[Item] Judul: {Judul}, Tahun: {Tahun}");
        public void InfoItem() => Console.WriteLine($"Informasi Judul: {Judul} | Tahun: {Tahun}");
    }

    class Buku : Item
    {
        public string Penulis { get; set; }
        public Buku(string judul, int tahun, string penulis) : base(judul, tahun) { Penulis = penulis; }
        public override void Deskripsi() => Console.WriteLine($"[Buku] Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}");
        public void CekPenulis() => Console.WriteLine($"Penulis buku '{Judul}' adalah: {Penulis}");
    }

    class Majalah : Item
    {
        public int Edisi { get; set; }
        public Majalah(string judul, int tahun, int edisi) : base(judul, tahun) { Edisi = edisi; }
        public override void Deskripsi() => Console.WriteLine($"[Majalah] Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}");
        public void InfoEdisi() => Console.WriteLine($"Majalah '{Judul}' - Edisi ke-{Edisi}, Tahun {Tahun}");
    }

    class Novel : Buku
    {
        public Novel(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }
        public override void Deskripsi() => Console.WriteLine($"[Novel] Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}");
        public void BacaSinopsis()
        {
            Console.WriteLine($"Membaca sinopsis novel '{Judul}' karya {Penulis}...");
            Console.WriteLine("Sinopsis: Sebuah karya yang mengisahkan perjuangan, persahabatan, cinta.");
        }
    }

    class Komik : Buku
    {
        public Komik(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }
        public override void Deskripsi() => Console.WriteLine($"[Komik] Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}");
        public void TampilkanIlustrasi()
        {
            Console.WriteLine($"Menampilkan ilustrasi dari komik '{Judul}'...");
        }
    }

    class MajalahAnak : Majalah
    {
        public MajalahAnak(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }
        public override void Deskripsi() => Console.WriteLine($"[MajalahAnak] Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}");
        public void KategoriAnak() => Console.WriteLine($"Majalah '{Judul}' masuk kategori: Anak-anak (Usia 5-12 tahun)");
    }

    class MajalahTeknologi : Majalah
    {
        public MajalahTeknologi(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }
        public override void Deskripsi() => Console.WriteLine($"[MajalahTeknologi] Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}");
        public void TopikTeknologi()
        {
            Console.WriteLine($"Topik utama majalah teknologi '{Judul}' edisi {Edisi}:");
            Console.WriteLine("Kecerdasan Buatan, Internet of Things, Komputasi Awan");
        }
    }

    class Perpustakaan
    {
        private List<Item> daftarItem = new List<Item>();
        public void TambahItem(Item item)
        {
            daftarItem.Add(item);
            Console.WriteLine($"Item '{item.Judul}' berhasil ditambahkan ke perpustakaan.");
        }
        public void DaftarItem()
        {
  
            for (int i = 0; i < daftarItem.Count; i++) { Console.Write($"{i + 1}. "); daftarItem[i].Deskripsi(); }

        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Perpustakaan perpustakaan = new Perpustakaan();

            Novel novel1 = new Novel("Laut Bercerita", 2017, "Leila S.Chudori");
            Komik komik1 = new Komik("Detektif Conan", 1994, "Gosho Aoyama");
            Majalah majalah1 = new Majalah("National Geographic", 2022, 45);
            MajalahAnak majAnak1 = new MajalahAnak("Bobo", 2023, 12);
            MajalahTeknologi majTek1 = new MajalahTeknologi("PC Magazine", 2024, 88);

            perpustakaan.TambahItem(novel1);
            perpustakaan.TambahItem(komik1);
            perpustakaan.TambahItem(majalah1);
            perpustakaan.TambahItem(majAnak1);
            perpustakaan.TambahItem(majTek1);

            perpustakaan.DaftarItem();

            Console.WriteLine("Deskripsi pada Novel dan Majalah");
            novel1.Deskripsi();
            majalah1.Deskripsi();
            Console.WriteLine();

            Console.WriteLine("BacaSinopsis pada Novel");
            novel1.BacaSinopsis();
            Console.WriteLine();

            Console.WriteLine("Informasi Lengkap Novel");
            Console.WriteLine($"Judul  : {novel1.Judul}");
            Console.WriteLine($"Tahun  : {novel1.Tahun}");
            Console.WriteLine($"Penulis: {novel1.Penulis}");
            novel1.InfoItem();
            novel1.CekPenulis();
            Console.WriteLine();

            Console.WriteLine("TopikTeknologi pada MajalahTeknologi");
            majTek1.TopikTeknologi();
            Console.WriteLine();

            Console.WriteLine("Item bertipe Komik");
            Item itemKomik = new Komik("One Piece Vol.1", 1997, "Eiichiro Oda");
            itemKomik.Deskripsi();
            Console.WriteLine();

            List<Item> semuaItem = new List<Item>
            {
                new Novel("Harry Potter", 1997, "J.K. Rowling"),
                new Komik("Dragon Ball", 1984, "Akira Toriyama"),
                new Majalah("Tempo", 2023, 30),
                new MajalahAnak("Donal Bebek", 2023, 5),
                new MajalahTeknologi("InfoKomputer", 2024, 100)
            };
            foreach (Item item in semuaItem) item.Deskripsi();
            Console.WriteLine();

            komik1.TampilkanIlustrasi();
            majAnak1.KategoriAnak();
            majTek1.InfoEdisi();
            novel1.CekPenulis();
        }
    }
}
