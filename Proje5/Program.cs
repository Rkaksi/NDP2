using System.Collections;

SiraliListe liste = new SiraliListe();
liste.Ekle(30, "Mart");
liste.Ekle(10, "Ocak");
liste.Ekle(20, "Şubat");
liste.Sil((object)20);
foreach (DictionaryEntry kayit in liste)
    Console.WriteLine($"{kayit.Key}: {kayit.Value}");


public class SiraliListe : IEnumerable
{
    private DictionaryEntry[] kayitlar = new DictionaryEntry[4];

    public int ElemanSayisi { get; private set; }

    public object[] Anahtarlar => KayitlariDiziyeAl(true);
    public object[] Degerler => KayitlariDiziyeAl(false);

    public int HashUret(object anahtar)
    {
        ArgumentNullException.ThrowIfNull(anahtar);
        return anahtar.GetHashCode() & int.MaxValue;
    }

    public void Ekle(object anahtar, object deger)
    {
        int indeks = AnahtariBul(anahtar);
        if (indeks >= 0)
            throw new ArgumentException("Bu anahtar zaten var.", nameof(anahtar));

        indeks = ~indeks;
        if (ElemanSayisi == kayitlar.Length)
            Array.Resize(ref kayitlar, kayitlar.Length * 2);

        for (int i = ElemanSayisi; i > indeks; i--)
            kayitlar[i] = kayitlar[i - 1];

        kayitlar[indeks] = new DictionaryEntry(anahtar, deger);
        ElemanSayisi++;
    }

    public void Sil(object anahtar)
    {
        int indeks = AnahtariBul(anahtar);
        if (indeks >= 0)
            Sil(indeks);
    }

    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        for (int i = indeks; i < ElemanSayisi - 1; i++)
            kayitlar[i] = kayitlar[i + 1];

        ElemanSayisi--;
        kayitlar[ElemanSayisi] = default;
    }

    public void Temizle()
    {
        Array.Clear(kayitlar, 0, ElemanSayisi);
        ElemanSayisi = 0;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return kayitlar[i];
    }

    private int AnahtariBul(object anahtar)
    {
        ArgumentNullException.ThrowIfNull(anahtar);
        int sol = 0;
        int sag = ElemanSayisi - 1;
        while (sol <= sag)
        {
            int orta = sol + (sag - sol) / 2;
            int karsilastirma = Comparer.Default.Compare(kayitlar[orta].Key, anahtar);
            if (karsilastirma == 0)
                return orta;

            if (karsilastirma < 0)
                sol = orta + 1;
            else
                sag = orta - 1;
        }

        return ~sol;
    }

    private object[] KayitlariDiziyeAl(bool anahtarlar)
    {
        object[] sonuc = new object[ElemanSayisi];
        for (int i = 0; i < ElemanSayisi; i++)
            sonuc[i] = anahtarlar ? kayitlar[i].Key : kayitlar[i].Value;

        return sonuc;
    }
}
