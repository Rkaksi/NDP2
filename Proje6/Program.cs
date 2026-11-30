using System.Collections;
using System.Collections.Generic;

Liste<string> liste = new Liste<string>();
liste.Ekle("Defter");
liste.Ekle("Kalem");
liste.Ekle(0, "Silgi");
liste.Sirala();
liste.Sil("Silgi");
foreach (string eleman in liste)
    Console.WriteLine(eleman);


public class Liste<T> : IEnumerable<T>
{
    private T[] elemanlar;

    public Liste(int kapasite = 4)
    {
        if (kapasite < 0)
            throw new ArgumentOutOfRangeException(nameof(kapasite));

        elemanlar = new T[kapasite];
    }

    public int ElemanSayisi { get; private set; }

    public T this[int indeks]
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

    public void Ekle(T eleman) => Ekle(ElemanSayisi, eleman);

    public void Ekle(int indeks, T eleman)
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

    public void Sil(T eleman)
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

    public bool VarMi(T eleman) => Bul(eleman) >= 0;

    public int Bul(T eleman)
    {
        for (int i = 0; i < ElemanSayisi; i++)
            if (EqualityComparer<T>.Default.Equals(elemanlar[i], eleman))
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
            T eleman = elemanlar[i];
            int j = i - 1;
            while (j >= 0 && Comparer<T>.Default.Compare(elemanlar[j], eleman) > 0)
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

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return elemanlar[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void IndeksiKontrolEt(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));
    }
}
