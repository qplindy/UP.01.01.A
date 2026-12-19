using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSUniversalLib
{
    public class Calculation
    {
        /// <summary>
        /// Рассчитывает итоговое количество условных единиц закупки с учетом страхового запаса.
        /// </summary>
        /// <param name="categoryId">Идентификатор категории товара (1, 2 или 3).</param>
        /// <param name="supplierId">Идентификатор поставщика (1 или 2).</param>
        /// <param name="count">Количество необходимого товара для заказа.</param>
        /// <param name="price">Базовая цена товара.</param>
        /// <param name="discount">Размер скидки (в процентах от 0 до 100 или в долях от 0 до 1).</param>
        /// <returns>Целое количество условных единиц закупки или -1 при некорректных входных данных.</returns>
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0)
            {
                return -1;
            }

            double normalizedDiscount;
            if (discount < 0 || discount >= 100)
            {
                return -1;
            }
            else if (discount >= 1)
            {
                normalizedDiscount = discount / 100.0;
            }
            else
            {
                normalizedDiscount = discount;
            }

            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15;
                    break;
                case 2:
                    categoryCoefficient = 1.4;
                    break;
                case 3:
                    categoryCoefficient = 2.05;
                    break;
                default:
                    return -1; 
            }

            double supplierLossRate;
            switch (supplierId)
            {
                case 1:
                    supplierLossRate = 0.003;
                    break;
                case 2:
                    supplierLossRate = 0.0012; 
                    break;
                default:
                    return -1; 
            }

            double baseQuantity = count * (price * (1.0 - normalizedDiscount)) * categoryCoefficient;

            double totalQuantity = baseQuantity / (1.0 - supplierLossRate);

            return (int)Math.Ceiling(totalQuantity);
        }
    }
}
