using System;
using System.Collections.Generic;
using Xunit;
using ChequeSplitterLib;

namespace ChequeSplitterTests
{
    public class ChequeUtilsTests
    {
        // === SplitAmountPerPerson Tests ===

        [Fact]
        public void SplitAmountPerPerson_WithEvenAmountAndPeople_ReturnsCorrectSplit()
        {
            decimal result = ChequeUtils.SplitAmountPerPerson(100m, 4);
            Assert.Equal(25m, result);
        }

        [Fact]
        public void SplitAmountPerPerson_WithDecimalResult_RoundsToTwoDecimalPlaces()
        {
            decimal result = ChequeUtils.SplitAmountPerPerson(100m, 3);
            Assert.Equal(33.33m, result);
        }

        [Fact]
        public void SplitAmountPerPerson_WithZeroPeople_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => ChequeUtils.SplitAmountPerPerson(100m, 0));
        }

        // === CalculateWeightedTip Tests ===

        [Fact]
        public void CalculateWeightedTip_WithValidInput_ReturnsCorrectTipPerPerson()
        {
            var meals = new Dictionary<string, decimal>
            {
                {"Alice", 40m},
                {"Bob", 60m}
            };

            var result = ChequeUtils.CalculateWeightedTip(meals, 10f);

            Assert.Equal(4m, result["Alice"]);
            Assert.Equal(6m, result["Bob"]);
        }

        [Fact]
        public void CalculateWeightedTip_WithEmptyDictionary_ThrowsArgumentException()
        {
            var meals = new Dictionary<string, decimal>();
            Assert.Throws<ArgumentException>(() => ChequeUtils.CalculateWeightedTip(meals, 10f));
        }

        [Fact]
        public void CalculateWeightedTip_WithDifferentMealCosts_ReturnsProportionalTips()
        {
            var meals = new Dictionary<string, decimal>
            {
                {"Alice", 30m},
                {"Bob", 70m}
            };

            var result = ChequeUtils.CalculateWeightedTip(meals, 20f);
            Assert.Equal(6m, result["Alice"]);
            Assert.Equal(14m, result["Bob"]);
        }

        // === CalculateTipPerPerson Tests ===

        [Fact]
        public void CalculateTipPerPerson_WithValidInput_ReturnsCorrectAmount()
        {
            decimal result = ChequeUtils.CalculateTipPerPerson(200m, 4, 10f);
            Assert.Equal(5m, result);
        }

        [Fact]
        public void CalculateTipPerPerson_WithZeroPatrons_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => ChequeUtils.CalculateTipPerPerson(200m, 0, 10f));
        }

        [Fact]
        public void CalculateTipPerPerson_WithRoundedTip_ReturnsTwoDecimalPlaces()
        {
            decimal result = ChequeUtils.CalculateTipPerPerson(105m, 3, 10f);
            Assert.Equal(3.5m, result);
        }
    }
}
