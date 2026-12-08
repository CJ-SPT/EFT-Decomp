// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200319A")]
public sealed class ThrowOperation : PossibleDestroyOperation<ThrowResult>, IOneItemOperation, IInventoryOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200319B")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x401017A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401017B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401017C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ThrowOperation _003C_003E4__this;

        [Token(Token = "0x401017D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012D7F")]
        [Address(RVA = "0x11A8A90", Offset = "0x11A7490", VA = "0x1811A8A90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D7F token=0x6012D7F RVA=0x11A8A90");
        }

        [Token(Token = "0x6012D80")]
        [Address(RVA = "0x11A8E10", Offset = "0x11A7810", VA = "0x1811A8E10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D80 token=0x6012D80 RVA=0x11A8E10");
        }
    }

    [Token(Token = "0x4010176")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly bool _downDirection;

    [Token(Token = "0x4010177")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly IPlayer _player;

    [Token(Token = "0x4010178")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly Item Item__BackingField;

    [Token(Token = "0x4010179")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x17003082")]
    public override Item Item
    {
        [Token(Token = "0x6012D73")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D73 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
    }

    [Token(Token = "0x17003083")]
    protected override ItemAddress From
    {
        [Token(Token = "0x6012D74")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D74 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17003084")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012D75")]
        [Address(RVA = "0x1196670", Offset = "0x1195070", VA = "0x181196670", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D75 token=0x6012D75 RVA=0x1196670"); }
    }

    [Token(Token = "0x17003085")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012D76")]
        [Address(RVA = "0x1196690", Offset = "0x1195090", VA = "0x181196690", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D76 token=0x6012D76 RVA=0x1196690"); }
    }

    [Token(Token = "0x17003086")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012D77")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06012D77 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17003087")]
    protected override bool DestroysMainItem
    {
        [Token(Token = "0x6012D78")]
        [Address(RVA = "0x11A7FE0", Offset = "0x11A69E0", VA = "0x1811A7FE0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D78 token=0x6012D78 RVA=0x11A7FE0"); }
    }

    [Token(Token = "0x6012D79")]
    [Address(RVA = "0x11A8290", Offset = "0x11A6C90", VA = "0x1811A8290")]
    internal ThrowOperation(
        ushort id,
        ItemController controller,
        ThrowResult throwResult,
        [CanBeNull] IEnumerable<ItemsCount> destroyedItems,
        IPlayer player,
        bool downDirection = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D79 token=0x6012D79 RVA=0x11A8290");
    }

    [Token(Token = "0x6012D7A")]
    [Address(RVA = "0x11A8480", Offset = "0x11A6E80", VA = "0x1811A8480", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__17))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D7A token=0x6012D7A RVA=0x11A8480");
    }

    [Token(Token = "0x6012D7B")]
    [Address(RVA = "0x11A8600", Offset = "0x11A7000", VA = "0x1811A8600", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D7B token=0x6012D7B RVA=0x11A8600");
    }

    [Token(Token = "0x6012D7C")]
    [Address(RVA = "0x11A8780", Offset = "0x11A7180", VA = "0x1811A8780", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D7C token=0x6012D7C RVA=0x11A8780");
    }

    [Token(Token = "0x6012D7D")]
    [Address(RVA = "0x11A8810", Offset = "0x11A7210", VA = "0x1811A8810", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D7D token=0x6012D7D RVA=0x11A8810");
    }

    [Token(Token = "0x6012D7E")]
    [Address(RVA = "0x11A8A40", Offset = "0x11A7440", VA = "0x1811A8A40", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D7E token=0x6012D7E RVA=0x11A8A40");
    }
}
