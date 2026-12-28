// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.NullTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsNotNull method.
    /// </summary>
    [TestClass]
    public sealed class NullIsNotNullTests
    {
        [TestMethod]
        [Description("Calling IsNotNull on null should fail.")]
        public void IsNotNullTest1()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                object o = null;
                Condition.Requires(o).IsNotNull();
            });
        }

        [TestMethod]
        [Description("Calling IsNotNull on a reference should pass.")]
        public void IsNotNullTest2()
        {
            object o = new object();
            Condition.Requires(o).IsNotNull();
        }

        [TestMethod]
        [Description("Calling IsNotNull on a null Nullable<T> should fail.")]
        public void IsNotNullTest3()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                int? i = null;
                Condition.Requires(i).IsNotNull();
            });
        }

        [TestMethod]
        [Description("Calling IsNotNull on a set Nullable<T> should pass.")]
        public void IsNotNullTest4()
        {
            int? i = 3;
            Condition.Requires(i).IsNotNull();
        }

        [TestMethod]
        [Description("Calling IsNotNull with conditionDescription parameter should pass.")]
        public void IsNotNullTest5()
        {
            object o = new object();
            Condition.Requires(o).IsNotNull(string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotNull should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsNotNullTest6()
        {
            object o = null;
            try
            {
                Condition.Requires(o, "o").IsNotNull("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe o xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotNull on Nullable<T> with conditionDescription parameter should pass.")]
        public void IsNotNullTest7()
        {
            int? i = 4;
            Condition.Requires(i).IsNotNull(string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotNull on Nullable<T> should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsNotNullTest8()
        {
            int? i = null;
            try
            {
                Condition.Requires(i, "i").IsNotNull("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe i xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotNull on null should succeed when exceptions are suppressed.")]
        public void IsNotNullTest9()
        {
            object o = null;
            Condition.Check(o).IsNotNull();
        }
    }
}
