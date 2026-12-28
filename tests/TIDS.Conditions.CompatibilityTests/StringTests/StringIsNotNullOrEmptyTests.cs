// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.StringTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsNotNullOrEmpty method.
    /// </summary>
    [TestClass]
    public sealed class StringIsNotNullOrEmptyTests
    {
        [TestMethod]
        [Description("Calling IsNullOrEmpty on string x with 'x.Length > 0' should pass.")]
        public void IsNotNullOrEmptyTest1()
        {
            string a = "test";
            Condition.Requires(a).IsNotNullOrEmpty();
        }

        [TestMethod]
        [Description("Calling IsNullOrEmpty on string (\"\") should fail.")]
        public void IsNotNullOrEmptyTest2()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = String.Empty;
                Condition.Requires(a).IsNotNullOrEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsNullOrEmpty on string (null) should fail.")]
        public void IsNotNullOrEmptyTest3()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                string a = null;
                // A null value will never be found
                Condition.Requires(a).IsNotNullOrEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsNotNullOrEmpty with conditionDescription parameter should pass.")]
        public void IsNotNullOrEmptyTest4()
        {
            string a = "test";
            Condition.Requires(a).IsNotNullOrEmpty(string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotNullOrEmpty should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsNotNullOrEmptyTest5()
        {
            string a = string.Empty;
            try
            {
                Condition.Requires(a, "a").IsNotNullOrEmpty("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNullOrEmpty on string (\"\") should succeed when exceptions are suppressed.")]
        public void IsNotNullOrEmptyTest6()
        {
            string a = String.Empty;
            Condition.Check(a).IsNotNullOrEmpty();
        }
    }
}
