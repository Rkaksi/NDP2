DiziListe liste = new DiziListe();
liste.SonaEkle(30);
liste.SonaEkle(10);
liste.ArayaEkle(1, 20);
liste.Sirala();
liste.TerCevir();
liste.Sil((object)20);
foreach (object eleman in liste)
    Console.WriteLine(eleman);
