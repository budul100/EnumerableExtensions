using System.Collections.Generic;

namespace EnumerableExtensions.Tests.Commons;

internal sealed class TestParent(IEnumerable<TestObject> testObjects)
{
    #region Public Properties

    public IEnumerable<TestObject> TestObjects { get; set; } = testObjects;

    #endregion Public Properties
}
