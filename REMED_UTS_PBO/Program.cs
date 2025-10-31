using System;
using System.Collections.Generic;

// ABSTRAKSI - Interface
interface IBarang
{
    bool Masuk(int jumlah);
    bool Keluar(int jumlah);
}

// ABSTRAKSI - Abstract Class & ENKAPSULASI
abstract class Barang : IBarang
{
    public string Kode { get; set; }
    public string Nama { get; set; }
    public int Stok { get; private set; } // ENKAPSULASI - private set

    public Barang(string kode, string nama, int stok)
    {
        Kode = kode;
        Nama = nama;
        Stok = stok;
    }

    protected void SetStok(int jumlah)
    {
        Stok += jumlah;
    }

    public bool Masuk(int jumlah)
    {
        if (jumlah <= 0) return false;
        SetStok(jumlah);
        return true;
    }

    public abstract bool Keluar(int jumlah); // Abstract method
}

// PEWARISAN - Barang Umum
class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stok) : base(kode, nama, stok) { }

    // POLIMORFISME - Override
    public override bool Keluar(int jumlah)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Gagal: Jumlah harus lebih dari 0");
            return false;
        }
        if (jumlah > Stok)
        {
            Console.WriteLine($"Gagal: Stok tidak cukup (tersedia: {Stok})");
            return false;
        }
        SetStok(-jumlah);
        return true;
    }

    public string JenisBarang() => "Barang Umum";
}

// PEWARISAN - Barang Mudah Pecah
class BarangPecah : Barang
{
    public BarangPecah(string kode, string nama, int stok) : base(kode, nama, stok) { }

    // POLIMORFISME - Override dengan aturan max 10
    public override bool Keluar(int jumlah)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Gagal: Jumlah harus lebih dari 0");
            return false;
        }
        if (jumlah > 10)
        {
            Console.WriteLine("Gagal: Barang pecah maksimal 10 unit per transaksi");
            return false;
        }
        if (jumlah > Stok)
        {
            Console.WriteLine($"Gagal: Stok tidak cukup (tersedia: {Stok})");
            return false;
        }
        SetStok(-jumlah);
        return true;
    }

    public string JenisBarang() => "Barang Mudah Pecah";
}

class Transaksi
{
    public string Info { get; set; }
    public void Cetak() => Console.WriteLine(Info);
}

class Warehouse
{
    List<Barang> barangs = new List<Barang>();
    List<Transaksi> history = new List<Transaksi>();

    public void Tambah(Barang b)
    {
        barangs.Add(b);
        Console.WriteLine("✓ Ditambahkan");
    }

    public void Ubah(string kode, string nama)
    {
        Barang b = Cari(kode);
        if (b != null) { b.Nama = nama; Console.WriteLine("✓ Diubah"); }
        else Console.WriteLine("✗ Tidak ada");
    }

    public void Info(string kode)
    {
        Barang b = Cari(kode);
        if (b != null)
        {
            string jenis = b is BarangUmum ? "Barang Umum" : "Barang Mudah Pecah";
            Console.WriteLine($"\nJenis: {jenis}");
            Console.WriteLine($"Kode: {b.Kode}");
            Console.WriteLine($"Nama: {b.Nama}");
            Console.WriteLine($"Stok: {b.Stok}");
        }
        else Console.WriteLine("✗ Barang tidak ditemukan");
    }

    public void IN(string kode, int jml)
    {
        Barang b = Cari(kode);
        if (b == null)
        {
            Console.WriteLine("✗ Gagal: Barang tidak ditemukan");
            return;
        }
        if (jml <= 0)
        {
            Console.WriteLine("✗ Gagal: Jumlah harus lebih dari 0");
            return;
        }
        if (b.Masuk(jml))
        {
            history.Add(new Transaksi { Info = $"IN  | {b.Kode}/{b.Nama} | Jumlah: {jml} | Stok: {b.Stok}" });
            Console.WriteLine($"✓ Berhasil! Stok sekarang: {b.Stok}");
        }
    }

    public void OUT(string kode, int jml)
    {
        Barang b = Cari(kode);
        if (b == null)
        {
            Console.WriteLine("✗ Gagal: Barang tidak ditemukan");
            return;
        }
        if (b.Keluar(jml))
        {
            history.Add(new Transaksi { Info = $"OUT | {b.Kode}/{b.Nama} | Jumlah: {jml} | Stok: {b.Stok}" });
            Console.WriteLine($"✓ Berhasil! Stok sekarang: {b.Stok}");
        }
    }

    public void Riwayat()
    {
        Console.WriteLine("\n=== RIWAYAT ===");
        foreach (var t in history) t.Cetak();
    }

    public void Daftar()
    {
        Console.WriteLine("\n=== DAFTAR BARANG ===");
        int total = 0;
        foreach (var b in barangs)
        {
            string jenis = b is BarangUmum ? "[Umum]" : "[Mudah Pecah]";
            Console.WriteLine($"{jenis} {b.Kode} | {b.Nama} | Stok: {b.Stok}");
            total += b.Stok;
        }
        Console.WriteLine($"\nTotal: {barangs.Count} jenis barang, {total} unit");
    }

    Barang Cari(string kode)
    {
        foreach (var b in barangs)
            if (b.Kode == kode) return b;
        return null;
    }
}

class Program
{
    static void Main()
    {
        Warehouse w = new Warehouse();

        while (true)
        {
            Console.WriteLine("\n=== MENU UTAMA ===");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Lihat Info Barang");
            Console.WriteLine("4. Barang Masuk (IN)");
            Console.WriteLine("5. Barang Keluar (OUT)");
            Console.WriteLine("6. Lihat Riwayat");
            Console.WriteLine("7. Lihat Daftar");
            Console.WriteLine("8. Keluar");
            Console.Write("Pilih: ");
            string p = Console.ReadLine();

            if (p == "1")
            {
                Console.Write("Jenis (umum/pecah): ");
                string j = Console.ReadLine().ToLower();
                Console.Write("Kode: ");
                string k = Console.ReadLine();
                Console.Write("Nama: ");
                string n = Console.ReadLine();
                Console.Write("Stok: ");
                int s = int.Parse(Console.ReadLine());
                w.Tambah(j == "umum" ? new BarangUmum(k, n, s) : (Barang)new BarangPecah(k, n, s));
            }
            else if (p == "2")
            {
                Console.Write("Kode: ");
                string k = Console.ReadLine();
                Console.Write("Nama: ");
                string n = Console.ReadLine();
                w.Ubah(k, n);
            }
            else if (p == "3")
            {
                Console.Write("Kode: ");
                w.Info(Console.ReadLine());
            }
            else if (p == "4")
            {
                Console.Write("Kode: ");
                string k = Console.ReadLine();
                Console.Write("Jumlah: ");
                w.IN(k, int.Parse(Console.ReadLine()));
            }
            else if (p == "5")
            {
                Console.Write("Kode: ");
                string k = Console.ReadLine();
                Console.Write("Jumlah: ");
                w.OUT(k, int.Parse(Console.ReadLine()));
            }
            else if (p == "6") w.Riwayat();
            else if (p == "7") w.Daftar();
            else if (p == "8") break;
        }
    }
}