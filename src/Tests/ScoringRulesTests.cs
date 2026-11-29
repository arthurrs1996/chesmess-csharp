using ChessMess.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChessMess.Tests;

[TestClass]
public sealed class ScoringRulesTests
{
    [TestMethod]
    public void ThreePlayers_WinnerTotalIncludesBye() =>
        Assert.AreEqual(2.5, TournamentSamples.ThreePlayersWithResults().GetTotalScore(1));

    [TestMethod]
    public void ThreePlayers_SolkoffUsesOpponentTotals() =>
        Assert.AreEqual(3.5, TournamentSamples.ThreePlayersWithResults().GetSolkoffPoints(1));

    [TestMethod]
    public void ThreePlayers_SonnebornBergerWeightsByScore() =>
        Assert.AreEqual(2.5, TournamentSamples.ThreePlayersWithResults().GetSonnebornBergerPoints(1));

    [TestMethod]
    public void CompletedTable_TotalsSixPoints() =>
        Assert.AreEqual(6, TournamentSamples.ThreePlayersWithResults().GetTableScoreTotal(1, 1));

    [TestMethod]
    public void PartialTable_SumsRecordedGames() =>
        Assert.AreEqual(2, TournamentSamples.FourPlayersWithTwoResults().GetTableScoreTotal(1, 1));

    [TestMethod]
    public void CompletedGameCount_CountsRecordedGames() =>
        Assert.AreEqual(2, TournamentSamples.FourPlayersWithTwoResults().GetCompletedGameCount(1));

    [TestMethod]
    public void RecordedGame_CannotBeRecordedAgain()
    {
        var service = TournamentSamples.FourPlayersWithTwoResults();
        Assert.ThrowsExactly<InvalidOperationException>(() => service.RecordGameScore(1, 1, 1, 2, 0, 1));
    }

    [TestMethod]
    public void OpenGame_CannotBeEdited()
    {
        var service = TournamentSamples.FourPlayers();
        service.GenerateRound(1);
        Assert.ThrowsExactly<InvalidOperationException>(() => service.EditGameScore(1, 1, 1, 2, 1, 0));
    }

    [TestMethod]
    public void Bye_CannotBeEdited()
    {
        var service = TournamentSamples.NinePlayers();
        service.GenerateRound(1);
        var bye = service.GetRoundGames(1).First(game => game.ParticipantTwoId <= 0);
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            service.EditGameScore(1, bye.TableNumber, bye.ParticipantOneId, bye.ParticipantTwoId, 0, 1));
    }

    [TestMethod]
    public void UnknownGame_Throws()
    {
        var service = TournamentSamples.FourPlayers();
        service.GenerateRound(1);
        Assert.ThrowsExactly<ArgumentException>(() => service.RecordGameScore(1, 1, 1, 99, 1, 0));
    }

    [TestMethod]
    public void ScoresThatDoNotTotalOne_Throw()
    {
        var service = TournamentSamples.FourPlayers();
        service.GenerateRound(1);
        Assert.ThrowsExactly<ArgumentException>(() => service.RecordGameScore(1, 1, 1, 2, 1, 1));
    }

    [TestMethod]
    public void FormatScore_WholeNumber_OmitsDecimal() =>
        Assert.AreEqual("2", TournamentService.FormatScore(2));

    [TestMethod]
    public void FormatScore_HalfPoint_KeepsOneDecimal() =>
        Assert.AreEqual("1.5", TournamentService.FormatScore(1.5));

    [TestMethod]
    public void Standings_EqualScores_RankYoungerCategoryFirst()
    {
        var service = new TournamentService();
        service.AddClub("Club");
        service.AddParticipant("Young", 1, 10, 1);
        service.AddParticipant("Old", 1, 18, 9);
        Assert.AreEqual("Old", service.CurrentStandings()[0].Name);
    }

    [TestMethod]
    public void Standings_EqualScoresAndCategory_RankLowerNumberFirst()
    {
        var service = new TournamentService();
        service.AddClub("Club");
        service.AddParticipant("Second", 1, 12, 2);
        service.AddParticipant("First", 1, 12, 1);
        Assert.AreEqual("First", service.CurrentStandings()[0].Name);
    }

    [TestMethod]
    public void ClubStandings_EqualScores_RankNameAlphabetically()
    {
        var service = new TournamentService();
        service.AddClub("beta");
        service.AddClub("Alpha");
        Assert.AreEqual("Alpha", service.CurrentClubStandings()[0].Name);
    }
}
