using System;
using EnumerableExtensions;
using EnumerableExtensionsTests.Commons;
using Xunit;

namespace EnumerableExtensionsTests;

public class CountTests
    : Base
{
    #region Public Methods

    [Fact]
    public void CountOrDefault_AnySource_EnumeratesOnce()
    {
        disposalCount = 0;

        Assert.Equal(3, GetWithDisposal(1, 2, 3).CountOrDefault());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void MaxOrDefault_AnySource_EnumeratesOnce()
    {
        disposalCount = 0;

        Assert.Equal(3, GetWithDisposal(3, 1, 2).MaxOrDefault());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void MaxOrDefault_EmptyOrValues_ReturnsDefaultOrMax()
    {
        var valuesDefaultInt = Array.Empty<int>();
        var valuesDefaultDateTime = Array.Empty<DateTime>();

        Assert.True(valuesDefaultInt.MaxOrDefault() == default);
        Assert.True(valuesDefaultDateTime.MaxOrDefault() == default);
        Assert.Equal(3, GetWithDisposal(3, 1, 2).MaxOrDefault());
    }

    [Fact]
    public void MaxOrNull_EmptyOrValues_ReturnsNullOrMax()
    {
        var valuesDefaultInt = Array.Empty<int>();
        var valuesDefaultDateTime = Array.Empty<DateTime>();

        Assert.True(valuesDefaultInt.MaxOrNull() == default);
        Assert.True(valuesDefaultDateTime.MaxOrNull() == default);
        Assert.Equal(3, GetWithDisposal(3, 1, 2).MaxOrNull());
    }

    [Fact]
    public void MinOrDefault_EmptyOrValues_ReturnsDefaultOrMin()
    {
        var valuesDefaultInt = Array.Empty<int>();
        var valuesDefaultDateTime = Array.Empty<DateTime>();

        Assert.True(valuesDefaultInt.MinOrDefault() == default);
        Assert.True(valuesDefaultDateTime.MinOrDefault() == default);
        Assert.Equal(1, GetWithDisposal(3, 1, 2).MinOrDefault());
    }

    [Fact]
    public void MinOrNull_EmptyOrValues_ReturnsNullOrMin()
    {
        var valuesDefaultInt = Array.Empty<int>();
        var valuesDefaultDateTime = Array.Empty<DateTime>();

        Assert.True(valuesDefaultInt.MinOrNull() == default);
        Assert.True(valuesDefaultDateTime.MinOrNull() == default);
        Assert.Equal(1, GetWithDisposal(3, 1, 2).MinOrNull());
    }

    #endregion Public Methods
}
