using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHang.Class
{
    public static class InvoiceCalculator
    {
        public static decimal CalculateLineTotal(decimal quantity, decimal unitPrice, decimal discountPercent)
        {
            if (quantity <= 0m)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Số lượng phải lớn hơn 0.");
            if (unitPrice < 0m)
                throw new ArgumentOutOfRangeException(nameof(unitPrice), "Đơn giá không được âm.");
            if (discountPercent < 0m || discountPercent > 100m)
                throw new ArgumentOutOfRangeException(nameof(discountPercent), "Giảm giá phải nằm trong khoảng 0 - 100%.");

            decimal subtotal = quantity * unitPrice;
            return subtotal - (subtotal * discountPercent / 100m);
        }

        public static decimal CalculateRemainingStock(decimal currentStock, decimal soldQuantity)
        {
            if (soldQuantity <= 0m)
                throw new ArgumentOutOfRangeException(nameof(soldQuantity), "Số lượng bán phải lớn hơn 0.");
            if (soldQuantity > currentStock)
                throw new InvalidOperationException("Số lượng hàng trong kho chỉ còn " + currentStock + ".");

            return currentStock - soldQuantity;
        }
    }
}
