// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031AA")]
public sealed class WeaponRechamberOperation : AbstractAsyncOperation<DiscardResult>, IOneItemOperation, IInventoryOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031AB")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x40101B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40101B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40101B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WeaponRechamberOperation _003C_003E4__this;

        [Token(Token = "0x40101B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012DBC")]
        [Address(RVA = "0x11AD2E0", Offset = "0x11ABCE0", VA = "0x1811AD2E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DBC token=0x6012DBC RVA=0x11AD2E0");
        }

        [Token(Token = "0x6012DBD")]
        [Address(RVA = "0x11AD760", Offset = "0x11AC160", VA = "0x1811AD760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DBD token=0x6012DBD RVA=0x11AD760");
        }
    }

    [Token(Token = "0x40101AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly Ammo AmmoInChamber;

    [Token(Token = "0x40101AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly Weapon _weapon;

    [Token(Token = "0x40101AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly ItemAddress _from;

    [Token(Token = "0x40101B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly Item _ammoInMagazine;

    [Token(Token = "0x40101B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CanBeNull]
    private readonly Magazine _magazine;

    [Token(Token = "0x17003091")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012DB4")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB4 token=0x6012DB4 RVA=0x722830"); }
    }

    [Token(Token = "0x17003092")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012DB5")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012DB5 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x17003093")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012DB6")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012DB6 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6012DB7")]
    [Address(RVA = "0x11ACAF0", Offset = "0x11AB4F0", VA = "0x1811ACAF0")]
    internal WeaponRechamberOperation(ushort id, ItemController controller, Weapon weapon, DiscardResult discardResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB7 token=0x6012DB7 RVA=0x11ACAF0");
    }

    [Token(Token = "0x6012DB8")]
    [Address(RVA = "0x11ACE00", Offset = "0x11AB800", VA = "0x1811ACE00", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__12))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB8 token=0x6012DB8 RVA=0x11ACE00");
    }

    [Token(Token = "0x6012DB9")]
    [Address(RVA = "0x11ACF80", Offset = "0x11AB980", VA = "0x1811ACF80", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB9 token=0x6012DB9 RVA=0x11ACF80");
    }

    [Token(Token = "0x6012DBA")]
    [Address(RVA = "0x11AD050", Offset = "0x11ABA50", VA = "0x1811AD050", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DBA token=0x6012DBA RVA=0x11AD050");
    }

    [Token(Token = "0x6012DBB")]
    [Address(RVA = "0x11AD290", Offset = "0x11ABC90", VA = "0x1811AD290", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DBB token=0x6012DBB RVA=0x11AD290");
    }
}
