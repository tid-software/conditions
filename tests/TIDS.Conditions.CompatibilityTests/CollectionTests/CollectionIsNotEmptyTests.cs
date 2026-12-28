// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;
using System.Collections.ObjectModel;

namespace TIDS.Conditions.CompatibilityTests.CollectionTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsNotEmpty method.
    /// </summary>
    [TestClass]
    public sealed class CollectionIsNotEmptyTests
    {
        [TestMethod]
        [Description("Calling IsNotEmpty on null reference should fail.")]
        public void IsNotEmptyTest1()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                ICollection c = null;
                Condition.Requires(c).IsNotEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsNotEmpty on an empty ICollection should fail.")]
        public void IsNotEmptyTest2()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Collection<int> c = new Collection<int>();
                Condition.Requires(c).IsNotEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsNotEmpty on null reference should fail.")]
        public void IsNotEmptyTest3()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                IEnumerable c = null;
                Condition.Requires(c).IsNotEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsNotEmpty on an not empty IEnumerable should fail.")]
        public void IsNotEmptyTest4()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                EmptyTestEnumerable c = new EmptyTestEnumerable();
                Condition.Requires(c).IsNotEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsNotEmpty on an not empty ICollection should pass.")]
        public void IsNotEmptyTest5()
        {
            Collection<int> c = new Collection<int> { 1 };
            Condition.Requires(c).IsNotEmpty();
        }

        [TestMethod]
        [Description("Calling IsNotEmpty on an not empty IEnumerable should pass.")]
        public void IsNotEmptyTest6()
        {
            NonEmptyTestEnumerable c = new NonEmptyTestEnumerable();
            Condition.Requires(c).IsNotEmpty();
        }

        [TestMethod]
        [Description("Calling IsNotEmpty with conditional description parameter on an not empty ICollection should pass.")]
        public void IsNotEmptyTest7()
        {
            NonEmptyTestEnumerable c = new NonEmptyTestEnumerable();
            Condition.Requires(c).IsNotEmpty("conditionDescription");
        }

        [TestMethod]
        [Description("Calling a failing IsNotEmpty with a non generic collection should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsNotEmptyTest8()
        {
            EmptyTestEnumerable c = new EmptyTestEnumerable();
            try
            {
                Condition.Requires(c, "c").IsNotEmpty("{0} should have no elements what so ever");
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("c should have no elements what so ever", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotEmpty on null reference should succeed when exceptions are suppressed.")]
        public void IsNotEmptyTest9()
        {
            ICollection c = null;
            Condition.Check(c).IsNotEmpty();
        }
    }
}
