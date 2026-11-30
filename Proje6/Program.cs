Liste<int> liste = new Liste<int>(2);
liste.Ekle(30);
liste.Ekle(10);
liste.Ekle(indeks: 1, eleman: 20);

Console.WriteLine($"Eleman sayısı: {liste.ElemanSayisi}");
Console.WriteLine($"20 listede var mı? {liste.VarMi(20)}");
Console.WriteLine($"20'nin indeksi: {liste.Bul(20)}");
Console.WriteLine($"İlk eleman: {liste[0]}");

liste[0] = 40;
liste.Sirala();
Console.WriteLine("Artan sıra:");
foreach (int eleman in liste)
    Console.WriteLine(eleman);

liste.TerCevir();
Console.WriteLine("Ters sıra:");
foreach (int eleman in liste)
    Console.WriteLine(eleman);

liste.Sil(eleman: 20);
liste.Sil(indeks: 0);
Console.WriteLine($"İki silme işleminden sonra: {liste[0]}");

liste.Temizle();
Console.WriteLine($"Temizlendikten sonra eleman sayısı: {liste.ElemanSayisi}");
