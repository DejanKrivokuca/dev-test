using Ignyte.MOTB.RazorComponents.SharedServices;

namespace Ignyte.MOTB.Blazor.Client.Tests.Services;

[TestFixture]
public class EntryServiceTests
{
    [Test]
    public void GenerateEntryName_StandardUsername_ReturnsPrefixAndPaddedNumber()
    {
        var result = EntryService.GenerateEntryName("ijecmenic", 11);

        Assert.That(result, Is.EqualTo("ij-entry-12"));
    }

    [Test]
    public void GenerateEntryName_ZeroExistingEntries_ReturnsOne()
    {
        var result = EntryService.GenerateEntryName("ijecmenic", 0);

        Assert.That(result, Is.EqualTo("ij-entry-01"));
    }

    [Test]
    public void GenerateEntryName_SingleDigitNumber_PadsWithZero()
    {
        var result = EntryService.GenerateEntryName("john", 8);

        Assert.That(result, Is.EqualTo("jo-entry-09"));
    }

    [Test]
    public void GenerateEntryName_TwoDigitNumber_NoPadding()
    {
        var result = EntryService.GenerateEntryName("john", 99);

        Assert.That(result, Is.EqualTo("jo-entry-100"));
    }

    [Test]
    public void GenerateEntryName_SingleCharUsername_UsesSingleChar()
    {
        var result = EntryService.GenerateEntryName("a", 0);

        Assert.That(result, Is.EqualTo("a-entry-01"));
    }

    [Test]
    public void GenerateEntryName_TwoCharUsername_UsesBothChars()
    {
        var result = EntryService.GenerateEntryName("ab", 4);

        Assert.That(result, Is.EqualTo("ab-entry-05"));
    }

    [Test]
    public void GenerateEntryName_UppercaseUsername_ReturnsLowercased()
    {
        var result = EntryService.GenerateEntryName("IJecmenic", 0);

        Assert.That(result, Is.EqualTo("ij-entry-01"));
    }

    [Test]
    public void GenerateEntryName_MixedCaseUsername_ReturnsLowercased()
    {
        var result = EntryService.GenerateEntryName("John", 2);

        Assert.That(result, Is.EqualTo("jo-entry-03"));
    }
}
