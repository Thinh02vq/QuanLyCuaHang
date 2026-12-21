using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuanLyCuaHang.Class;

namespace QuanLyCuaHang.Tests
{
    [TestClass]
    public class InvoiceCalculatorTests
    {
        [TestMethod]
        public void CalculateLineTotal_WithoutDiscount_ReturnsSubtotal()
        {
            decimal result = InvoiceCalculator.CalculateLineTotal(3m, 50000m, 0m);
            Assert.AreEqual(150000m, result);
        }

        [TestMethod]
        public void CalculateLineTotal_WithValidDiscount_ReturnsDiscountedTotal()
        {
            decimal result = InvoiceCalculator.CalculateLineTotal(2m, 100000m, 10m);
            Assert.AreEqual(180000m, result);
        }

        [TestMethod]
        public void CalculateLineTotal_FullDiscount_ReturnsZero()
        {
            decimal result = InvoiceCalculator.CalculateLineTotal(2m, 50000m, 100m);
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        public void CalculateLineTotal_ZeroOrNegativeQuantity_ThrowsException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => InvoiceCalculator.CalculateLineTotal(0m, 50000m, 0m));
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => InvoiceCalculator.CalculateLineTotal(-1m, 50000m, 0m));
        }

        [TestMethod]
        public void CalculateLineTotal_NegativeUnitPrice_ThrowsException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => InvoiceCalculator.CalculateLineTotal(1m, -1000m, 0m));
        }

        [TestMethod]
        public void CalculateLineTotal_DiscountOutOfRange_ThrowsException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => InvoiceCalculator.CalculateLineTotal(1m, 50000m, -1m));
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => InvoiceCalculator.CalculateLineTotal(1m, 50000m, 101m));
        }

        [TestMethod]
        public void CalculateRemainingStock_ValidQuantity_ReturnsRemaining()
        {
            decimal result = InvoiceCalculator.CalculateRemainingStock(10m, 4m);
            Assert.AreEqual(6m, result);
        }

        [TestMethod]
        public void CalculateRemainingStock_SellAll_ReturnsZero()
        {
            decimal result = InvoiceCalculator.CalculateRemainingStock(5m, 5m);
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        public void CalculateRemainingStock_ZeroQuantity_ThrowsException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => InvoiceCalculator.CalculateRemainingStock(10m, 0m));
        }

        [TestMethod]
        public void CalculateRemainingStock_NotEnoughStock_ThrowsException()
        {
            Assert.ThrowsException<InvalidOperationException>(
                () => InvoiceCalculator.CalculateRemainingStock(5m, 10m));
        }
        [TestMethod]
        public void CalculateLineTotal_ZeroUnitPrice_ReturnsZero()
        {
            decimal result = InvoiceCalculator.CalculateLineTotal(1m, 0m, 0m);
            Assert.AreEqual(0m, result);
        }
    }
}