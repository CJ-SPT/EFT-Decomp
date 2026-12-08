// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030E1")]
public sealed class UnknownItem : Item, IItemInfoContainer
{
    [Token(Token = "0x20030E2")]
    private sealed class UnknownItemTemplate : ItemTemplate
    {
        [Token(Token = "0x20030E3")]
        [CompilerGenerated]
        private sealed class _003Cget_AllResources_003Ed__1
            : IEnumerable<ResourceKey>,
                IEnumerable,
                IEnumerator<ResourceKey>,
                IEnumerator,
                IDisposable
        {
            [Token(Token = "0x400FF69")]
            [FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x400FF6A")]
            [FieldOffset(Offset = "0x18")]
            private ResourceKey _003C_003E2__current;

            [Token(Token = "0x400FF6B")]
            [FieldOffset(Offset = "0x20")]
            private int _003C_003El__initialThreadId;

            [Token(Token = "0x17002FEF")]
            private ResourceKey System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EResourceKey_003E_002ECurrent
            {
                [Token(Token = "0x6012A7C")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A7C token=0x6012A7C RVA=0x765DD0"); }
            }

            [Token(Token = "0x17002FF0")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x6012A7E")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A7E token=0x6012A7E RVA=0x765DD0"); }
            }

            [Token(Token = "0x6012A79")]
            [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
            [DebuggerHidden]
            public _003Cget_AllResources_003Ed__1(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A79 token=0x6012A79 RVA=0x76B320");
            }

            [Token(Token = "0x6012A7A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A7A token=0x6012A7A RVA=0x6C2000");
            }

            [Token(Token = "0x6012A7B")]
            [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A7B token=0x6012A7B RVA=0x117AC60");
            }

            [Token(Token = "0x6012A7D")]
            [Address(RVA = "0x117AC70", Offset = "0x1179670", VA = "0x18117AC70", Slot = "10")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A7D token=0x6012A7D RVA=0x117AC70");
            }

            [Token(Token = "0x6012A7F")]
            [Address(RVA = "0x117ACB0", Offset = "0x11796B0", VA = "0x18117ACB0", Slot = "4")]
            [DebuggerHidden]
            private IEnumerator<ResourceKey> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EResourceKey_003E_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A7F token=0x6012A7F RVA=0x117ACB0");
            }

            [Token(Token = "0x6012A80")]
            [Address(RVA = "0x117ACB0", Offset = "0x11796B0", VA = "0x18117ACB0", Slot = "5")]
            [DebuggerHidden]
            private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A80 token=0x6012A80 RVA=0x117ACB0");
            }
        }

        [Token(Token = "0x17002FEE")]
        public override IEnumerable<ResourceKey> AllResources
        {
            [Token(Token = "0x6012A77")]
            [Address(RVA = "0x117AAB0", Offset = "0x11794B0", VA = "0x18117AAB0", Slot = "9")]
            [IteratorStateMachine(typeof(_003Cget_AllResources_003Ed__1))]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A77 token=0x6012A77 RVA=0x117AAB0"); }
        }

        [Token(Token = "0x6012A78")]
        [Address(RVA = "0x117AB00", Offset = "0x1179500", VA = "0x18117AB00")]
        public UnknownItemTemplate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A78 token=0x6012A78 RVA=0x117AB00");
        }
    }

    [Token(Token = "0x400FF67")]
    [FieldOffset(Offset = "0x0")]
    private static readonly UnknownItemTemplate _unknownTemplate;

    [Token(Token = "0x400FF68")]
    [FieldOffset(Offset = "0x78")]
    private ItemInfo _itemInfo;

    [Token(Token = "0x17002FE9")]
    protected override float Weight
    {
        [Token(Token = "0x6012A6D")]
        [Address(RVA = "0x117A5C0", Offset = "0x1178FC0", VA = "0x18117A5C0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A6D token=0x6012A6D RVA=0x117A5C0"); }
    }

    [Token(Token = "0x17002FEA")]
    public override float TotalWeight
    {
        [Token(Token = "0x6012A6E")]
        [Address(RVA = "0x117A5C0", Offset = "0x1178FC0", VA = "0x18117A5C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A6E token=0x6012A6E RVA=0x117A5C0"); }
    }

    [Token(Token = "0x17002FEB")]
    public override int Width
    {
        [Token(Token = "0x6012A6F")]
        [Address(RVA = "0x117A5E0", Offset = "0x1178FE0", VA = "0x18117A5E0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A6F token=0x6012A6F RVA=0x117A5E0"); }
    }

    [Token(Token = "0x17002FEC")]
    public override int Height
    {
        [Token(Token = "0x6012A70")]
        [Address(RVA = "0x117A600", Offset = "0x1179000", VA = "0x18117A600", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A70 token=0x6012A70 RVA=0x117A600"); }
    }

    [Token(Token = "0x17002FED")]
    public override ResourceKey Prefab
    {
        [Token(Token = "0x6012A71")]
        [Address(RVA = "0x117A620", Offset = "0x1179020", VA = "0x18117A620", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A71 token=0x6012A71 RVA=0x117A620"); }
    }

    [Token(Token = "0x6012A72")]
    [Address(RVA = "0x117A680", Offset = "0x1179080", VA = "0x18117A680")]
    public UnknownItem(ItemInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A72 token=0x6012A72 RVA=0x117A680");
    }

    [Token(Token = "0x6012A73")]
    [Address(RVA = "0x117A820", Offset = "0x1179220", VA = "0x18117A820", Slot = "28")]
    private void EFT_002EIItemInfoContainer_002ESetItemInfo(ItemInfo itemInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A73 token=0x6012A73 RVA=0x117A820");
    }

    [Token(Token = "0x6012A74")]
    [Address(RVA = "0x117A890", Offset = "0x1179290", VA = "0x18117A890", Slot = "24")]
    public override int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A74 token=0x6012A74 RVA=0x117A890");
    }

    [Token(Token = "0x6012A75")]
    [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "23")]
    public override ItemInfo GetInfo()
    {
        // Reimplemented token=0x06012A75 nativeRVA=0x722900.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._itemInfo;
    }

    [Token(Token = "0x6012A76")]
    [Address(RVA = "0x117A8B0", Offset = "0x11792B0", VA = "0x18117A8B0")]
    static UnknownItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A76 token=0x6012A76 RVA=0x117A8B0");
    }
}
