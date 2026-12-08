// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200311D")]
public abstract class AbstractOperation : IInventoryOperation, IOperationInfo
{
    [Token(Token = "0x200311E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x401001D")]
        [FieldOffset(Offset = "0x10")]
        public AbstractOperation _003C_003E4__this;

        [Token(Token = "0x401001E")]
        [FieldOffset(Offset = "0x18")]
        public Callback callback;

        [Token(Token = "0x6012BAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BAB token=0x6012BAB RVA=0x6C2000");
        }

        [Token(Token = "0x6012BAC")]
        [Address(RVA = "0x118B3C0", Offset = "0x1189DC0", VA = "0x18118B3C0")]
        internal void _003CExecuteWithoutDispose_003Eg__CallbackInMainThread_007C0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BAC token=0x6012BAC RVA=0x118B3C0");
        }
    }

    [Token(Token = "0x200311F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_1
    {
        [Token(Token = "0x401001F")]
        [FieldOffset(Offset = "0x10")]
        public IResult result;

        [Token(Token = "0x4010020")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6012BAD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BAD token=0x6012BAD RVA=0x6C2000");
        }

        [Token(Token = "0x6012BAE")]
        [Address(RVA = "0x118B580", Offset = "0x1189F80", VA = "0x18118B580")]
        internal void _003CExecuteWithoutDispose_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BAE token=0x6012BAE RVA=0x118B580");
        }
    }

    [Token(Token = "0x2003120")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4010021")]
        [FieldOffset(Offset = "0x10")]
        public AbstractOperation _003C_003E4__this;

        [Token(Token = "0x4010022")]
        [FieldOffset(Offset = "0x18")]
        public Callback callback;

        [Token(Token = "0x6012BAF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BAF token=0x6012BAF RVA=0x6C2000");
        }

        [Token(Token = "0x6012BB0")]
        [Address(RVA = "0x118B5C0", Offset = "0x1189FC0", VA = "0x18118B5C0")]
        internal void _003CExecute_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB0 token=0x6012BB0 RVA=0x118B5C0");
        }
    }

    [Token(Token = "0x2003121")]
    [CompilerGenerated]
    private sealed class _003Cget_Items_003Ed__21 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010023")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010024")]
        [FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x4010025")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010026")]
        [FieldOffset(Offset = "0x28")]
        public AbstractOperation _003C_003E4__this;

        [Token(Token = "0x4010027")]
        [FieldOffset(Offset = "0x30")]
        private AbstractOperation _003Coperation_003E5__2;

        [Token(Token = "0x4010028")]
        [FieldOffset(Offset = "0x38")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x17003028")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012BB5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB5 token=0x6012BB5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003029")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012BB7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB7 token=0x6012BB7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012BB1")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Items_003Ed__21(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB1 token=0x6012BB1 RVA=0x76B320");
        }

        [Token(Token = "0x6012BB2")]
        [Address(RVA = "0x118B620", Offset = "0x118A020", VA = "0x18118B620", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB2 token=0x6012BB2 RVA=0x118B620");
        }

        [Token(Token = "0x6012BB3")]
        [Address(RVA = "0x118B6F0", Offset = "0x118A0F0", VA = "0x18118B6F0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB3 token=0x6012BB3 RVA=0x118B6F0");
        }

        [Token(Token = "0x6012BB4")]
        [Address(RVA = "0x118BC00", Offset = "0x118A600", VA = "0x18118BC00")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB4 token=0x6012BB4 RVA=0x118BC00");
        }

        [Token(Token = "0x6012BB6")]
        [Address(RVA = "0x118BC60", Offset = "0x118A660", VA = "0x18118BC60", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB6 token=0x6012BB6 RVA=0x118BC60");
        }

        [Token(Token = "0x6012BB8")]
        [Address(RVA = "0x118BCA0", Offset = "0x118A6A0", VA = "0x18118BCA0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB8 token=0x6012BB8 RVA=0x118BCA0");
        }

        [Token(Token = "0x6012BB9")]
        [Address(RVA = "0x118BCA0", Offset = "0x118A6A0", VA = "0x18118BCA0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BB9 token=0x6012BB9 RVA=0x118BCA0");
        }
    }

    [Token(Token = "0x4010019")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly ushort Id__BackingField;

    [Token(Token = "0x401001A")]
    [FieldOffset(Offset = "0x18")]
    protected readonly ItemController Controller;

    [Token(Token = "0x401001B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EOperationStatus Status__BackingField;

    [Token(Token = "0x401001C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly MongoID OwnerId__BackingField;

    [Token(Token = "0x17003021")]
    public ushort Id
    {
        [Token(Token = "0x6012B93")]
        [Address(RVA = "0x760300", Offset = "0x75ED00", VA = "0x180760300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012B93 nativeRVA=0x760300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
    }

    [Token(Token = "0x17003022")]
    public virtual bool BlockHands
    {
        [Token(Token = "0x6012B94")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06012B94 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003023")]
    public EOperationStatus Status
    {
        [Token(Token = "0x6012B95")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012B95 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x6012B96")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06012B96 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x17003024")]
    public MongoID OwnerId
    {
        [Token(Token = "0x6012B97")]
        [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B97 token=0x6012B97 RVA=0x90B890"); }
    }

    [Token(Token = "0x17003025")]
    private ushort EFT_002EIOperationInfo_002EOperationId
    {
        [Token(Token = "0x6012B98")]
        [Address(RVA = "0x760300", Offset = "0x75ED00", VA = "0x180760300", Slot = "4")]
        get
        {
            // Reimplemented token=0x06012B98 nativeRVA=0x760300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
    }

    [Token(Token = "0x17003026")]
    protected CommandStatus DisposeEventStatus
    {
        [Token(Token = "0x6012B99")]
        [Address(RVA = "0x118A570", Offset = "0x1188F70", VA = "0x18118A570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B99 token=0x6012B99 RVA=0x118A570"); }
    }

    [Token(Token = "0x17003027")]
    private IEnumerable<Item> Items
    {
        [Token(Token = "0x6012B9D")]
        [Address(RVA = "0x118AA70", Offset = "0x1189470", VA = "0x18118AA70")]
        [IteratorStateMachine(typeof(_003Cget_Items_003Ed__21))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B9D token=0x6012B9D RVA=0x118AA70"); }
    }

    [Token(Token = "0x6012B9A")]
    [Address(RVA = "0x118A640", Offset = "0x1189040", VA = "0x18118A640")]
    protected AbstractOperation(ushort id, ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B9A token=0x6012B9A RVA=0x118A640");
    }

    [Token(Token = "0x6012B9B")]
    [Address(RVA = "0x118A790", Offset = "0x1189190", VA = "0x18118A790")]
    internal void ExecuteWithoutDispose(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B9B token=0x6012B9B RVA=0x118A790");
    }

    [Token(Token = "0x6012B9C")]
    [Address(RVA = "0x118A910", Offset = "0x1189310", VA = "0x18118A910")]
    internal void Execute(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B9C token=0x6012B9C RVA=0x118A910");
    }

    [Token(Token = "0x6012B9E")]
    [Address(RVA = "0x118AB20", Offset = "0x1189520", VA = "0x18118AB20")]
    public bool WaitingForForeignEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B9E token=0x6012B9E RVA=0x118AB20");
    }

    [Token(Token = "0x6012B9F")]
    [Address(RVA = "0x118AD60", Offset = "0x1189760", VA = "0x18118AD60", Slot = "7")]
    public virtual IResult CanExecute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B9F token=0x6012B9F RVA=0x118AD60");
    }

    [Token(Token = "0x6012BA0")]
    protected abstract void ExecuteInternal(Callback callback);

    [Token(Token = "0x6012BA1")]
    public abstract InventoryOperationDescriptor ToDescriptor();

    [Token(Token = "0x6012BA2")]
    public abstract BaseInventoryCommand ToBaseInventoryCommand(string ownerId);

    [Token(Token = "0x6012BA3")]
    [Address(RVA = "0x118ADC0", Offset = "0x11897C0", VA = "0x18118ADC0", Slot = "11")]
    public virtual IEnumerable<BaseInventoryCommand> ToBaseInventoryCommands(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BA3 token=0x6012BA3 RVA=0x118ADC0");
    }

    [Token(Token = "0x6012BA4")]
    [Address(RVA = "0x118AE30", Offset = "0x1189830", VA = "0x18118AE30")]
    protected static BackEndInventoryController.FullItemLocation FromItemAddress(ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BA4 token=0x6012BA4 RVA=0x118AE30");
    }

    [Token(Token = "0x6012BA5")]
    [Address(RVA = "0x118B040", Offset = "0x1189A40", VA = "0x18118B040")]
    protected static IItemOwner GetRealOwner(ItemAddress itemAddress, [CanBeNull] ItemAddress originalAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BA5 token=0x6012BA5 RVA=0x118B040");
    }

    [Token(Token = "0x6012BA6")]
    [Address(RVA = "0x118B060", Offset = "0x1189A60", VA = "0x18118B060")]
    [CanBeNull]
    protected static OwnerInfo ConvertOwner(IItemOwner from, string mainProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BA6 token=0x6012BA6 RVA=0x118B060");
    }

    [Token(Token = "0x6012BA7")]
    [Address(RVA = "0x118B100", Offset = "0x1189B00", VA = "0x18118B100")]
    [CanBeNull]
    protected OwnerInfo OwnerInfoFromOperationOwner(string mainProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BA7 token=0x6012BA7 RVA=0x118B100");
    }

    [Token(Token = "0x6012BA8")]
    [Address(RVA = "0x118B1C0", Offset = "0x1189BC0", VA = "0x18118B1C0")]
    [CanBeNull]
    private static OwnerInfo CreateOwner(string visitorId, EOwnerType visitorType, string mainProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BA8 token=0x6012BA8 RVA=0x118B1C0");
    }

    [Token(Token = "0x6012BA9")]
    public abstract void Dispose();

    [Token(Token = "0x6012BAA")]
    [Address(RVA = "0x118B2C0", Offset = "0x1189CC0", VA = "0x18118B2C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BAA token=0x6012BAA RVA=0x118B2C0");
    }
}
