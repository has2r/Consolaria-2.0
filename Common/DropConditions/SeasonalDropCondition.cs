using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace Consolaria.Common {
    public class EasterDropCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return SeasonalEvents.IsEaster();
            return false;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.EasterDropCondition");
    }

    public class ThanksgivingDropCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return SeasonalEvents.IsThanksgiving();
            return false;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.ThanksgivingDropCondition");
    }

    public class ChineseNewYearDropCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return SeasonalEvents.IsChineseNewYear() && Conditions.SoulOfWhateverConditionCanDrop(info);
            return false;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.ChineseNewYearDropCondition");
    }

    public class LanternNightDropCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return LanternNight.LanternsUp && Conditions.SoulOfWhateverConditionCanDrop(info);
            return false;
        }

        public bool CanShowItemDropInUI() => false;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.LanternNightDropCondition");
    }
}