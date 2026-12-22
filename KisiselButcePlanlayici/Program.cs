using System;
using System.Text;

namespace KisiselButcePlanlayici
{
    // BLI 1117 Programlama Temelleri - Ekip Projesi
    // Kişisel Bütçe ve Hedef Tasarruf Planlayıcı (C# Konsol Uygulaması)
    internal class Program
    {
        // ---------------- SABİTLER ----------------
        const int MAKS_KAYIT = 100;

        // ---------------- KAYIT DİZİLERİ ----------------
        // Veriler program belleğinde dizilerde tutulur (veritabanı yok).
        static string[] aciklamalar = new string[MAKS_KAYIT];
        static string[] kategoriler = new string[MAKS_KAYIT];
        static double[] tutarlar = new double[MAKS_KAYIT];
        static bool[] gelirMi = new bool[MAKS_KAYIT];   // true = gelir, false = gider
        static int[] aylar = new int[MAKS_KAYIT];       // 1-12
        static int kayitSayisi = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int secim;
            do
            {
                MenuyuGoster();
                secim = TamSayiAl("Seçiminiz: ", 0, 9);
                Console.WriteLine();

                switch (secim)
                {
                    case 1: KayitEkle(true); break;
                    case 2: KayitEkle(false); break;
                    case 3: KayitlariListele(); break;
                    case 4: KayitAra(); break;
                    case 5: AylikHarcamaFiltrele(); break;
                    case 6: TutaraGoreSirala(); break;
                    case 7: TasarrufPlanla(); break;
                    case 8: KayitSil(); break;
                     case 9: YillikOzet(); break;
                    case 0: Console.WriteLine("Programdan çıkılıyor. İyi günler!"); break;
                }

                if (secim != 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Devam etmek için Enter'a basın...");
                    Console.ReadLine();
                    Console.Clear();
                }
            } while (secim != 0);
        }

