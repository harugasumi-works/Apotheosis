
using System;
using Apotheosis.Common.Data;

namespace Apotheosis.Common.Progression
{
    public static class ExperienceProgression
    {
        public static int AddExperience(
            CharacterProgressModule progress,
            double amount)
        {
            ArgumentNullException.ThrowIfNull(progress);

            if (double.IsNaN(amount) ||
                double.IsInfinity(amount) ||
                amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            if (progress.CharacterLevel < 1 ||
                progress.CharacterLevel > ExperienceRules.MaxLevel)
            {
                throw new InvalidOperationException(
                    "Character level is outside the valid range.");
            }

            if (double.IsNaN(progress.Experience) ||
                double.IsInfinity(progress.Experience) ||
                progress.Experience < 0)
            {
                throw new InvalidOperationException(
                    "Character experience is invalid.");
            }

            // Ordinary leveling ends at Level 100.
            if (progress.CharacterLevel == ExperienceRules.MaxLevel)
            {
                progress.Experience = 0;
                return 0;
            }

            double totalExperience = progress.Experience + amount;

            if (double.IsInfinity(totalExperience))
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            progress.Experience = totalExperience;

            int levelsGained = 0;

            while (progress.CharacterLevel < ExperienceRules.MaxLevel)
            {
                long requiredExperience =
                    ExperienceRules.GetRequiredExperience(
                        progress.CharacterLevel);

                if (progress.Experience < requiredExperience)
                {
                    break;
                }

                progress.Experience -= requiredExperience;
                progress.CharacterLevel++;

                // Established level-up reward.
                progress.UnspentStatPoints += 2;

                levelsGained++;
            }

            // Ordinary EXP overflow does not transfer into
            // the separate post-Level-100 progression.
            if (progress.CharacterLevel == ExperienceRules.MaxLevel)
            {
                progress.Experience = 0;
            }

            return levelsGained;
        }
    }
}
