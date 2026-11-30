using System.Collections;

Kuyruk kuyruk = new Kuyruk();
kuyruk.KuyrugaGir("Ada");
kuyruk.KuyrugaGir("Deniz");
Console.WriteLine($"Çıkan: {kuyruk.KuyruktanCik()}");
Console.WriteLine($"Sıradaki: {kuyruk.Bak()}");


public class Kuyruk : IEnumerable
{
    private object[] elemanlar = new object[4];
    private int bas;

    public int ElemanSayisi { get; private set; }

    public void KuyrugaGir(object eleman)
    {
        if (ElemanSayisi == elemanlar.Length)
        {
            object[] yeniDizi = new object[elemanlar.Length * 2];
            for (int i = 0; i < ElemanSayisi; i++)
                yeniDizi[i] = elemanlar[(bas + i) % elemanlar.Length];

            elemanlar = yeniDizi;
            bas = 0;
        }

        int son = (bas + ElemanSayisi) % elemanlar.Length;
        elemanlar[son] = eleman;
        ElemanSayisi++;
    }

    public object KuyruktanCik()
    {
        object eleman = Bak();
        elemanlar[bas] = null;
        bas = (bas + 1) % elemanlar.Length;
        ElemanSayisi--;
        return eleman;
    }

    public object Bak()
    {
        if (ElemanSayisi == 0)
            throw new InvalidOperationException("Kuyruk boş.");

        return elemanlar[bas];
    }

    public void Temizle()
    {
        Array.Clear(elemanlar, 0, elemanlar.Length);
        bas = 0;
        ElemanSayisi = 0;
    }

    public object[] Diziye()
    {
        object[] sonuc = new object[ElemanSayisi];
        for (int i = 0; i < ElemanSayisi; i++)
            sonuc[i] = elemanlar[(bas + i) % elemanlar.Length];

        return sonuc;
    }

    public IEnumerator GetEnumerator() => Diziye().GetEnumerator();
}
