// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;

namespace TIDS.Conditions.CompatibilityTests.CollectionTests
{
    /// <summary>
    /// Helper class that implements <see cref="IEnumerable"/> and can be used to simulate an non-empty
    /// collection.
    /// </summary>
    internal sealed class NonEmptyTestEnumerable : IEnumerable
    {
        public IEnumerator GetEnumerator()
        {
            // Return one element
            yield return null;
        }
    }
}
