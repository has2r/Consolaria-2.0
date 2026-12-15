using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Vanity.Developer;

sealed class DevEquipSlotLoader : ILoadable {
    public static int Has2rShadesSlot { get; private set; } = -1;
    public static int Has2rMaskSlot { get; private set; } = -1;
    public static int Has2rJacketSlot { get; private set; } = -1;
    public static int Has2rPantsSlot { get; private set; } = -1;

    public static int PeegeOnHoodSlot { get; private set; } = -1;
    public static int PeegeOnChestguardSlot { get; private set; } = -1;
    public static int PeegeOnGreavesSlot { get; private set; } = -1;
    public static int PeegeOnCapeSlot { get; private set; } = -1;

    public static int SerorkHelmetSlot { get; private set; } = -1;
    public static int SerorkMaskSlot { get; private set; } = -1;
    public static int SerorkBreasplateSlot { get; private set; } = -1;
    public static int SerorkGreavesSlot { get; private set; } = -1;

    void ILoadable.Load(Mod mod) {
        Has2rShadesSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(Has2rShades)}_Head", EquipType.Head, name: nameof(Has2rShades));
        Has2rMaskSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(Has2rMask)}_Head", EquipType.Head, name: nameof(Has2rMask));
        Has2rJacketSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(Has2rJacket)}_Body", EquipType.Body, name: nameof(Has2rJacket));
        Has2rPantsSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(Has2rPants)}_Legs", EquipType.Legs, name: nameof(Has2rPants));

        PeegeOnHoodSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(PeegeonHood)}_Head", EquipType.Head, name: nameof(PeegeonHood));
        PeegeOnChestguardSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(PeegeonChestguard)}_Body", EquipType.Body, name: nameof(PeegeonChestguard));
        PeegeOnGreavesSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(PeegeonGreaves)}_Legs", EquipType.Legs, name: nameof(PeegeonGreaves));
        PeegeOnCapeSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(PeegeonCape)}_Back", EquipType.Back, name: nameof(PeegeonCape));

        SerorkHelmetSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkHelmet)}_Head", EquipType.Head, name: nameof(SerorkHelmet));
        SerorkMaskSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkMask)}_Head", EquipType.Head, name: nameof(SerorkMask));
        SerorkBreasplateSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkBreastplate)}_Body", EquipType.Body, name: nameof(SerorkBreastplate));
        SerorkGreavesSlot = EquipLoader.AddEquipTexture(Consolaria.Instance, $"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkGreaves)}_Legs", EquipType.Legs, name: nameof(SerorkGreaves));

        On_Player.GetHairSettings += On_Player_GetHairSettings;
    }

    private void On_Player_GetHairSettings(On_Player.orig_GetHairSettings orig, Player self, out bool fullHair, out bool hatHair, out bool hideHair, out bool backHairDraw, out bool drawsBackHairWithoutHeadgear) {
        orig(self, out fullHair, out hatHair, out hideHair, out backHairDraw, out drawsBackHairWithoutHeadgear);

        if (self.head == Has2rMaskSlot || self.head == Has2rShadesSlot) {
            fullHair = true;
        }
        if (self.head == SerorkMaskSlot) {
            fullHair = true;
        }
    }

    void ILoadable.Unload() { }
}
