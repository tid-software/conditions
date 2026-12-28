// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
namespace TIDS.Conditions.CompatibilityTests
{
    [TestClass]
    public sealed class ExtendabilityTests
    {
        [TestMethod]
        [Description("Tests whether the framework can be extended.")]
        public void ExtendabilityTest01()
        {
            int value = 1;

            Condition.Requires(value).MyExtension(new[] { 1 });
        }

        [TestMethod]
        [Description("Tests whether the framework can be extended. This method should fail.")]
        public void ExtendabilityTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                int value = 1;

                Condition.Requires(value).MyExtension(new[] { 2 });
            });
        }

        [TestMethod]
        [Description("Tests whether the framework can be extended. This method should fail.")]
        public void ExtendabilityTest03()
        {
            Assert.ThrowsExactly<PostconditionException>(() =>
            {
                int value = 1;

                Condition.Ensures(value).MyExtension(new[] { 2 });
            });
        }

        [TestMethod]
        [Description("Tests whether the API works without the use of extension methods.")]
        public void ExtendabilityTest04()
        {
            int value = 1;
            ValidatorExtensions.IsGreaterOrEqual(Condition.Requires(value, "value"), 0);
        }
    }
}
