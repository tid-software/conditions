// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Globalization;
using System.Threading;

namespace TIDS.Conditions.CompatibilityTests.StringTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.DoesNotEndWith method.
    /// </summary>
    [TestClass]
    public sealed class StringDoesNotEndWithTests
    {
        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith x' should fail.")]
        public void DoesNotEndWithTest01()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                Condition.Requires(a).DoesNotEndWith(a);
            });
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith \"est\"' should fail.")]
        public void DoesNotEndWithTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                Condition.Requires(a).DoesNotEndWith("est");
            });
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith null' should pass.")]
        public void DoesNotEndWithTest03()
        {
            string a = "test";
            // A null value will never be found
            Condition.Requires(a).DoesNotEndWith(null);
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith \"\"' should fail.")]
        public void DoesNotEndWithTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                // An empty string will always be found
                Condition.Requires(a).DoesNotEndWith(String.Empty);
            });
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (null) with 'x DoesNotEndWith \"\"' should pass.")]
        public void DoesNotEndWithTest05()
        {
            string a = null;
            // A null string only contains other null strings.
            Condition.Requires(a).DoesNotEndWith(String.Empty);
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (null) with 'x DoesNotEndWith null' should fail.")]
        public void DoesNotEndWithTest06()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                string a = null;
                Condition.Requires(a).DoesNotEndWith(null);
            });
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith \"me test\"' should pass.")]
        public void DoesNotEndWithTest07()
        {
            string a = "test";
            Condition.Requires(a).DoesNotEndWith("me test");
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith \"test\"' should fail with a correct exception message.")]
        public void DoesNotEndWithTest08()
        {
            string a = "test";
            var error = Assert.ThrowsExactly<ArgumentException>(() => Condition.Requires(a, "a").DoesNotEndWith("test"));
            Assert.AreEqual("a", error.ParamName);
            Assert.StartsWith("Must not end with the specified text.", error.Message);
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith with conditionDescription parameter should pass.")]
        public void DoesNotEndWithTest09()
        {
            string a = "test";
            Condition.Requires(a).DoesNotEndWith("test me", string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing DoesNotEndWith should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void DoesNotEndWithTest10()
        {
            string a = "test me";
            try
            {
                Condition.Requires(a, "a").DoesNotEndWith("me", "qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith should be language dependent.")]
        public void DoesNotEndWithTest11()
        {
            CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;

            string a = "hello and hi";

            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");

                // We check this using the Turkish-I problem.
                // see: http://msdn.microsoft.com/en-us/library/ms973919.aspx#stringsinnet20_topic5
                string turkishUpperCase = "HI";

                Condition.Requires(a).DoesNotEndWith(turkishUpperCase, StringComparison.CurrentCultureIgnoreCase);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = originalCulture;
            }
        }

        [TestMethod]
        [Description("Calling DoesNotEndWith on string x (\"test\") with 'x DoesNotEndWith x' should succeed when exceptions are suppressed.")]
        public void DoesNotEndWithTest12()
        {
            string a = "test";
            Condition.Check(a).DoesNotEndWith(a);
        }
    }
}
