using System.Collections;

SiraliListe liste = new SiraliListe();
liste.Ekle(30, "Mart");
liste.Ekle(10, "Ocak");
liste.Ekle(20, "Şubat");
liste.Sil((object)20);
foreach (DictionaryEntry kayit in liste)
    Console.WriteLine($"{kayit.Key}: {kayit.Value}");
