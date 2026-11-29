using ChessMess.Models;
using ChessMess.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChessMess.Tests;

[TestClass]
public sealed class RosterTests
{
    [TestMethod]
    public void AddClub_TrimsName()
    {
        var service = new TournamentService();
        service.AddClub("  North  ");
        Assert.AreEqual("North", service.Clubs[0].Name);
    }

    [TestMethod]
    public void AddClub_EmptyName_Throws()
    {
        var service = new TournamentService();
        Assert.ThrowsExactly<ArgumentException>(() => service.AddClub("   "));
    }

    [TestMethod]
    public void AddClub_DuplicateName_Throws()
    {
        var service = Club();
        var error = Assert.ThrowsExactly<ArgumentException>(() => service.AddClub(" north "));
        Assert.AreEqual("Er bestaat al een club met de naam \"north\".", error.Message);
    }

    [TestMethod]
    public void UpdateClub_DuplicateName_Throws()
    {
        var service = Club();
        service.AddClub("South");
        Assert.ThrowsExactly<ArgumentException>(() => service.UpdateClub(2, "NORTH"));
    }

    [TestMethod]
    public void UpdateClub_KeepsItsOwnName()
    {
        var service = Club();
        service.UpdateClub(1, "north");
        Assert.AreEqual("north", service.Clubs[0].Name);
    }

    [TestMethod]
    public void UpdateClub_RenamesClub()
    {
        var service = Club();
        service.UpdateClub(1, " South ");
        Assert.AreEqual("South", service.Clubs[0].Name);
    }

    [TestMethod]
    public void UpdateClub_MissingClub_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.UpdateClub(9, "Other"));
    }

    [TestMethod]
    public void RemoveClub_RemovesEmptyClub()
    {
        var service = Club();
        service.RemoveClub(1);
        Assert.AreEqual(0, service.ClubCount);
    }

    [TestMethod]
    public void RemoveClub_WithParticipants_Throws()
    {
        var service = TournamentSamples.FourPlayers();
        Assert.ThrowsExactly<InvalidOperationException>(() => service.RemoveClub(1));
    }

    [TestMethod]
    public void RemoveClub_MissingClub_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.RemoveClub(4));
    }

    [TestMethod]
    public void AddParticipant_UnknownClub_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.AddParticipant("Ann", 8, 12, 1));
    }

    [TestMethod]
    public void AddParticipant_EmptyName_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.AddParticipant(" ", 1, 12, 1));
    }

    [TestMethod]
    public void AddParticipant_AgeAboveEighteen_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.AddParticipant("Ann", 1, 19, 1));
    }

    [TestMethod]
    public void UpdateParticipant_TrimsName() =>
        Assert.AreEqual("Anna", UpdatedParticipant().Name);

    [TestMethod]
    public void UpdateParticipant_ChangesClub() =>
        Assert.AreEqual(2, UpdatedParticipant().ClubId);

    [TestMethod]
    public void UpdateParticipant_ChangesAge() =>
        Assert.AreEqual(17, UpdatedParticipant().Age);

    [TestMethod]
    public void UpdateParticipant_ChangesNumber() =>
        Assert.AreEqual(4, UpdatedParticipant().Number);

    [TestMethod]
    public void UpdateParticipant_MissingParticipant_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.UpdateParticipant(3, "Ann", 1, 12, 1));
    }

    [TestMethod]
    public void RemoveParticipant_RemovesPlayer()
    {
        var service = Club();
        service.AddParticipant("Ann", 1, 12, 1);
        service.RemoveParticipant(1);
        Assert.AreEqual(0, service.ParticipantCount);
    }

    [TestMethod]
    public void RemoveParticipant_MissingParticipant_Throws()
    {
        var service = Club();
        Assert.ThrowsExactly<ArgumentException>(() => service.RemoveParticipant(1));
    }

    [TestMethod]
    public void AddParticipant_AfterRound_Throws()
    {
        var service = TournamentSamples.FourPlayers();
        service.GenerateRound(1);
        Assert.ThrowsExactly<InvalidOperationException>(() => service.AddParticipant("Late", 1, 12, 5));
    }

    [TestMethod]
    public void RemoveParticipant_AfterRound_Throws()
    {
        var service = TournamentSamples.FourPlayers();
        service.GenerateRound(1);
        Assert.ThrowsExactly<InvalidOperationException>(() => service.RemoveParticipant(1));
    }

    private static TournamentService Club()
    {
        var service = new TournamentService();
        service.AddClub("North");
        return service;
    }

    private static Participant UpdatedParticipant()
    {
        var service = Club();
        service.AddClub("South");
        service.AddParticipant("Ann", 1, 12, 1);
        service.UpdateParticipant(1, " Anna ", 2, 17, 4);
        return service.Participants[0];
    }
}
