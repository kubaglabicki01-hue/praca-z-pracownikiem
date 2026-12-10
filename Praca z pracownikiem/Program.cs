
using System.Text.Json;
using praca_z_pracownikiem;

Pracownik pracownik1 = new Pracownik("Jan", "Jarzob", 30, 1.59);

Pracownik pracownik2 = new Pracownik("Anna", "Penna", 25, 1.65);

Pracownik pracownik3 = new Pracownik("Marek", "Proboszcz", 40, 1.81);

Pracownik pracownik4 = new Pracownik("Bozydar", "Kowalski", 28, 1.76);

List<Pracownik> pracownicy = [pracownik1, pracownik2, pracownik3, pracownik4];
Pracownik pracownik5 = new Pracownik("Katarzyna", "Stopa", 35, 1.68);
pracownicy.Add(pracownik5);

Console.WriteLine(pracownicy[0].Imie);

string json_lista = JsonSerializer.Serialize(pracownicy);
File.WriteAllText("pracownicy.json", json_lista);
Console.WriteLine("Serializacja zakoczona");

foreach (Pracownik item in pracownicy)
{
    Console.WriteLine($"Imie: {item.Imie}\n" +
        $"Nazwisko: {item.Nazwisko}\n" +
        $"Wiek: {item.Wiek}\n" +
        $"Wzrost: {item.Wzrost}\n");
}

List<Pracownik> pracownicy2 = [pracownik1, pracownik2, pracownik3, pracownik4];
Pracownik pracownik0 = new Pracownik("Katarzyna", "Stopa", 35, 1.68);
pracownicy.Add(pracownik0);
Console.WriteLine(pracownicy[0].Wiek);

string json_lista0 = JsonSerializer.Serialize(pracownicy);
File.WriteAllText("pracownicy.json", json_lista0);
Console.WriteLine("Serializacja zakoczona");

string json_fromlista = File.ReadAllText("pracownicy.json");
List<Pracownik> pracownicy_fromjson = JsonSerializer.Deserialize<List<Pracownik>>(json_fromlista);
Console.WriteLine("Deserializacja zakończona");

Console.WriteLine("Update:");
pracownicy_fromjson[0].Imie = "Janusz";
File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(pracownicy_fromjson));

Console.WriteLine("Delete:");
pracownicy_fromjson.RemoveAt(1);
File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(pracownicy_fromjson));

Console.WriteLine("----Wybbierz opcje----");
Console.WriteLine("1. Dodaj pracownika");
Console.WriteLine("2. Zaktualizuj pracownika");
Console.WriteLine("3. Usuń pracownika");
Console.WriteLine("4. Wyświetl listę pracowników");
Console.WriteLine("5. Zakończ program");

switch(Console.ReadLine())
{
    case "1":
        Console.WriteLine("Dodawanie pracownika");



        break;
    case "2":
        Console.WriteLine("Aktualizacja pracownika");


        break;
    case "3":
        Console.WriteLine("Usuwanie pracownika");


        break;
    case "4":
        Console.WriteLine("Wyświetlanie listy pracowników");


        break;
    case "5":
        Console.WriteLine("Zakończenie programu");


        break;
    default:
        Console.WriteLine("Nieprawidłowa opcja");


        break;
}
