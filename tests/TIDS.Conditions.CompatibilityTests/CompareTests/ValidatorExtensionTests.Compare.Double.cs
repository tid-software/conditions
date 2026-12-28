// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
// NOTE: This file a copy of ValidatorExtensionTests.Compare.Base.cs with all occurrences of 'xxx' replaced
// with 'Double'.

namespace TIDS.Conditions.CompatibilityTests.CompareTests
{
    [TestClass]
    public sealed class CompareDoubleTests
    {
        private static readonly Double One = 1;
        private static readonly Double Two = 2;
        private static readonly Double Three = 3;
        private static readonly Double Four = 4;
        private static readonly Double Five = 5;

        [TestMethod]
        [Description("Calling IsInRange on Double x with 'lower bound > x < upper bound' should fail.")]
        public void IsDoubleInRangeTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = One;
                Condition.Requires(a).IsInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsInRange on Double x with 'lower bound = x < upper bound' should pass.")]
        public void IsDoubleInRangeTest02()
        {
            Double a = Two;
            Condition.Requires(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsInRange on Double x with 'lower bound < x < upper bound' should pass.")]
        public void IsDoubleInRangeTest03()
        {
            Double a = Three;
            Condition.Requires(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsInRange on Double x with 'lower bound < x = upper bound' should pass.")]
        public void IsDoubleInRangeTest04()
        {
            Double a = Four;
            Condition.Requires(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsInRange on Double x with 'lower bound < x > upper bound' should fail.")]
        public void IsDoubleInRangeTest05()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Five;
                Condition.Requires(a).IsInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsInRange on Double x with conditionDescription should pass.")]
        public void IsDoubleInRangeTest06()
        {
            Double a = Four;
            Condition.Requires(a).IsInRange(Two, Four, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsInRange on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleInRangeTest07()
        {
            Double a = Five;
            try
            {
                Condition.Requires(a, "a").IsInRange(Two, Four, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsInRange on Double x with 'lower bound > x < upper bound' should succeed when exceptions are suppressed.")]
        public void IsDoubleInRangeTest08()
        {
            Double a = One;
            Condition.Check(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with 'lower bound > x < upper bound' should pass.")]
        public void IsDoubleNotInRangeTest01()
        {
            Double a = One;
            Condition.Requires(a).IsNotInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with 'lower bound = x < upper bound' should fail.")]
        public void IsDoubleNotInRangeTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Double a = Two;
                Condition.Requires(a).IsNotInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with 'lower bound < x < upper bound' should fail.")]
        public void IsDoubleNotInRangeTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Double a = Three;
                Condition.Requires(a).IsNotInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with 'lower bound < x = upper bound' should fail.")]
        public void IsDoubleNotInRangeTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Double a = Four;
                Condition.Requires(a).IsNotInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with 'lower bound < x > upper bound' should pass.")]
        public void IsDoubleNotInRangeTest05()
        {
            Double a = Five;
            Condition.Requires(a).IsNotInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with conditionDescription should pass.")]
        public void IsDoubleNotInRangeTest06()
        {
            Double a = Five;
            Condition.Requires(a).IsNotInRange(Two, Four, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotInRange on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleNotInRangeTest07()
        {
            Double a = Four;
            try
            {
                Condition.Requires(a, "a").IsNotInRange(Two, Four, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Double x with 'lower bound = x < upper bound' should succeed when exceptions are suppressed.")]
        public void IsDoubleNotInRangeTest08()
        {
            Double a = Two;
            Condition.Check(a).IsNotInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Double x with 'lower bound < x' should fail.")]
        public void IsDoubleGreaterThanTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = One;
                Condition.Requires(a).IsGreaterThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Double x with 'lower bound = x' should fail.")]
        public void IsDoubleGreaterThanTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Two;
                Condition.Requires(a).IsGreaterThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Double x with 'lower bound < x' should pass.")]
        public void IsDoubleGreaterThanTest03()
        {
            Double a = Three;
            Condition.Requires(a).IsGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Double x with conditionDescription should pass.")]
        public void IsDoubleGreaterThanTest04()
        {
            Double a = Three;
            Condition.Requires(a).IsGreaterThan(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsGreaterThan on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleGreaterThanTest05()
        {
            Double a = Three;
            try
            {
                Condition.Requires(a, "a").IsGreaterThan(Three, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Double x with 'lower bound < x' should succeed when exceptions are suppressed.")]
        public void IsDoubleGreaterThanTest06()
        {
            Double a = One;
            Condition.Check(a).IsGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Double x with 'x < upper bound' should pass.")]
        public void IsDoubleNotGreaterThanTest01()
        {
            Double a = One;
            Condition.Requires(a).IsNotGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Double x with 'x = upper bound' should pass.")]
        public void IsDoubleNotGreaterThanTest02()
        {
            Double a = Two;
            Condition.Requires(a).IsNotGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Double x with 'x > upper bound' should fail.")]
        public void IsDoubleNotGreaterThanTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Three;
                Condition.Requires(a).IsNotGreaterThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Double x with conditionDescription should pass.")]
        public void IsDoubleNotGreaterThanTest04()
        {
            Double a = Two;
            Condition.Requires(a).IsNotGreaterThan(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotGreaterThan on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleNotGreaterThanTest05()
        {
            Double a = Three;
            try
            {
                Condition.Requires(a, "a").IsNotGreaterThan(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Double x with 'x > upper bound' should succeed when exceptions are suppressed.")]
        public void IsDoubleNotGreaterThanTest06()
        {
            Double a = Three;
            Condition.Check(a).IsNotGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Double x with 'lower bound > x' should fail.")]
        public void IsDoubleGreaterOrEqualTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = One;
                Condition.Requires(a).IsGreaterOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Double x with 'lower bound = x' should pass.")]
        public void IsDoubleGreaterOrEqualTest02()
        {
            Double a = Two;
            Condition.Requires(a).IsGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Double x with 'lower bound < x' should pass.")]
        public void IsDoubleGreaterOrEqualTest03()
        {
            Double a = Three;
            Condition.Requires(a).IsGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Double x with conditionDescription should pass.")]
        public void IsDoubleGreaterOrEqualTest04()
        {
            Double a = Three;
            Condition.Requires(a).IsGreaterOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsGreaterOrEqual on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleGreaterOrEqualTest05()
        {
            Double a = One;
            try
            {
                Condition.Requires(a, "a").IsGreaterOrEqual(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Double x with 'lower bound > x' should succeed when exceptions are suppressed.")]
        public void IsDoubleGreaterOrEqualTest06()
        {
            Double a = One;
            Condition.Check(a).IsGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Double x with 'x < upper bound' should pass.")]
        public void IsDoubleNotGreaterOrEqualTest01()
        {
            Double a = One;
            Condition.Requires(a).IsNotGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Double x with 'x = upper bound' should fail.")]
        public void IsDoubleNotGreaterOrEqualTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Two;
                Condition.Requires(a).IsNotGreaterOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Double x with 'x > upper bound' should fail.")]
        public void IsDoubleNotGreaterOrEqualTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Three;
                Condition.Requires(a).IsNotGreaterOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Double x with conditionDescription should pass.")]
        public void IsDoubleNotGreaterOrEqualTest04()
        {
            Double a = One;
            Condition.Requires(a).IsNotGreaterOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotGreaterOrEqual on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleNotGreaterOrEqualTest05()
        {
            Double a = Three;
            try
            {
                Condition.Requires(a, "a").IsNotGreaterOrEqual(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Double x with 'x = upper bound' should succeed when exceptions are suppressed.")]
        public void IsDoubleNotGreaterOrEqualTest06()
        {
            Double a = Two;
            Condition.Check(a).IsNotGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsLessThan on Double x with 'x < upper bound' should pass.")]
        public void IsDoubleLessThanTest01()
        {
            Double a = One;
            Condition.Requires(a).IsLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsLessThan on Double x with 'x = upper bound' should fail.")]
        public void IsDoubleLessThanTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Two;
                Condition.Requires(a).IsLessThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsLessThan on Double x with 'x > upper bound' should fail.")]
        public void IsDoubleLessThanTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Three;
                Condition.Requires(a).IsLessThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsLessThan on Double x with conditionDescription should pass.")]
        public void IsDoubleLessThanTest04()
        {
            Double a = Two;
            Condition.Requires(a).IsLessThan(Three, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsLessThan on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleLessThanTest05()
        {
            Double a = Three;
            try
            {
                Condition.Requires(a, "a").IsLessThan(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsLessThan on Double x with 'x = upper bound' should succeed when exceptions are suppressed.")]
        public void IsDoubleLessThanTest06()
        {
            Double a = Two;
            Condition.Check(a).IsLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Double x with 'lower bound > x' should fail.")]
        public void IsDoubleNotLessThanTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = One;
                Condition.Requires(a).IsNotLessThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Double x with 'lower bound = x' should pass.")]
        public void IsDoubleNotLessThanTest02()
        {
            Double a = Two;
            Condition.Requires(a).IsNotLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Double x with 'lower bound < x' should pass.")]
        public void IsDoubleNotLessThanTest03()
        {
            Double a = Three;
            Condition.Requires(a).IsNotLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Double x with conditionDescription should pass.")]
        public void IsDoubleNotLessThanTest04()
        {
            Double a = Two;
            Condition.Requires(a).IsNotLessThan(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotLessThan on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleNotLessThanTest05()
        {
            Double a = Two;
            try
            {
                Condition.Requires(a, "a").IsNotLessThan(Three, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Double x with 'lower bound > x' should succeed when exceptions are suppressed.")]
        public void IsDoubleNotLessThanTest06()
        {
            Double a = One;
            Condition.Check(a).IsNotLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Double x with 'x < upper bound' should pass.")]
        public void IsDoubleLessOrEqualTest01()
        {
            Double a = One;
            Condition.Requires(a).IsLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Double x with 'x = upper bound' should pass.")]
        public void IsDoubleLessOrEqualTest02()
        {
            Double a = Two;
            Condition.Requires(a).IsLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Double x with 'x > upper bound' should fail.")]
        public void IsDoubleLessOrEqualTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Three;
                Condition.Requires(a).IsLessOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Double x with conditionDescription should pass.")]
        public void IsDoubleLessOrEqualTest04()
        {
            Double a = Two;
            Condition.Requires(a).IsLessOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsLessOrEqual on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleLessOrEqualTest05()
        {
            Double a = Three;
            try
            {
                Condition.Requires(a, "a").IsLessOrEqual(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Double x with 'x > upper bound' should succeed when exceptions are suppressed.")]
        public void IsDoubleLessOrEqualTest06()
        {
            Double a = Three;
            Condition.Check(a).IsLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Double x with 'lower bound > x' should fail.")]
        public void IsDoubleNotLessOrEqualTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = One;
                Condition.Requires(a).IsNotLessOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Double x with 'lower bound = x' should fail.")]
        public void IsDoubleNotLessOrEqualTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Double a = Two;
                Condition.Requires(a).IsNotLessOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Double x with 'lower bound < x' should pass.")]
        public void IsDoubleNotLessOrEqualTest03()
        {
            Double a = Three;
            Condition.Requires(a).IsNotLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Double x with conditionDescription should pass.")]
        public void IsDoubleNotLessOrEqualTest04()
        {
            Double a = Three;
            Condition.Requires(a).IsNotLessOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotLessOrEqual on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleNotLessOrEqualTest05()
        {
            Double a = Two;
            try
            {
                Condition.Requires(a, "a").IsNotLessOrEqual(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Double x with 'lower bound > x' should succeed when exceptions are suppressed.")]
        public void IsDoubleNotLessOrEqualTest06()
        {
            Double a = One;
            Condition.Check(a).IsNotLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Double x with 'x < other' should fail.")]
        public void IsDoubleEqualToTest01()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Double a = One;
                Condition.Requires(a).IsEqualTo(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Double x with 'x = other' should pass.")]
        public void IsDoubleEqualToTest02()
        {
            Double a = Two;
            Condition.Requires(a).IsEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Double x with 'x > other' should fail.")]
        public void IsDoubleEqualToTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Double a = Three;
                Condition.Requires(a).IsEqualTo(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Double x with conditionDescription should pass.")]
        public void IsDoubleEqualToTest04()
        {
            Double a = Two;
            Condition.Requires(a).IsEqualTo(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsEqualTo on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleEqualToTest05()
        {
            Double a = Three;
            try
            {
                Condition.Requires(a, "a").IsEqualTo(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Double x with 'x < other' should succeed when exceptions are suppressed.")]
        public void IsDoubleEqualToTest06()
        {
            Double a = One;
            Condition.Check(a).IsEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Double x with 'x < other' should pass.")]
        public void IsDoubleNotEqualToTest01()
        {
            Double a = One;
            Condition.Requires(a).IsNotEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Double x with 'x = other' should fail.")]
        public void IsDoubleNotEqualToTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Double a = Two;
                Condition.Requires(a).IsNotEqualTo(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Double x with 'x > other' should pass.")]
        public void IsDoubleNotEqualToTest03()
        {
            Double a = Three;
            Condition.Requires(a).IsNotEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Double x with conditionDescription should pass.")]
        public void IsDoubleNotEqualToTest04()
        {
            Double a = Three;
            Condition.Requires(a).IsNotEqualTo(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotEqualTo on Double should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsDoubleNotEqualToTest05()
        {
            Double a = Two;
            try
            {
                Condition.Requires(a, "a").IsNotEqualTo(Two, "abc {0} xyz");
                Assert.Fail();
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("abc a xyz", ex.Message);
            }
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Double x with 'x = other' should succeed when exceptions are suppressed.")]
        public void IsDoubleNotEqualToTest06()
        {
            Double a = Two;
            Condition.Check(a).IsNotEqualTo(Two);
        }

    }
}
