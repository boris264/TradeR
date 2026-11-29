using NUnit.Framework;
using TradeR.SharedKernel.Common;

namespace TradeR.Tests.SharedKernel.Common
{
    [TestFixture]
    public class RiskRewardCalculatorTests
    {
        private const double Tolerance = 1e-9;

        [TestCase(95, 100, 1, 105, TestName = "CalculateTakeProfitFromStopLoss_LongOneToOne_ReturnsTakeProfitAbovePrice")]
        [TestCase(95, 100, 2, 110, TestName = "CalculateTakeProfitFromStopLoss_LongOneToTwo_ReturnsTwiceTheDistanceAbovePrice")]
        [TestCase(1810.0535, 1824, 2, 1851.893, TestName = "CalculateTakeProfitFromStopLoss_LongFractionalPrices_ReturnsTwiceTheDistanceAbovePrice")]
        public void CalculateTakeProfitFromStopLoss_StopBelowPrice_ReturnsTakeProfitAbovePrice(
            double stopLossPrice,
            double price,
            int reward,
            double expectedTakeProfit)
        {
            double takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(stopLossPrice, price, reward);

            Assert.That(takeProfit, Is.EqualTo(expectedTakeProfit).Within(Tolerance));
        }

        [TestCase(105, 100, 1, 95, TestName = "CalculateTakeProfitFromStopLoss_ShortOneToOne_ReturnsTakeProfitBelowPrice")]
        [TestCase(105, 100, 3, 85, TestName = "CalculateTakeProfitFromStopLoss_ShortOneToThree_ReturnsThreeTimesTheDistanceBelowPrice")]
        [TestCase(1990.4535, 1976, 2, 1947.093, TestName = "CalculateTakeProfitFromStopLoss_ShortFractionalPrices_ReturnsTwiceTheDistanceBelowPrice")]
        public void CalculateTakeProfitFromStopLoss_StopAbovePrice_ReturnsTakeProfitBelowPrice(
            double stopLossPrice,
            double price,
            int reward,
            double expectedTakeProfit)
        {
            double takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(stopLossPrice, price, reward);

            Assert.That(takeProfit, Is.EqualTo(expectedTakeProfit).Within(Tolerance));
        }

        [TestCase(95, 100, 105, TestName = "CalculateTakeProfitFromStopLoss_LongDefaultReward_IsOneToOne")]
        [TestCase(105, 100, 95, TestName = "CalculateTakeProfitFromStopLoss_ShortDefaultReward_IsOneToOne")]
        public void CalculateTakeProfitFromStopLoss_DefaultReward_IsOneToOne(
            double stopLossPrice,
            double price,
            double expectedTakeProfit)
        {
            double takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(stopLossPrice, price);

            Assert.That(takeProfit, Is.EqualTo(expectedTakeProfit).Within(Tolerance));
        }
    }
}
