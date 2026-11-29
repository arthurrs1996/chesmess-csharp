using ChessMess.Models;
using ChessMess.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChessMess.Tests;

[TestClass]
public sealed class PersistenceEdgeTests
{
    [TestMethod]
    public void DefaultDatabasePath_UsesDatabaseFileName() =>
        Assert.IsTrue(TournamentService.DefaultDatabasePath.EndsWith(TournamentService.DatabaseFileName, StringComparison.Ordinal));

    [TestMethod]
    public void Load_MissingFile_ClearsExistingRoster()
    {
        var service = new TournamentService();
        service.AddClub("North");
        service.LoadFromFile(TempPath(".db"));
        Assert.AreEqual(0, service.ClubCount);
    }

    [TestMethod]
    public void Load_ReplacesTournamentAlreadyInMemory()
    {
        var path = TempPath(".db");
        try
        {
            TournamentSamples.FourPlayersWithTwoResults().SaveToFile(path);
            var service = TournamentSamples.ClubTie();
            service.LoadFromFile(path);
            Assert.AreEqual("Club", service.Clubs[0].Name);
        }
        finally
        {
            Delete(path);
        }
    }

    [TestMethod]
    public void Save_CreatesMissingDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), "chesmess-" + Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, "nested", "tournament.db");
        try
        {
            TournamentSamples.FourPlayers().SaveToFile(path);
            Assert.IsTrue(File.Exists(path));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    public void Load_WrongDatabaseVersion_Throws()
    {
        var path = TempPath(".db");
        try
        {
            TournamentSamples.FourPlayers().SaveToFile(path);
            var bytes = File.ReadAllBytes(path);
            bytes[60] = 0;
            bytes[61] = 0;
            bytes[62] = 0;
            bytes[63] = 2;
            File.WriteAllBytes(path, bytes);
            var service = new TournamentService();
            Assert.ThrowsExactly<InvalidOperationException>(() => service.LoadFromFile(path));
        }
        finally
        {
            Delete(path);
        }
    }

    [TestMethod]
    public void LegacyFile_UnknownSection_Throws()
    {
        var path = TempPath(".txt");
        try
        {
            File.WriteAllText(path, "notes\n1;hello\n");
            var service = new TournamentService();
            Assert.ThrowsExactly<InvalidOperationException>(() => service.LoadFromFile(path));
        }
        finally
        {
            Delete(path);
        }
    }

    [TestMethod]
    public void Json_WithAge_KeepsAge() =>
        Assert.AreEqual(12, LoadJson(AgeJson).Participants[0].Age);

    [TestMethod]
    public void Json_WithResultAndGame_AddsBothToTotal() =>
        Assert.AreEqual(2.5, LoadJson(AgeJson).GetTotalScore(1));

    [TestMethod]
    public void Json_OpenGame_StaysIncomplete() =>
        Assert.IsFalse(LoadJson(AgeJson).GetRoundGames(1)[0].IsComplete);

    [TestMethod]
    public void Json_LetterCategory_MapsToRepresentativeAge() =>
        Assert.AreEqual(13, LoadJson(LetterCategoryJson).Participants[0].Age);

    [TestMethod]
    public void Json_LetterCategory_MapsToCategoryC() =>
        Assert.AreEqual(Category.C, LoadJson(LetterCategoryJson).Participants[0].Category);

    [TestMethod]
    public void Json_WithoutCollections_LoadsEmptyTournament() =>
        Assert.AreEqual(0, LoadJson("{}").ClubCount);

    private const string AgeJson = """
        {"clubs":[{"id":1,"name":"Club"}],"participants":[{"id":1,"name":"Ann","clubId":1,"age":12,"number":3}],"results":[{"round":1,"participantId":1,"score":1.5}],"games":[{"round":1,"tableNumber":1,"participantOneId":1,"participantTwoId":2,"scoreOne":null,"scoreTwo":null},{"round":1,"tableNumber":1,"participantOneId":1,"participantTwoId":3,"scoreOne":1,"scoreTwo":0}]}
        """;

    private const string LetterCategoryJson = """
        {"clubs":[{"id":1,"name":"Club"}],"participants":[{"id":1,"name":"Ann","clubId":1,"category":"C","number":3}],"results":[],"games":[]}
        """;

    private static TournamentService LoadJson(string json)
    {
        var path = TempPath(".json");
        try
        {
            File.WriteAllText(path, json);
            var service = new TournamentService();
            service.LoadFromFile(path);
            return service;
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
