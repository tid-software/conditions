// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.StringTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsNullOrEmpty method.
    /// </summary>
    [TestClass]
    public sealed class StringIsNullOrEmptyTests
    {
            [TestMethod]
            [Description("Calling IsNullOrEmpty on string x with 'x.Length > 0' should fail.")]
            public void IsNullOrEmptyTest1()
            {
                Assert.ThrowsExactly<ArgumentException>(() =>
                {
                    string a = "test";
                    Condition.Requires(a).IsNullOrEmpty();
                });
            }

            [TestMethod]
            [Description("Calling IsNullOrEmpty on string (\"\") should pass.")]
            public void IsNullOrEmptyTest2()
            {
                string a = String.Empty;
                Condition.Requires(a).IsNullOrEmpty();
            }

            [TestMethod]
            [Description("Calling IsNullOrEmpty on string (null) should pass.")]
            public void IsNullOrEmptyTest3()
            {
                string a = null;
                // A null value will never be found
                Condition.Requires(a).IsNullOrEmpty();
            }

            [TestMethod]
            [Description("Calling IsNullOrEmpty with conditionDescription parameter should pass.")]
            public void IsNullOrEmptyTest4()
            {
                string a = string.Empty;
                Condition.Requires(a).IsNullOrEmpty(string.Empty);
            }

            [TestMethod]
            [Description("Calling a failing IsNullOrEmpty should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
            public void IsNullOrEmptyTest5()
            {
                string a = "test";
                try
                {
                    Condition.Requires(a, "a").IsNullOrEmpty("qwe {0} xyz");
                    Assert.Fail();
                }
                catch (ArgumentException ex)
                {
                    Assert.Contains("qwe a xyz", ex.Message);
                }
            }

            [TestMethod]
            [Description("Calling IsNullOrEmpty on string x with 'x.Length > 0' should succeed when exceptions are suppressed.")]
            public void IsNullOrEmptyTest6()
            {
                string a = "test";
                Condition.Check(a).IsNullOrEmpty();
            }
    }
}
