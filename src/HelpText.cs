namespace ChessMess;

internal static class HelpText
{
    public const string Body = """
        AAN DE SLAG
        1. Voeg clubs toe en registreer deelnemers. De categorie volgt automatisch uit de leeftijd.
        2. Sla regelmatig op. Het toernooi wordt bewaard als SQLite-bestand (.db). Oudere JSON- en tekstbestanden kunnen nog worden geladen.

        LEEFTIJDSCATEGORIEËN
        A: 17-18 · B: 15-16 · C: 13-14 · D: 11-12 · E: jonger dan 11. Leeftijd boven 18 wordt niet geaccepteerd.

        RONDES EN UITSLAGEN
        Het toernooi telt vier rondes. Deelnemers worden over round-robin tafels verdeeld (zes partijen per tafel); byes leveren automatisch 1 punt op. Een volgende ronde start pas als de vorige compleet is. Scores: 1-0, 0,5-0,5 of 0-1. Standen gebruiken totaalscore, Solkoff en Sonneborn-Berger. Na de eerste ronde staat rosterbeheer vast. Uitslagen kunnen via Ronde bekijken worden aangepast.
        """;
}
