using System.Collections;

Yigin yigin = new Yigin();
yigin.Doldur("Birinci");
yigin.Doldur("İkinci");
Console.WriteLine($"Çıkan: {yigin.Cek()}");
Console.WriteLine($"Üstte kalan: {yigin.Bak()}");


public class Yigin : IEnumerable
{
    private object[] elemanlar = new object[4];

    public int ElemanSayisi { get; private set; }

    public void Doldur(object eleman)
    {
        if (ElemanSayisi == elemanlar.Length)
            Array.Resize(ref elemanlar, elemanlar.Length * 2);

        elemanlar[ElemanSayisi] = eleman;
        ElemanSayisi++;
    }

    public object Cek()
    {
        object eleman = Bak();
        ElemanSayisi--;
        elemanlar[ElemanSayisi] = null;
        return eleman;
    }

    public object Bak()
    {
        if (ElemanSayisi == 0)
            throw new InvalidOperationException("Yığın boş.");

        return elemanlar[ElemanSayisi - 1];
    }

    public void Temizle()
    {
        Array.Clear(elemanlar, 0, ElemanSayisi);
        ElemanSayisi = 0;
    }

    public object[] Diziye()
    {
        object[] sonuc = new object[ElemanSayisi];
        for (int i = 0; i < ElemanSayisi; i++)
            sonuc[i] = elemanlar[ElemanSayisi - 1 - i];

        return sonuc;
    }

    public IEnumerator GetEnumerator() => Diziye().GetEnumerator();
}
