using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuanLyCuaHang.Class;

namespace QuanLyCuaHang.Tests
{
    [TestClass]
    public class InputValidatorTests
    {
        [TestMethod]
        public void TryParseNonNegativeDecimal_Zero_ReturnsTrue()
        {
            decimal value;
            bool ok = InputValidator.TryParseNonNegativeDecimal("0", out value);
            Assert.IsTrue(ok);
            Assert.AreEqual(0m, value);
        }

        [TestMethod]
        public void TryParseNonNegativeDecimal_NegativeOrText_ReturnsFalse()
        {
            decimal value;
            Assert.IsFalse(InputValidator.TryParseNonNegativeDecimal("-5", out value));
            Assert.IsFalse(InputValidator.TryParseNonNegativeDecimal("abc", out value));
            Assert.IsFalse(InputValidator.TryParseNonNegativeDecimal("   ", out value));
        }

        [TestMethod]
        public void TryParsePositiveDecimal_Zero_ReturnsFalse()
        {
            decimal value;
            Assert.IsFalse(InputValidator.TryParsePositiveDecimal("0", out value));
            Assert.IsTrue(InputValidator.TryParsePositiveDecimal("12", out value));
            Assert.AreEqual(12m, value);
        }

        [TestMethod]
        public void TryParseDiscountPercent_Boundaries_ValidateCorrectly()
        {
            decimal value;
            Assert.IsTrue(InputValidator.TryParseDiscountPercent("0", out value));
            Assert.IsTrue(InputValidator.TryParseDiscountPercent("100", out value));
            Assert.IsFalse(InputValidator.TryParseDiscountPercent("-1", out value));
            Assert.IsFalse(InputValidator.TryParseDiscountPercent("101", out value));
        }

        [TestMethod]
        public void HasPhoneDigits_EmptyOrMask_ReturnsFalse()
        {
            Assert.IsFalse(InputValidator.HasPhoneDigits(""));
            Assert.IsFalse(InputValidator.HasPhoneDigits("   "));
            Assert.IsFalse(InputValidator.HasPhoneDigits("(  )    -"));
            Assert.IsFalse(InputValidator.HasPhoneDigits("(   )     -"));
            Assert.IsTrue(InputValidator.HasPhoneDigits("0900 000 000"));
        }

        [TestMethod]
        public void IsValidDateRange_ChecksOrderCorrectly()
        {
            Assert.IsTrue(InputValidator.IsValidDateRange(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1)));
            Assert.IsTrue(InputValidator.IsValidDateRange(new DateTime(2026, 12, 1), new DateTime(2026, 12, 5)));
            Assert.IsFalse(InputValidator.IsValidDateRange(new DateTime(2026, 12, 10), new DateTime(2026, 12, 5)));
        }
        [TestMethod]
        public void IsValidDateRange_CrossYearBoundary_ReturnsExpected()
        {
            Assert.IsTrue(InputValidator.IsValidDateRange(new DateTime(2026, 12, 31), new DateTime(2027, 1, 1)));
            Assert.IsFalse(InputValidator.IsValidDateRange(new DateTime(2027, 1, 1), new DateTime(2026, 12, 31)));
        }
    }
}