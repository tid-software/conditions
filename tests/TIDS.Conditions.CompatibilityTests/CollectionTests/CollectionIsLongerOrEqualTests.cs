// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;

namespace TIDS.Conditions.CompatibilityTests.CollectionTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsLongerOrEqual method.
    /// </summary>
    [TestClass]
    public sealed class CollectionIsLongerOrEqualTests
    {
        [TestMethod]
        [Description("Calling IsLongerOrEqual(1) with a collection containing no elements should fail.")]
        public void CollectionIsLongerOrEqualTest01()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int>();

                Condition.Requires(set).IsLongerOrEqual(1);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(0) with a collection containing no elements should pass.")]
        public void CollectionIsLongerOrEqualTest02()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Requires(set).IsLongerOrEqual(0);
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(-1) with a collection containing no elements should pass.")]
        public void CollectionIsLongerOrEqualTest03()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Requires(set).IsLongerOrEqual(-1);
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(1) with a collection containing one element should pass.")]
        public void CollectionIsLongerOrEqualTest04()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int> { 1 };

            Condition.Requires(set).IsLongerOrEqual(1);
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(0) with a collection containing one element should pass.")]
        public void CollectionIsLongerOrEqualTest05()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int> { 1 };

            Condition.Requires(set).IsLongerOrEqual(0);
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(1) with an ArrayList containing one element should pass.")]
        public void CollectionIsLongerOrEqualTest06()
        {
            // ArrayList implements ICollection.
            ArrayList list = new ArrayList { 1 };

            Condition.Requires(list).IsLongerOrEqual(1);
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(2) with an ArrayList containing one element should fail.")]
        public void CollectionIsLongerOrEqualTest07()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // ArrayList implements ICollection.
                ArrayList list = new ArrayList { 1 };

                Condition.Requires(list).IsLongerOrEqual(2);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(0) on a null reference should pass.")]
        public void CollectionIsLongerOrEqualTest08()
        {
            IEnumerable list = null;

            Condition.Requires(list).IsLongerOrEqual(0);
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(1) on a null reference should fail.")]
        public void CollectionIsLongerOrEqualTest09()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                IEnumerable list = null;

                Condition.Requires(list).IsLongerOrEqual(1);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual with the condtionDescription parameter should pass.")]
        public void CollectionIsLongerOrEqualTest10()
        {
            IEnumerable list = null;

            Condition.Requires(list).IsLongerOrEqual(0, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsLongerOrEqual should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void CollectionIsLongerOrEqualTest11()
        {
            IEnumerable list = null;
            try
            {
                Condition.Requires(list, "list").IsLongerOrEqual(1, "abc {0} def");
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc list def", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsLongerOrEqual(1) with a collection containing no elements should succeed when exceptions are suppressed.")]
        public void CollectionIsLongerOrEqualTest12()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Check(set).IsLongerOrEqual(1);
        }
    }
}
