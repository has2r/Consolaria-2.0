using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Consolaria.Content.NPCs.Bosses.EternalHorror;

sealed partial class EternalHorror : ModNPC {
    public static LocalizedText BestiaryText {
        get; private set;
    }

    public static FlavorTextBestiaryInfoElement FlavorTextElement { get; private set; }

    private partial void SetBestiaryInfo() {
        float scale = 1f;
        float xOffset = 20f;
        NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
            Position = new Vector2(0, -xOffset),
            Scale = scale,
            PortraitPositionYOverride = -14f,
            PortraitScale = scale
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

        NPCID.Sets.BossBestiaryPriority.Add(Type);
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
        FlavorTextElement = new FlavorTextBestiaryInfoElement(BestiaryText.ToString());

        bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                FlavorTextElement
            ]);
    }
}
