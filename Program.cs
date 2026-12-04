using System.Security.Cryptography;
bool weiterlaufen = true;
while (weiterlaufen)
{
    Console.WriteLine("================================");
    Console.WriteLine("        SECURITY TOOLKIT");
    Console.WriteLine("================================");

    Console.WriteLine("[1] Passwort überprüfen");
    Console.WriteLine("[2] Passwort generieren");
    Console.WriteLine("[3] Programm beenden");

    Console.WriteLine("Deine Auswahl:");
    bool istZahl = int.TryParse(Console.ReadLine(), out int eingabe);
    if (istZahl)
    {
        switch (eingabe)

        {
            case 1:
                Console.WriteLine("Passwortprüfung wird gestartet...");
                Console.WriteLine("Gib ein Passwort ein:");
                string passworteingabe = Console.ReadLine() ?? "";
                PrüfePasswort(passworteingabe);
                break;

            case 2:
                {
                    Console.WriteLine("Passwortgenerieren  wird gestartet...");
                    Console.WriteLine("Generiere sicheres Passwort...");
                    Console.WriteLine("Wie lang soll das Passwort sein?");
                    string laengenText = Console.ReadLine() ?? "";
                    bool laengeOk = int.TryParse(laengenText, out int laenge);
                    if (laengeOk && laenge >= 4)
                    {
                        string passwort = ErzeugePasswort(laenge);
                        Console.WriteLine("Generiertes Passwort: " + passwort);
                    }
                    else
                    {
                        Console.WriteLine("Bitte eine Zahl ab 4 eingeben!");
                    }
                    break;
                }

            case 3:

                Console.WriteLine("Programm wird beendet...");
                weiterlaufen = false;
                break;

            default:

                Console.WriteLine("Ungültige Menüauswahl!");

                break;
        }
    }

    else
    {
        Console.WriteLine("Das war keine Zahl!");
    }
}


static string ErzeugePasswort(int laenge)
{
    string zeichen = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%&*?";
    bool passwortGültig = false;
    string passwort = "";
    while (!passwortGültig)
    {
        passwort = "";
        for (int i = 1; i <= laenge; i++)
        {

            int position = RandomNumberGenerator.GetInt32(0, zeichen.Length);

            passwort += zeichen[position];
        }
        bool hatGrossbuchstabe = passwort.Any(char.IsUpper);
        bool hatkleinbustabe = passwort.Any(char.IsLower);
        bool hatzahl = passwort.Any(char.IsDigit);
        bool hatsonderzeichen = passwort.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
        passwortGültig = hatGrossbuchstabe && hatkleinbustabe && hatzahl && hatsonderzeichen;

    }
    return passwort;
}

static void PrüfePasswort(string passworteingabe)
{
    string[] schwachePasswoerter = { "123456", "passwort", "qwertz", "admin" };
    bool istSchwach = schwachePasswoerter.Contains(passworteingabe);
    if (istSchwach)
    {
        Console.WriteLine("Das Passwort ist bekannt und unsicher!");
    }
    bool hatzahl = passworteingabe.Any(char.IsDigit);
    bool hatGroßbuchstaben = passworteingabe.Any(char.IsUpper);
    bool hatkleinbuchstaben = passworteingabe.Any(char.IsLower);
    bool hatSonderzeichen = passworteingabe.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
    int passwortlänge = passworteingabe.Length;
    if (passworteingabe.Length == 0)
    {
        Console.WriteLine("Du hast kein passwort eingegeben!");
    }

    if (!hatzahl)
    {
        Console.WriteLine("Das passwort enthält keine zahl!");
    }
    if (!hatGroßbuchstaben)
    {
        Console.WriteLine("Das passwort enthält keinen Großbuchstaben");
    }
    if (!hatkleinbuchstaben)
    {
        Console.WriteLine("das passwort enthält keinen kleinen Buchstaben!");
    }
    if (passworteingabe.Length < 12)
    {
        Console.WriteLine("Dein passwort ist zu kurz!");
    }
    if (!hatSonderzeichen)
    {
        Console.WriteLine("das passwort enthält kein Sonderzeichen!");
    }
    if (passworteingabe.Length >= 12 && hatzahl && hatGroßbuchstaben && hatkleinbuchstaben && hatSonderzeichen)
    {
        Console.WriteLine("Alle 5 Sicherheitskriterien erfüllt!");
    }
    else
    {
        Console.WriteLine("Nicht alle Sicherheitskriterien erfüllt!");
    }

    Console.WriteLine("===== PASSWORTANALYSE =====");
    Console.WriteLine("Deine Passwortlänge ist: " + passwortlänge);
    Console.WriteLine("Enthält Zahlen: " + hatzahl);
    Console.WriteLine("Enthält Großbuchstaben: " + hatGroßbuchstaben);
    Console.WriteLine("Enthält kleinbuchstaben: " + hatkleinbuchstaben);
    Console.WriteLine("Enthält Sonderzeichen: " + hatSonderzeichen);

}

