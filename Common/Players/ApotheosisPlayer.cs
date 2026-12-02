
using Apotheosis.Common.Data;
using InnoVault.DataModules;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Apotheosis.Common.Players
{
    public sealed class ApotheosisPlayer : ModPlayer
    {
        public DataModuleStore Modules { get; private set; } = new();

        public CharacterProgressModule Progress =>
            Modules.Get<CharacterProgressModule>();

        public override void Initialize()
        {
            Modules = new DataModuleStore();
        }

        public override void SaveData(TagCompound tag)
        {
            Modules.SaveData(tag);
        }

        public override void LoadData(TagCompound tag)
        {
            Modules.LoadData(tag);
        }
    }
}
