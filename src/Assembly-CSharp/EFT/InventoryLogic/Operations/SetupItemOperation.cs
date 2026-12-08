// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200318F")]
public sealed class SetupItemOperation
    : AbstractAsyncOperation<DiscardResult>,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003190")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x401014A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401014B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401014C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SetupItemOperation _003C_003E4__this;

        [Token(Token = "0x401014D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012D4B")]
        [Address(RVA = "0x11A4570", Offset = "0x11A2F70", VA = "0x1811A4570", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D4B token=0x6012D4B RVA=0x11A4570");
        }

        [Token(Token = "0x6012D4C")]
        [Address(RVA = "0x11A48C0", Offset = "0x11A32C0", VA = "0x1811A48C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D4C token=0x6012D4C RVA=0x11A48C0");
        }
    }

    [Token(Token = "0x4010142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly Item Item;

    [Token(Token = "0x4010143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly Vector3 _position;

    [Token(Token = "0x4010144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private readonly Quaternion _rotation;

    [Token(Token = "0x4010145")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly string _zoneId;

    [Token(Token = "0x4010146")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly float _setupTime;

    [Token(Token = "0x4010147")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly ItemAddress _from;

    [Token(Token = "0x4010148")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly IPlayer _player;

    [Token(Token = "0x4010149")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private IEnumerator _timer;

    [Token(Token = "0x17003073")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012D40")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012D40 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x17003074")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012D41")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012D41 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x17003075")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012D42")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012D42 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6012D43")]
    [Address(RVA = "0x11A33D0", Offset = "0x11A1DD0", VA = "0x1811A33D0")]
    public SetupItemOperation(
        ushort id,
        ItemController controller,
        DiscardResult discardResult,
        string zoneId,
        Vector3 position,
        Quaternion rotation,
        IPlayer player,
        float setupTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D43 token=0x6012D43 RVA=0x11A33D0");
    }

    [Token(Token = "0x6012D44")]
    [Address(RVA = "0x11A3610", Offset = "0x11A2010", VA = "0x1811A3610", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__15))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D44 token=0x6012D44 RVA=0x11A3610");
    }

    [Token(Token = "0x6012D45")]
    [Address(RVA = "0x11A3790", Offset = "0x11A2190", VA = "0x1811A3790", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D45 token=0x6012D45 RVA=0x11A3790");
    }

    [Token(Token = "0x6012D46")]
    [Address(RVA = "0x11A39B0", Offset = "0x11A23B0", VA = "0x1811A39B0")]
    private void LootItemDestroyedHandler(IKillable killable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D46 token=0x6012D46 RVA=0x11A39B0");
    }

    [Token(Token = "0x6012D47")]
    [Address(RVA = "0x11A3D20", Offset = "0x11A2720", VA = "0x1811A3D20", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D47 token=0x6012D47 RVA=0x11A3D20");
    }

    [Token(Token = "0x6012D48")]
    [Address(RVA = "0x11A3FE0", Offset = "0x11A29E0", VA = "0x1811A3FE0", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D48 token=0x6012D48 RVA=0x11A3FE0");
    }

    [Token(Token = "0x6012D49")]
    [Address(RVA = "0x11A4340", Offset = "0x11A2D40", VA = "0x1811A4340", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D49 token=0x6012D49 RVA=0x11A4340");
    }

    [Token(Token = "0x6012D4A")]
    [Address(RVA = "0x11A4390", Offset = "0x11A2D90", VA = "0x1811A4390")]
    [CompilerGenerated]
    private void _003CDispose_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D4A token=0x6012D4A RVA=0x11A4390");
    }
}
