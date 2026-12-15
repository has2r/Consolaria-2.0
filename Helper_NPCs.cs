using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria;

public static class Helper_NPCs {
    public static bool CanActivateOnHitEffects(this NPC npc) => !npc.immortal && npc.lifeMax > 5;

    public static void KillNPC(this NPC npc) {
        npc.active = false;
        npc.life = -1;
        if (!Helper.IsClient()) {
            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI, 0f, 0f, 0f, 0, 0, 0);
        }
    }

    public static bool NearestTheSame(this NPC NPC, out NPC npc2, int type = -1) {
        for (int i = 0; i < Main.npc.Length; i++) {
            NPC npc = Main.npc[i];
            if (i != NPC.whoAmI && npc.active && (npc.type == NPC.type || type == npc.type) && Math.Abs(NPC.position.X - npc.position.X) + Math.Abs(NPC.position.Y - npc.position.Y) < NPC.width) {
                npc2 = npc;
                return true;
            }
        }
        npc2 = null;
        return false;
    }

    public static void OffsetNPC(this NPC NPC, NPC npc, float offsetSpeed = 0.05f) {
        if (NPC.position.X < npc.position.X) {
            NPC.velocity.X -= offsetSpeed;
        }
        else {
            NPC.velocity.X += offsetSpeed;
        }
        if (NPC.position.Y < npc.position.Y) {
            NPC.velocity.Y -= offsetSpeed;
        }
        else {
            NPC.velocity.Y += offsetSpeed;
        }
    }

    public static void OffsetTheSameNPC(this NPC npc1, float offsetSpeed = 0.05f) {
        if (npc1.NearestTheSame(out NPC npc2)) {
            npc1.OffsetNPC(npc2, offsetSpeed);
        }
    }

    public static void FaceTarget_New(this NPC npc) {
        NPCAimedTarget targetData10 = npc.GetTargetData();
        Vector2 targetPosition = (targetData10.Invalid ? npc.Center : targetData10.Center);
        Vector2 targetVelocity = (targetData10.Invalid ? npc.velocity : targetData10.Velocity);

        npc.direction = (npc.Center.X < targetPosition.X).ToDirectionInt();
    }

    public static bool IsFacingLeft(this NPC npc) => npc.direction < 0;

    public static void ResetTrails(this NPC npc) {
        Array.Fill(npc.oldPos, npc.position);
        Array.Fill(npc.oldRot, npc.rotation);
    }

    public static void MoveTo(this Entity entity, Vector2 position, float speed = 10f, float inertia = 15f) {
        Vector2 movement = position - entity.position;
        Vector2 movement2 = movement * (speed / movement.Length());
        entity.velocity += (movement2 - entity.velocity) / inertia;
    }

    public static void MoveToWithDeceleration(this Entity entity, Vector2 position, float speed = 5f, float inertia = 15f, float minDistance = 10f, float deceleration = 0.97f) {
        Vector2 direction = position - entity.Center;
        if (direction.Length() > minDistance) {
            direction.Normalize();
            entity.velocity = (entity.velocity * inertia + direction * speed) / (inertia + 1f);
        }
        else {
            entity.velocity *= MathF.Pow(deceleration, 2f);
        }
    }

    public static bool ShouldTargetPlayer(this NPC npc) => npc.target < 0 || npc.target == 255 || !npc.HasValidTarget/*npc.GetTargetPlayer().dead || !npc.GetTargetPlayer().active*/;

    //public static Player GetTargetPlayer(this NPC npc) => npc.target >= 0 && npc.target <= Main.player.Length ? Main.player[npc.target] : null;

    public static T As<T>(this NPC npc) where T : ModNPC => npc.ModNPC as T;

    public static void SetDefaultsToEnemy(this NPC npc, int lifeMax,
                                                        int damage,
                                                        int defense,
                                                        float knockBackResist = 0f,
                                                        float spawnSlots = 0f,
                                                        int aiStyle = -1,
                                                        bool boss = false) {
        npc.aiStyle = aiStyle;

        npc.lifeMax = lifeMax;
        npc.damage = damage;
        npc.defense = defense;
        npc.knockBackResist = knockBackResist;

        npc.friendly = false;

        npc.npcSlots = spawnSlots;

        npc.boss = boss;
    }

    public static void SetHitSounds(this NPC npc, SoundStyle? hitSound,
                                                  SoundStyle? deathSound) {
        npc.HitSound = hitSound;
        npc.DeathSound = deathSound;
    }

    public static void SetMiscellaneousProperties(this NPC npc, float dropCoins,
                                                                bool noGravity = true,
                                                                bool noTileCollide = true,
                                                                bool lavaImmune = false) {
        npc.value = dropCoins;

        npc.noGravity = noGravity;
        npc.noTileCollide = noTileCollide;

        npc.lavaImmune = lavaImmune;
    }

    public static void SetHitboxSizeValues(this NPC npc, ushort width,
                                                         ushort height = 0) {
        npc.width = width;
        npc.height = height == 0 ? width : height;
    }

    public static ushort GetCurrentFrame(this NPC npc, ushort frameHeight) => (ushort)(npc.frame.Y / (float)frameHeight);

    public static byte GetCurrentFrameByte(this NPC npc, ushort frameHeight) => (byte)(npc.frame.Y / frameHeight);

    public static byte GetCurrentFrame(this NPC npc, int frameHeight) => npc.GetCurrentFrameByte((ushort)frameHeight);

    public static ushort GetFrameHeight(this NPC npc) => (ushort)(TextureAssets.Npc[npc.type].Height() / Main.npcFrameCount[npc.type]);

    public static void SetCurrentFrame(this NPC npc, byte frame, ushort frameHeight) => npc.frame.Y = frame * frameHeight;

    public static void SetCurrentFrame(this NPC npc, int frame, int frameHeight) => npc.SetCurrentFrame((byte)frame, (ushort)frameHeight);

    public static void SetMaxFrames(this NPC npc, byte count) => Main.npcFrameCount[npc.type] = count;

    public static int GetMaxFrames(this NPC npc) => Main.npcFrameCount[npc.type];

    public static Texture2D GetTexture(this NPC npc) => TextureAssets.Npc[npc.type].Value;

    public static void QuickDraw_Vector2Scale(this NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color lightColor, Rectangle? frameBox = null, Vector2? scale = null, SpriteEffects? effect = null, float exRot = 0, float yOffset = 0f, float xOffset = 0f, Texture2D? texture = null) {
        Texture2D tex = texture ?? npc.GetTexture();
        Rectangle sourceRectangle = frameBox ?? npc.frame;
        spriteBatch.Draw(tex, npc.Center + Vector2.UnitY * yOffset + Vector2.UnitX * xOffset - screenPos + Vector2.UnitY * npc.gfxOffY, sourceRectangle, lightColor,
            npc.rotation + exRot, sourceRectangle.Centered(), scale ?? Vector2.One * npc.scale, effect ?? npc.spriteDirection.ToSpriteEffects(), 0);
    }

    public static void QuickDraw(this NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color lightColor, Rectangle? frameBox = null, float scale = 1f, SpriteEffects? effect = null, float exRot = 0, float yOffset = 0f, float xOffset = 0f, Texture2D? texture = null, Vector2? origin = null,
         Vector2? position = null, Vector2? scaleVector2 = null, float? rotation = null) {
        Texture2D tex = texture ?? npc.GetTexture();
        Rectangle sourceRectangle = frameBox ?? npc.frame;
        origin ??= sourceRectangle.Centered();
        position ??= npc.Center;
        scaleVector2 ??= Vector2.One;
        rotation ??= npc.rotation + exRot;
        spriteBatch.Draw(tex, position.Value + Vector2.UnitY * yOffset + Vector2.UnitX * xOffset - screenPos + Vector2.UnitY * npc.gfxOffY, sourceRectangle, lightColor,
            rotation.Value, origin.Value, npc.scale * scale * scaleVector2.Value, effect ?? npc.spriteDirection.ToSpriteEffects(), 0);
    }

    public static DrawData QuickDrawAsDrawData(this NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color lightColor, Rectangle? frameBox = null, float scale = 1f, SpriteEffects? effect = null, float exRot = 0, float yOffset = 0f, float xOffset = 0f, Texture2D? texture = null) {
        Texture2D tex = texture ?? npc.GetTexture();
        Rectangle sourceRectangle = frameBox ?? npc.frame;
        return new DrawData(tex, npc.Center + Vector2.UnitY * yOffset + Vector2.UnitX * xOffset - screenPos + Vector2.UnitY * npc.gfxOffY, sourceRectangle, lightColor,
            npc.rotation + exRot, sourceRectangle.Centered(), npc.scale * scale, effect ?? npc.spriteDirection.ToSpriteEffects(), 0);
    }
}
