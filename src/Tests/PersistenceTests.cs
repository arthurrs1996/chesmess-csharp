using System.Text;
using ChessMess.Models;
using ChessMess.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChessMess.Tests;

[TestClass]
public sealed class PersistenceTests
{
    private const string LegacyText = "clubs\n1;Club;Name\nparticipants\n1;Anna;1;2;7\nresults\n1;1;2.0\n";
    private const string NumericCategoryJson = "{\"clubs\":[{\"id\":1,\"name\":\"Club\"}],\"participants\":[{\"id\":1,\"name\":\"Alice\",\"clubId\":1,\"category\":2,\"number\":7}],\"results\":[],\"games\":[]}";

    [TestMethod]
    public void Save_WritesSqliteDatabase() =>
        WithSavedTournament(path =>
        {
            var header = new byte[15];
            using var stream = File.OpenRead(path);
            Assert.AreEqual(header.Length, stream.Read(header, 0, header.Length));
            Assert.AreEqual("SQLite format 3", Encoding.ASCII.GetString(header));
        });

    [TestMethod]
    public void Load_RestoresClubCount() =>
        WithSavedTournament(path => Assert.AreEqual(1, Load(path).ClubCount));

    [TestMethod]
    public void Load_RestoresParticipantCount() =>
        WithSavedTournament(path => Assert.AreEqual(4, Load(path).ParticipantCount));

    [TestMethod]
    public void Load_RestoresScore() =>
        WithSavedTournament(path => Assert.AreEqual(1.5, Load(path).GetTotalScore(1)));

    [TestMethod]
    public void Load_RestoresGames() =>
        WithSavedTournament(path => Assert.AreEqual(6, Load(path).GetRoundGames(1).Count));

    [TestMethod]
    public void Load_RestoresCategoryFromAge() =>
        WithSavedTournament(path => Assert.AreEqual(Category.A, Load(path).Participants[0].Category));

    [TestMethod]
    public void Load_RestoresRecordedAndOpenGames() =>
        WithSavedTournament(path =>
        {
            var games = Load(path).GetRoundGames(1);
            var recorded = games.Single(game => game.ParticipantOneId == 1 && game.ParticipantTwoId == 2);
            var open = games.Single(game => game.ParticipantOneId == 3 && game.ParticipantTwoId == 4);
            Assert.AreEqual(1, recorded.ScoreOne);
            Assert.AreEqual(0, recorded.ScoreTwo);
            Assert.IsFalse(open.IsComplete);
        });

    [TestMethod]
    public void Load_RestoresByeGame()
    {
        var path = TempPath(".db");
        try
        {
            var service = TournamentSamples.NinePlayers();
            service.GenerateRound(1);
            var bye = service.GetRoundGames(1).Single(game => game.ParticipantOneId == 1 && game.ParticipantTwoId < 0);
            service.SaveToFile(path);
            var loaded = Load(path).GetRoundGames(1).Single(game => game.ParticipantOneId == 1 && game.ParticipantTwoId < 0);
            Assert.AreEqual(bye.ParticipantTwoId, loaded.ParticipantTwoId);
            Assert.AreEqual(bye.ScoreOne, loaded.ScoreOne);
            Assert.AreEqual(bye.ScoreTwo, loaded.ScoreTwo);
        }
        finally
        {
            Delete(path);
        }
    }

    [TestMethod]
    public void Save_ReplacesPreviousDatabase()
    {
        var path = TempPath(".db");
        try
        {
            TournamentSamples.FourPlayersWithTwoResults().SaveToFile(path);
            TournamentSamples.ClubTie().SaveToFile(path);
            var loaded = Load(path);
            Assert.AreEqual(2, loaded.ClubCount);
            Assert.AreEqual("North", loaded.Clubs[0].Name);
            Assert.AreEqual(3, loaded.ParticipantCount);
        }
        finally
        {
            Delete(path);
        }
    }

    [TestMethod]
    public void LegacyFile_RoundTripsThroughDatabase()
    {
        var source = TempPath(".txt");
        var database = TempPath(".db");
        try
        {
            File.WriteAllText(source, LegacyText);
            var imported = Load(source);
            imported.SaveToFile(database);
            var loaded = Load(database);
            Assert.AreEqual("Club;Name", loaded.Clubs[0].Name);
            Assert.AreEqual(15, loaded.Participants[0].Age);
            Assert.AreEqual(2.0, loaded.GetTotalScore(1));
        }
        finally
        {
            Delete(source);
            Delete(database);
        }
    }

    [TestMethod]
    public void LegacyFile_LoadsClub() =>
        Assert.AreEqual(1, LoadLegacy().ClubCount);

    [TestMethod]
    public void LegacyFile_KeepsNameAfterDelimiter() =>
        Assert.AreEqual("Club;Name", LoadLegacy().Clubs[0].Name);

    [TestMethod]
    public void LegacyFile_MapsNumericCategoryToAge() =>
        Assert.AreEqual(15, LoadLegacy().Participants[0].Age);

    [TestMethod]
    public void LegacyFile_LoadsResult() =>
        Assert.AreEqual(2.0, LoadLegacy().GetTotalScore(1));

    [TestMethod]
    public void OlderJson_MapsNumericCategoryToAge() =>
        Assert.AreEqual(15, LoadNumericCategory().Participants[0].Age);

    [TestMethod]
    public void OlderJson_MapsNumericCategoryToCategoryB() =>
        Assert.AreEqual(Category.B, LoadNumericCategory().Participants[0].Category);

    private static TournamentService Load(string path)
    {
        var loaded = new TournamentService();
        loaded.LoadFromFile(path);
        return loaded;
    }

    private static TournamentService LoadLegacy() => LoadText(LegacyText, ".txt");

    private static TournamentService LoadNumericCategory() => LoadText(NumericCategoryJson, ".json");

    private static TournamentService LoadText(string contents, string extension)
    {
        var path = TempPath(extension);
        try
        {
            File.WriteAllText(path, contents);
            return Load(path);
        }
        finally
        {
            Delete(path);
        }
    }

    private static void WithSavedTournament(Action<string> assert)
    {
        var path = TempPath(".db");
        try
        {
            TournamentSamples.FourPlayersWithTwoResults().SaveToFile(path);
            assert(path);
        }
        finally
        {
            Delete(path);
        }
    }

    private static string TempPath(string extension) =>
        Path.Combine(Path.GetTempPath(), "chesmess-" + Guid.NewGuid().ToString("N") + extension);

    private static void Delete(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}
