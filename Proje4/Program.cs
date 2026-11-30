using System.Collections;

HashTablo tablo = new HashTablo();
tablo.Ekle(1, "Kalem");
tablo.Ekle(9, "Silgi");
tablo.Ekle(2, "Defter");
tablo.Sil(2);
foreach (DictionaryEntry kayit in tablo)
    Console.WriteLine($"{kayit.Key}: {kayit.Value}");


public class HashTablo : IEnumerable
{
    private class Dugum
    {
        public readonly DictionaryEntry Kayit;
        public Dugum Sonraki;

        public Dugum(object anahtar, object deger, Dugum sonraki)
        {
            Kayit = new DictionaryEntry(anahtar, deger);
            Sonraki = sonraki;
        }
    }

    private Dugum[] kovalar = new Dugum[8];

    public int ElemanSayisi { get; private set; }

    public object[] Anahtarlar => KayitlariDiziyeAl(true);
    public object[] Degerler => KayitlariDiziyeAl(false);

    public int HashUret(object anahtar)
    {
        ArgumentNullException.ThrowIfNull(anahtar);
        return (int)((uint)anahtar.GetHashCode() % (uint)kovalar.Length);
    }

    public void Ekle(object anahtar, object deger)
    {
        int indeks = HashUret(anahtar);
        for (Dugum dugum = kovalar[indeks]; dugum != null; dugum = dugum.Sonraki)
            if (object.Equals(dugum.Kayit.Key, anahtar))
                throw new ArgumentException("Bu anahtar zaten var.", nameof(anahtar));

        if (ElemanSayisi == kovalar.Length)
        {
            Buyut();
            indeks = HashUret(anahtar);
        }

        kovalar[indeks] = new Dugum(anahtar, deger, kovalar[indeks]);
        ElemanSayisi++;
    }

    public void Sil(object anahtar)
    {
        int indeks = HashUret(anahtar);
        Dugum onceki = null;
        for (Dugum dugum = kovalar[indeks]; dugum != null; dugum = dugum.Sonraki)
        {
            if (object.Equals(dugum.Kayit.Key, anahtar))
            {
                if (onceki == null)
                    kovalar[indeks] = dugum.Sonraki;
                else
                    onceki.Sonraki = dugum.Sonraki;

                ElemanSayisi--;
                return;
            }

            onceki = dugum;
        }
    }

    public void Temizle()
    {
        Array.Clear(kovalar, 0, kovalar.Length);
        ElemanSayisi = 0;
    }

    public IEnumerator GetEnumerator()
    {
        foreach (Dugum kova in kovalar)
            for (Dugum dugum = kova; dugum != null; dugum = dugum.Sonraki)
                yield return dugum.Kayit;
    }

    private object[] KayitlariDiziyeAl(bool anahtarlar)
    {
        object[] sonuc = new object[ElemanSayisi];
        int indeks = 0;
        foreach (DictionaryEntry kayit in this)
            sonuc[indeks++] = anahtarlar ? kayit.Key : kayit.Value;

        return sonuc;
    }

    private void Buyut()
    {
        Dugum[] eskiKovalar = kovalar;
        kovalar = new Dugum[kovalar.Length * 2];
        foreach (Dugum kova in eskiKovalar)
        {
            Dugum dugum = kova;
            while (dugum != null)
            {
                Dugum sonraki = dugum.Sonraki;
                int indeks = HashUret(dugum.Kayit.Key);
                dugum.Sonraki = kovalar[indeks];
                kovalar[indeks] = dugum;
                dugum = sonraki;
            }
        }
    }
}
