// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x200350E")]
public class InventoryRequirements : ExfiltrationRequirement
{
    [Token(Token = "0x200350F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4010F8B")]
        [FieldOffset(Offset = "0x10")]
        public InventoryRequirements _003C_003E4__this;

        [Token(Token = "0x4010F8C")]
        [FieldOffset(Offset = "0x18")]
        public ExfiltrationPoint point;

        [Token(Token = "0x4010F8D")]
        [FieldOffset(Offset = "0x20")]
        public Player player;

        [Token(Token = "0x4010F8E")]
        [FieldOffset(Offset = "0x28")]
        public Action<AddItemEventArgs> addHandler;

        [Token(Token = "0x4010F8F")]
        [FieldOffset(Offset = "0x30")]
        public Action<RemoveItemEventArgs> removeHandler;

        [Token(Token = "0x6014535")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014535 token=0x6014535 RVA=0x6C2000");
        }

        [Token(Token = "0x6014536")]
        [Address(RVA = "0x135CF10", Offset = "0x135B910", VA = "0x18135CF10")]
        internal void _003CEnter_003Eb__0(AddItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014536 token=0x6014536 RVA=0x135CF10");
        }

        [Token(Token = "0x6014537")]
        [Address(RVA = "0x135D090", Offset = "0x135BA90", VA = "0x18135D090")]
        internal void _003CEnter_003Eb__1(RemoveItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014537 token=0x6014537 RVA=0x135D090");
        }

        [Token(Token = "0x6014538")]
        [Address(RVA = "0x135D210", Offset = "0x135BC10", VA = "0x18135D210")]
        internal void _003CEnter_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014538 token=0x6014538 RVA=0x135D210");
        }
    }

    [Token(Token = "0x4010F8A")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<Player, Action> _presenceUnsubcribes;

    [Token(Token = "0x601452F")]
    [Address(RVA = "0x135C550", Offset = "0x135AF50", VA = "0x18135C550")]
    public bool AddOperationAffectRequirement(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601452F token=0x601452F RVA=0x135C550");
    }

    [Token(Token = "0x6014530")]
    [Address(RVA = "0x135C6B0", Offset = "0x135B0B0", VA = "0x18135C6B0")]
    public bool RemoveOperationAffectRequirement(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014530 token=0x6014530 RVA=0x135C6B0");
    }

    [Token(Token = "0x6014531")]
    [Address(RVA = "0x135C810", Offset = "0x135B210", VA = "0x18135C810", Slot = "11")]
    public override void Enter(Player player, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014531 token=0x6014531 RVA=0x135C810");
    }

    [Token(Token = "0x6014532")]
    [Address(RVA = "0x135CBB0", Offset = "0x135B5B0", VA = "0x18135CBB0", Slot = "12")]
    public override void Exit(Player player, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014532 token=0x6014532 RVA=0x135CBB0");
    }

    [Token(Token = "0x6014533")]
    [Address(RVA = "0x135CC90", Offset = "0x135B690", VA = "0x18135CC90", Slot = "14")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014533 token=0x6014533 RVA=0x135CC90");
    }

    [Token(Token = "0x6014534")]
    [Address(RVA = "0x135CE50", Offset = "0x135B850", VA = "0x18135CE50")]
    public InventoryRequirements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014534 token=0x6014534 RVA=0x135CE50");
    }
}
