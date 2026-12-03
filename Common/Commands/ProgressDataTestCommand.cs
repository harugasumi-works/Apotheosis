using System;
using Apotheosis.Common.Players;
using Apotheosis.Common.Progression;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace Apotheosis.Common.Commands {
	public sealed class ProgressDataTestCommand: ModCommand {
		public override CommandType Type => CommandType.Chat;
		public override string Command => "apotheosisdata";
		public override string Description => "Temporary Apotheosis persistence test.";
		public override string Usage => "/apotheosisdata set | show";
		public override void Action(CommandCaller caller, string input, string[] args) {
			if(Main.netMode != NetmodeID.SinglePlayer) {
				caller.Reply("Single-player testing only.", Color.Red);
				return;
			}
			if(args.Length != 1) {
				caller.Reply(Usage, Color.Yellow);
				return;
			}
			var data = caller.Player.GetModPlayer < ApotheosisPlayer > ().Progress;
			switch(args[0].ToLowerInvariant()) {
				case "set":
					data.CharacterLevel = 37;
					data.Experience = 12345;
					data.Strength = 3;
					data.Intelligence = 5;
					data.Endurance = 7;
					data.Speed = 11;
					data.Luck = 13;
					data.UnspentStatPoints = 17;
					data.UnspentSkillPoints = 19;
					data.CurrentPathId = "test-path";
					data.CurrentStageId = "test-stage";
					data.LearnedSkillIds.Clear();
					data.LearnedSkillIds.Add("test-skill-a");
					data.LearnedSkillIds.Add("test-skill-b");
					caller.Reply("Test data assigned. Save and reload your character.", Color.LightGreen);
					break;
				case "show":
					caller.Reply($"Level: {data.CharacterLevel}, EXP: {data.Experience}", Color.LightGreen);
					caller.Reply($"STR: {data.Strength}, INT: {data.Intelligence}, " + $"END: {data.Endurance}, SPD: {data.Speed}, " + $"LCK: {data.Luck}", Color.LightGreen);
					caller.Reply($"Stat Points: {data.UnspentStatPoints}, " + $"Skill Points: {data.UnspentSkillPoints}", Color.LightGreen);
					caller.Reply($"Path: {data.CurrentPathId}, " + $"Stage: {data.CurrentStageId}", Color.LightGreen);
					caller.Reply($"Skills: {string.Join(", ", data.LearnedSkillIds)}", Color.LightGreen);
					break;
				case "gain":
					int levelsGained = ExperienceProgression.AddExperience(data, 50 );
					caller.Reply($"Added 50 EXP. Levels gained: {levelsGained}.", Color.LightGreen);
					caller.Reply($"Level: {data.CharacterLevel}, " + $"EXP: {data.Experience}, " + $"Stat Points: {data.UnspentStatPoints}", Color.LightGreen);
					break;
				default:
					caller.Reply(Usage, Color.Yellow);
					break;
			}
		}
	}
}