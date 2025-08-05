using System;
using System.Collections.Generic;

namespace ChequeSplitterLib
{
    public class ChequeUtils
    {
        // 1. Split amount equally
        public static decimal SplitAmountPerPerson(decimal totalAmount, int numberOfPeople)
        {
            if (numberOfPeople <= 0)
                throw new ArgumentException("Number of people must be greater than zero.");

            return Math.Round(totalAmount / numberOfPeople, 2);
        }

        // 2. Weighted tip distribution
        public static Dictionary<string, decimal> CalculateWeightedTip(Dictionary<string, decimal> meals, float tipPercent)
        {
            var result = new Dictionary<string, decimal>();

            if (meals == null || meals.Count == 0)
                throw new ArgumentException("Meal list cannot be empty.");

            decimal totalMealCost = 0;
            foreach (var meal in meals.Values)
                totalMealCost += meal;

            decimal totalTip = totalMealCost * ((decimal)tipPercent / 100);

            foreach (var kvp in meals)
            {
                decimal weight = kvp.Value / totalMealCost;
                result[kvp.Key] = Math.Round(weight * totalTip, 2);
            }

            return result;
        }

        // 3. Tip per person
        public static decimal CalculateTipPerPerson(decimal price, int patrons, float tipPercent)
        {
            if (patrons <= 0)
                throw new ArgumentException("Number of patrons must be greater than zero.");

            decimal totalTip = price * ((decimal)tipPercent / 100);
            return Math.Round(totalTip / patrons, 2);
        }
    }
}
