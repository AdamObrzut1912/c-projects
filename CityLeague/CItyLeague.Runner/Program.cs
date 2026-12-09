using CityLeague.Core;

Console.OutputEncoding = System.Text.Encoding.UTF8;

void TryRegister(League league, string team)
{
    try
    {
        bool added = league.RegisterTeam(team);
        if (added)
        {
            Console.WriteLine($"Zarejestrowano \"{team}\"");
        }
        else
        {
            Console.WriteLine($"Duplikat (odrzucono) \"{team}\"");
        }
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"Błąd dla \"{team}\": {e.Message}");
    }
}

void TryRecord(League league, string home, string away, int homeScore, int awayScore)
{
    try
    {
        bool recorded = league.RecordMatch(home, away, homeScore, awayScore);
        if (recorded)
        {
            Console.WriteLine($"Mecz {home} vs {away} ({homeScore}:{awayScore}) zapisany");
        }
        else
        {
            Console.WriteLine($"Mecz {home} vs {away} odrzucony (duplikat)");
        }
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"Błąd dla meczu {home} vs {away} ({homeScore}:{awayScore}): {e.Message}");
    }
}

void PrintTable(League league)
{
    Console.WriteLine("Drużyna | Mecze | Punkty");
    foreach (TableRow row in league.GetTable())
    {
        Console.WriteLine($"{row.Name} | {row.Matches} | {row.Points}");
    }
}

// === 1. Piłka nożna ===
Console.WriteLine("=== Piłka nożna ===");
League ligaPilkiNoznej = new FootballLeague();

TryRegister(ligaPilkiNoznej, "   Sokoły   ");
TryRegister(ligaPilkiNoznej, "");              // pusta nazwa -> wyjątek
TryRegister(ligaPilkiNoznej, "Orły");
TryRegister(ligaPilkiNoznej, "Wilki");
TryRegister(ligaPilkiNoznej, "Sokoły");        // duplikat po przycięciu spacji -> false

TryRecord(ligaPilkiNoznej, "Sokoły", "Orły", 2, 1);   // wygrana Sokołów (3, 0)
TryRecord(ligaPilkiNoznej, "Orły", "Sokoły", 1, 1);   // rewanż w drugą stronę -> poprawny (1, 1)
TryRecord(ligaPilkiNoznej, "Sokoły", "Orły", 3, 0);   // duplikat tego samego meczu -> false
TryRecord(ligaPilkiNoznej, "Sokoły", "Wilki", -1, 2); // zły wynik -> wyjątek (nie blokuje meczu)
TryRecord(ligaPilkiNoznej, "Sokoły", "Wilki", 0, 2);  // poprawny wynik po błędzie (0, 3)
TryRecord(ligaPilkiNoznej, "Orły", "Orły", 1, 0);     // drużyna sama ze sobą -> wyjątek
TryRecord(ligaPilkiNoznej, "Sokoły", "Koty", 1, 0);   // nieznana drużyna -> wyjątek

PrintTable(ligaPilkiNoznej);

// === 2. Koszykówka ===
Console.WriteLine();
Console.WriteLine("=== Koszykówka ===");
League ligaKoszykowki = new BasketballLeague();

TryRegister(ligaKoszykowki, "Byki");
TryRegister(ligaKoszykowki, "Byki");           // duplikat -> false
TryRegister(ligaKoszykowki, "Sokoły");         // ta sama nazwa co w piłce, ale osobna liga

TryRecord(ligaKoszykowki, "Byki", "Sokoły", 85, 78);  // wygrana Byków (2, 1)
TryRecord(ligaKoszykowki, "Sokoły", "Byki", 80, 80);  // remis w koszykówce -> wyjątek
TryRecord(ligaKoszykowki, "Sokoły", "Byki", 92, 90);  // poprawny rewanż (2, 1)

PrintTable(ligaKoszykowki);

// === 3. Siatkówka ===
Console.WriteLine();
Console.WriteLine("=== Siatkówka ===");
League ligaSiatkowki = new VolleyballLeague();

TryRegister(ligaSiatkowki, "Tygrysy");
TryRegister(ligaSiatkowki, "Lwy");
TryRegister(ligaSiatkowki, "Pumy");

TryRecord(ligaSiatkowki, "Tygrysy", "Lwy", 3, 0);     // 3:0 -> (3, 0)
TryRecord(ligaSiatkowki, "Lwy", "Pumy", 3, 2);        // 3:2 -> (2, 1)
TryRecord(ligaSiatkowki, "Pumy", "Tygrysy", 2, 3);    // 2:3 -> (1, 2)
TryRecord(ligaSiatkowki, "Tygrysy", "Pumy", 2, 2);    // nikt nie ma 3 -> wyjątek
TryRecord(ligaSiatkowki, "Tygrysy", "Pumy", 4, 1);    // wynik > 3 -> wyjątek

PrintTable(ligaSiatkowki);