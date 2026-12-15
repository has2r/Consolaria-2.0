using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Common.ScreenEffects;

sealed class EternalHorrorSceneEffect : ModSceneEffect {
    public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;

    public override int Music {
        get {
            if (!Main.dedServ) {
                bool drank = !Main.swapMusic == Main.drunkWorld && !Main.remixWorld;
                int result = EternalHorror.bloodMoon || Main.bloodMoon ? MusicLoader.GetMusicSlot(Mod, "Assets/Music/EerieOcram") :
                    ModContent.GetInstance<ConsolariaConfig>().vanillaBossMusicEnabled ? 
                    (drank ? MusicID.OtherworldlyBoss2 : MusicID.Boss5)
                    : 
                    (drank ? MusicLoader.GetMusicSlot(Mod, "Assets/Music/Ocram") : MusicLoader.GetMusicSlot(Mod, "Assets/Music/EmperorOfDarkness"));
                return result;
            }

            return -1;
        }
    }

    public override bool IsSceneEffectActive(Player player) => EternalHorrorSummonHandler.EternalHorrorSummonStarted;

    public override void SpecialVisuals(Player player, bool isActive) {
        player.ManageSpecialBiomeVisuals(ShaderLoader.EternalHorrorTintFilterName, EternalHorrorSummonHandler.EternalHorrorSummonEnded);
        if (ShaderLoader.EternalHorrorTintFilter.IsActive()) {
            ShaderLoader.EternalHorrorTintFilter.GetShader()
                .UseOpacity(0.125f)
                .UseTargetPosition(player.Center);
        }
    }
}
