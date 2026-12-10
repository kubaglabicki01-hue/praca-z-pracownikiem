
using System.Text.Json;
using praca_z_pracownikiem;

Pracownik pracownik1 = new Pracownik("Jan", "Jarzob", 30, 1.75);

Pracownik pracownik2 = new Pracownik("Anna", "Penna", 25, 1.65);

Pracownik pracownik3 = new Pracownik("Marek", "Proboszcz", 40, 1.80);

Pracownik pracownik4 = new Pracownik("Bozydar", "Kowalski", 28, 1.70);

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

List<Pracownik> pracownicy = [pracownik1, pracownik2, pracownik3, pracownik4];
Pracownik pracownik5 = new Pracownik("Katarzyna", "Stopa", 35, 1.68);
pracownicy.Add(pracownik5);

Console.WriteLine(pracownicy[0].Imie);

string json_lista = JsonSerializer.Serialize(pracownicy);
File.WriteAllText("pracownicy.json", json_lista);
Console.WriteLine("Serializacja zakoczona");

string json_fromlista = File.ReadAllText("pracownicy.json");
List<Pracownik> pracownicy_fromjson = JsonSerializer.Deserialize<List<Pracownik>>(json_fromlista);
Console.WriteLine("Deserializacja zakończona");

Console.WriteLine("Update:");
ReadHouse("pracownicy.json");
pracownicy_fromjson[0].Imie = "Janusz";
File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(pracownicy_fromjson));

Console.WriteLine("Delete:");
ReadHouse("pracownicy.json");
pracownicy_fromjson.RemoveAt(1);
File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(pracownicy_fromjson));
ReadHouse("pracownicy.json");



