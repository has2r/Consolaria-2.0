using Consolaria.Content.NPCs.Bosses.Turkor;
using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.Initializers;
using Terraria.ModLoader;

namespace Consolaria.Content.Achievements;

public sealed class WiensbrauAchievement : ModAchievement {
    public CustomFlagCondition Condition { get; private set; } = null;

    public override void SetStaticDefaults() {
        Achievement.SetCategory(AchievementCategory.Challenger);

        Condition = AddCondition();
    }

    public override Position GetDefaultPosition() => new After("LUCKY_BREAK");

    public override Position GetAdvisorPosition() => ModAchievement.AfterLastAdvisorAchievement;
}
