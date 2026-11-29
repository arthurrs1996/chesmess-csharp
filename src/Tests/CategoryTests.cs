using ChessMess.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChessMess.Tests;

[TestClass]
public sealed class CategoryTests
{
    [TestMethod]
    public void FromAge_Sixteen_IsCategoryB() =>
        Assert.AreEqual(Category.B, CategoryExtensions.FromAge(16));

    [TestMethod]
    public void FromAge_Zero_IsCategoryE() =>
        Assert.AreEqual(Category.E, CategoryExtensions.FromAge(0));

    [TestMethod]
    public void FromAge_Eleven_IsCategoryD() =>
        Assert.AreEqual(Category.D, CategoryExtensions.FromAge(11));

    [TestMethod]
    public void FromAge_Thirteen_IsCategoryC() =>
        Assert.AreEqual(Category.C, CategoryExtensions.FromAge(13));

    [TestMethod]
    public void FromAge_Seventeen_IsCategoryA() =>
        Assert.AreEqual(Category.A, CategoryExtensions.FromAge(17));

    [TestMethod]
    public void FromAge_Eighteen_IsCategoryA() =>
        Assert.AreEqual(Category.A, CategoryExtensions.FromAge(18));

    [TestMethod]
    public void FromAge_Negative_Throws() =>
        Assert.ThrowsExactly<ArgumentException>(() => CategoryExtensions.FromAge(-1));

    [TestMethod]
    public void FromAge_Nineteen_Throws() =>
        Assert.ThrowsExactly<ArgumentException>(() => CategoryExtensions.FromAge(19));

    [TestMethod]
    public void RepresentativeAge_CategoryC_IsThirteen() =>
        Assert.AreEqual(13, CategoryExtensions.RepresentativeAge(3));

    [TestMethod]
    public void RepresentativeAge_Unknown_Throws() =>
        Assert.ThrowsExactly<ArgumentException>(() => CategoryExtensions.RepresentativeAge(9));
}
