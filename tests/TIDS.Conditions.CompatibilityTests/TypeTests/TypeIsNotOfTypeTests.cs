// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
using System.Collections;
using System.Collections.ObjectModel;

namespace TIDS.Conditions.CompatibilityTests.TypeTests
{
    /// <summary>
    /// Tests the ValidatorExtensions.IsNotOfType method.
    /// </summary>
    [TestClass]
    public sealed class TypeIsNotOfTypeTests
    {
        [TestMethod]
        [Description("Calling IsNotOfType on null reference should pass.")]
        public void IsNotOfTypeTest00()
        {
            object o = null;

            // Null objects have no type, so check must always succeed.
            Condition.Requires(o).IsNotOfType(typeof(object));
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a down-casted object tested to be the down-casted type should fail.")]
        public void IsNotOfTypeTest01()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                object o = "String";

                Condition.Requires(o).IsNotOfType(typeof(object));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a down-casted object tested to be the real type should fail.")]
        public void IsNotOfTypeTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                object o = "String";

                Condition.Requires(o).IsNotOfType(typeof(string));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on an object tested to be the parent type should fail.")]
        public void IsNotOfTypeTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string s = "String";

                Condition.Requires(s).IsNotOfType(typeof(object));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a down-casted object tested to be the down-casted type should fail.")]
        public void IsNotOfTypeTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                string s = "String";

                Condition.Requires(s).IsNotOfType(typeof(string));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a System.Object tested to be System.Object type should fail.")]
        public void IsNotOfTypeTest05()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                object o = new object();

                Condition.Requires(o).IsNotOfType(typeof(object));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a down-casted object tested to be an incomparable type should pass.")]
        public void IsNotOfTypeTest06()
        {
            object o = "String";

            Condition.Requires(o).IsNotOfType(typeof(EventArgs));
        }

        [TestMethod]
        [Description("Calling IsNotOfType on an object tested to be an incomparable type should pass.")]
        public void IsNotOfTypeTest07()
        {
            string s = "String";

            Condition.Requires(s).IsNotOfType(typeof(EventArgs));
        }

        [TestMethod]
        [Description("Calling IsNotOfType on an object implementing ICollection tested not to implement ICollection should fail.")]
        public void IsNotOfTypeTest08()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                ICollection o = new Collection<int>();

                Condition.Requires(o).IsNotOfType(typeof(ICollection));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a DayOfWeek tested to implement DayOfWeek should fail with an ArgumentException.")]
        public void IsNotOfTypeTest09()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                object day = DayOfWeek.Monday;

                Condition.Requires(day).IsNotOfType(typeof(DayOfWeek));
            });
        }

        [TestMethod]
        [Description("Calling IsNotOfType on a down-casted object tested to be the down-casted type should succed when exceptions are suppressed.")]
        public void IsNotOfTypeTest10()
        {
            object o = "String";

            Condition.Check(o).IsNotOfType(typeof(object));
        }
    }
}
