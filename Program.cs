namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreditCalculator();
                        break;
                    case "2":
                        CurrencyConverter();
                        break;
                    case "3":
                        DepositCalculator();
                        break;
                    case "4":
                        Console.WriteLine("Программа завершена. До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Пожалуйста, выберите 1-4.\n");
                        break;
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("=== ФИНАНСОВЫЙ КАЛЬКУЛЯТОР ===\n");
            Console.WriteLine("1. Расчет кредита");
            Console.WriteLine("2. Конвертер валют");
            Console.WriteLine("3. Калькулятор вкладов");
            Console.WriteLine("4. Выход\n");
            Console.Write("Выберите опцию: ");
        }

        static void CreditCalculator()
        {
            Console.WriteLine("\n=== КРЕДИТНЫЙ КАЛЬКУЛЯТОР ===\n");

            try
            {
                Console.Write("Введите сумму кредита (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.Write("Введите срок кредита (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Введите процентную ставку (% годовых): ");
                decimal rate = decimal.Parse(Console.ReadLine());

                // Расчет аннуитетного платежа
                decimal monthlyRate = rate / 12 / 100;
                decimal monthlyPayment;

                if (monthlyRate == 0)
                {
                    monthlyPayment = amount / months;
                }
                else
                {
                    monthlyPayment = amount * monthlyRate * (decimal)Math.Pow(1 + (double)monthlyRate, months) /
                                   ((decimal)Math.Pow(1 + (double)monthlyRate, months) - 1);
                }

                decimal totalPayment = monthlyPayment * months;
                decimal overpayment = totalPayment - amount;

                Console.WriteLine($"\nРезультаты расчета:");
                Console.WriteLine($"Ежемесячный платеж: {monthlyPayment:F2} руб");
                Console.WriteLine($"Общая сумма выплат: {totalPayment:F2} руб");
                Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введены некорректные данные!\n");
            }
        }

        static void CurrencyConverter()
        {
            Console.WriteLine("\n=== КОНВЕРТЕР ВАЛЮТ ===\n");
            Console.WriteLine("Доступные валюты: RUB, USD, EUR");
            Console.WriteLine("Курсы:");
            Console.WriteLine("USD → RUB: 90.0");
            Console.WriteLine("EUR → RUB: 98.5");
            Console.WriteLine("EUR → USD: 1.09\n");

            try
            {
                Console.Write("Введите исходную валюту (RUB/USD/EUR): ");
                string fromCurrency = Console.ReadLine().ToUpper();

                Console.Write("Введите целевую валюту (RUB/USD/EUR): ");
                string toCurrency = Console.ReadLine().ToUpper();

                Console.Write("Введите сумму для конвертации: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                decimal result = ConvertCurrency(amount, fromCurrency, toCurrency);

                Console.WriteLine($"\nРезультат: {amount} {fromCurrency} = {result:F2} {toCurrency}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}\n");
            }
        }

        static decimal ConvertCurrency(decimal amount, string from, string to)
        {
            // Сначала конвертируем в RUB
            decimal inRub = from switch
            {
                "RUB" => amount,
                "USD" => amount * 90.0m,
                "EUR" => amount * 98.5m,
                _ => throw new ArgumentException("Неизвестная валюта")
            };

            // Затем из RUB в целевую валюту
            return to switch
            {
                "RUB" => inRub,
                "USD" => inRub / 90.0m,
                "EUR" => inRub / 98.5m,
                _ => throw new ArgumentException("Неизвестная валюта")
            };
        }

        static void DepositCalculator()
        {
            Console.WriteLine("\n=== КАЛЬКУЛЯТОР ВКЛАДОВ ===\n");

            try
            {
                Console.Write("Введите сумму вклада (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.Write("Введите срок вклада (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Введите процентную ставку (% годовых): ");
                decimal rate = decimal.Parse(Console.ReadLine());

                Console.Write("Тип вклада (1 - без капитализации, 2 - с капитализацией): ");
                int type = int.Parse(Console.ReadLine());

                decimal income;
                decimal totalAmount;

                if (type == 1) // Без капитализации
                {
                    income = amount * rate / 100 * months / 12;
                    totalAmount = amount + income;
                    Console.WriteLine("\nРасчет по формуле: Сумма × Ставка × Срок / 12 / 100");
                }
                else // С капитализацией
                {
                    totalAmount = amount * (decimal)Math.Pow(1 + (double)rate / 100 / 12, months);
                    income = totalAmount - amount;
                    Console.WriteLine("\nРасчет по формуле: Сумма × (1 + Ставка/100/12)^Срок");
                }

                Console.WriteLine($"Доход по вкладу: {income:F2} руб");
                Console.WriteLine($"Итоговая сумма: {totalAmount:F2} руб\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введены некорректные данные!\n");
            }
        }
    }
}

