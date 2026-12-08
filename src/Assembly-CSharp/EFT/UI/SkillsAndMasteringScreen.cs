// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B38")]
public class SkillsAndMasteringScreen : UIElement
{
    [Token(Token = "0x2003B39")]
    public sealed class SkillsAndMasteringTabController : UIElementTabController<SkillsAndMasteringScreen>
    {
        [Token(Token = "0x40131B6")]
        [FieldOffset(Offset = "0x18")]
        private readonly Profile _profile;

        [Token(Token = "0x40131B7")]
        [FieldOffset(Offset = "0x20")]
        private readonly IEftSession _session;

        [Token(Token = "0x40131B8")]
        [FieldOffset(Offset = "0x28")]
        private readonly InventoryController _inventoryController;

        [Token(Token = "0x40131B9")]
        [FieldOffset(Offset = "0x30")]
        private readonly IHealthController _healthController;

        [Token(Token = "0x6016894")]
        [Address(RVA = "0x167E640", Offset = "0x167D040", VA = "0x18167E640")]
        public SkillsAndMasteringTabController(
            SkillsAndMasteringScreen skillsTab,
            Profile profile,
            IEftSession session,
            InventoryController inventoryController,
            IHealthController healthController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016894 token=0x6016894 RVA=0x167E640");
        }

        [Token(Token = "0x6016895")]
        [Address(RVA = "0x167E830", Offset = "0x167D230", VA = "0x18167E830", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016895 token=0x6016895 RVA=0x167E830");
        }
    }

    [Token(Token = "0x2003B3A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40131BA")]
        [FieldOffset(Offset = "0x10")]
        public Profile profile;

        [Token(Token = "0x40131BB")]
        [FieldOffset(Offset = "0x18")]
        public IHealthController healthController;

        [Token(Token = "0x40131BC")]
        [FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x40131BD")]
        [FieldOffset(Offset = "0x28")]
        public IEftSession session;

        [Token(Token = "0x40131BE")]
        [FieldOffset(Offset = "0x30")]
        public SkillsAndMasteringScreen _003C_003E4__this;

        [Token(Token = "0x6016896")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016896 token=0x6016896 RVA=0x6C2000");
        }

        [Token(Token = "0x6016897")]
        [Address(RVA = "0x167E870", Offset = "0x167D270", VA = "0x18167E870")]
        internal void _003CShow_003Eb__0(SkillsScreen x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016897 token=0x6016897 RVA=0x167E870");
        }

        [Token(Token = "0x6016898")]
        [Address(RVA = "0x167E8A0", Offset = "0x167D2A0", VA = "0x18167E8A0")]
        internal void _003CShow_003Eb__1(MasteringScreen x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016898 token=0x6016898 RVA=0x167E8A0");
        }

        [Token(Token = "0x6016899")]
        [Address(RVA = "0x167E8D0", Offset = "0x167D2D0", VA = "0x18167E8D0")]
        internal void _003CShow_003Eb__2(SeasonalPerksList x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016899 token=0x6016899 RVA=0x167E8D0");
        }

        [Token(Token = "0x601689A")]
        [Address(RVA = "0x167E900", Offset = "0x167D300", VA = "0x18167E900")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601689A token=0x601689A RVA=0x167E900");
        }
    }

    [Token(Token = "0x40131AE")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PlayerExperiencePanel _playerExperiencePanel;

    [Token(Token = "0x40131AF")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SkillsScreen _skillsScreen;

    [Token(Token = "0x40131B0")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private MasteringScreen _masteringScreen;

    [Token(Token = "0x40131B1")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SeasonalPerksList _seasonalPerksList;

    [Token(Token = "0x40131B2")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Tab _skillsTab;

    [Token(Token = "0x40131B3")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Tab _masteringTab;

    [Token(Token = "0x40131B4")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Tab _seasonalPerksTab;

    [Token(Token = "0x40131B5")]
    [FieldOffset(Offset = "0xA8")]
    private TabGroup _skillMasterTabGroup;

    [Token(Token = "0x6016891")]
    [Address(RVA = "0x167D6D0", Offset = "0x167C0D0", VA = "0x18167D6D0")]
    private void Show(Profile profile, IEftSession session, InventoryController inventoryController, IHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016891 token=0x6016891 RVA=0x167D6D0");
    }

    [Token(Token = "0x6016892")]
    [Address(RVA = "0x167E0B0", Offset = "0x167CAB0", VA = "0x18167E0B0")]
    private TabGroup CreateTabGroup(bool isSeasonal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016892 token=0x6016892 RVA=0x167E0B0");
    }

    [Token(Token = "0x6016893")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SkillsAndMasteringScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016893 token=0x6016893 RVA=0xBD6320");
    }
}
