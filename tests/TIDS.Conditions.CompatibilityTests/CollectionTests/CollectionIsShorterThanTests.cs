// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;

namespace TIDS.Conditions.CompatibilityTests.CollectionTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsShorterThan method.
    /// </summary>
    [TestClass]
    public sealed class CollectionIsShorterThanTests
    {
        [TestMethod]
        [Description("Calling IsShorterThan(1) with a collection containing no elements should pass.")]
        public void CollectionIsShorterThanTest01()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Requires(set).IsShorterThan(1);
        }

        [TestMethod]
        [Description("Calling IsShorterThan(0) with a collection containing no elements should fail.")]
        public void CollectionIsShorterThanTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int>();

                Condition.Requires(set).IsShorterThan(0);
            });
        }

        [TestMethod]
        [Description("Calling IsShorterThan(-1) with a collection containing no elements should fail.")]
        public void CollectionIsShorterThanTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int>();

                Condition.Requires(set).IsShorterThan(-1);
            });
        }

        [TestMethod]
        [Description("Calling IsShorterThan(2) with a collection containing one element should pass.")]
        public void CollectionIsShorterThanTest04()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int> { 1 };

            Condition.Requires(set).IsShorterThan(2);
        }

        [TestMethod]
        [Description("Calling IsShorterThan(1) with a collection containing one element should fail.")]
        public void CollectionIsShorterThanTest05()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int> { 1 };

                Condition.Requires(set).IsShorterThan(1);
            });
        }

        [TestMethod]
        [Description("Calling IsShorterThan(1) with an ArrayList containing one element should fail.")]
        public void CollectionIsShorterThanTest06()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // ArrayList implements ICollection.
                ArrayList list = new ArrayList { 1 };

                Condition.Requires(list).IsShorterThan(1);
            });
        }

        [TestMethod]
        [Description("Calling IsShorterThan(1) with an ArrayList containing no elements should pass.")]
        public void CollectionIsShorterThanTest07()
        {
            // ArrayList implements ICollection.
            ArrayList list = new ArrayList();

            Condition.Requires(list).IsShorterThan(1);
        }

        [TestMethod]
        [Description("Calling IsShorterThan(1) on a null reference should pass.")]
        public void CollectionIsShorterThanTest08()
        {
            IEnumerable list = null;

            Condition.Requires(list).IsShorterThan(1);
        }

        [TestMethod]
        [Description("Calling IsShorterThan(0) on a null reference should fail.")]
        public void CollectionIsShorterThanTest09()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                IEnumerable list = null;

                Condition.Requires(list).IsShorterThan(0);
            });
        }

        [TestMethod]
        [Description("Calling IsShorterThan with the condtionDescription parameter should pass.")]
        public void CollectionIsShorterThanTest10()
        {
            IEnumerable list = null;

            Condition.Requires(list).IsShorterThan(1, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsShorterThan should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void CollectionIsShorterThanTest11()
        {
            IEnumerable list = null;
            try
            {
                Condition.Requires(list, "list").IsShorterThan(0, "abc {0} def");
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc list def", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsShorterThan(0) with a collection containing no elements should succeed when exceptions are suppressed.")]
        public void CollectionIsShorterThanTest12()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Check(set).IsShorterThan(0);
        }
    }
}
