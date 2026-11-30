Yigin yigin = new Yigin();
yigin.Doldur("Birinci");
yigin.Doldur("İkinci");
yigin.Doldur("Üçüncü");

Console.WriteLine($"Eleman sayısı: {yigin.ElemanSayisi}");
Console.WriteLine($"En üstteki: {yigin.Bak()}");
Console.WriteLine($"Çekilen: {yigin.Cek()}");
Console.WriteLine($"Dizi: {string.Join(", ", yigin.Diziye())}");

Console.WriteLine("Üstten alta:");
foreach (object eleman in yigin)
    Console.WriteLine(eleman);

yigin.Temizle();
Console.WriteLine($"Temizlendikten sonra eleman sayısı: {yigin.ElemanSayisi}");
