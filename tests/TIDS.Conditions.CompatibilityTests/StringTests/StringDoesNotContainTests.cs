// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.StringTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.DoesNotContain method.
    /// </summary>
    [TestClass]
    public sealed class StringDoesNotContainTests
    {
        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain x' should fail.")]
        public void DoesNotContainTest01()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                Condition.Requires(a).DoesNotContain(a);
            });
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain \"es\"' should fail.")]
        public void DoesNotContainTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                Condition.Requires(a).DoesNotContain("es");
            });
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain null' should pass.")]
        public void DoesNotContainTest03()
        {
            string a = "test";
            // A null value will never be found
            Condition.Requires(a).DoesNotContain(null);
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain \"\"' should fail.")]
        public void DoesNotContainTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string a = "test";
                // An empty string will always be found
                Condition.Requires(a).DoesNotContain(String.Empty);
            });
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (null) with 'x DoesNotContain \"\"' should pass.")]
        public void DoesNotContainTest05()
        {
            string a = null;
            // A null string only contains other null strings.
            Condition.Requires(a).DoesNotContain(String.Empty);
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (null) with 'x DoesNotContain null' should fail.")]
        public void DoesNotContainTest06()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                string a = null;
                Condition.Requires(a).DoesNotContain(null);
            });
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain \"test me\"' should pass.")]
        public void DoesNotContainTest07()
        {
            string a = "test";
            Condition.Requires(a).DoesNotContain("test me");
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain \"test\"' should fail with a correct exception message.")]
        public void DoesNotContainTest08()
        {
            string a = "test";
            var error = Assert.ThrowsExactly<ArgumentException>(() => Condition.Requires(a, "a").DoesNotContain("test"));
            Assert.AreEqual("a", error.ParamName);
            Assert.StartsWith("Must not contain the specified text.", error.Message);
        }

        [TestMethod]
        [Description("Calling DoesNotContain with conditionDescription parameter should pass.")]
        public void DoesNotContainTest09()
        {
            string a = "test";
            Condition.Requires(a).DoesNotContain("test me", string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing DoesNotContain should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void DoesNotContainTest10()
        {
            string a = "test me";
            try
            {
                Condition.Requires(a, "a").DoesNotContain("test", "qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling DoesNotContain on string x (\"test\") with 'x DoesNotContain x' should succeed when exceptions are suppressed.")]
        public void DoesNotContainTest11()
        {
            string a = "test";
            Condition.Check(a).DoesNotContain(a);
        }
    }
}
