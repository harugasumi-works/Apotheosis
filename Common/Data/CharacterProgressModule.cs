
using System.Collections.Generic;
using InnoVault.DataModules;

namespace Apotheosis.Common.Data
{
    public sealed class CharacterProgressModule : DataModule
    {
        // Character level and experience
        public int CharacterLevel = 1;
        public double Experience = 0;

        // Attribute allocations
        public int Strength = 0;
        public int Intelligence = 0;
        public int Endurance = 0;
        public int Speed = 0;
        public int Luck = 0;

        // Unspent progression points
        public int UnspentStatPoints = 0;
        public int UnspentSkillPoints = 0;

        // Job progression identifiers
        // Empty means no selection has been recorded yet.
        public string CurrentPathId = "";
        public string CurrentStageId = "";

        // Learned skill identifiers
        public List<string> LearnedSkillIds = new();
    }
}
