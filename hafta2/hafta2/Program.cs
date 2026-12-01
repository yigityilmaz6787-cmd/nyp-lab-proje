using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık.");
                return;
            }

            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı.");
                return;
            }

            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata: {Ad} kapalıyken parlaklık ayarlanamaz. Önce cihazı açınız.");
                return;
            }

            if (deger < 1 || deger > 100)
            {
                Console.WriteLine($"Hata: Parlaklık değeri 1 ile 100 arasında olmalıdır. Mevcut parlaklık (%{Parlaklik}) korundu.");
                return;
            }

            Parlaklik = deger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata: {Ad} kapalıyken hedef sıcaklık ayarlanamaz. Önce cihazı açınız.");
                return;
            }

            if (deger < 16 || deger > 30)
            {
                Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut sıcaklık ({HedefSicaklik}°C) korundu.");
                return;
            }

            HedefSicaklik = deger;
            Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik}°C olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik}°C");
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
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    public interface ICihazYonetici
    {
        void CihazlariListele();
        bool CihazEkle(Cihaz yeniCihaz);
        void CihazAc(int kimlik);
        void CihazKapat(int kimlik);
        Cihaz CihazGetir(int kimlik);
        void CihazAyarla(int kimlik, int deger);
    }

    public class CihazYonetici : ICihazYonetici
    {
        private readonly List<Cihaz> _cihazlar;

        public CihazYonetici(List<Cihaz> cihazlar)
        {
            _cihazlar = cihazlar;
        }

        public Cihaz CihazGetir(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- KAYITLI CİHAZLAR ---");
            foreach (Cihaz cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public bool CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazGetir(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return false;
            }

            _cihazlar.Add(yeniCihaz);
            Console.WriteLine("Yeni cihaz başarıyla eklendi.");
            return true;
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazGetir(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            cihaz.Ac();
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazGetir(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            cihaz.Kapat();
        }

        public void CihazAyarla(int kimlik, int deger)
        {
            Cihaz cihaz = CihazGetir(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (cihaz is IAyarlanabilir ayarlanabilirCihaz)
            {
                ayarlanabilirCihaz.Ayarla(deger);
            }
            else
            {
                Console.WriteLine($"Hata: {cihaz.Ad} ayarlanabilir bir cihaz değildir.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Yatak Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };

            ICihazYonetici yonetici = new CihazYonetici(cihazlar);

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
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.Write("Cihaz Kimliği (Sayı): ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Hata: Kimlik sayısal bir değer olmalıdır.");
                            break;
                        }

                        Console.Write("Cihaz Adı: ");
                        string ad = Console.ReadLine();

                        Console.WriteLine("Cihaz Türü Seçiniz: (1: Lamba, 2: Klima, 3: Güvenlik Sistemi)");
                        Console.Write("Tür: ");
                        string turSecim = Console.ReadLine();

                        Cihaz yeniCihaz = null;
                        switch (turSecim)
                        {
                            case "1":
                                yeniCihaz = new Lamba(yeniKimlik, ad);
                                break;
                            case "2":
                                yeniCihaz = new Klima(yeniKimlik, ad);
                                break;
                            case "3":
                                yeniCihaz = new GuvenlikSistemi(yeniKimlik, ad);
                                break;
                            default:
                                Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                                break;
                        }

                        if (yeniCihaz != null)
                        {
                            yonetici.CihazEkle(yeniCihaz);
                        }
                        break;

                    case "3":
                        Console.Write("Açmak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                            break;
                        }

                        yonetici.CihazAc(acilacakKimlik);
                        break;

                    case "4":
                        Console.Write("Kapatmak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                            break;
                        }

                        yonetici.CihazKapat(kapanacakKimlik);
                        break;

                    case "5":
                        Console.Write("Ayarlamak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                            break;
                        }

                        Cihaz secilenCihaz = yonetici.CihazGetir(ayarlanacakKimlik);
                        if (secilenCihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                            break;
                        }

                        if (!(secilenCihaz is IAyarlanabilir))
                        {
                            Console.WriteLine($"Hata: {secilenCihaz.Ad} ayarlanabilir bir cihaz değildir.");
                            break;
                        }

                        if (!secilenCihaz.AcikMi)
                        {
                            Console.WriteLine($"Hata: {secilenCihaz.Ad} kapalıyken ayarlanamaz. Önce cihazı açınız.");
                            break;
                        }

                        if (secilenCihaz is Lamba)
                        {
                            Console.Write("Yeni parlaklık değeri (1-100): ");
                        }
                        else if (secilenCihaz is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değeri (16-30 °C): ");
                        }

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Hata: Geçersiz değer formatı.");
                            break;
                        }

                        yonetici.CihazAyarla(ayarlanacakKimlik, yeniDeger);
                        break;

                    case "0":
                        Console.WriteLine("Programdan çıkılıyor...");
                        return;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen tekrar deneyin.");
                        break;
                }
            }
        }
    }
}
