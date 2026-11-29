using System;
using System.Linq;
using EnumerableExtensions;
using EnumerableExtensionsTests.Commons;
using Xunit;

namespace EnumerableExtensionsTests;

public class GroupTests
    : Base
{
    #region Public Methods

    [Fact]
    public void Framed_StartAndEnd_ReturnsFrames()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(1),
            new TestObject(1),
            new TestObject(2),
            new TestObject(1))
            .Framed(v => v.Value1 == 1).ToArray();

        Assert.Equal(2, result.Length);
        Assert.Equal(2, result[0].Count());
        Assert.Equal(3, result[1].Count());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void Framed_WithoutEnd_ReturnsEmpty()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(1),
            new TestObject(2))
            .Framed(v => v.Value1 == 1).ToArray();

        Assert.Empty(result);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void Framed_WithoutStart_ReturnsEmpty()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(2),
            new TestObject(1))
            .Framed(v => v.Value1 == 1).ToArray();

        Assert.Empty(result);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void GroupByHash_Items_GroupsByPropertyHash()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(1),
            new TestObject(2),
            new TestObject(1))
            .GroupByHash(v => v.Value1).ToArray();

        Assert.Equal(2, result.Length);
        Assert.Equal(2, result[0].Count());
        Assert.Single(result[1]);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void GroupByHash_NullSource_ReturnsEmpty()
    {
        Assert.Empty(((TestObject[])null).GroupByHash(v => v.Value1));
    }

    [Fact]
    public void SplitAtChange_ChangingProperty_SplitsAtChanges()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(1),
            new TestObject(1),
            new TestObject(2),
            new TestObject(1))
            .SplitAtChange(v => v.Value1).ToArray();

        Assert.Equal(3, result.Length);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void SplitAt_NullPredicate_ThrowsImmediately()
    {
        // No enumeration, the exception must be thrown by the call itself
        Assert.Throws<ArgumentNullException>(
            () => GetWithDisposal(1, 2).SplitAt(null));
    }

    [Fact]
    public void SplitAt_Predicate_SplitsAtMatches()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(1),
            new TestObject(1),
            new TestObject(2),
            new TestObject(1))
            .SplitAt(v => v.Value1 == 1).ToArray();

        Assert.Equal(2, result.Length);
        Assert.Equal(2, result[0].Count());
        Assert.Equal(3, result[1].Count());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void SplitAt_SingleGroup_ReturnsSingleGroup()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(2))
            .SplitAt(v => v.Value1 == 1).ToArray();

        var item = Assert.Single(result);
        Assert.Single(item);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void SplitAt_WithoutEnd_ReturnsRemainingGroup()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(1),
            new TestObject(1),
            new TestObject(2),
            new TestObject(1),
            new TestObject(1),
            new TestObject(2))
            .SplitAt(v => v.Value1 == 1).ToArray();

        Assert.Equal(4, result.Length);
        Assert.Equal(2, result[0].Count());
        Assert.Equal(3, result[1].Count());
        Assert.Equal(2, result[2].Count());
        Assert.Equal(2, result[3].Count());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void SplitAt_WithoutStart_ReturnsLeadingGroup()
    {
        disposalCount = 0;

        var result = GetWithDisposal(
            new TestObject(2),
            new TestObject(1),
            new TestObject(1),
            new TestObject(1),
            new TestObject(2),
            new TestObject(1))
            .SplitAt(v => v.Value1 == 1).ToArray();

        Assert.Equal(4, result.Length);
        Assert.Equal(2, result[0].Count());
        Assert.Equal(2, result[1].Count());
        Assert.Equal(2, result[2].Count());
        Assert.Equal(3, result[3].Count());

        Assert.Equal(1, disposalCount);
    }

    #endregion Public Methods
}
