// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.StringTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsLongerThan method.
    /// </summary>
    [TestClass]
    public sealed class StringIsLongerThanTests
    {
        [TestMethod]
        [Description("Calling IsLongerThan on string x with 'lower bound < x.Length' should pass.")]
        public void IsLongerThan01()
        {
            string a = "test";
            Condition.Requires(a).IsLongerThan(3);
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with 'lower bound = x.Length' should fail.")]
        public void IsLongerThan2()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                Condition.Requires(a).IsLongerThan(4);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with '-1 < x.Length' should pass.")]
        public void IsLongerThan003()
        {
            string a = String.Empty;
            Condition.Requires(a).IsLongerThan(-1);
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with 'lower bound = x.Length' should fail.")]
        public void IsLongerThan04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = String.Empty;
                Condition.Requires(a).IsLongerThan(0);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with '-1 < null' should pass.")]
        public void IsLongerThan05()
        {
            string a = null;
            Condition.Requires(a).IsLongerThan(-1);
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with 'lower bound = null' should fail.")]
        public void IsLongerThan06()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                string a = null;
                Condition.Requires(a).IsLongerThan(0);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerThan with conditionDescription parameter should pass.")]
        public void IsLongerThan07()
        {
            string a = string.Empty;
            Condition.Requires(a).IsLongerThan(-1, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsLongerThan should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsLongerThan08()
        {
            string a = null;
            try
            {
                Condition.Requires(a, "a").IsLongerThan(0, "qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with 'lower bound = 1' should fail.")]
        public void IsLongerThan09()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // Testing a string with length of one and minLength = 1 to achieve 100% code coverage.
                string a = "1";
                Condition.Requires(a).IsLongerThan(1);
            });
        }

        [TestMethod]
        [Description("Calling IsLongerThan on string x with 'lower bound = x.Length' should succeed when exceptions are suppressed.")]
        public void IsLongerThan10()
        {
            string a = "test";
            Condition.Check(a).IsLongerThan(4);
        }
    }
}
