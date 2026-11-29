using System.Linq;
using EnumerableExtensions;
using EnumerableExtensionsTests.Commons;
using Xunit;

namespace EnumerableExtensionsTests;

public class AnyTests
    : Base
{
    #region Public Methods

    [Fact]
    public void AnyItemNonDefault_NonDefaultItem_ReturnsTrue()
    {
        disposalCount = 0;

        Assert.True(GetWithDisposal(
            default,
            new TestObject(1),
            default).AnyItemNonDefault());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void AnyItemNonDefault_OnlyDefaults_ReturnsFalse()
    {
        disposalCount = 0;

        Assert.False(GetWithDisposal<TestObject>(
            default,
            default,
            default).AnyItemNonDefault());

        Assert.Equal(1, disposalCount);
    }

    [Fact]
    public void IfAny_NullSource_ReturnsEmpty()
    {
        TestParent[] values = default;
        var result = values.IfAny()
            .SelectMany(t => t.TestObjects).IfAny();

        Assert.False(result.Any());
    }

    [Fact]
    public void NonDefaults_MixedItems_ReturnsOnlyNonDefaults()
    {
        disposalCount = 0;

        Assert.Single(GetWithDisposal(
            default,
            new TestObject(1),
            default).NonDefaults());

        Assert.Equal(1, disposalCount);
    }

    #endregion Public Methods
}
