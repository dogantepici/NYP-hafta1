using System;
using System.Collections.Generic;

public interface IAyarlanabilir
{
    void Ayarla(int deger);
}

public abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.Write($"ID: {Kimlik} | Ad: {Ad} | Durum: {durum}");
    }
}

public class Lamba : Cihaz, IAyarlanabilir
{
    private int parlaklik;

    public int Parlaklik
    {
        get { return parlaklik; }
        private set
        {
            if (value >= 1 && value <= 100)
            {
                parlaklik = value;
                Console.WriteLine($"{Ad} parlaklığı %{parlaklik} olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır! Mevcut değer değiştirilmedi.");
            }
        }
    }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        parlaklik = 50;
    }

    public void Ayarla(int deger)
    {
        Parlaklik = deger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($" | Tür: Lamba | Parlaklık: %{Parlaklik}");
    }
}

public class Klima : Cihaz, IAyarlanabilir
{
    private int hedefSicaklik;

    public int HedefSicaklik
    {
        get { return hedefSicaklik; }
        private set
        {
            if (value >= 16 && value <= 30)
            {
                hedefSicaklik = value;
                Console.WriteLine($"{Ad} hedef sıcaklığı {hedefSicaklik} °C olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hata: Sıcaklık 16 ile 30 °C arasında olmalıdır! Mevcut değer değiştirilmedi.");
            }
        }
    }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        hedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        HedefSicaklik = deger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($" | Tür: Klima | Hedef Sıcaklık: {HedefSicaklik} °C");
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"ID: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
    }
}

class Program
{
    static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambası"),
            new Klima(2, "Yatak Odası Kliması"),
            new GuvenlikSistemi(3, "Giriş Kamerası")
        };

        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
            Console.WriteLine("1. Cihazları Listele");
            Console.WriteLine("2. Yeni Cihaz Ekle");
            Console.WriteLine("3. Cihaz Aç");
            Console.WriteLine("4. Cihaz Kapat");
            Console.WriteLine("5. Cihaz Ayarla");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            if (secim == "0") break;

            switch (secim)
            {
                case "1":
                    Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
                    foreach (Cihaz cihaz in cihazlar)
                    {
                        cihaz.BilgileriGoster();
                    }
                    break;

                case "2":
                    Console.Write("Cihaz Kimliği (ID): ");
                    if (!int.TryParse(Console.ReadLine(), out int yeniId))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                        break;
                    }

                    bool idVarMi = false;
                    foreach (Cihaz cihaz in cihazlar)
                    {
                        if (cihaz.Kimlik == yeniId)
                        {
                            idVarMi = true;
                            break;
                        }
                    }

                    if (idVarMi)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                        break;
                    }

                    Console.Write("Cihaz Adı: ");
                    string yeniAd = Console.ReadLine();

                    Console.WriteLine("Cihaz Türü Seçin (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                    string turSecim = Console.ReadLine();

                    if (turSecim == "1")
                    {
                        cihazlar.Add(new Lamba(yeniId, yeniAd));
                        Console.WriteLine("Lamba başarıyla eklendi.");
                    }
                    else if (turSecim == "2")
                    {
                        cihazlar.Add(new Klima(yeniId, yeniAd));
                        Console.WriteLine("Klima başarıyla eklendi.");
                    }
                    else if (turSecim == "3")
                    {
                        cihazlar.Add(new GuvenlikSistemi(yeniId, yeniAd));
                        Console.WriteLine("Güvenlik sistemi başarıyla eklendi.");
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçersiz tür seçimi!");
                    }
                    break;

                case "3":
                    Console.Write("Açılacak Cihazın Kimliği (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int acilacakId))
                    {
                        Cihaz bulunan = CihazBul(cihazlar, acilacakId);
                        if (bulunan == null)
                            Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
                        else
                        {
                            bulunan.Ac();
                            Console.WriteLine($"{bulunan.Ad} açıldı.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                    }
                    break;

                case "4":
                    Console.Write("Kapatılacak Cihazın Kimliği (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int kapanacakId))
                    {
                        Cihaz bulunan = CihazBul(cihazlar, kapanacakId);
                        if (bulunan == null)
                            Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
                        else
                        {
                            bulunan.Kapat();
                            Console.WriteLine($"{bulunan.Ad} kapatıldı.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                    }
                    break;

                case "5":
                    Console.Write("Ayarlanacak Cihazın Kimliği (ID): ");
                    if (!int.TryParse(Console.ReadLine(), out int ayarId))
                    {
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                        break;
                    }

                    Cihaz hedefCihaz = CihazBul(cihazlar, ayarId);
                    if (hedefCihaz == null)
                    {
                        Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
                        break;
                    }

                    if (!(hedefCihaz is IAyarlanabilir ayarlanabilirCihaz))
                    {
                        Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir!");
                        break;
                    }

                    if (!hedefCihaz.AcikMi)
                    {
                        Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz! Önce cihazı açınız.");
                        break;
                    }

                    if (hedefCihaz is Lamba)
                    {
                        Console.Write("Yeni Parlaklık Değerini Giriniz (1-100): ");
                    }
                    else if (hedefCihaz is Klima)
                    {
                        Console.Write("Yeni Hedef Sıcaklık Değerini Giriniz (16-30 °C): ");
                    }

                    if (int.TryParse(Console.ReadLine(), out int yeniDeger))
                    {
                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçerli bir sayısal değer giriniz.");
                    }
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                    break;
            }
        }
    }

    static Cihaz CihazBul(List<Cihaz> liste, int id)
    {
        foreach (Cihaz c in liste)
        {
            if (c.Kimlik == id) return c;
        }
        return null;
    }
}