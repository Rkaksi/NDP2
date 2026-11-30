Liste<string> liste = new Liste<string>();
liste.Ekle("Defter");
liste.Ekle("Kalem");
liste.Ekle(0, "Silgi");
liste.Sirala();
liste.Sil("Silgi");
foreach (string eleman in liste)
    Console.WriteLine(eleman);
