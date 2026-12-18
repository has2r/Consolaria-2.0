using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace Consolaria.Common {
    public class DrunkWorldCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return Main.drunkWorld;
            return false;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.DrunkWorldCondition");
    }

    public class ForTheWorthyCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return Main.getGoodWorld;
            return false;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.ForTheWorthyCondition");
    }

    public class AnniversaryWorldCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return Main.tenthAnniversaryWorld;
            return false;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.AnniversaryWorldCondition");
    }

    public class GetFixedBoiCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return Main.zenithWorld;
            return false;
        }

        public bool CanShowItemDropInUI() => false;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.GetFixedBoiCondition");
    }

    public class UpsideDownWorldCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return Main.remixWorld;
            return false;
        }

        public bool CanShowItemDropInUI() => false;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.UpsideDownWorldCondition");
    }

    public class HardSeedsCondition : IItemDropRuleCondition {
        public bool CanDrop(DropAttemptInfo info) {
            if (!info.IsInSimulation)
                return Main.zenithWorld || Main.remixWorld || Main.getGoodWorld;
            return false;
        }

        public bool CanShowItemDropInUI() => false;

        public string GetConditionDescription() => Language.GetTextValue("Mods.Consolaria.Conditions.HardSeedsCondition");
    }
}