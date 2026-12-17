
using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1: รับข้อมูลจากผู้ใช้
            Console.Write("Customer name: ");
            string name = Console.ReadLine();

            Console.Write("Previous meter: ");
            string previousInput = Console.ReadLine();

            Console.Write("Current meter: ");
            string currentInput = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            int previousMeter;
            int currentMeter;

            if (string.IsNullOrWhiteSpace(name) ||
                !int.TryParse(previousInput, out previousMeter) ||
                !int.TryParse(currentInput, out currentMeter) ||
                previousMeter < 0 ||
                currentMeter < 0 ||
                currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วย
            int unitsUsed = currentMeter - previousMeter;

            // TODO 4: เลือกอัตราค่าไฟฟ้า
            decimal rate;

            if (unitsUsed <= 150)
            {
                rate = LowRate;
            }
            else if (unitsUsed <= 400)
            {
                rate = MediumRate;
            }
            else
            {
                rate = HighRate;
            }

            // TODO 5: คำนวณค่าใช้จ่ายและภาษี
            decimal electricity = unitsUsed * rate;
            decimal subtotal = electricity + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal totalPayment = subtotal + vat;

            // TODO 6: แสดงผลลัพธ์
            Console.WriteLine();
            Console.WriteLine("=== Electricity Bill ===");
            Console.WriteLine($"Customer        : {name}");
            Console.WriteLine($"Units used      : {unitsUsed}");
            Console.WriteLine($"Rate per unit   : {rate:N2}");
            Console.WriteLine($"Electricity     : {electricity:N2}");
            Console.WriteLine($"Service fee     : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal        : {subtotal:N2}");
            Console.WriteLine($"VAT             : {vat:N2}");
            Console.WriteLine($"Total payment   : {totalPayment:N2} Baht");
        }
    }
}
