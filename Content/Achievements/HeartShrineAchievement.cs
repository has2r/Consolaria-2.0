using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace Consolaria.Content.Achievements;

public sealed class HeartShrineAchievement : ModAchievement {
    public CustomFlagCondition Condition { get; private set; } = null;

    public override void SetStaticDefaults() {
        Achievement.SetCategory(AchievementCategory.Explorer);

        Condition = AddCondition();
    }

    public override Position GetDefaultPosition() => new After("WHERES_MY_HONEY");

    public override Position GetAdvisorPosition() => ModAchievement.AfterLastAdvisorAchievement;
}
