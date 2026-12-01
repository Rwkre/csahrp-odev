Console.WriteLine("Merhaba! adın ne?");
string ad = Console.ReadLine()!;
Console.WriteLine("Memnun oldum " + ad);
Console.WriteLine("Film izlemek ister misin?");
string cevap1;
cevap1 = Console.ReadLine()!;
if (cevap1 == "evet" || cevap1 == "olur")
{
    Console.WriteLine("Ne izleyelim?");
    Console.ReadLine();
    Console.WriteLine("O zaman haydi izleyelim");
}
else
{
    Console.WriteLine("Başka bir şey yapmak ister misin?");
    
    string cevap2;
    cevap2 = Console.ReadLine()!;

    if (cevap2 == "evet" || cevap2 == "olur")
    {
        Console.WriteLine("Ne yapalım?");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("O zaman ben gidiyorum, kapatmak için kapat yazabilirsin.");
        if (Console.ReadLine() == "kapat")
        {
        Console.WriteLine("Görüşürüz");    
        }
    }
}
