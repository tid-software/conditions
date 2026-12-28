// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Linq.Expressions;

namespace TIDS.Conditions.CompatibilityTests.EvaluationTests
{
    [TestClass]
    public sealed class EvaluationEvaluateTests
    {
        [TestMethod]
        [Description("Calling Evaluate on integer x with boolean 'true' should pass.")]
        public void EvaluateTest01()
        {
            int a = 3;
            Condition.Requires(a).Evaluate(true);
        }

        [TestMethod]
        [Description("Calling the Evaluate overload with the description on integer x with boolean 'true' should pass.")]
        public void EvaluateTest02()
        {
            int a = 3;
            Condition.Requires(a).Evaluate(true, String.Empty);
        }

        [TestMethod]
        [Description("Calling Evaluate on integer x with boolean 'false' should fail.")]
        public void EvaluateTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                int a = 3;
                Condition.Requires(a).Evaluate(false);
            });
        }

        [TestMethod]
        [Description("Calling the Evaluate overload with the description on integer x with boolean 'false' should fail.")]
        public void EvaluateTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                int a = 3;
                Condition.Requires(a).Evaluate(false, String.Empty);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate on integer x (3) with expression '(x) => (x == 3)' should pass.")]
        public void EvaluateTest05()
        {
            int a = 3;
            Expression<Func<int, bool>> expression = x => (x == 3);
            Condition.Requires(a).Evaluate(expression);
        }

        [TestMethod]
        [Description("Calling Evaluate on integer x (3) with expression '(x) => (x == 4)' should fail.")]
        public void EvaluateTest06()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                int a = 3;
                Condition.Requires(a).Evaluate(x => x == 4);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate on string x (hoi) with expression '(x) => (x == hoi)' should pass.")]
        public void EvaluateTest07()
        {
            string a = "hoi";
            Condition.Requires(a).Evaluate(x => x == "hoi");
        }

        [TestMethod]
        [Description("Calling Evaluate on object x with expression 'x => true' should pass.")]
        public void EvaluateTest08()
        {
            object a = new object();
            Condition.Requires(a).Evaluate(x => true);
        }

        [TestMethod]
        [Description("Calling Evaluate on null object x with expression '(x) => (x != null)' should fail with ArgumentNullException.")]
        public void EvaluateTest09()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                object a = null;
                Condition.Requires(a).Evaluate(x => x != null);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate on null object x with expression '(x) => (x == 3)' should fail with ArgumentNullException.")]
        public void EvaluateTest10()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                int? a = null;
                Condition.Requires(a).Evaluate(x => x == 3);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate on null object x with boolean 'false' should fail with ArgumentNullException.")]
        public void EvaluateTest11()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                object a = null;
                Condition.Requires(a).Evaluate(false);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate on enum x with boolean 'false' should fail with InvalidEnumArgumentException.")]
        public void EvaluateTest12()
        {
            Assert.ThrowsExactly<System.ComponentModel.InvalidEnumArgumentException>(() =>
            {
                DayOfWeek day = DayOfWeek.Thursday;
                Condition.Requires(day).Evaluate(false);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate on enum x with expression 'x => false' should fail with InvalidEnumArgumentException.")]
        public void EvaluateTest13()
        {
            Assert.ThrowsExactly<System.ComponentModel.InvalidEnumArgumentException>(() =>
            {
                DayOfWeek day = DayOfWeek.Thursday;
                Condition.Requires(day).Evaluate(x => false);
            });
        }

        [TestMethod]
        [Description("Calling the Evaluate overload containing the description message, should result in a exception message containing that description.")]
        public void EvaluateTest14()
        {
            object a = null;
            var error = Assert.ThrowsExactly<ArgumentNullException>(() => Condition.Requires(a).Evaluate(a != null, "{0} should not be null"));
            Assert.AreEqual("a", error.ParamName);
            Assert.StartsWith("a should not be null", error.Message);
        }

        [TestMethod]
        [Description("Calling the Evaluate overload containing a invalid description message, should pass and result in a exception message containing that description.")]
        public void EvaluateTest15()
        {
            object a = null;
            var error = Assert.ThrowsExactly<ArgumentNullException>(() => Condition.Requires(a).Evaluate(a != null, "{1} should not be null"));
            Assert.AreEqual("a", error.ParamName);
            Assert.StartsWith("{1} should not be null", error.Message);
        }

        [TestMethod]
        [Description("Calling Evaluate with lambda 'null' should fail with an ArgumentException.")]
        public void EvaluateTest16()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Condition.Requires(3).Evaluate(null);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate with lambda 'null' should fail with an PostconditionException.")]
        public void EvaluateTest17()
        {
            Assert.ThrowsExactly<PostconditionException>(() =>
            {
                Condition.Ensures(3).Evaluate(null);
            });
        }

        [TestMethod]
        [Description("Calling Evaluate with boolen 'false' should succeed when exceptions are suppressed.")]
        public void EvaluateTest18()
        {
            Condition.Check(3).Evaluate(false);
        }

        [TestMethod]
        [Description("Calling Evaluate with lambda 'null' should succeed when exceptions are suppressed.")]
        public void EvaluateTest19()
        {
            Condition.Check(3).Evaluate(null);
        }
    }
}
