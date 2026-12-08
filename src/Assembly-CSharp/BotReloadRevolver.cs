// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x200037F")]
public sealed class BotReloadRevolver : BotReload
{
    [Token(Token = "0x2000380")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400124B")]
        [FieldOffset(Offset = "0x10")]
        public string templateId;

        [Token(Token = "0x400124C")]
        [FieldOffset(Offset = "0x18")]
        public Func<Item, bool> _003C_003E9__0;

        [Token(Token = "0x60016FC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FC token=0x60016FC RVA=0x6C2000");
        }

        [Token(Token = "0x60016FD")]
        [Address(RVA = "0xD990F0", Offset = "0xD97AF0", VA = "0x180D990F0")]
        internal bool _003CAddAmmoToPocketsSingleAmmoStack_003Eb__0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FD token=0x60016FD RVA=0xD990F0");
        }
    }

    [Token(Token = "0x2000381")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400124D")]
        [FieldOffset(Offset = "0x10")]
        public BotReloadRevolver _003C_003E4__this;

        [Token(Token = "0x400124E")]
        [FieldOffset(Offset = "0x18")]
        public Magazine currentMagazine;

        [Token(Token = "0x60016FE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FE token=0x60016FE RVA=0x6C2000");
        }

        [Token(Token = "0x60016FF")]
        [Address(RVA = "0xD972F0", Offset = "0xD95CF0", VA = "0x180D972F0")]
        internal bool _003CCanReload_003Eb__0(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FF token=0x60016FF RVA=0xD972F0");
        }
    }

    [Token(Token = "0x4001245")]
    [FieldOffset(Offset = "0x50")]
    private int _ammoMaxStackCount;

    [Token(Token = "0x4001246")]
    [FieldOffset(Offset = "0x54")]
    private bool _ammoInited;

    [Token(Token = "0x4001247")]
    [FieldOffset(Offset = "0x58")]
    private Dictionary<ItemAddress, Item> _defaultAmmoInInventory;

    [Token(Token = "0x4001248")]
    [FieldOffset(Offset = "0x60")]
    private Dictionary<ItemAddress, Item> _searchCache;

    [Token(Token = "0x4001249")]
    private const float TRY_RELOAD_PERIOD = 1.3f;

    [Token(Token = "0x400124A")]
    [FieldOffset(Offset = "0x68")]
    private float _prevTryReloadTime;

    [Token(Token = "0x60016F6")]
    [Address(RVA = "0xD97C70", Offset = "0xD96670", VA = "0x180D97C70")]
    public BotReloadRevolver(BotOwner owner, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F6 token=0x60016F6 RVA=0xD97C70");
    }

    [Token(Token = "0x60016F7")]
    [Address(RVA = "0xD97E00", Offset = "0xD96800", VA = "0x180D97E00")]
    private void TryInitAmmo(Magazine foundMag, List<Ammo> ammoList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F7 token=0x60016F7 RVA=0xD97E00");
    }

    [Token(Token = "0x60016F8")]
    [Address(RVA = "0xD98170", Offset = "0xD96B70", VA = "0x180D98170", Slot = "5")]
    public override bool CanReload(bool withCheckByPeriod, out Magazine foundMag, out List<Ammo> ammoForInternalReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F8 token=0x60016F8 RVA=0xD98170");
    }

    [Token(Token = "0x60016F9")]
    [Address(RVA = "0xD986D0", Offset = "0xD970D0", VA = "0x180D986D0", Slot = "9")]
    protected override void AddAmmoToPockets(string templateId, int targetCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F9 token=0x60016F9 RVA=0xD986D0");
    }

    [Token(Token = "0x60016FA")]
    [Address(RVA = "0xD986F0", Offset = "0xD970F0", VA = "0x180D986F0", Slot = "10")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FA token=0x60016FA RVA=0xD986F0");
    }

    [Token(Token = "0x60016FB")]
    [Address(RVA = "0xD98860", Offset = "0xD97260", VA = "0x180D98860")]
    private void AddAmmoToPocketsSingleAmmoStack(string templateId, int targetCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FB token=0x60016FB RVA=0xD98860");
    }
}
