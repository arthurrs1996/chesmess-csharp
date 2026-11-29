using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChessMess.Tests;

[TestClass]
public sealed class RoundRulesTests
{
    [TestMethod]
    public void NoRoundYet_CanStart() =>
        Assert.IsTrue(TournamentSamples.FourPlayers().CanStartNextRound());

    [TestMethod]
    public void IncompleteRound_CannotStartNext() =>
        Assert.IsFalse(TournamentSamples.FourPlayersWithTwoResults().CanStartNextRound());

    [TestMethod]
    public void CompletedRound_CanStartNext() =>
        Assert.IsTrue(TournamentSamples.PlayedThrough(1).CanStartNextRound());

    [TestMethod]
    public void FinishedTournament_CannotStartNext() =>
        Assert.IsFalse(TournamentSamples.PlayedThrough(4).CanStartNextRound());

    [TestMethod]
    public void MissingRound_IsNotComplete() =>
        Assert.IsFalse(TournamentSamples.FourPlayers().IsRoundComplete(1));

    [TestMethod]
    public void GenerateRound_WithoutPlayers_Throws()
    {
        var service = new ChessMess.Services.TournamentService();
        service.AddClub("Club");
        Assert.ThrowsExactly<InvalidOperationException>(() => service.GenerateRound(1));
    }

    [TestMethod]
    public void GenerateRound_Zero_Throws()
    {
        var service = TournamentSamples.FourPlayers();
        Assert.ThrowsExactly<ArgumentException>(() => service.GenerateRound(0));
    }

    [TestMethod]
    public void GenerateRound_SkipsAhead_Throws()
    {
        var service = TournamentSamples.FourPlayers();
        Assert.ThrowsExactly<InvalidOperationException>(() => service.GenerateRound(3));
    }

    [TestMethod]
    public void GenerateRound_ExistingRound_DoesNotDuplicateGames()
    {
        var service = TournamentSamples.FourPlayers();
        service.GenerateRound(1);
        service.GenerateRound(1);
        Assert.AreEqual(6, service.GetRoundGames(1).Count);
    }
}
