// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.StringTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsEmpty method.
    /// </summary>
    [TestClass]
    public sealed class StringIsEmptyTests
    {
        [TestMethod]
        [Description("Calling IsEmpty on string x with 'x == String.Empty' should pass.")]
        public void IsStringEmptyTest1()
        {
            string s = String.Empty;
            Condition.Requires(s).IsEmpty();
        }

        [TestMethod]
        [Description("Calling IsEmpty on string x with 'x != String.Empty' should fail.")]
        public void IsStringEmptyTest2()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                string s = null;
                Condition.Requires(s).IsEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsEmpty on string x with 'x != String.Empty' should fail.")]
        public void IsStringEmptyTest3()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string s = "test";
                Condition.Requires(s).IsEmpty();
            });
        }

        [TestMethod]
        [Description("Calling IsEmpty with conditionDescription parameter should pass.")]
        public void IsStringEmptyTest4()
        {
            string a = String.Empty;
            Condition.Requires(a).IsEmpty(string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsEmpty should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsStringEmptyTest5()
        {
            string a = "test";
            try
            {
                Condition.Requires(a, "a").IsEmpty("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsEmpty on string x with 'x != String.Empty' should succeed when exceptions are suppressed.")]
        public void IsStringEmptyTest6()
        {
            string s = null;
            Condition.Check(s).IsEmpty();
        }
    }
}
