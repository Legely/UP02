using System;

namespace EquipmentReplacement.Core
{
    /// <summary>Результат оптимизации: минимальные затраты и план замен по годам.</summary>
    public class OptimizationResult
    {
        public double TotalCost { get; set; }
        /// <summary>План: true — оборудование в этом году сохраняется, false — заменяется.</summary>
        public bool[] Keep { get; set; }
        public double[,] CostTable { get; set; }
    }

    /// <summary>Расчётный модуль: динамическое программирование задачи о замене оборудования.</summary>
    public static class EquipmentOptimizer
    {
        /// <summary>Заполняет таблицу оптимальных затрат F(t, s) обратным ходом
        /// и восстанавливает план замен прямым проходом.
        /// n — срок планирования (лет); replaceCost — стоимость нового оборудования;
        /// runningCosts[a] — затраты на эксплуатацию оборудования возраста a
        /// (для возрастов, больших последнего элемента, используется последнее значение);
        /// initialAge — возраст оборудования в начале первого года.</summary>
        public static OptimizationResult Solve(int n, double replaceCost, double[] runningCosts, int initialAge)
        {
            if (n < 1) throw new ArgumentException("Срок планирования должен быть не меньше 1 года.");
            if (runningCosts == null || runningCosts.Length == 0)
                throw new ArgumentException("Таблица затрат на эксплуатацию пуста.");
            if (replaceCost < 0) throw new ArgumentException("Стоимость замены не может быть отрицательной.");
            if (initialAge < 0) throw new ArgumentException("Начальный возраст не может быть отрицательным.");

            int maxAge = runningCosts.Length - 1;
            var F = new double[n, maxAge + 1];
            // F(t, s): минимальные затраты с года t до конца при возрасте оборудования s в начале года t.
            // Последний год: либо сохранить (runningCosts[min(s,maxAge)]), либо заменить (replaceCost + runningCosts[0]).
            for (int s = 0; s <= maxAge; s++)
                F[n - 1, s] = Math.Min(runningCosts[Math.Min(s, maxAge)], replaceCost + runningCosts[0]);

            for (int t = n - 2; t >= 0; t--)
                for (int s = 0; s <= maxAge; s++)
                {
                    double keep = runningCosts[Math.Min(s, maxAge)] + F[t + 1, Math.Min(s + 1, maxAge)];
                    double replace = replaceCost + runningCosts[0] + F[t + 1, 1];
                    F[t, s] = Math.Min(keep, replace);
                }

            // Восстановление плана прямым проходом
            var keepPlan = new bool[n];
            int age = Math.Min(initialAge, maxAge);
            for (int t = 0; t < n; t++)
            {
                double keep = runningCosts[Math.Min(age, maxAge)] + (t < n - 1 ? F[t + 1, Math.Min(age + 1, maxAge)] : 0);
                double replace = replaceCost + runningCosts[0] + (t < n - 1 ? F[t + 1, 1] : 0);
                keepPlan[t] = keep <= replace;
                age = keepPlan[t] ? Math.Min(age + 1, maxAge) : 1;
            }

            return new OptimizationResult
            {
                TotalCost = F[0, Math.Min(initialAge, maxAge)],
                Keep = keepPlan,
                CostTable = F
            };
        }
    }
}
