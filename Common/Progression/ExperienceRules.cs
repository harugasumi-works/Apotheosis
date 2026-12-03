
using System;

namespace Apotheosis.Common.Progression
{
    public static class ExperienceRules
    {
        public const int MaxLevel = 100;

        public static long GetRequiredExperience(int currentLevel)
        {
            if (currentLevel < 1 || currentLevel > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(currentLevel));
            }

            if (currentLevel == MaxLevel)
            {
                return 0;
            }

            return 10L * currentLevel * currentLevel;
        }

        public static double GetOrdinaryMobReward(int currentLevel)
        {
            return GetRequiredExperience(currentLevel) * 0.005d;
        }

        public static double GetBossReward(
            int currentLevel,
            int defeatCount)
        {
            if (defeatCount < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(defeatCount));
            }

            double multiplier = defeatCount switch
            {
                1 => 1.0d,
                2 => 0.5d,
                3 => 0.25d,
                4 => 0.125d,
                5 => 0.0625d,
                _ => 0.05d
            };

            return GetRequiredExperience(currentLevel) * multiplier;
        }

        public static long GetCumulativeExperienceToLevel(
            int targetLevel)
        {
            if (targetLevel < 1 || targetLevel > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(targetLevel));
            }

            long n = targetLevel - 1;

            return 10L * n * (n + 1) * (2 * n + 1) / 6;
        }
    }
}
