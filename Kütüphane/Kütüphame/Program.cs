using System;
using System.Collections.Generic;

class Kitap
{
    public int KitapId { get; set; }
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public bool Mevcut { get; set; } = true;

    public Kitap(int kitapId, string ad, string yazar)
    {
        KitapId = kitapId;
        Ad = ad;
        Yazar = yazar;
    }

    public override string ToString()
    {
        string durum = Mevcut ? "Mevcut" : "Ödünçte";
        return $"[{KitapId}] {Ad} - {Yazar} ({durum})";
    }
}

class Uye
{
    public int UyeId { get; set; }
    public string Ad { get; set; }
    public List<Kitap> OduncKitaplar { get; set; } = new List<Kitap>();

    public Uye(int uyeId, string ad)
    {
        UyeId = uyeId;
        Ad = ad;
    }

    public override string ToString()
    {
        return $"[{UyeId}] {Ad} - Ödünç Kitap Sayısı: {OduncKitaplar.Count}";
    }
}

class Kutuphane
{
    private List<Kitap> kitaplar = new List<Kitap>();
    private List<Uye> uyeler = new List<Uye>();

    // Kitap İşlemleri
    public void KitapEkle(Kitap kitap) => kitaplar.Add(kitap);

    public void KitaplariListele()
    {
        foreach (var kitap in kitaplar)
            Console.WriteLine(kitap);
    }

    private Kitap KitapBul(int kitapId) => kitaplar.Find(k => k.KitapId == kitapId);

    // Üye İşlemleri
    public void UyeEkle(Uye uye) => uyeler.Add(uye);

    public void UyeleriListele()
    {
        foreach (var uye in uyeler)
            Console.WriteLine(uye);
    }

    private Uye UyeBul(int uyeId) => uyeler.Find(u => u.UyeId == uyeId);

    // Ödünç İşlemleri
    public void OduncAl(int uyeId, int kitapId)
    {
        var uye = UyeBul(uyeId);
        var kitap = KitapBul(kitapId);

        if (uye != null && kitap != null && kitap.Mevcut)
        {
            kitap.Mevcut = false;
            uye.OduncKitaplar.Add(kitap);
            Console.WriteLine($"{uye.Ad}, '{kitap.Ad}' kitabını ödünç aldı.");
        }
        else
        {
            Console.WriteLine("İşlem başarısız! (Üye/Kitap bulunamadı veya kitap ödünçte)");
        }
    }

    public void IadeEt(int uyeId, int kitapId)
    {
        var uye = UyeBul(uyeId);
        var kitap = KitapBul(kitapId);

        if (uye != null && kitap != null && uye.OduncKitaplar.Contains(kitap))
        {
            kitap.Mevcut = true;
            uye.OduncKitaplar.Remove(kitap);
            Console.WriteLine($"{uye.Ad}, '{kitap.Ad}' kitabını iade etti.");
        }
        else
        {
            Console.WriteLine("İade işlemi başarısız!");
        }
    }
}

class Program
{
    static void Main()
    {
        Kutuphane kutuphane = new Kutuphane();

        // Kitap ekleme
        kutuphane.KitapEkle(new Kitap(1, "Suç ve Ceza", "Dostoyevski"));
        kutuphane.KitapEkle(new Kitap(2, "Sefiller", "Victor Hugo"));
        kutuphane.KitapEkle(new Kitap(3, "Notre Dammın Kamburu","Victor Hugo"));

        // Üye ekleme
        kutuphane.UyeEkle(new Uye(1, "Ahmet"));
        kutuphane.UyeEkle(new Uye(2, "Ayşe"));

        // Listeleme
        Console.WriteLine("\n📚 Kitaplar:");
        kutuphane.KitaplariListele();

        Console.WriteLine("\n👥 Üyeler:");
        kutuphane.UyeleriListele();

        // Ödünç alma
        Console.WriteLine("\n🔖 İşlemler:");
        kutuphane.OduncAl(1, 1);
        kutuphane.KitaplariListele();

        // İade etme
        kutuphane.IadeEt(1, 1);
        kutuphane.KitaplariListele();

        Console.ReadLine();
    }
}
