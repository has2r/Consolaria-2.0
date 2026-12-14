using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.UI;

namespace Consolaria.Common;

public class UIImage_OcramCrown : UIElement {
    private Asset<Texture2D> _texture, _texture2;
    public float ImageScale = 1f;
    public float Rotation;
    public bool ScaleToFit;
    public bool AllowResizingDimensions = true;
    public Color Color = Color.White;
    public Vector2 NormalizedOrigin = Vector2.Zero;
    public bool RemoveFloatingPointsFromDrawPosition;
    private Texture2D _nonReloadingTexture, _nonReloadingTexture2;

    public UIImage_OcramCrown(Asset<Texture2D> texture, Asset<Texture2D> texture2) {
        SetImage(texture, texture2);
    }

    public UIImage_OcramCrown(Texture2D nonReloadingTexture, Texture2D nonReloadingTexture2) {
        SetImage(nonReloadingTexture, nonReloadingTexture2);
    }

    public void SetImage(Asset<Texture2D> texture, Asset<Texture2D> texture2) {
        _texture = texture;
        _texture2 = texture2;
        _nonReloadingTexture = null;
        _nonReloadingTexture2 = null;
        if (AllowResizingDimensions) {
            Width.Set(_texture.Width(), 0f);
            Height.Set(_texture.Height(), 0f);
        }
    }

    public void SetImage(Texture2D nonReloadingTexture, Texture2D nonReloadingTexture2) {
        _texture = null;
        _texture2 = null;
        _nonReloadingTexture = nonReloadingTexture;
        _nonReloadingTexture2 = nonReloadingTexture2;
        if (AllowResizingDimensions) {
            Width.Set(_nonReloadingTexture.Width, 0f);
            Height.Set(_nonReloadingTexture.Height, 0f);
        }
    }

    private Vector2 _mouseVelocity;

    public override void Update(GameTime gameTime) {
        
    }

    protected override void DrawSelf(SpriteBatch spriteBatch) {
        CalculatedStyle dimensions = GetDimensions();
        Texture2D texture2D = null;
        if (_texture != null)
            texture2D = _texture.Value;

        if (_nonReloadingTexture != null)
            texture2D = _nonReloadingTexture;

        Texture2D texture2D2 = null;
        if (_texture2 != null)
            texture2D2 = _texture2.Value;

        if (_nonReloadingTexture2 != null)
            texture2D2 = _nonReloadingTexture2;

        //ShaderLoader.DistortShader.SetDefault(texture2D.Width * 2, texture2D.Height * 2);
        //ShaderLoader.ApplyEffect(ShaderLoader.DistortShader.Effect, spriteBatch, () => {
        if (ScaleToFit) {
            spriteBatch.Draw(texture2D, dimensions.ToRectangle(), Color);
            return;
        }

        Vector2 vector = texture2D.Size();
        Vector2 vector2 = dimensions.Position() + vector * (1f - ImageScale) / 2f + vector * NormalizedOrigin;
        if (RemoveFloatingPointsFromDrawPosition)
            vector2 = vector2.Floor();

        Vector2 vector_2 = texture2D2.Size();

        spriteBatch.Draw(texture2D, vector2, null, Color/*.MultiplyRGBA(EternalHorror.MainPurpleColor).MultiplyAlpha(1f)*/, Rotation, vector * NormalizedOrigin, ImageScale, SpriteEffects.None, 0f);

        Vector2 mousePosition = Main.MouseScreen + new Vector2(-28f - 8f + 4f, -28f + 8f + 4f);

        float distance = vector2.Distance(mousePosition) / 5f;
        distance = Helper.Clamp01(distance);

        float strength = 2f;

        if (!Main.instance.IsActive || !new Rectangle(0, 0, Main.screenWidth, Main.screenHeight).Contains(Main.MouseScreen.ToPoint())) {
            strength = 0f;
        }

        _mouseVelocity = Vector2.Lerp(_mouseVelocity, vector2.DirectionTo(mousePosition) * strength * distance, 0.5f);

        spriteBatch.Draw(texture2D2, vector2 + new Vector2(29f, 12f) + _mouseVelocity, null, Color/*.MultiplyRGBA(EternalHorror.MainPurpleColor).MultiplyAlpha(1f)*/, Rotation, vector_2 * NormalizedOrigin, ImageScale, SpriteEffects.None, 0f);
        //});
    }
}
