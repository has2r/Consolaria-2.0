using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Crossmod.Thorium.Buffs;

public sealed class JadeBuff : ThoriumBuff_Base {
    public override void SetStaticDefaults() {
        Main.buffNoTimeDisplay[Type] = true;

        Main.debuff[Type] = true;
        BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex) {
        player.statDefense += EternalHorror.CanEternalHorrorExistInAWorld ? 30 : 10;
        player.GetDamage(DamageClass.Generic) += EternalHorror.CanEternalHorrorExistInAWorld ? 0.45f : 0.15f;
    }
}
