// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;

namespace TIDS.Conditions.CompatibilityTests.CollectionTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsNotLongerThan method.
    /// </summary>
    [TestClass]
    public sealed class CollectionIsNotLongerThanTests
    {
        [TestMethod]
        [Description("Calling IsNotLongerThan(1) with a collection containing no elements should pass.")]
        public void CollectionIsNotLongerThanTest01()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Requires(set).IsNotLongerThan(1);
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(0) with a collection containing no elements should pass.")]
        public void CollectionIsNotLongerThanTest02()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Requires(set).IsNotLongerThan(0);
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(-1) with a collection containing no elements should fail.")]
        public void CollectionIsNotLongerThanTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int>();

                Condition.Requires(set).IsNotLongerThan(-1);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(1) with a collection containing two element should fail.")]
        public void CollectionIsNotLongerThanTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int> { 1, 2 };

                Condition.Requires(set).IsNotLongerThan(1);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(2) with a collection containing two elements should pass.")]
        public void CollectionIsNotLongerThanTest05()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int> { 1, 2 };

            Condition.Requires(set).IsNotLongerThan(2);
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(1) with an ArrayList containing one element should pass.")]
        public void CollectionIsNotLongerThanTest06()
        {
            // ArrayList implements ICollection.
            ArrayList list = new ArrayList { 1 };

            Condition.Requires(list).IsNotLongerThan(1);
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(0) with an ArrayList containing one element should fail.")]
        public void CollectionIsNotLongerThanTest07()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // ArrayList implements ICollection.
                ArrayList list = new ArrayList { 1 };

                Condition.Requires(list).IsNotLongerThan(0);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(0) on a null reference should pass.")]
        public void CollectionIsNotLongerThanTest08()
        {
            IEnumerable list = null;

            Condition.Requires(list).IsNotLongerThan(0);
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(-1) on a null reference should fail.")]
        public void CollectionIsNotLongerThanTest09()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                IEnumerable list = null;

                Condition.Requires(list).IsNotLongerThan(-1);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan with the condtionDescription parameter should pass.")]
        public void CollectionIsNotLongerThanTest10()
        {
            IEnumerable list = null;

            Condition.Requires(list).IsNotLongerThan(1, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotLongerThan should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void CollectionIsNotLongerThanTest11()
        {
            IEnumerable list = null;
            try
            {
                Condition.Requires(list, "list").IsNotLongerThan(-1, "abc {0} def");
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc list def", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotLongerThan(-1) with a collection containing no elements should succeed when exceptions are suppressed.")]
        public void CollectionIsNotLongerThanTest12()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Check(set).IsNotLongerThan(-1);
        }
    }
}
