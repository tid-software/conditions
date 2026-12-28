// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;

namespace TIDS.Conditions.CompatibilityTests.CollectionTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.HasLength method.
    /// </summary>
    [TestClass]
    public sealed class CollectionHasLengthTests
    {
        [TestMethod]
        [Description("Calling HasLength(0) with an non-generic collection containing no elements should pass.")]
        public void CollectionHasLengthTest01()
        {
            // Queue only implements ICollection, no generic ICollection<T>
            Queue queue = new Queue();

            Condition.Requires(queue).HasLength(0);
        }

        [TestMethod]
        [Description("Calling HasLength(0) with an typed collection containing no elements should pass.")]
        public void CollectionHasLengthTest02()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int>();

            Condition.Requires(set).HasLength(0);
        }

        [TestMethod]
        [Description("Calling HasLength(1) with an non-generic collection containing one element should pass.")]
        public void CollectionHasLengthTest03()
        {
            // Queue only implements ICollection, no generic ICollection<T>
            Queue queue = new Queue();
            queue.Enqueue(1);

            Condition.Requires(queue).HasLength(1);
        }

        [TestMethod]
        [Description("Calling HasLength(1) with an typed collection containing one element should pass.")]
        public void CollectionHasLengthTest04()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int> { 1 };

            Condition.Requires(set).HasLength(1);
        }

        [TestMethod]
        [Description("Calling HasLength(0) with a collection containing one element should fail.")]
        public void CollectionHasLengthTest05()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int> { 1 };

                Condition.Requires(set).HasLength(0);
            });
        }

        [TestMethod]
        [Description("Calling HasLength(1) with an ArrayList containing one element should fail.")]
        public void CollectionHasLengthTest06()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // ArrayList implements ICollection.
                ArrayList list = new ArrayList();

                Condition.Requires(list).HasLength(1);
            });
        }

        [TestMethod]
        [Description("Calling HasLength(0) with an ArrayList containing no elements should pass.")]
        public void CollectionHasLengthTest07()
        {
            // ArrayList implements ICollection.
            ArrayList list = new ArrayList();

            Condition.Requires(list).HasLength(0);
        }

        [TestMethod]
        [Description("Calling HasLength(0) on a null reference should pass.")]
        public void CollectionHasLengthTest08()
        {
            IEnumerable list = null;

            Condition.Requires(list).HasLength(0);
        }

        [TestMethod]
        [Description("Calling HasLength(1) on a null reference should fail.")]
        public void CollectionHasLengthTest09()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                IEnumerable list = null;

                Condition.Requires(list).HasLength(1);
            });
        }

        [TestMethod]
        [Description("Calling HasLength(0) with an typed collection containing no elements should fail.")]
        public void CollectionHasLengthTest10()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // HashSet only implements generic ICollection<T>, no ICollection.
                HashSet<int> set = new HashSet<int>();

                Condition.Requires(set).HasLength(1);
            });
        }

        [TestMethod]
        [Description("Calling HasLength with the condtionDescription parameter should pass.")]
        public void CollectionHasLengthTest11()
        {
            IEnumerable list = null;

            Condition.Requires(list).HasLength(0, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing HasLength should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void CollectionHasLengthTest12()
        {
            IEnumerable list = null;
            try
            {
                Condition.Requires(list, "list").HasLength(1, "the given {0} should have 1 element");
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("the given list should have 1 element", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling HasLength(0) with a collection containing one element should succeed when exceptions are suppressed.")]
        public void CollectionHasLengthTest13()
        {
            // HashSet only implements generic ICollection<T>, no ICollection.
            HashSet<int> set = new HashSet<int> { 1 };

            Condition.Check(set).HasLength(0);
        }
    }
}