        // ---------------- MENÜ ----------------
        static void MenuyuGoster()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("   KİŞİSEL BÜTÇE VE HEDEF TASARRUF PLANLAYICI");
            Console.WriteLine("==============================================");
            Console.WriteLine("1. Gelir Ekle");
            Console.WriteLine("2. Gider Ekle");
            Console.WriteLine("3. Tüm Kayıtları Listele");
            Console.WriteLine("4. Açıklamaya Göre Ara");
            Console.WriteLine("5. Aylık Harcamaları Filtrele");
            Console.WriteLine("6. Tutara Göre Sırala");
            Console.WriteLine("7. Hedef Tasarruf Planla");
            Console.WriteLine("8. Kayıt Sil");
            Console.WriteLine("9. 12 Aylık Özet");
            Console.WriteLine("0. Çıkış");
            Console.WriteLine("----------------------------------------------");
        }

        // ---------------- 1-2. KAYIT EKLEME ----------------
        static void KayitEkle(bool gelir)
        {
            if (kayitSayisi >= MAKS_KAYIT)
            {
                Console.WriteLine("Kayıt kapasitesi doldu, yeni kayıt eklenemiyor.");
                return;
            }

            Console.WriteLine(gelir ? "--- GELİR EKLE ---" : "--- GİDER EKLE ---");

            string aciklama;
            do
            {
                Console.Write("Açıklama: ");
                aciklama = (Console.ReadLine() ?? "").Trim();
                if (aciklama.Length == 0)
                    Console.WriteLine("Açıklama boş olamaz.");
            } while (aciklama.Length == 0);

            string kategori = KategoriSec(gelir);
            double tutar = PozitifSayiAl("Tutar (TL): ");
            int ay = TamSayiAl("Ay (1-12): ", 1, 12);

            aciklamalar[kayitSayisi] = aciklama;
            kategoriler[kayitSayisi] = kategori;
            tutarlar[kayitSayisi] = tutar;
            gelirMi[kayitSayisi] = gelir;
            aylar[kayitSayisi] = ay;
            kayitSayisi++;

            Console.WriteLine($"Kayıt eklendi: {aciklama} - {kategori} - {tutar:N2} TL");
        }

        static string KategoriSec(bool gelir)
        {
            string kategori = "";
            if (gelir)
            {
                Console.WriteLine("Kategori: 1-Maaş  2-Burs  3-Ek İş  4-Diğer");
                int secim = TamSayiAl("Kategori seçimi: ", 1, 4);
                switch (secim)
                {
                    case 1: kategori = "Maaş"; break;
                    case 2: kategori = "Burs"; break;
                    case 3: kategori = "Ek İş"; break;
                    default: kategori = "Diğer Gelir"; break;
                }
            }
            else
            {
                Console.WriteLine("Kategori: 1-Kira  2-Market  3-Ulaşım  4-Fatura  5-Eğlence  6-Diğer");
                int secim = TamSayiAl("Kategori seçimi: ", 1, 6);
                switch (secim)
                {
                    case 1: kategori = "Kira"; break;
                    case 2: kategori = "Market"; break;
                    case 3: kategori = "Ulaşım"; break;
                    case 4: kategori = "Fatura"; break;
                    case 5: kategori = "Eğlence"; break;
                    default: kategori = "Diğer Gider"; break;
                }
            }
            return kategori;
        }

        // ---------------- 3. LİSTELEME ----------------
        static void KayitlariListele()
        {
            Console.WriteLine("--- TÜM KAYITLAR ---");
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıt yok.");
                return;
            }

            double toplamGelir = 0, toplamGider = 0;
            for (int i = 0; i < kayitSayisi; i++)
            {
                string tur = gelirMi[i] ? "GELİR" : "GİDER";
                Console.WriteLine($"{i + 1,3}. [{tur}] {aylar[i],2}. ay | {kategoriler[i],-12} | {aciklamalar[i],-20} | {tutarlar[i],10:N2} TL");

                if (gelirMi[i])
                    toplamGelir += tutarlar[i];
                else
                    toplamGider += tutarlar[i];
            }

            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"Toplam Gelir : {toplamGelir:N2} TL");
            Console.WriteLine($"Toplam Gider : {toplamGider:N2} TL");
            Console.WriteLine($"Bakiye       : {toplamGelir - toplamGider:N2} TL");
        }

        // ---------------- 4. ARAMA (string metotları) ----------------
        static void KayitAra()
        {
            Console.WriteLine("--- AÇIKLAMAYA GÖRE ARA ---");
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Aranacak kayıt yok.");
                return;
            }

            string aranan;
            do
            {
                Console.Write("Aranacak kelime: ");
                aranan = (Console.ReadLine() ?? "").Trim();
                if (aranan.Length == 0)
                    Console.WriteLine("Lütfen bir kelime girin.");
            } while (aranan.Length == 0);

            string arananKucuk = aranan.ToLower();
            int bulunan = 0;

            for (int i = 0; i < kayitSayisi; i++)
            {
                if (aciklamalar[i].ToLower().Contains(arananKucuk))
                {
                    string tur = gelirMi[i] ? "GELİR" : "GİDER";
                    Console.WriteLine($"{i + 1,3}. [{tur}] {aylar[i],2}. ay | {kategoriler[i],-12} | {aciklamalar[i],-20} | {tutarlar[i],10:N2} TL");
                    bulunan++;
                }
            }

            if (bulunan == 0)
                Console.WriteLine($"\"{aranan}\" içeren kayıt bulunamadı.");
            else
                Console.WriteLine($"Toplam {bulunan} kayıt bulundu.");
        }

        // ---------------- 5. AYLIK FİLTRELEME (döngüler) ----------------
        static void AylikHarcamaFiltrele()
        {
            Console.WriteLine("--- AYLIK HARCAMALARI FİLTRELE ---");
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıt yok.");
                return;
            }

            int ay = TamSayiAl("Hangi ay (1-12): ", 1, 12);

            // Gider kategorileri ve her birinin toplamı (paralel diziler)
            string[] giderKategorileri = { "Kira", "Market", "Ulaşım", "Fatura", "Eğlence", "Diğer Gider" };
            double[] kategoriToplamlari = new double[giderKategorileri.Length];
            double toplamGider = 0;
            int bulunan = 0;

            Console.WriteLine();
            Console.WriteLine($"{ay}. ayın giderleri:");
            for (int i = 0; i < kayitSayisi; i++)
            {
                // Sadece giderleri ve seçilen ayı al
                if (!gelirMi[i] && aylar[i] == ay)
                {
                    Console.WriteLine($"  - {kategoriler[i],-12} | {aciklamalar[i],-20} | {tutarlar[i],10:N2} TL");
                    toplamGider += tutarlar[i];
                    bulunan++;

                    // Kaydın kategorisini bul ve o kategorinin toplamına ekle
                    for (int k = 0; k < giderKategorileri.Length; k++)
                    {
                        if (kategoriler[i] == giderKategorileri[k])
                        {
                            kategoriToplamlari[k] += tutarlar[i];
                            break;
                        }
                    }
                }
            }

            if (bulunan == 0)
            {
                Console.WriteLine($"{ay}. ayda gider kaydı bulunamadı.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Kategori bazında harcama:");
            for (int k = 0; k < giderKategorileri.Length; k++)
            {
                if (kategoriToplamlari[k] > 0)
                {
                    double yuzde = kategoriToplamlari[k] / toplamGider * 100;
                    Console.WriteLine($"  {giderKategorileri[k],-12}: {kategoriToplamlari[k],10:N2} TL  (%{yuzde:F1})");
                }
            }
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"{ay}. ay toplam gider: {toplamGider:N2} TL ({bulunan} kayıt)");
        }

        // ---------------- 6. SIRALAMA (Array.Sort) ----------------
        static void TutaraGoreSirala()
        {
            Console.WriteLine("--- TUTARA GÖRE SIRALA ---");
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Sıralanacak kayıt yok.");
                return;
            }

            // Orijinal diziler bozulmasın diye tutarların ve sıra numaralarının kopyası alınır
            double[] siraliTutarlar = new double[kayitSayisi];
            int[] indeksler = new int[kayitSayisi];
            for (int i = 0; i < kayitSayisi; i++)
            {
                siraliTutarlar[i] = tutarlar[i];
                indeksler[i] = i;
            }

            // Array.Sort(anahtarlar, eşlikEdenler): tutarları küçükten büyüğe sıralar,
            // indeksler dizisini de aynı şekilde yeniden düzenler.
            Array.Sort(siraliTutarlar, indeksler);

            Console.WriteLine("Kayıtlar (en yüksek tutardan en düşüğe):");
            int sira = 1;
            // Büyükten küçüğe yazdırmak için dizi sondan başa doğru gezilir
            for (int j = kayitSayisi - 1; j >= 0; j--)
            {
                int i = indeksler[j];
                string tur = gelirMi[i] ? "GELİR" : "GİDER";
                Console.WriteLine($"{sira,3}. [{tur}] {aylar[i],2}. ay | {kategoriler[i],-12} | {aciklamalar[i],-20} | {tutarlar[i],10:N2} TL");
                sira++;
            }
        }

        // ---------------- 7. TASARRUF PLANLAMA (recursive) ----------------
        static void TasarrufPlanla()
        {
            Console.WriteLine("--- HEDEF TASARRUF PLANLA ---");

            // Başlangıç birikimi: mevcut bakiye (gelirler - giderler), negatifse 0
            double bakiye = 0;
            for (int i = 0; i < kayitSayisi; i++)
                bakiye += gelirMi[i] ? tutarlar[i] : -tutarlar[i];
            double baslangic = bakiye > 0 ? bakiye : 0;
            Console.WriteLine($"Başlangıç birikimi (mevcut bakiye): {baslangic:N2} TL");

            double hedef = PozitifSayiAl("Hedef tutar (TL): ");
            double aylikBirikim = PozitifSayiAl("Her ay biriktireceğiniz tutar (TL): ");
            double yillikFaiz = SifirVeyaPozitifSayiAl("Yıllık faiz / getiri oranı (%, yoksa 0): ");
            double aylikFaizOrani = yillikFaiz / 100 / 12;

            if (baslangic >= hedef)
            {
                Console.WriteLine("Mevcut bakiyeniz hedefe zaten ulaşmış durumda!");
                return;
            }

            int ay = HedefeKacAy(baslangic, hedef, aylikBirikim, aylikFaizOrani, 0);

            if (ay == -1)
            {
                Console.WriteLine("Bu birikimle hedefe 50 yıl içinde ulaşılamıyor. Aylık tutarı artırmayı deneyin.");
                return;
            }

            int yil = ay / 12;
            int kalanAy = ay % 12;
            Console.WriteLine();
            Console.WriteLine($"Hedefinize {ay} ayda ulaşırsınız ({yil} yıl {kalanAy} ay).");
            Console.WriteLine($"Bu sürede toplam {aylikBirikim * ay:N2} TL kenara koymuş olursunuz.");
        }

        // ÖZ YİNELEMELİ (RECURSIVE) METOT
        // Her çağrıda bir ay ilerler: birikime faiz eklenir, ardından aylık birikim eklenir.
        // Durma koşulları: birikim hedefe ulaştıysa geçen ay sayısını döndürür;
        // 600 aya (50 yıl) ulaşıldıysa -1 döndürür (sonsuz çağrıyı önlemek için).
        static int HedefeKacAy(double birikim, double hedef, double aylikBirikim, double aylikFaizOrani, int ay)
        {
            if (birikim >= hedef)
                return ay;                 // temel durum 1: hedefe ulaşıldı

            if (ay >= 600)
                return -1;                 // temel durum 2: güvenlik sınırı

            double yeniBirikim = birikim * (1 + aylikFaizOrani) + aylikBirikim;
            return HedefeKacAy(yeniBirikim, hedef, aylikBirikim, aylikFaizOrani, ay + 1);  // metot kendini çağırır
        }
                // ---------------- 8. KAYIT SİLME ----------------
        static void KayitSil()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Silinecek kayıt yok.");
                return;
            }

            KayitlariListele();
            int numara = TamSayiAl("Silinecek kayıt numarası: ", 1, kayitSayisi);
            int indeks = numara - 1;   // liste 1'den, dizi 0'dan başlar
            string silinen = aciklamalar[indeks];

            // Silinen kaydın arkasındakileri bir geri kaydır
            for (int i = indeks; i < kayitSayisi - 1; i++)
            {
                aciklamalar[i] = aciklamalar[i + 1];
                kategoriler[i] = kategoriler[i + 1];
                tutarlar[i] = tutarlar[i + 1];
                gelirMi[i] = gelirMi[i + 1];
                aylar[i] = aylar[i + 1];
            }

            kayitSayisi--;
            Console.WriteLine($"Kayıt silindi: {silinen}");
        }
                // ---------------- 9. 12 AYLIK ÖZET ----------------
        static void YillikOzet()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıt yok.");
                return;
            }

            Console.WriteLine("--- 12 AYLIK GELİR-GİDER ÖZETİ ---");
            for (int ay = 1; ay <= 12; ay++)
            {
                double gelir = 0, gider = 0;
                for (int i = 0; i < kayitSayisi; i++)
                {
                    if (aylar[i] == ay)
                    {
                        if (gelirMi[i])
                            gelir += tutarlar[i];
                        else
                            gider += tutarlar[i];
                    }
                }
                Console.WriteLine($"{ay,2}. ay | Gelir: {gelir,10:N2} | Gider: {gider,10:N2} | Fark: {gelir - gider,10:N2} TL");
            }
        }
        // ---------------- YARDIMCI METOTLAR ----------------
        // Geçersiz giriş yapıldıkça tekrar sorar (TryParse ile veri kontrolü).
        static int TamSayiAl(string mesaj, int min, int max)
        {
            int sayi;
            while (true)
            {
                Console.Write(mesaj);
                if (int.TryParse(Console.ReadLine(), out sayi) && sayi >= min && sayi <= max)
                    return sayi;
                Console.WriteLine($"Lütfen {min} ile {max} arasında bir tam sayı girin.");
            }
        }

        static double PozitifSayiAl(string mesaj)
        {
            double sayi;
            while (true)
            {
                Console.Write(mesaj);
                if (double.TryParse(Console.ReadLine(), out sayi) && sayi > 0)
                    return sayi;
                Console.WriteLine("Lütfen sıfırdan büyük bir sayı girin.");
            }
        }

        static double SifirVeyaPozitifSayiAl(string mesaj)
        {
            double sayi;
            while (true)
            {
                Console.Write(mesaj);
                if (double.TryParse(Console.ReadLine(), out sayi) && sayi >= 0)
                    return sayi;
                Console.WriteLine("Lütfen 0 veya daha büyük bir sayı girin.");
            }
        }
    }
}
