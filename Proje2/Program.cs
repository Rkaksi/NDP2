Kuyruk kuyruk = new Kuyruk();
kuyruk.KuyrugaGir("Ayşe");
kuyruk.KuyrugaGir("Ahmet");
kuyruk.KuyrugaGir("Ece");

Console.WriteLine($"Eleman sayısı: {kuyruk.ElemanSayisi}");
Console.WriteLine($"Sıradaki: {kuyruk.Bak()}");
Console.WriteLine($"Çıkan: {kuyruk.KuyruktanCik()}");
Console.WriteLine($"Dizi: {string.Join(", ", kuyruk.Diziye())}");

Console.WriteLine("Baştan sona:");
foreach (object eleman in kuyruk)
    Console.WriteLine(eleman);

kuyruk.Temizle();
Console.WriteLine($"Temizlendikten sonra eleman sayısı: {kuyruk.ElemanSayisi}");
