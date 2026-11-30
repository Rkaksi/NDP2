DiziListe liste = new DiziListe(2);
liste.SonaEkle(8);
liste.SonaEkle(12);
liste.ArayaEkle(1, 18);

Console.WriteLine($"Eleman sayısı: {liste.ElemanSayisi}");
Console.WriteLine($"20 listede var mı? {liste.VarMi(20)}");
Console.WriteLine($"20'nin indeksi: {liste.Bul(20)}");
Console.WriteLine($"İlk eleman: {liste[0]}");

liste[0] = 60;
liste.Sirala();
Console.WriteLine("Artan sıra:");
foreach (object eleman in liste)
    Console.WriteLine(eleman);

liste.TerCevir();
Console.WriteLine("Ters sıra:");
foreach (object eleman in liste)
    Console.WriteLine(eleman);

liste.Sil(eleman: 12);
liste.Sil(indeks: 0);
Console.WriteLine($"İki silme işleminden sonra: {liste[0]}");

liste.Temizle();
Console.WriteLine($"Temizlendikten sonra eleman sayısı: {liste.ElemanSayisi}");
