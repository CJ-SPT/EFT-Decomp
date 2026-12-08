// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer.Operations;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A64")]
public class ReloadCylinderMagazineHandsOperation
    : BaseHandsOperation<(ReloadCylinderMagazineCommandMessage, Firearms, ObservedPlayerHandsController), IHandsOperationResult>
{
    [Token(Token = "0x2002A65")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400E97A")]
        [FieldOffset(Offset = "0x10")]
        public ReloadCylinderMagazineHandsOperation _003C_003E4__this;

        [Token(Token = "0x400E97B")]
        [FieldOffset(Offset = "0x18")]
        public ReloadCylinderMagazineCommandMessage commandMessage;

        [Token(Token = "0x400E97C")]
        [FieldOffset(Offset = "0x20")]
        public Firearms firearms;

        [Token(Token = "0x400E97D")]
        [FieldOffset(Offset = "0x28")]
        public Ammo ammoForLoad;

        [Token(Token = "0x400E97E")]
        [FieldOffset(Offset = "0x30")]
        public ObservedPlayerHandsController handsController;

        [Token(Token = "0x400E97F")]
        [FieldOffset(Offset = "0x38")]
        public SafeTaskCompleteSource complete;

        [Token(Token = "0x60108B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B4 token=0x60108B4 RVA=0x6C2000");
        }

        [Token(Token = "0x60108B5")]
        [Address(RVA = "0xF4EAB0", Offset = "0xF4D4B0", VA = "0x180F4EAB0")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B5 token=0x60108B5 RVA=0xF4EAB0");
        }

        [Token(Token = "0x60108B6")]
        [Address(RVA = "0xF4EBB0", Offset = "0xF4D5B0", VA = "0x180F4EBB0")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B6 token=0x60108B6 RVA=0xF4EBB0");
        }

        [Token(Token = "0x60108B7")]
        [Address(RVA = "0xF4ECD0", Offset = "0xF4D6D0", VA = "0x180F4ECD0")]
        internal void _003CStart_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B7 token=0x60108B7 RVA=0xF4ECD0");
        }

        [Token(Token = "0x60108B8")]
        [Address(RVA = "0xF4ED50", Offset = "0xF4D750", VA = "0x180F4ED50")]
        internal void _003CStart_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B8 token=0x60108B8 RVA=0xF4ED50");
        }

        [Token(Token = "0x60108B9")]
        [Address(RVA = "0xF4EFB0", Offset = "0xF4D9B0", VA = "0x180F4EFB0")]
        internal void _003CStart_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B9 token=0x60108B9 RVA=0xF4EFB0");
        }
    }

    [Token(Token = "0x400E977")]
    [FieldOffset(Offset = "0x20")]
    private int _indexOfShellForRemove;

    [Token(Token = "0x400E978")]
    [FieldOffset(Offset = "0x24")]
    private int _indexOfFreeCamora;

    [Token(Token = "0x400E979")]
    [FieldOffset(Offset = "0x28")]
    private bool _reloadAborted;

    [Token(Token = "0x1700280C")]
    public override bool CanFastForward
    {
        [Token(Token = "0x60108AD")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x060108AD nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60108AC")]
    [Address(RVA = "0xF4DB20", Offset = "0xF4C520", VA = "0x180F4DB20")]
    public static ReloadCylinderMagazineHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108AC token=0x60108AC RVA=0xF4DB20");
    }

    [Token(Token = "0x60108AE")]
    [Address(RVA = "0xF4DC00", Offset = "0xF4C600", VA = "0x180F4DC00", Slot = "12")]
    public override IHandsOperationResult Start((ReloadCylinderMagazineCommandMessage, Firearms, ObservedPlayerHandsController) input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108AE token=0x60108AE RVA=0xF4DC00");
    }

    [Token(Token = "0x60108AF")]
    [Address(RVA = "0xF4E920", Offset = "0xF4D320", VA = "0x180F4E920", Slot = "17")]
    public override void CheckAbort(CommandMessageType messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108AF token=0x60108AF RVA=0xF4E920");
    }

    [Token(Token = "0x60108B0")]
    [Address(RVA = "0xF4E930", Offset = "0xF4D330", VA = "0x180F4E930")]
    private void RemoveAllShells(Firearms firearms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B0 token=0x60108B0 RVA=0xF4E930");
    }

    [Token(Token = "0x60108B1")]
    [Address(RVA = "0xF4E9D0", Offset = "0xF4D3D0", VA = "0x180F4E9D0")]
    private void RemoveAllAmmo(Firearms firearms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B1 token=0x60108B1 RVA=0xF4E9D0");
    }

    [Token(Token = "0x60108B2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B2 token=0x60108B2 RVA=0x6C2000");
    }

    [Token(Token = "0x60108B3")]
    [Address(RVA = "0xF4E9F0", Offset = "0xF4D3F0", VA = "0x180F4E9F0")]
    public ReloadCylinderMagazineHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108B3 token=0x60108B3 RVA=0xF4E9F0");
    }
}
