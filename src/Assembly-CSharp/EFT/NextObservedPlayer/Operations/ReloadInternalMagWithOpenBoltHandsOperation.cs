// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B5A")]
public class ReloadInternalMagWithOpenBoltHandsOperation
    : BaseHandsOperation<(ReloadInternalMagWithOpenBoltMessage, Firearms), IHandsOperationResult>
{
    [Token(Token = "0x2002B5B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400EFB3")]
        [FieldOffset(Offset = "0x10")]
        public Firearms firearms;

        [Token(Token = "0x400EFB4")]
        [FieldOffset(Offset = "0x18")]
        public Ammo ammoToLoad;

        [Token(Token = "0x400EFB5")]
        [FieldOffset(Offset = "0x20")]
        public ReloadInternalMagWithOpenBoltHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EFB6")]
        [FieldOffset(Offset = "0x28")]
        public ReloadInternalMagWithOpenBoltMessage commandMessage;

        [Token(Token = "0x400EFB7")]
        [FieldOffset(Offset = "0x30")]
        public SafeTaskCompleteSource complete;

        [Token(Token = "0x6010F94")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F94 token=0x6010F94 RVA=0x6C2000");
        }

        [Token(Token = "0x6010F95")]
        [Address(RVA = "0xFEF360", Offset = "0xFEDD60", VA = "0x180FEF360")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F95 token=0x6010F95 RVA=0xFEF360");
        }

        [Token(Token = "0x6010F96")]
        [Address(RVA = "0xFEF390", Offset = "0xFEDD90", VA = "0x180FEF390")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F96 token=0x6010F96 RVA=0xFEF390");
        }

        [Token(Token = "0x6010F97")]
        [Address(RVA = "0xFEF3D0", Offset = "0xFEDDD0", VA = "0x180FEF3D0")]
        internal void _003CStart_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F97 token=0x6010F97 RVA=0xFEF3D0");
        }

        [Token(Token = "0x6010F98")]
        [Address(RVA = "0xFEF460", Offset = "0xFEDE60", VA = "0x180FEF460")]
        internal void _003CStart_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F98 token=0x6010F98 RVA=0xFEF460");
        }
    }

    [Token(Token = "0x400EFB0")]
    [FieldOffset(Offset = "0x20")]
    private int _magFreeSpace;

    [Token(Token = "0x400EFB1")]
    [FieldOffset(Offset = "0x24")]
    private int _availableAmmo;

    [Token(Token = "0x400EFB2")]
    [FieldOffset(Offset = "0x28")]
    private bool _reloadAborted;

    [Token(Token = "0x6010F8F")]
    [Address(RVA = "0xFEE7F0", Offset = "0xFED1F0", VA = "0x180FEE7F0")]
    public static ReloadInternalMagWithOpenBoltHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F8F token=0x6010F8F RVA=0xFEE7F0");
    }

    [Token(Token = "0x6010F90")]
    [Address(RVA = "0xFEE8D0", Offset = "0xFED2D0", VA = "0x180FEE8D0", Slot = "12")]
    public override IHandsOperationResult Start((ReloadInternalMagWithOpenBoltMessage, Firearms) input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F90 token=0x6010F90 RVA=0xFEE8D0");
    }

    [Token(Token = "0x6010F91")]
    [Address(RVA = "0xFEF210", Offset = "0xFEDC10", VA = "0x180FEF210", Slot = "17")]
    public override void CheckAbort(CommandMessageType messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F91 token=0x6010F91 RVA=0xFEF210");
    }

    [Token(Token = "0x6010F92")]
    [Address(RVA = "0xFEF220", Offset = "0xFEDC20", VA = "0x180FEF220", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F92 token=0x6010F92 RVA=0xFEF220");
    }

    [Token(Token = "0x6010F93")]
    [Address(RVA = "0xFEF2B0", Offset = "0xFEDCB0", VA = "0x180FEF2B0")]
    public ReloadInternalMagWithOpenBoltHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F93 token=0x6010F93 RVA=0xFEF2B0");
    }
}
