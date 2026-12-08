// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x200037C")]
public class BotReloadOnlyBarrel : BotReload
{
    [Token(Token = "0x200037D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x400123F")]
        [FieldOffset(Offset = "0x10")]
        public BotReloadOnlyBarrel _003C_003E4__this;

        [Token(Token = "0x4001240")]
        [FieldOffset(Offset = "0x18")]
        public Magazine currentMagazine;

        [Token(Token = "0x4001241")]
        [FieldOffset(Offset = "0x20")]
        public Weapon weapon;

        [Token(Token = "0x60016EF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EF token=0x60016EF RVA=0x6C2000");
        }

        [Token(Token = "0x60016F0")]
        [Address(RVA = "0xD972F0", Offset = "0xD95CF0", VA = "0x180D972F0")]
        internal bool _003CCanReload_003Eb__0(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F0 token=0x60016F0 RVA=0xD972F0");
        }

        [Token(Token = "0x60016F1")]
        [Address(RVA = "0xD973C0", Offset = "0xD95DC0", VA = "0x180D973C0")]
        internal bool _003CCanReload_003Eb__1(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F1 token=0x60016F1 RVA=0xD973C0");
        }
    }

    [Token(Token = "0x200037E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x4001242")]
        [FieldOffset(Offset = "0x10")]
        public BotReloadOnlyBarrel _003C_003E4__this;

        [Token(Token = "0x4001243")]
        [FieldOffset(Offset = "0x18")]
        public int stockCount;

        [Token(Token = "0x4001244")]
        [FieldOffset(Offset = "0x20")]
        public MongoID ammoToAdd;

        [Token(Token = "0x60016F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F2 token=0x60016F2 RVA=0x6C2000");
        }

        [Token(Token = "0x60016F3")]
        [Address(RVA = "0xD97490", Offset = "0xD95E90", VA = "0x180D97490")]
        internal void _003CReloadAmmo_003Eb__0(IResult s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F3 token=0x60016F3 RVA=0xD97490");
        }

        [Token(Token = "0x60016F4")]
        [Address(RVA = "0xD97730", Offset = "0xD96130", VA = "0x180D97730")]
        internal void _003CReloadAmmo_003Eb__1(IResult s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F4 token=0x60016F4 RVA=0xD97730");
        }

        [Token(Token = "0x60016F5")]
        [Address(RVA = "0xD979D0", Offset = "0xD963D0", VA = "0x180D979D0")]
        internal void _003CReloadAmmo_003Eb__2(IResult s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F5 token=0x60016F5 RVA=0xD979D0");
        }
    }

    [Token(Token = "0x60016EC")]
    [Address(RVA = "0xD962F0", Offset = "0xD94CF0", VA = "0x180D962F0")]
    public BotReloadOnlyBarrel(BotOwner owner, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EC token=0x60016EC RVA=0xD962F0");
    }

    [Token(Token = "0x60016ED")]
    [Address(RVA = "0xD96360", Offset = "0xD94D60", VA = "0x180D96360", Slot = "5")]
    public override bool CanReload(bool withCheckByPeriod, out Magazine foundMag, out List<Ammo> ammoForInternalReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016ED token=0x60016ED RVA=0xD96360");
    }

    [Token(Token = "0x60016EE")]
    [Address(RVA = "0xD96AA0", Offset = "0xD954A0", VA = "0x180D96AA0", Slot = "8")]
    protected override void ReloadAmmo(List<Ammo> foundAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EE token=0x60016EE RVA=0xD96AA0");
    }
}
