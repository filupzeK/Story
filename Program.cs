using System;
using System.Formats.Asn1;

string choice = "";



Console.WriteLine("Du står ute på gatan, det är mörkt och det regnar. Du försöker hitta närmsta affären men din mobil är urladdad.");
Console.WriteLine("Ute på gatan ser du en en skum gubbe. Gubben ser inte ut att vara till mycket hjälp.");
Console.WriteLine("Du ser dig omkring och märker att det står en annan figur längre bort. Kanske han kan hjälpa?");
Console.WriteLine("Gå fram till gubben först");
choice = Console.ReadLine();
choice = choice.ToLower();

     

    while (choice != "gubben")
{

    Console.WriteLine("Han är inte så läskig..");
    choice = Console.ReadLine();
}
if (choice == "gubben")

{

    Console.WriteLine("Du går fram till gubben.");
    Console.WriteLine("Gubben kollar på dig.");
    Console.WriteLine("Vill du fråga gubben hur man kommer till affären eller lämna?");


    Console.WriteLine("Fråga?");

    choice = Console.ReadLine();

}
while (choice != "fråga")
{
    Console.WriteLine("Kanske fråga..?");
    choice = Console.ReadLine();
}

    if (choice == "fråga")
    {
        Console.WriteLine("Du frågar gubben vart affären ligger, men han ger dig inget svar");
        Console.WriteLine("Du kollar ner besviket");
        Console.WriteLine("Marken börjar att bullra, något händer ovanför dig...");
        Console.WriteLine("Vill du kolla upp eller fortsätta att kolla ner?");
        choice = Console.ReadLine();
        choice = choice.ToLower();
    }

while (choice != "upp" && choice != "ner")
{
    Console.WriteLine("Du måste kolla upp eller ner.");
    choice = Console.ReadLine();
}


if (choice == "upp")
{
    Console.WriteLine("Du kollar upp och ett stort svart föremål är påväg mot dig");
    Console.WriteLine("BOOM, föremålet tar ut dig och du försvinner");
    Console.WriteLine("Du får aldrig reda på vart affären är...");
}



else if (choice == "ner")
{
    Console.WriteLine("Du fortsätter att kolla ner, bullret blir högre");
    Console.WriteLine("BOOM, allt går svart och du försvinner");
    Console.WriteLine("Du får aldrig reda på vad som hände...");
}



Console.ReadLine();