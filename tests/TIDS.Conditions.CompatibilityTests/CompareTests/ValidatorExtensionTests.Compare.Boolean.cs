// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests.CompareTests
{
    [TestClass]
    public sealed class CompareBooleanTests
    {

        [TestMethod]
        [Description("Calling IsTrue on Boolean x with 'x == true' should pass.")]
        public void IsTrueTest01()
        {
            bool b = true;
            Condition.Requires(b).IsTrue();
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean x with 'x == false' should fail.")]
        public void IsTrueTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                bool b = false;
                Condition.Requires(b).IsTrue();
            });
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean? x with 'x == true' should pass.")]
        public void IsTrueTest03()
        {
            bool? b = true;
            Condition.Requires(b).IsTrue();
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean? x with 'x == false' should fail.")]
        public void IsTrueTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                bool? b = false;
                Condition.Requires(b).IsTrue();
            });
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean? x with 'x == null' should fail.")]
        public void IsTrueTest05()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                bool? b = null;
                Condition.Requires(b).IsTrue();
            });
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean x with 'x == true' and conditionDescription should pass.")]
        public void IsTrueTest06()
        {
            bool b = true;
            Condition.Requires(b).IsTrue(string.Empty);
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean? x with 'x == true' and conditionDescription should pass.")]
        public void IsTrueTest07()
        {
            bool? b = true;
            Condition.Requires(b).IsTrue(string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsTrue on Boolean should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsTrueTest08()
        {
            bool b = false;
            try
            {
                Condition.Requires(b, "b").IsTrue("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe b xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling a failing IsTrue on Boolean? should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsTrueTest09()
        {
            bool? b = false;
            try
            {
                Condition.Requires(b, "b").IsTrue("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe b xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsTrue on Boolean x with 'x == false' should succeed when exceptions are suppressed.")]
        public void IsTrueTest10()
        {
            bool b = false;
            Condition.Check(b).IsTrue();
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean x with 'x == false' should pass.")]
        public void IsFalseTest01()
        {
            bool b = false;
            Condition.Requires(b).IsFalse();
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean x with 'x == true' should fail.")]
        public void IsFalseTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                bool b = true;
                Condition.Requires(b).IsFalse();
            });
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean? x with 'x == false' should pass.")]
        public void IsFalseTest03()
        {
            bool? b = false;
            Condition.Requires(b).IsFalse();
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean? x with 'x == true' should fail.")]
        public void IsFalseTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                bool? b = true;
                Condition.Requires(b).IsFalse();
            });
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean? x with 'x == null' should fail.")]
        public void IsFalseTest05()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                bool? b = null;
                Condition.Requires(b).IsFalse();
            });
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean x with 'x == false' and conditionDescription should pass.")]
        public void IsFalseTest06()
        {
            bool b = false;
            Condition.Requires(b).IsFalse(string.Empty);
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean? x with 'x == false' and conditionDescription should pass.")]
        public void IsFalseTest07()
        {
            bool? b = false;
            Condition.Requires(b).IsFalse(string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsFalse on Boolean should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsFalseTest08()
        {
            bool b = true;
            try
            {
                Condition.Requires(b, "b").IsFalse("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe b xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling a failing IsFalse on Boolean? should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsFalseTest09()
        {
            bool? b = true;
            try
            {
                Condition.Requires(b, "b").IsFalse("qwe {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("qwe b xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsFalse on Boolean x with 'x == true' should succeed when exceptions are suppressed.")]
        public void IsFalseTest10()
        {
            bool b = true;
            Condition.Check(b).IsFalse();
        }

    }
}
