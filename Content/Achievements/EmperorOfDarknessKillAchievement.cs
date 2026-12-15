using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Terraria.ModLoader;

namespace Consolaria.Content.Achievements;

public sealed class EmperorOfDarknessKillAchievement : ModAchievement {
    public override void SetStaticDefaults() {
        Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Slayer);

        AddNPCKilledCondition(ModContent.NPCType<EternalHorror>());
    }

    public override Position GetDefaultPosition() => new After("CHAMPION_OF_TERRARIA");

    public override Position GetAdvisorPosition() => new After("CHAMPION_OF_TERRARIA");
}
