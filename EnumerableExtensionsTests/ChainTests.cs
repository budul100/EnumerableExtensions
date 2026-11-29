using System;
using System.Linq;
using EnumerableExtensions;
using EnumerableExtensionsTests.Commons;
using Xunit;

namespace EnumerableExtensionsTests;

public class ChainTests
    : Base
{
    #region Private Fields

    private static readonly int[] expected = [1, 2, 1];

    #endregion Private Fields

    #region Public Methods

    [Fact]
    public void DistinctSuccessive_NullItems_TreatsNullAsValue()
    {
        var x = GetWithDisposal("a", "a", default, default, "a", "a");

        var result = x.DistinctSuccessive();

        Assert.Equal(3, result.Count());
    }

    [Fact]
    public void DistinctSuccessive_RepeatedItems_ReturnsOneItemPerRun()
    {
        var a = new object();
        var b = new object();

        var x = GetWithDisposal(b, b, a, a, b, b);

        var result = x.DistinctSuccessive();

        Assert.Equal(3, result.Count());
    }

    [Fact]
    public void DistinctSuccessive_ValueTypes_ReturnsOneItemPerRun()
    {
        var result = GetWithDisposal(1, 1, 2, 2, 1).DistinctSuccessive().ToArray();

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToConsecutivePairs_EmptySource_ReturnsEmpty()
    {
        var result = Array.Empty<string>()
            .ToConsecutivePairs((x, y) => new { x, y }).ToArray();

        Assert.Empty(result);
    }

    [Fact]
    public void ToConsecutivePairs_Items_ReturnsOverlappingPairs()
    {
        disposalCount = 0;

        var result = GetWithDisposal("a", "b", "c")
            .ToConsecutivePairs((x, y) => new { x, y }).ToArray();

        Assert.Equal(4, result.Length);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void ToConsecutiveTriples_EmptySource_ReturnsEmpty()
    {
        var result = Array.Empty<string>()
            .ToConsecutiveTriples((x, y, z) => new { x, y, z }).ToArray();

        Assert.Empty(result);
    }

    [Fact]
    public void ToConsecutiveTriples_Items_ReturnsOverlappingTriples()
    {
        disposalCount = 0;

        var result = GetWithDisposal("a", "b", "c", "d")
            .ToConsecutiveTriples((x, y, z) => new { x, y, z }).ToArray();

        Assert.Equal(6, result.Length);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void ToConsecutiveTriples_TooFewItems_ReturnsPaddedTriples()
    {
        disposalCount = 0;

        var result = GetWithDisposal("a", "b")
            .ToConsecutiveTriples((x, y, z) => new { x, y, z }).ToArray();

        Assert.Equal(4, result.Length);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void ToPairs_Items_ReturnsPairs()
    {
        disposalCount = 0;

        var result = GetWithDisposal("a", "b", "c")
            .ToPairs((x, y) => new { x, y }).ToArray();

        Assert.Equal(2, result.Length);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void ToPairs_NullGetter_ThrowsImmediately()
    {
        // No enumeration, the exception must be thrown by the call itself
        Assert.Throws<ArgumentNullException>(
            () => GetWithDisposal("a", "b").ToPairs<string, string>(null));
    }

    [Fact]
    public void ToTriples_Items_ReturnsTriples()
    {
        disposalCount = 0;

        var result = GetWithDisposal("a", "b", "c", "d")
            .ToTriples((x, y, z) => new { x, y, z }).ToArray();

        Assert.Equal(2, result.Length);

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void ToTriples_TooFewItems_ReturnsEmpty()
    {
        disposalCount = 0;

        var result = GetWithDisposal("a", "b")
            .ToTriples((x, y, z) => new { x, y, z }).ToArray();

        Assert.Empty(result);

        Assert.Equal(1, disposalCount);
    }

    #endregion Public Methods
}
