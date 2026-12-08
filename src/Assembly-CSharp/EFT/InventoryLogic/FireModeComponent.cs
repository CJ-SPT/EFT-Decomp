// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D70")]
public class FireModeComponent : ItemComponent
{
    [Token(Token = "0x2002D71")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400F4E2")]
        [FieldOffset(Offset = "0x10")]
        public Weapon.EFireMode fireMode;

        [Token(Token = "0x6011917")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011917 token=0x6011917 RVA=0x6C2000");
        }

        [Token(Token = "0x6011918")]
        [Address(RVA = "0x106ABA0", Offset = "0x10695A0", VA = "0x18106ABA0")]
        internal bool _003CSetFireMode_003Eb__0(Weapon.EFireMode mode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011918 token=0x6011918 RVA=0x106ABA0");
        }
    }

    [Token(Token = "0x400F4DF")]
    [FieldOffset(Offset = "0x18")]
    private readonly IFireModeComponentTemplate _template;

    [NonSerialized]
    [Token(Token = "0x400F4E0")]
    [FieldOffset(Offset = "0x20")]
    public BindableEvent OnChanged;

    [Token(Token = "0x400F4E1")]
    [FieldOffset(Offset = "0x28")]
    [Diffable]
    public Weapon.EFireMode FireMode;

    [Token(Token = "0x17002B5A")]
    public Weapon.EFireMode[] AvailableEFireModes
    {
        [Token(Token = "0x6011911")]
        [Address(RVA = "0x106A4D0", Offset = "0x1068ED0", VA = "0x18106A4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011911 token=0x6011911 RVA=0x106A4D0"); }
    }

    [Token(Token = "0x17002B5B")]
    public int BurstShotsCount
    {
        [Token(Token = "0x6011912")]
        [Address(RVA = "0x106A520", Offset = "0x1068F20", VA = "0x18106A520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011912 token=0x6011912 RVA=0x106A520"); }
    }

    [Token(Token = "0x6011913")]
    [Address(RVA = "0x106A570", Offset = "0x1068F70", VA = "0x18106A570")]
    public void SetFireMode(Weapon.EFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011913 token=0x6011913 RVA=0x106A570");
    }

    [Token(Token = "0x6011914")]
    [Address(RVA = "0x106A7A0", Offset = "0x10691A0", VA = "0x18106A7A0")]
    public FireModeComponent(Item item, IFireModeComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011914 token=0x6011914 RVA=0x106A7A0");
    }

    [Token(Token = "0x6011915")]
    [Address(RVA = "0x106A930", Offset = "0x1069330", VA = "0x18106A930")]
    public Weapon.EFireMode GetNextFireMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011915 token=0x6011915 RVA=0x106A930");
    }

    [Token(Token = "0x6011916")]
    [Address(RVA = "0x106A9D0", Offset = "0x10693D0", VA = "0x18106A9D0")]
    public Weapon.EFireMode GetForceAutoFireMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011916 token=0x6011916 RVA=0x106A9D0");
    }
}
