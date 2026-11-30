using System.Collections;
using System.Collections.Generic;

DiziListe liste = new DiziListe();
liste.SonaEkle(30);
liste.SonaEkle(10);
liste.ArayaEkle(1, 20);
liste.Sirala();
liste.TerCevir();
liste.Sil((object)20);
foreach (object eleman in liste)
    Console.WriteLine(eleman);


public class DiziListe : IEnumerable
{
    private object[] elemanlar;

    public DiziListe(int kapasite = 4)
    {
        if (kapasite < 0)
            throw new ArgumentOutOfRangeException(nameof(kapasite));

        elemanlar = new object[kapasite];
    }

    public int ElemanSayisi { get; private set; }

    public object this[int indeks]
    {
        get
        {
            IndeksiKontrolEt(indeks);
            return elemanlar[indeks];
        }
        set
        {
            IndeksiKontrolEt(indeks);
            elemanlar[indeks] = value;
        }
    }

    public void SonaEkle(object eleman) => ArayaEkle(ElemanSayisi, eleman);

    public void ArayaEkle(int indeks, object eleman)
    {
        if (indeks < 0 || indeks > ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        if (ElemanSayisi == elemanlar.Length)
            Array.Resize(ref elemanlar, Math.Max(4, elemanlar.Length * 2));

        for (int i = ElemanSayisi; i > indeks; i--)
            elemanlar[i] = elemanlar[i - 1];

        elemanlar[indeks] = eleman;
        ElemanSayisi++;
    }

    public void Sil(object eleman)
    {
        int indeks = Bul(eleman);
        if (indeks >= 0)
            Sil(indeks);
    }

    public void Sil(int indeks)
    {
        IndeksiKontrolEt(indeks);
        for (int i = indeks; i < ElemanSayisi - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        ElemanSayisi--;
        elemanlar[ElemanSayisi] = default;
    }

    public bool VarMi(object eleman) => Bul(eleman) >= 0;

    public int Bul(object eleman)
    {
        for (int i = 0; i < ElemanSayisi; i++)
            if (object.Equals(elemanlar[i], eleman))
                return i;

        return -1;
    }

    public void Temizle()
    {
        Array.Clear(elemanlar, 0, ElemanSayisi);
        ElemanSayisi = 0;
    }

    public void Sirala()
    {
        for (int i = 1; i < ElemanSayisi; i++)
        {
            object eleman = elemanlar[i];
            int j = i - 1;
            while (j >= 0 && Comparer.Default.Compare(elemanlar[j], eleman) > 0)
            {
                elemanlar[j + 1] = elemanlar[j];
                j--;
            }
            elemanlar[j + 1] = eleman;
        }
    }

    public void TerCevir()
    {
        for (int i = 0; i < ElemanSayisi / 2; i++)
        {
            int karsi = ElemanSayisi - 1 - i;
            (elemanlar[i], elemanlar[karsi]) = (elemanlar[karsi], elemanlar[i]);
        }
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return elemanlar[i];
    }

    private void IndeksiKontrolEt(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));
    }
}
