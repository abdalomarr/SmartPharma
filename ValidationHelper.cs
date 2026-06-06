using System;
using System.Linq;

namespace SmartPharma
{
    public static class ValidationHelper
    {
        public static bool IsValidName(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;

            // إذا احتوى النص على أي رقم، تعيد الدالة false (الاسم غير صالح)
            if (text.Any(char.IsDigit))
            {
                return false;
            }

            return true; // النص سليم ولا يحتوي على أرقام
        }

        // 1. فحص وجود نص (ألا يكون الحقل فارغاً)
        public static bool IsRequiredValid(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        // 2. فحص باركود الدواء (أرقام فقط وموجبة)
        public static bool IsBarcodeNumeric(string barcodeText)
        {
            return long.TryParse(barcodeText, out long result) && result > 0;
        }

        // 3. فحص الأسماء (حروف ومسافات فقط، تمنع الأرقام والرموز)
        public static bool IsTextOnly(string inputText)
        {
            if (string.IsNullOrWhiteSpace(inputText)) return false;

            foreach (char c in inputText)
            {
                if (char.IsDigit(c) || char.IsPunctuation(c) || char.IsSymbol(c))
                {
                    return false;
                }
            }
            return true;
        }

        // 4. فحص السعر
        public static bool IsPriceValid(string priceText, out double validPrice)
        {
            return double.TryParse(priceText, out validPrice) && validPrice > 0;
        }

        // 5. فحص الكمية (أرقام صحيحة موجبة)
        public static bool IsQuantityValid(string qtyText, out int validQty)
        {
            return int.TryParse(qtyText, out validQty) && validQty >= 0;
        }
    }
} // نهاية الكلاس - تأكد ألا توجد دوال بعد هذا القوس!