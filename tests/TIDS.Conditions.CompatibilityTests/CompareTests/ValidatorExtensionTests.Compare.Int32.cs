// Adapted from CuttingEdge.Conditions. Copyright (c) 2009 S. van Deursen. See LICENSE.
// NOTE: This file a copy of ValidatorExtensionTests.Compare.Base.cs with all occurrences of 'xxx' replaced
// with 'Int32'.

namespace TIDS.Conditions.CompatibilityTests.CompareTests
{
    [TestClass]
    public sealed class CompareInt32Tests
    {
        private static readonly Int32 One = 1;
        private static readonly Int32 Two = 2;
        private static readonly Int32 Three = 3;
        private static readonly Int32 Four = 4;
        private static readonly Int32 Five = 5;

        [TestMethod]
        [Description("Calling IsInRange on Int32 x with 'lower bound > x < upper bound' should fail.")]
        public void IsInt32InRangeTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = One;
                Condition.Requires(a).IsInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsInRange on Int32 x with 'lower bound = x < upper bound' should pass.")]
        public void IsInt32InRangeTest02()
        {
            Int32 a = Two;
            Condition.Requires(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsInRange on Int32 x with 'lower bound < x < upper bound' should pass.")]
        public void IsInt32InRangeTest03()
        {
            Int32 a = Three;
            Condition.Requires(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsInRange on Int32 x with 'lower bound < x = upper bound' should pass.")]
        public void IsInt32InRangeTest04()
        {
            Int32 a = Four;
            Condition.Requires(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsInRange on Int32 x with 'lower bound < x > upper bound' should fail.")]
        public void IsInt32InRangeTest05()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Five;
                Condition.Requires(a).IsInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsInRange on Int32 x with conditionDescription should pass.")]
        public void IsInt32InRangeTest06()
        {
            Int32 a = Four;
            Condition.Requires(a).IsInRange(Two, Four, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsInRange on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32InRangeTest07()
        {
            Int32 a = Five;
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
        [Description("Calling IsInRange on Int32 x with 'lower bound > x < upper bound' should succeed when exceptions are suppressed.")]
        public void IsInt32InRangeTest08()
        {
            Int32 a = One;
            Condition.Check(a).IsInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Int32 x with 'lower bound > x < upper bound' should pass.")]
        public void IsInt32NotInRangeTest01()
        {
            Int32 a = One;
            Condition.Requires(a).IsNotInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Int32 x with 'lower bound = x < upper bound' should fail.")]
        public void IsInt32NotInRangeTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Int32 a = Two;
                Condition.Requires(a).IsNotInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Int32 x with 'lower bound < x < upper bound' should fail.")]
        public void IsInt32NotInRangeTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Int32 a = Three;
                Condition.Requires(a).IsNotInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Int32 x with 'lower bound < x = upper bound' should fail.")]
        public void IsInt32NotInRangeTest04()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Int32 a = Four;
                Condition.Requires(a).IsNotInRange(Two, Four);
            });
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Int32 x with 'lower bound < x > upper bound' should pass.")]
        public void IsInt32NotInRangeTest05()
        {
            Int32 a = Five;
            Condition.Requires(a).IsNotInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsNotInRange on Int32 x with conditionDescription should pass.")]
        public void IsInt32NotInRangeTest06()
        {
            Int32 a = Five;
            Condition.Requires(a).IsNotInRange(Two, Four, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotInRange on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32NotInRangeTest07()
        {
            Int32 a = Four;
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
        [Description("Calling IsNotInRange on Int32 x with 'lower bound = x < upper bound' should succeed when exceptions are suppressed.")]
        public void IsInt32NotInRangeTest08()
        {
            Int32 a = Two;
            Condition.Check(a).IsNotInRange(Two, Four);
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Int32 x with 'lower bound < x' should fail.")]
        public void IsInt32GreaterThanTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = One;
                Condition.Requires(a).IsGreaterThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Int32 x with 'lower bound = x' should fail.")]
        public void IsInt32GreaterThanTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Two;
                Condition.Requires(a).IsGreaterThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Int32 x with 'lower bound < x' should pass.")]
        public void IsInt32GreaterThanTest03()
        {
            Int32 a = Three;
            Condition.Requires(a).IsGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterThan on Int32 x with conditionDescription should pass.")]
        public void IsInt32GreaterThanTest04()
        {
            Int32 a = Three;
            Condition.Requires(a).IsGreaterThan(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsGreaterThan on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32GreaterThanTest05()
        {
            Int32 a = Three;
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
        [Description("Calling IsGreaterThan on Int32 x with 'lower bound < x' should succeed when exceptions are suppressed.")]
        public void IsInt32GreaterThanTest06()
        {
            Int32 a = One;
            Condition.Check(a).IsGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Int32 x with 'x < upper bound' should pass.")]
        public void IsInt32NotGreaterThanTest01()
        {
            Int32 a = One;
            Condition.Requires(a).IsNotGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Int32 x with 'x = upper bound' should pass.")]
        public void IsInt32NotGreaterThanTest02()
        {
            Int32 a = Two;
            Condition.Requires(a).IsNotGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Int32 x with 'x > upper bound' should fail.")]
        public void IsInt32NotGreaterThanTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Three;
                Condition.Requires(a).IsNotGreaterThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotGreaterThan on Int32 x with conditionDescription should pass.")]
        public void IsInt32NotGreaterThanTest04()
        {
            Int32 a = Two;
            Condition.Requires(a).IsNotGreaterThan(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotGreaterThan on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32NotGreaterThanTest05()
        {
            Int32 a = Three;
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
        [Description("Calling IsNotGreaterThan on Int32 x with 'x > upper bound' should succeed when exceptions are suppressed.")]
        public void IsInt32NotGreaterThanTest06()
        {
            Int32 a = Three;
            Condition.Check(a).IsNotGreaterThan(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Int32 x with 'lower bound > x' should fail.")]
        public void IsInt32GreaterOrEqualTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = One;
                Condition.Requires(a).IsGreaterOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Int32 x with 'lower bound = x' should pass.")]
        public void IsInt32GreaterOrEqualTest02()
        {
            Int32 a = Two;
            Condition.Requires(a).IsGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Int32 x with 'lower bound < x' should pass.")]
        public void IsInt32GreaterOrEqualTest03()
        {
            Int32 a = Three;
            Condition.Requires(a).IsGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsGreaterOrEqual on Int32 x with conditionDescription should pass.")]
        public void IsInt32GreaterOrEqualTest04()
        {
            Int32 a = Three;
            Condition.Requires(a).IsGreaterOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsGreaterOrEqual on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32GreaterOrEqualTest05()
        {
            Int32 a = One;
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
        [Description("Calling IsGreaterOrEqual on Int32 x with 'lower bound > x' should succeed when exceptions are suppressed.")]
        public void IsInt32GreaterOrEqualTest06()
        {
            Int32 a = One;
            Condition.Check(a).IsGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Int32 x with 'x < upper bound' should pass.")]
        public void IsInt32NotGreaterOrEqualTest01()
        {
            Int32 a = One;
            Condition.Requires(a).IsNotGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Int32 x with 'x = upper bound' should fail.")]
        public void IsInt32NotGreaterOrEqualTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Two;
                Condition.Requires(a).IsNotGreaterOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Int32 x with 'x > upper bound' should fail.")]
        public void IsInt32NotGreaterOrEqualTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Three;
                Condition.Requires(a).IsNotGreaterOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotGreaterOrEqual on Int32 x with conditionDescription should pass.")]
        public void IsInt32NotGreaterOrEqualTest04()
        {
            Int32 a = One;
            Condition.Requires(a).IsNotGreaterOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotGreaterOrEqual on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32NotGreaterOrEqualTest05()
        {
            Int32 a = Three;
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
        [Description("Calling IsNotGreaterOrEqual on Int32 x with 'x = upper bound' should succeed when exceptions are suppressed.")]
        public void IsInt32NotGreaterOrEqualTest06()
        {
            Int32 a = Two;
            Condition.Check(a).IsNotGreaterOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsLessThan on Int32 x with 'x < upper bound' should pass.")]
        public void IsInt32LessThanTest01()
        {
            Int32 a = One;
            Condition.Requires(a).IsLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsLessThan on Int32 x with 'x = upper bound' should fail.")]
        public void IsInt32LessThanTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Two;
                Condition.Requires(a).IsLessThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsLessThan on Int32 x with 'x > upper bound' should fail.")]
        public void IsInt32LessThanTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Three;
                Condition.Requires(a).IsLessThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsLessThan on Int32 x with conditionDescription should pass.")]
        public void IsInt32LessThanTest04()
        {
            Int32 a = Two;
            Condition.Requires(a).IsLessThan(Three, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsLessThan on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32LessThanTest05()
        {
            Int32 a = Three;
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
        [Description("Calling IsLessThan on Int32 x with 'x = upper bound' should succeed when exceptions are suppressed.")]
        public void IsInt32LessThanTest06()
        {
            Int32 a = Two;
            Condition.Check(a).IsLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Int32 x with 'lower bound > x' should fail.")]
        public void IsInt32NotLessThanTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = One;
                Condition.Requires(a).IsNotLessThan(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Int32 x with 'lower bound = x' should pass.")]
        public void IsInt32NotLessThanTest02()
        {
            Int32 a = Two;
            Condition.Requires(a).IsNotLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Int32 x with 'lower bound < x' should pass.")]
        public void IsInt32NotLessThanTest03()
        {
            Int32 a = Three;
            Condition.Requires(a).IsNotLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessThan on Int32 x with conditionDescription should pass.")]
        public void IsInt32NotLessThanTest04()
        {
            Int32 a = Two;
            Condition.Requires(a).IsNotLessThan(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotLessThan on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32NotLessThanTest05()
        {
            Int32 a = Two;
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
        [Description("Calling IsNotLessThan on Int32 x with 'lower bound > x' should succeed when exceptions are suppressed.")]
        public void IsInt32NotLessThanTest06()
        {
            Int32 a = One;
            Condition.Check(a).IsNotLessThan(Two);
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Int32 x with 'x < upper bound' should pass.")]
        public void IsInt32LessOrEqualTest01()
        {
            Int32 a = One;
            Condition.Requires(a).IsLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Int32 x with 'x = upper bound' should pass.")]
        public void IsInt32LessOrEqualTest02()
        {
            Int32 a = Two;
            Condition.Requires(a).IsLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Int32 x with 'x > upper bound' should fail.")]
        public void IsInt32LessOrEqualTest03()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Three;
                Condition.Requires(a).IsLessOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsLessOrEqual on Int32 x with conditionDescription should pass.")]
        public void IsInt32LessOrEqualTest04()
        {
            Int32 a = Two;
            Condition.Requires(a).IsLessOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsLessOrEqual on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32LessOrEqualTest05()
        {
            Int32 a = Three;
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
        [Description("Calling IsLessOrEqual on Int32 x with 'x > upper bound' should succeed when exceptions are suppressed.")]
        public void IsInt32LessOrEqualTest06()
        {
            Int32 a = Three;
            Condition.Check(a).IsLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Int32 x with 'lower bound > x' should fail.")]
        public void IsInt32NotLessOrEqualTest01()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = One;
                Condition.Requires(a).IsNotLessOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Int32 x with 'lower bound = x' should fail.")]
        public void IsInt32NotLessOrEqualTest02()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                Int32 a = Two;
                Condition.Requires(a).IsNotLessOrEqual(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Int32 x with 'lower bound < x' should pass.")]
        public void IsInt32NotLessOrEqualTest03()
        {
            Int32 a = Three;
            Condition.Requires(a).IsNotLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsNotLessOrEqual on Int32 x with conditionDescription should pass.")]
        public void IsInt32NotLessOrEqualTest04()
        {
            Int32 a = Three;
            Condition.Requires(a).IsNotLessOrEqual(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotLessOrEqual on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32NotLessOrEqualTest05()
        {
            Int32 a = Two;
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
        [Description("Calling IsNotLessOrEqual on Int32 x with 'lower bound > x' should succeed when exceptions are suppressed.")]
        public void IsInt32NotLessOrEqualTest06()
        {
            Int32 a = One;
            Condition.Check(a).IsNotLessOrEqual(Two);
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Int32 x with 'x < other' should fail.")]
        public void IsInt32EqualToTest01()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Int32 a = One;
                Condition.Requires(a).IsEqualTo(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Int32 x with 'x = other' should pass.")]
        public void IsInt32EqualToTest02()
        {
            Int32 a = Two;
            Condition.Requires(a).IsEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Int32 x with 'x > other' should fail.")]
        public void IsInt32EqualToTest03()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Int32 a = Three;
                Condition.Requires(a).IsEqualTo(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsEqualTo on Int32 x with conditionDescription should pass.")]
        public void IsInt32EqualToTest04()
        {
            Int32 a = Two;
            Condition.Requires(a).IsEqualTo(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsEqualTo on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32EqualToTest05()
        {
            Int32 a = Three;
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
        [Description("Calling IsEqualTo on Int32 x with 'x < other' should succeed when exceptions are suppressed.")]
        public void IsInt32EqualToTest06()
        {
            Int32 a = One;
            Condition.Check(a).IsEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Int32 x with 'x < other' should pass.")]
        public void IsInt32NotEqualToTest01()
        {
            Int32 a = One;
            Condition.Requires(a).IsNotEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Int32 x with 'x = other' should fail.")]
        public void IsInt32NotEqualToTest02()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                Int32 a = Two;
                Condition.Requires(a).IsNotEqualTo(Two);
            });
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Int32 x with 'x > other' should pass.")]
        public void IsInt32NotEqualToTest03()
        {
            Int32 a = Three;
            Condition.Requires(a).IsNotEqualTo(Two);
        }

        [TestMethod]
        [Description("Calling IsNotEqualTo on Int32 x with conditionDescription should pass.")]
        public void IsInt32NotEqualToTest04()
        {
            Int32 a = Three;
            Condition.Requires(a).IsNotEqualTo(Two, string.Empty);
        }

        [TestMethod]
        [Description("Calling a failing IsNotEqualTo on Int32 should throw an Exception with an exception message that contains the given parameterized condition description argument.")]
        public void IsInt32NotEqualToTest05()
        {
            Int32 a = Two;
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
        [Description("Calling IsNotEqualTo on Int32 x with 'x = other' should succeed when exceptions are suppressed.")]
        public void IsInt32NotEqualToTest06()
        {
            Int32 a = Two;
            Condition.Check(a).IsNotEqualTo(Two);
        }

    }
}
