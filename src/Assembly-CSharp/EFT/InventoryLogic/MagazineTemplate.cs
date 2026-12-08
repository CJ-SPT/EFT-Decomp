// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002ED9")]
public class MagazineTemplate : GearModTemplate
{
    [Token(Token = "0x2002EDA")]
    public struct VisibleRange
    {
        [Token(Token = "0x400F89F")]
        [FieldOffset(Offset = "0x0")]
        public int Start;

        [Token(Token = "0x400F8A0")]
        [FieldOffset(Offset = "0x4")]
        public int End;

        [Token(Token = "0x6011FE8")]
        [Address(RVA = "0x10E15D0", Offset = "0x10DFFD0", VA = "0x1810E15D0")]
        public bool Contains(int stackableItemStackObjectsCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE8 token=0x6011FE8 RVA=0x10E15D0");
        }
    }

    [Token(Token = "0x400F892")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static float MaxMalfunctionChance__BackingField;

    [Token(Token = "0x400F893")]
    [FieldOffset(Offset = "0x1A0")]
    public int magAnimationIndex;

    [Token(Token = "0x400F894")]
    [FieldOffset(Offset = "0x1A8")]
    public StackSlot[] Cartridges;

    [Token(Token = "0x400F895")]
    [FieldOffset(Offset = "0x1B0")]
    public float LoadUnloadModifier;

    [Token(Token = "0x400F896")]
    [FieldOffset(Offset = "0x1B4")]
    public float CheckTimeModifier;

    [Token(Token = "0x400F897")]
    [FieldOffset(Offset = "0x1B8")]
    public int CheckOverride;

    [Token(Token = "0x400F898")]
    [FieldOffset(Offset = "0x1BC")]
    public Weapon.EReloadMode ReloadMagType;

    [Token(Token = "0x400F899")]
    [FieldOffset(Offset = "0x1C0")]
    public string VisibleAmmoRangesString;

    [Token(Token = "0x400F89A")]
    [FieldOffset(Offset = "0x1C8")]
    public float MalfunctionChance;

    [Token(Token = "0x400F89B")]
    [FieldOffset(Offset = "0x1CC")]
    public bool MagazineWithBelt;

    [Token(Token = "0x400F89C")]
    [FieldOffset(Offset = "0x1D0")]
    public int BeltMagazineRefreshCount;

    [Token(Token = "0x400F89D")]
    [FieldOffset(Offset = "0x1D4")]
    public bool IsMagazineForStationaryWeapon;

    [Token(Token = "0x400F89E")]
    [FieldOffset(Offset = "0x1D8")]
    private List<VisibleRange> _visibleAmmoRanges;

    [Token(Token = "0x17002D70")]
    public static float MaxMalfunctionChance
    {
        [Token(Token = "0x6011FE2")]
        [Address(RVA = "0x10E1000", Offset = "0x10DFA00", VA = "0x1810E1000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE2 token=0x6011FE2 RVA=0x10E1000"); }
        [Token(Token = "0x6011FE3")]
        [Address(RVA = "0x10E1040", Offset = "0x10DFA40", VA = "0x1810E1040")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE3 token=0x6011FE3 RVA=0x10E1040"); }
    }

    [Token(Token = "0x17002D71")]
    public List<VisibleRange> VisibleAmmoRanges
    {
        [Token(Token = "0x6011FE4")]
        [Address(RVA = "0x10E1090", Offset = "0x10DFA90", VA = "0x1810E1090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE4 token=0x6011FE4 RVA=0x10E1090"); }
    }

    [Token(Token = "0x6011FE5")]
    [Address(RVA = "0x10E11F0", Offset = "0x10DFBF0", VA = "0x1810E11F0", Slot = "10")]
    public override void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE5 token=0x6011FE5 RVA=0x10E11F0");
    }

    [Token(Token = "0x6011FE6")]
    [Address(RVA = "0x10E12F0", Offset = "0x10DFCF0", VA = "0x1810E12F0")]
    private static List<VisibleRange> ParseVisibleRangesString(string visibleAmmoRangesString, List<VisibleRange> defaultVisibleRanges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE6 token=0x6011FE6 RVA=0x10E12F0");
    }

    [Token(Token = "0x6011FE7")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public MagazineTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE7 token=0x6011FE7 RVA=0x1099E60");
    }
}
