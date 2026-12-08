// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.DependencyManager;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x200301D")]
public static class ItemExtensions
{
    [Token(Token = "0x200301E")]
    public sealed class SameIdGenerator : IDatabaseIdGenerator
    {
        [Token(Token = "0x400FCAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly SameIdGenerator Instance;

        [Token(Token = "0x17002F2E")]
        public MongoID NextId
        {
            [Token(Token = "0x60125DF")]
            [Address(RVA = "0x1125780", Offset = "0x1124180", VA = "0x181125780", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125DF token=0x60125DF RVA=0x1125780"); }
        }

        [Token(Token = "0x60125E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private SameIdGenerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E0 token=0x60125E0 RVA=0x6C2000");
        }

        [Token(Token = "0x60125E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void RollBack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E1 token=0x60125E1 RVA=0x6C2000");
        }

        [Token(Token = "0x60125E2")]
        [Address(RVA = "0x11257D0", Offset = "0x11241D0", VA = "0x1811257D0")]
        static SameIdGenerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E2 token=0x60125E2 RVA=0x11257D0");
        }
    }

    [Token(Token = "0x200301F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400FCAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Predicate<IContainer> _003C0_003E__MergesWithChildren;

        [Token(Token = "0x400FCAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<IContainer> _003C1_003E__NotMergedWithChildren;
    }

    [Serializable]
    [Token(Token = "0x2003020")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FCAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FCAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__42_0;

        [Token(Token = "0x400FCAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, string> _003C_003E9__42_1;

        [Token(Token = "0x60125E3")]
        [Address(RVA = "0x1125870", Offset = "0x1124270", VA = "0x181125870")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E3 token=0x60125E3 RVA=0x1125870");
        }

        [Token(Token = "0x60125E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E4 token=0x60125E4 RVA=0x6C2000");
        }

        [Token(Token = "0x60125E5")]
        [Address(RVA = "0x1125910", Offset = "0x1124310", VA = "0x181125910")]
        internal bool _003CGetPrefabPathsWithChildren_003Eb__42_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E5 token=0x60125E5 RVA=0x1125910");
        }

        [Token(Token = "0x60125E6")]
        [Address(RVA = "0x11259D0", Offset = "0x11243D0", VA = "0x1811259D0")]
        internal string _003CGetPrefabPathsWithChildren_003Eb__42_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E6 token=0x60125E6 RVA=0x11259D0");
        }
    }

    [Token(Token = "0x2003021")]
    [CompilerGenerated]
    private sealed class _003CGetAllItems_003Ed__2 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400FCB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item topLevelItem;

        [Token(Token = "0x400FCB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item _003C_003E3__topLevelItem;

        [Token(Token = "0x400FCB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x17002F2F")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x60125EB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125EB token=0x60125EB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F30")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60125ED")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125ED token=0x60125ED RVA=0x765DD0"); }
        }

        [Token(Token = "0x60125E7")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllItems_003Ed__2(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E7 token=0x60125E7 RVA=0x76B320");
        }

        [Token(Token = "0x60125E8")]
        [Address(RVA = "0x1125A10", Offset = "0x1124410", VA = "0x181125A10", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E8 token=0x60125E8 RVA=0x1125A10");
        }

        [Token(Token = "0x60125E9")]
        [Address(RVA = "0x1125AE0", Offset = "0x11244E0", VA = "0x181125AE0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125E9 token=0x60125E9 RVA=0x1125AE0");
        }

        [Token(Token = "0x60125EA")]
        [Address(RVA = "0x1125DF0", Offset = "0x11247F0", VA = "0x181125DF0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125EA token=0x60125EA RVA=0x1125DF0");
        }

        [Token(Token = "0x60125EC")]
        [Address(RVA = "0x1125E50", Offset = "0x1124850", VA = "0x181125E50", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125EC token=0x60125EC RVA=0x1125E50");
        }

        [Token(Token = "0x60125EE")]
        [Address(RVA = "0x1125E90", Offset = "0x1124890", VA = "0x181125E90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125EE token=0x60125EE RVA=0x1125E90");
        }

        [Token(Token = "0x60125EF")]
        [Address(RVA = "0x1125E90", Offset = "0x1124890", VA = "0x181125E90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125EF token=0x60125EF RVA=0x1125E90");
        }
    }

    [Token(Token = "0x2003022")]
    [CompilerGenerated]
    private sealed class _003CGetAllItems_003Ed__5 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400FCB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item topLevelItem;

        [Token(Token = "0x400FCBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item _003C_003E3__topLevelItem;

        [Token(Token = "0x400FCBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Predicate<ContainerCollection> goInsideItemPredicate;

        [Token(Token = "0x400FCBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Predicate<ContainerCollection> _003C_003E3__goInsideItemPredicate;

        [Token(Token = "0x400FCBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Predicate<IContainer> goInsideContainerPredicate;

        [Token(Token = "0x400FCBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Predicate<IContainer> _003C_003E3__goInsideContainerPredicate;

        [Token(Token = "0x400FCBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FCC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x400FCC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private IEnumerator<Item> _003C_003E7__wrap3;

        [Token(Token = "0x17002F31")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x60125F6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F6 token=0x60125F6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F32")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60125F8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F8 token=0x60125F8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60125F0")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllItems_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F0 token=0x60125F0 RVA=0x76B320");
        }

        [Token(Token = "0x60125F1")]
        [Address(RVA = "0x1125F70", Offset = "0x1124970", VA = "0x181125F70", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F1 token=0x60125F1 RVA=0x1125F70");
        }

        [Token(Token = "0x60125F2")]
        [Address(RVA = "0x11261E0", Offset = "0x1124BE0", VA = "0x1811261E0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F2 token=0x60125F2 RVA=0x11261E0");
        }

        [Token(Token = "0x60125F3")]
        [Address(RVA = "0x1126810", Offset = "0x1125210", VA = "0x181126810")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F3 token=0x60125F3 RVA=0x1126810");
        }

        [Token(Token = "0x60125F4")]
        [Address(RVA = "0x1126870", Offset = "0x1125270", VA = "0x181126870")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F4 token=0x60125F4 RVA=0x1126870");
        }

        [Token(Token = "0x60125F5")]
        [Address(RVA = "0x11268D0", Offset = "0x11252D0", VA = "0x1811268D0")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F5 token=0x60125F5 RVA=0x11268D0");
        }

        [Token(Token = "0x60125F7")]
        [Address(RVA = "0x1126930", Offset = "0x1125330", VA = "0x181126930", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F7 token=0x60125F7 RVA=0x1126930");
        }

        [Token(Token = "0x60125F9")]
        [Address(RVA = "0x1126970", Offset = "0x1125370", VA = "0x181126970", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125F9 token=0x60125F9 RVA=0x1126970");
        }

        [Token(Token = "0x60125FA")]
        [Address(RVA = "0x1126970", Offset = "0x1125370", VA = "0x181126970", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125FA token=0x60125FA RVA=0x1126970");
        }
    }

    [Token(Token = "0x2003023")]
    [CompilerGenerated]
    private sealed class _003CGetAllItemsFromCollection_003Ed__3
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ContainerCollection topLevelCollection;

        [Token(Token = "0x400FCC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ContainerCollection _003C_003E3__topLevelCollection;

        [Token(Token = "0x400FCC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FCC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x400FCC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IEnumerator<Item> _003C_003E7__wrap3;

        [Token(Token = "0x17002F33")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012601")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012601 token=0x6012601 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F34")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012603")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012603 token=0x6012603 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60125FB")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllItemsFromCollection_003Ed__3(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125FB token=0x60125FB RVA=0x76B320");
        }

        [Token(Token = "0x60125FC")]
        [Address(RVA = "0x1126B00", Offset = "0x1125500", VA = "0x181126B00", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125FC token=0x60125FC RVA=0x1126B00");
        }

        [Token(Token = "0x60125FD")]
        [Address(RVA = "0x1126D70", Offset = "0x1125770", VA = "0x181126D70", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125FD token=0x60125FD RVA=0x1126D70");
        }

        [Token(Token = "0x60125FE")]
        [Address(RVA = "0x11273D0", Offset = "0x1125DD0", VA = "0x1811273D0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125FE token=0x60125FE RVA=0x11273D0");
        }

        [Token(Token = "0x60125FF")]
        [Address(RVA = "0x1127430", Offset = "0x1125E30", VA = "0x181127430")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125FF token=0x60125FF RVA=0x1127430");
        }

        [Token(Token = "0x6012600")]
        [Address(RVA = "0x1127490", Offset = "0x1125E90", VA = "0x181127490")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012600 token=0x6012600 RVA=0x1127490");
        }

        [Token(Token = "0x6012602")]
        [Address(RVA = "0x11274F0", Offset = "0x1125EF0", VA = "0x1811274F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012602 token=0x6012602 RVA=0x11274F0");
        }

        [Token(Token = "0x6012604")]
        [Address(RVA = "0x1127530", Offset = "0x1125F30", VA = "0x181127530", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012604 token=0x6012604 RVA=0x1127530");
        }

        [Token(Token = "0x6012605")]
        [Address(RVA = "0x1127530", Offset = "0x1125F30", VA = "0x181127530", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012605 token=0x6012605 RVA=0x1127530");
        }
    }

    [Token(Token = "0x2003024")]
    [CompilerGenerated]
    private sealed class _003CGetAllItemsFromCollections_003Ed__8
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEnumerable<ContainerCollection> topLevelCollections;

        [Token(Token = "0x400FCCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEnumerable<ContainerCollection> _003C_003E3__topLevelCollections;

        [Token(Token = "0x400FCCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<ContainerCollection> _003C_003E7__wrap1;

        [Token(Token = "0x400FCD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x17002F35")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x601260B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601260B token=0x601260B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F36")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601260D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601260D token=0x601260D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012606")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllItemsFromCollections_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012606 token=0x6012606 RVA=0x76B320");
        }

        [Token(Token = "0x6012607")]
        [Address(RVA = "0x1127610", Offset = "0x1126010", VA = "0x181127610", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012607 token=0x6012607 RVA=0x1127610");
        }

        [Token(Token = "0x6012608")]
        [Address(RVA = "0x11277A0", Offset = "0x11261A0", VA = "0x1811277A0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012608 token=0x6012608 RVA=0x11277A0");
        }

        [Token(Token = "0x6012609")]
        [Address(RVA = "0x1127BF0", Offset = "0x11265F0", VA = "0x181127BF0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012609 token=0x6012609 RVA=0x1127BF0");
        }

        [Token(Token = "0x601260A")]
        [Address(RVA = "0x1127C50", Offset = "0x1126650", VA = "0x181127C50")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601260A token=0x601260A RVA=0x1127C50");
        }

        [Token(Token = "0x601260C")]
        [Address(RVA = "0x1127CB0", Offset = "0x11266B0", VA = "0x181127CB0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601260C token=0x601260C RVA=0x1127CB0");
        }

        [Token(Token = "0x601260E")]
        [Address(RVA = "0x1127CF0", Offset = "0x11266F0", VA = "0x181127CF0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601260E token=0x601260E RVA=0x1127CF0");
        }

        [Token(Token = "0x601260F")]
        [Address(RVA = "0x1127CF0", Offset = "0x11266F0", VA = "0x181127CF0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601260F token=0x601260F RVA=0x1127CF0");
        }
    }

    [Token(Token = "0x2003025")]
    [CompilerGenerated]
    private sealed class _003CGetAllItemsFromGridItemCollectionNonAlloc_003Ed__4
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private GridItemCollection gridItemCollection;

        [Token(Token = "0x400FCD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public GridItemCollection _003C_003E3__gridItemCollection;

        [Token(Token = "0x400FCD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<Item> preAllocatedList;

        [Token(Token = "0x400FCD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public List<Item> _003C_003E3__preAllocatedList;

        [Token(Token = "0x400FCD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Dictionary<Item, LocationInGrid>.KeyCollection.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x400FCD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Item _003Citem_003E5__3;

        [Token(Token = "0x400FCDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private List<Item>.Enumerator _003C_003E7__wrap3;

        [Token(Token = "0x17002F37")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012615")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012615 token=0x6012615 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F38")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012617")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012617 token=0x6012617 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012610")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllItemsFromGridItemCollectionNonAlloc_003Ed__4(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012610 token=0x6012610 RVA=0x76B320");
        }

        [Token(Token = "0x6012611")]
        [Address(RVA = "0x1127DD0", Offset = "0x11267D0", VA = "0x181127DD0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012611 token=0x6012611 RVA=0x1127DD0");
        }

        [Token(Token = "0x6012612")]
        [Address(RVA = "0x1127F90", Offset = "0x1126990", VA = "0x181127F90", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012612 token=0x6012612 RVA=0x1127F90");
        }

        [Token(Token = "0x6012613")]
        [Address(RVA = "0x1128630", Offset = "0x1127030", VA = "0x181128630")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012613 token=0x6012613 RVA=0x1128630");
        }

        [Token(Token = "0x6012614")]
        [Address(RVA = "0x1128680", Offset = "0x1127080", VA = "0x181128680")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012614 token=0x6012614 RVA=0x1128680");
        }

        [Token(Token = "0x6012616")]
        [Address(RVA = "0x11286D0", Offset = "0x11270D0", VA = "0x1811286D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012616 token=0x6012616 RVA=0x11286D0");
        }

        [Token(Token = "0x6012618")]
        [Address(RVA = "0x1128710", Offset = "0x1127110", VA = "0x181128710", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012618 token=0x6012618 RVA=0x1128710");
        }

        [Token(Token = "0x6012619")]
        [Address(RVA = "0x1128710", Offset = "0x1127110", VA = "0x181128710", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012619 token=0x6012619 RVA=0x1128710");
        }
    }

    [Token(Token = "0x2003026")]
    [CompilerGenerated]
    private sealed class _003CGetAllParentItems_003Ed__34 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400FCDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ItemAddress location;

        [Token(Token = "0x400FCDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemAddress _003C_003E3__location;

        [Token(Token = "0x400FCE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool onlyMerged;

        [Token(Token = "0x400FCE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        public bool _003C_003E3__onlyMerged;

        [Token(Token = "0x17002F39")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x601261D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601261D token=0x601261D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F3A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601261F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601261F token=0x601261F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601261A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllParentItems_003Ed__34(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601261A token=0x601261A RVA=0x76B320");
        }

        [Token(Token = "0x601261B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601261B token=0x601261B RVA=0x6C2000");
        }

        [Token(Token = "0x601261C")]
        [Address(RVA = "0x1128850", Offset = "0x1127250", VA = "0x181128850", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601261C token=0x601261C RVA=0x1128850");
        }

        [Token(Token = "0x601261E")]
        [Address(RVA = "0x1128A10", Offset = "0x1127410", VA = "0x181128A10", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601261E token=0x601261E RVA=0x1128A10");
        }

        [Token(Token = "0x6012620")]
        [Address(RVA = "0x1128A50", Offset = "0x1127450", VA = "0x181128A50", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012620 token=0x6012620 RVA=0x1128A50");
        }

        [Token(Token = "0x6012621")]
        [Address(RVA = "0x1128A50", Offset = "0x1127450", VA = "0x181128A50", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012621 token=0x6012621 RVA=0x1128A50");
        }
    }

    [Token(Token = "0x2003027")]
    [CompilerGenerated]
    private sealed class _003CGetAllParentItemsAndSelf_003Ed__35
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FCE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item item;

        [Token(Token = "0x400FCE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item _003C_003E3__item;

        [Token(Token = "0x400FCE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool onlyMerged;

        [Token(Token = "0x400FCE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        public bool _003C_003E3__onlyMerged;

        [Token(Token = "0x400FCE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x17002F3B")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012626")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012626 token=0x6012626 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F3C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012628")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012628 token=0x6012628 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012622")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllParentItemsAndSelf_003Ed__35(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012622 token=0x6012622 RVA=0x76B320");
        }

        [Token(Token = "0x6012623")]
        [Address(RVA = "0x1128B30", Offset = "0x1127530", VA = "0x181128B30", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012623 token=0x6012623 RVA=0x1128B30");
        }

        [Token(Token = "0x6012624")]
        [Address(RVA = "0x1128C00", Offset = "0x1127600", VA = "0x181128C00", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012624 token=0x6012624 RVA=0x1128C00");
        }

        [Token(Token = "0x6012625")]
        [Address(RVA = "0x1128F40", Offset = "0x1127940", VA = "0x181128F40")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012625 token=0x6012625 RVA=0x1128F40");
        }

        [Token(Token = "0x6012627")]
        [Address(RVA = "0x1128FA0", Offset = "0x11279A0", VA = "0x181128FA0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012627 token=0x6012627 RVA=0x1128FA0");
        }

        [Token(Token = "0x6012629")]
        [Address(RVA = "0x1128FE0", Offset = "0x11279E0", VA = "0x181128FE0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012629 token=0x6012629 RVA=0x1128FE0");
        }

        [Token(Token = "0x601262A")]
        [Address(RVA = "0x1128FE0", Offset = "0x11279E0", VA = "0x181128FE0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601262A token=0x601262A RVA=0x1128FE0");
        }
    }

    [Token(Token = "0x2003028")]
    [CompilerGenerated]
    private sealed class _003CGetAllParentLocations_003Ed__32
        : IEnumerable<ItemAddress>,
            IEnumerable,
            IEnumerator<ItemAddress>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private ItemAddress _003C_003E2__current;

        [Token(Token = "0x400FCEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item item;

        [Token(Token = "0x400FCEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item _003C_003E3__item;

        [Token(Token = "0x400FCEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool onlyMerged;

        [Token(Token = "0x400FCF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        public bool _003C_003E3__onlyMerged;

        [Token(Token = "0x17002F3D")]
        private ItemAddress System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItemAddress_003E_002ECurrent
        {
            [Token(Token = "0x601262E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601262E token=0x601262E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F3E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012630")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012630 token=0x6012630 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601262B")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllParentLocations_003Ed__32(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601262B token=0x601262B RVA=0x76B320");
        }

        [Token(Token = "0x601262C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601262C token=0x601262C RVA=0x6C2000");
        }

        [Token(Token = "0x601262D")]
        [Address(RVA = "0x11290C0", Offset = "0x1127AC0", VA = "0x1811290C0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601262D token=0x601262D RVA=0x11290C0");
        }

        [Token(Token = "0x601262F")]
        [Address(RVA = "0x1129290", Offset = "0x1127C90", VA = "0x181129290", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601262F token=0x601262F RVA=0x1129290");
        }

        [Token(Token = "0x6012631")]
        [Address(RVA = "0x11292D0", Offset = "0x1127CD0", VA = "0x1811292D0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ItemAddress> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItemAddress_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012631 token=0x6012631 RVA=0x11292D0");
        }

        [Token(Token = "0x6012632")]
        [Address(RVA = "0x11292D0", Offset = "0x1127CD0", VA = "0x1811292D0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012632 token=0x6012632 RVA=0x11292D0");
        }
    }

    [Token(Token = "0x2003029")]
    [CompilerGenerated]
    private sealed class _003CGetAllParentLocations_003Ed__33
        : IEnumerable<ItemAddress>,
            IEnumerable,
            IEnumerator<ItemAddress>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private ItemAddress _003C_003E2__current;

        [Token(Token = "0x400FCF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ItemAddress location;

        [Token(Token = "0x400FCF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemAddress _003C_003E3__location;

        [Token(Token = "0x400FCF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool onlyMerged;

        [Token(Token = "0x400FCF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        public bool _003C_003E3__onlyMerged;

        [Token(Token = "0x17002F3F")]
        private ItemAddress System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItemAddress_003E_002ECurrent
        {
            [Token(Token = "0x6012636")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012636 token=0x6012636 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F40")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012638")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012638 token=0x6012638 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012633")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllParentLocations_003Ed__33(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012633 token=0x6012633 RVA=0x76B320");
        }

        [Token(Token = "0x6012634")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012634 token=0x6012634 RVA=0x6C2000");
        }

        [Token(Token = "0x6012635")]
        [Address(RVA = "0x11293B0", Offset = "0x1127DB0", VA = "0x1811293B0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012635 token=0x6012635 RVA=0x11293B0");
        }

        [Token(Token = "0x6012637")]
        [Address(RVA = "0x11295D0", Offset = "0x1127FD0", VA = "0x1811295D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012637 token=0x6012637 RVA=0x11295D0");
        }

        [Token(Token = "0x6012639")]
        [Address(RVA = "0x1129610", Offset = "0x1128010", VA = "0x181129610", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ItemAddress> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItemAddress_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012639 token=0x6012639 RVA=0x1129610");
        }

        [Token(Token = "0x601263A")]
        [Address(RVA = "0x1129610", Offset = "0x1128010", VA = "0x181129610", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601263A token=0x601263A RVA=0x1129610");
        }
    }

    [Token(Token = "0x200302A")]
    [CompilerGenerated]
    private sealed class _003CGetComponents_003Ed__1<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
        where T : class, IItemComponent
    {
        [Token(Token = "0x400FCF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _003C_003E2__current;

        [Token(Token = "0x400FCFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FCFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private IEnumerable<Item> items;

        [Token(Token = "0x400FCFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEnumerable<Item> _003C_003E3__items;

        [Token(Token = "0x400FCFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x17002F41")]
        private T System_002ECollections_002EGeneric_002EIEnumerator_003CT_003E_002ECurrent
        {
            [Token(Token = "0x601263F")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601263F token=0x601263F RVA=unavailable"); }
        }

        [Token(Token = "0x17002F42")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012641")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012641 token=0x6012641 RVA=unavailable"); }
        }

        [Token(Token = "0x601263B")]
        [DebuggerHidden]
        public _003CGetComponents_003Ed__1(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601263B token=0x601263B RVA=unavailable");
        }

        [Token(Token = "0x601263C")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601263C token=0x601263C RVA=unavailable");
        }

        [Token(Token = "0x601263D")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601263D token=0x601263D RVA=unavailable");
        }

        [Token(Token = "0x601263E")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601263E token=0x601263E RVA=unavailable");
        }

        [Token(Token = "0x6012640")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012640 token=0x6012640 RVA=unavailable");
        }

        [Token(Token = "0x6012642")]
        [DebuggerHidden]
        private IEnumerator<T> System_002ECollections_002EGeneric_002EIEnumerable_003CT_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012642 token=0x6012642 RVA=unavailable");
        }

        [Token(Token = "0x6012643")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012643 token=0x6012643 RVA=unavailable");
        }
    }

    [Token(Token = "0x200302B")]
    [CompilerGenerated]
    private sealed class _003CGetFirstLevelContainers_003Ed__19
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FCFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FCFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400FD00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FD01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ContainerCollection rootItem;

        [Token(Token = "0x400FD02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ContainerCollection _003C_003E3__rootItem;

        [Token(Token = "0x400FD03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FD04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<IContainer> _003C_003E7__wrap2;

        [Token(Token = "0x17002F43")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x6012649")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012649 token=0x6012649 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F44")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601264B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601264B token=0x601264B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012644")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetFirstLevelContainers_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012644 token=0x6012644 RVA=0x76B320");
        }

        [Token(Token = "0x6012645")]
        [Address(RVA = "0x11296F0", Offset = "0x11280F0", VA = "0x1811296F0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012645 token=0x6012645 RVA=0x11296F0");
        }

        [Token(Token = "0x6012646")]
        [Address(RVA = "0x1129880", Offset = "0x1128280", VA = "0x181129880", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012646 token=0x6012646 RVA=0x1129880");
        }

        [Token(Token = "0x6012647")]
        [Address(RVA = "0x1129CD0", Offset = "0x11286D0", VA = "0x181129CD0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012647 token=0x6012647 RVA=0x1129CD0");
        }

        [Token(Token = "0x6012648")]
        [Address(RVA = "0x1129D30", Offset = "0x1128730", VA = "0x181129D30")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012648 token=0x6012648 RVA=0x1129D30");
        }

        [Token(Token = "0x601264A")]
        [Address(RVA = "0x1129D90", Offset = "0x1128790", VA = "0x181129D90", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601264A token=0x601264A RVA=0x1129D90");
        }

        [Token(Token = "0x601264C")]
        [Address(RVA = "0x1129DD0", Offset = "0x11287D0", VA = "0x181129DD0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601264C token=0x601264C RVA=0x1129DD0");
        }

        [Token(Token = "0x601264D")]
        [Address(RVA = "0x1129DD0", Offset = "0x11287D0", VA = "0x181129DD0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601264D token=0x601264D RVA=0x1129DD0");
        }
    }

    [Token(Token = "0x200302C")]
    [CompilerGenerated]
    private sealed class _003CGetFirstLevelContainersOrSelf_003Ed__18
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FD05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FD06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400FD07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FD08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IContainer rootContainer;

        [Token(Token = "0x400FD09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IContainer _003C_003E3__rootContainer;

        [Token(Token = "0x400FD0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FD0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<IContainer> _003C_003E7__wrap2;

        [Token(Token = "0x17002F45")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x6012653")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012653 token=0x6012653 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F46")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012655")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012655 token=0x6012655 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601264E")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetFirstLevelContainersOrSelf_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601264E token=0x601264E RVA=0x76B320");
        }

        [Token(Token = "0x601264F")]
        [Address(RVA = "0x1129EB0", Offset = "0x11288B0", VA = "0x181129EB0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601264F token=0x601264F RVA=0x1129EB0");
        }

        [Token(Token = "0x6012650")]
        [Address(RVA = "0x112A040", Offset = "0x1128A40", VA = "0x18112A040", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012650 token=0x6012650 RVA=0x112A040");
        }

        [Token(Token = "0x6012651")]
        [Address(RVA = "0x112A590", Offset = "0x1128F90", VA = "0x18112A590")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012651 token=0x6012651 RVA=0x112A590");
        }

        [Token(Token = "0x6012652")]
        [Address(RVA = "0x112A5F0", Offset = "0x1128FF0", VA = "0x18112A5F0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012652 token=0x6012652 RVA=0x112A5F0");
        }

        [Token(Token = "0x6012654")]
        [Address(RVA = "0x112A650", Offset = "0x1129050", VA = "0x18112A650", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012654 token=0x6012654 RVA=0x112A650");
        }

        [Token(Token = "0x6012656")]
        [Address(RVA = "0x112A690", Offset = "0x1129090", VA = "0x18112A690", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012656 token=0x6012656 RVA=0x112A690");
        }

        [Token(Token = "0x6012657")]
        [Address(RVA = "0x112A690", Offset = "0x1129090", VA = "0x18112A690", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012657 token=0x6012657 RVA=0x112A690");
        }
    }

    [Token(Token = "0x200302D")]
    [CompilerGenerated]
    private sealed class _003CGetFirstLevelItems_003Ed__16 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400FD0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FD0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FD0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FD0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ContainerCollection rootItem;

        [Token(Token = "0x400FD10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ContainerCollection _003C_003E3__rootItem;

        [Token(Token = "0x400FD11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FD12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x400FD13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IEnumerator<Item> _003C_003E7__wrap3;

        [Token(Token = "0x17002F47")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x601265E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601265E token=0x601265E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F48")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012660")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012660 token=0x6012660 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012658")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetFirstLevelItems_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012658 token=0x6012658 RVA=0x76B320");
        }

        [Token(Token = "0x6012659")]
        [Address(RVA = "0x112A770", Offset = "0x1129170", VA = "0x18112A770", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012659 token=0x6012659 RVA=0x112A770");
        }

        [Token(Token = "0x601265A")]
        [Address(RVA = "0x112A9E0", Offset = "0x11293E0", VA = "0x18112A9E0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601265A token=0x601265A RVA=0x112A9E0");
        }

        [Token(Token = "0x601265B")]
        [Address(RVA = "0x112B060", Offset = "0x1129A60", VA = "0x18112B060")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601265B token=0x601265B RVA=0x112B060");
        }

        [Token(Token = "0x601265C")]
        [Address(RVA = "0x112B0C0", Offset = "0x1129AC0", VA = "0x18112B0C0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601265C token=0x601265C RVA=0x112B0C0");
        }

        [Token(Token = "0x601265D")]
        [Address(RVA = "0x112B120", Offset = "0x1129B20", VA = "0x18112B120")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601265D token=0x601265D RVA=0x112B120");
        }

        [Token(Token = "0x601265F")]
        [Address(RVA = "0x112B180", Offset = "0x1129B80", VA = "0x18112B180", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601265F token=0x601265F RVA=0x112B180");
        }

        [Token(Token = "0x6012661")]
        [Address(RVA = "0x112B1C0", Offset = "0x1129BC0", VA = "0x18112B1C0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012661 token=0x6012661 RVA=0x112B1C0");
        }

        [Token(Token = "0x6012662")]
        [Address(RVA = "0x112B1C0", Offset = "0x1129BC0", VA = "0x18112B1C0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012662 token=0x6012662 RVA=0x112B1C0");
        }
    }

    [Token(Token = "0x200302E")]
    [CompilerGenerated]
    private sealed class _003CGetFirstLevelItemsOrSelf_003Ed__17
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FD14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FD15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FD16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FD17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item rootItem;

        [Token(Token = "0x400FD18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item _003C_003E3__rootItem;

        [Token(Token = "0x400FD19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x17002F49")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012667")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012667 token=0x6012667 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F4A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012669")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012669 token=0x6012669 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012663")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetFirstLevelItemsOrSelf_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012663 token=0x6012663 RVA=0x76B320");
        }

        [Token(Token = "0x6012664")]
        [Address(RVA = "0x112B2A0", Offset = "0x1129CA0", VA = "0x18112B2A0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012664 token=0x6012664 RVA=0x112B2A0");
        }

        [Token(Token = "0x6012665")]
        [Address(RVA = "0x112B370", Offset = "0x1129D70", VA = "0x18112B370", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012665 token=0x6012665 RVA=0x112B370");
        }

        [Token(Token = "0x6012666")]
        [Address(RVA = "0x112B670", Offset = "0x112A070", VA = "0x18112B670")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012666 token=0x6012666 RVA=0x112B670");
        }

        [Token(Token = "0x6012668")]
        [Address(RVA = "0x112B6D0", Offset = "0x112A0D0", VA = "0x18112B6D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012668 token=0x6012668 RVA=0x112B6D0");
        }

        [Token(Token = "0x601266A")]
        [Address(RVA = "0x112B710", Offset = "0x112A110", VA = "0x18112B710", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601266A token=0x601266A RVA=0x112B710");
        }

        [Token(Token = "0x601266B")]
        [Address(RVA = "0x112B710", Offset = "0x112A110", VA = "0x18112B710", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601266B token=0x601266B RVA=0x112B710");
        }
    }

    [Token(Token = "0x200302F")]
    [CompilerGenerated]
    private sealed class _003CGetTopLevelItemsFromCollection_003Ed__14
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FD1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FD1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FD1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FD1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ContainerCollection topLevelCollection;

        [Token(Token = "0x400FD1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ContainerCollection _003C_003E3__topLevelCollection;

        [Token(Token = "0x400FD1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FD20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x17002F4B")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012671")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012671 token=0x6012671 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F4C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012673")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012673 token=0x6012673 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601266C")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetTopLevelItemsFromCollection_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601266C token=0x601266C RVA=0x76B320");
        }

        [Token(Token = "0x601266D")]
        [Address(RVA = "0x112B7F0", Offset = "0x112A1F0", VA = "0x18112B7F0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601266D token=0x601266D RVA=0x112B7F0");
        }

        [Token(Token = "0x601266E")]
        [Address(RVA = "0x112B980", Offset = "0x112A380", VA = "0x18112B980", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601266E token=0x601266E RVA=0x112B980");
        }

        [Token(Token = "0x601266F")]
        [Address(RVA = "0x112BE80", Offset = "0x112A880", VA = "0x18112BE80")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601266F token=0x601266F RVA=0x112BE80");
        }

        [Token(Token = "0x6012670")]
        [Address(RVA = "0x112BEE0", Offset = "0x112A8E0", VA = "0x18112BEE0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012670 token=0x6012670 RVA=0x112BEE0");
        }

        [Token(Token = "0x6012672")]
        [Address(RVA = "0x112BF40", Offset = "0x112A940", VA = "0x18112BF40", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012672 token=0x6012672 RVA=0x112BF40");
        }

        [Token(Token = "0x6012674")]
        [Address(RVA = "0x112BF80", Offset = "0x112A980", VA = "0x18112BF80", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012674 token=0x6012674 RVA=0x112BF80");
        }

        [Token(Token = "0x6012675")]
        [Address(RVA = "0x112BF80", Offset = "0x112A980", VA = "0x18112BF80", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012675 token=0x6012675 RVA=0x112BF80");
        }
    }

    [Token(Token = "0x60125AA")]
    [Address(RVA = "0x1122280", Offset = "0x1120C80", VA = "0x181122280")]
    public static int GetIndexOfItemType(this Item i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125AA token=0x60125AA RVA=0x1122280");
    }

    [Token(Token = "0x60125AB")]
    [IteratorStateMachine(typeof(_003CGetComponents_003Ed__1<>))]
    public static IEnumerable<T> GetComponents<T>(this IEnumerable<Item> items)
        where T : class, IItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125AB token=0x60125AB RVA=unavailable");
    }

    [Token(Token = "0x60125AC")]
    [Address(RVA = "0x11222F0", Offset = "0x1120CF0", VA = "0x1811222F0")]
    [IteratorStateMachine(typeof(_003CGetAllItems_003Ed__2))]
    public static IEnumerable<Item> GetAllItems(this Item topLevelItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125AC token=0x60125AC RVA=0x11222F0");
    }

    [Token(Token = "0x60125AD")]
    [Address(RVA = "0x11223A0", Offset = "0x1120DA0", VA = "0x1811223A0")]
    [IteratorStateMachine(typeof(_003CGetAllItemsFromCollection_003Ed__3))]
    public static IEnumerable<Item> GetAllItemsFromCollection(this ContainerCollection topLevelCollection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125AD token=0x60125AD RVA=0x11223A0");
    }

    [Token(Token = "0x60125AE")]
    [Address(RVA = "0x1122450", Offset = "0x1120E50", VA = "0x181122450")]
    [IteratorStateMachine(typeof(_003CGetAllItemsFromGridItemCollectionNonAlloc_003Ed__4))]
    public static IEnumerable<Item> GetAllItemsFromGridItemCollectionNonAlloc(
        this GridItemCollection gridItemCollection,
        List<Item> preAllocatedList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125AE token=0x60125AE RVA=0x1122450");
    }

    [Token(Token = "0x60125AF")]
    [Address(RVA = "0x1122560", Offset = "0x1120F60", VA = "0x181122560")]
    [IteratorStateMachine(typeof(_003CGetAllItems_003Ed__5))]
    public static IEnumerable<Item> GetAllItems(
        this Item topLevelItem,
        [CanBeNull] Predicate<ContainerCollection> goInsideItemPredicate,
        [CanBeNull] Predicate<IContainer> goInsideContainerPredicate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125AF token=0x60125AF RVA=0x1122560");
    }

    [Token(Token = "0x60125B0")]
    [Address(RVA = "0x11226E0", Offset = "0x11210E0", VA = "0x1811226E0")]
    public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<IContainer> goDeeperPredicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B0 token=0x60125B0 RVA=0x11226E0");
    }

    [Token(Token = "0x60125B1")]
    [Address(RVA = "0x11226F0", Offset = "0x11210F0", VA = "0x1811226F0")]
    public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<ContainerCollection> goDeeperPredicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B1 token=0x60125B1 RVA=0x11226F0");
    }

    [Token(Token = "0x60125B2")]
    [Address(RVA = "0x1122700", Offset = "0x1121100", VA = "0x181122700")]
    [IteratorStateMachine(typeof(_003CGetAllItemsFromCollections_003Ed__8))]
    public static IEnumerable<Item> GetAllItemsFromCollections(this IEnumerable<ContainerCollection> topLevelCollections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B2 token=0x60125B2 RVA=0x1122700");
    }

    [Token(Token = "0x60125B3")]
    [Address(RVA = "0x11227B0", Offset = "0x11211B0", VA = "0x1811227B0")]
    public static void GetAllItemsFromCollectionsNonAlloc(
        this IEnumerable<ContainerCollection> topLevelCollections,
        List<Item> preAllocatedList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B3 token=0x60125B3 RVA=0x11227B0");
    }

    [Token(Token = "0x60125B4")]
    [Address(RVA = "0x11229A0", Offset = "0x11213A0", VA = "0x1811229A0")]
    public static IEnumerable<Item> GetMergedItemContent(this Item thisItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B4 token=0x60125B4 RVA=0x11229A0");
    }

    [Token(Token = "0x60125B5")]
    [Address(RVA = "0x1122AB0", Offset = "0x11214B0", VA = "0x181122AB0")]
    public static IEnumerable<Item> GetNotMergedItems(this Item thisItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B5 token=0x60125B5 RVA=0x1122AB0");
    }

    [Token(Token = "0x60125B6")]
    public static void GetAllItemsNonAlloc<T>(
        this Item thisItem,
        [NotNull] List<T> preAllocatedList,
        bool onlyMerged = false,
        bool includeParent = true
    )
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B6 token=0x60125B6 RVA=unavailable");
    }

    [Token(Token = "0x60125B7")]
    [Address(RVA = "0x1122BC0", Offset = "0x11215C0", VA = "0x181122BC0")]
    public static void GetAllItemsFromCollectionNonAlloc(this ContainerCollection topLevelCollection, List<Item> preAllocatedList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B7 token=0x60125B7 RVA=0x1122BC0");
    }

    [Token(Token = "0x60125B8")]
    [Address(RVA = "0x1122F00", Offset = "0x1121900", VA = "0x181122F00")]
    [IteratorStateMachine(typeof(_003CGetTopLevelItemsFromCollection_003Ed__14))]
    public static IEnumerable<Item> GetTopLevelItemsFromCollection(this ContainerCollection topLevelCollection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B8 token=0x60125B8 RVA=0x1122F00");
    }

    [Token(Token = "0x60125B9")]
    public static void GetAllAssembledItems<T>(this Item thisItem, [NotNull] List<T> preAllocatedList)
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125B9 token=0x60125B9 RVA=unavailable");
    }

    [Token(Token = "0x60125BA")]
    [Address(RVA = "0x1122FB0", Offset = "0x11219B0", VA = "0x181122FB0")]
    [IteratorStateMachine(typeof(_003CGetFirstLevelItems_003Ed__16))]
    public static IEnumerable<Item> GetFirstLevelItems(this ContainerCollection rootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125BA token=0x60125BA RVA=0x1122FB0");
    }

    [Token(Token = "0x60125BB")]
    [Address(RVA = "0x1123060", Offset = "0x1121A60", VA = "0x181123060")]
    [IteratorStateMachine(typeof(_003CGetFirstLevelItemsOrSelf_003Ed__17))]
    private static IEnumerable<Item> GetFirstLevelItemsOrSelf(Item rootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125BB token=0x60125BB RVA=0x1123060");
    }

    [Token(Token = "0x60125BC")]
    [Address(RVA = "0x1123110", Offset = "0x1121B10", VA = "0x181123110")]
    [IteratorStateMachine(typeof(_003CGetFirstLevelContainersOrSelf_003Ed__18))]
    private static IEnumerable<IContainer> GetFirstLevelContainersOrSelf(IContainer rootContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125BC token=0x60125BC RVA=0x1123110");
    }

    [Token(Token = "0x60125BD")]
    [Address(RVA = "0x11231C0", Offset = "0x1121BC0", VA = "0x1811231C0")]
    [IteratorStateMachine(typeof(_003CGetFirstLevelContainers_003Ed__19))]
    public static IEnumerable<IContainer> GetFirstLevelContainers(this ContainerCollection rootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125BD token=0x60125BD RVA=0x11231C0");
    }

    [Token(Token = "0x60125BE")]
    [Address(RVA = "0x1123270", Offset = "0x1121C70", VA = "0x181123270")]
    public static bool IsEmpty(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125BE token=0x60125BE RVA=0x1123270");
    }

    [Token(Token = "0x60125BF")]
    [Address(RVA = "0x11232F0", Offset = "0x1121CF0", VA = "0x1811232F0")]
    public static bool IsNotEmpty(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125BF token=0x60125BF RVA=0x11232F0");
    }

    [Token(Token = "0x60125C0")]
    [Address(RVA = "0x1123370", Offset = "0x1121D70", VA = "0x181123370")]
    public static void GetAllAssembledItemsNonAlloc(this Item thisItem, [NotNull] List<Item> preAllocatedList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C0 token=0x60125C0 RVA=0x1123370");
    }

    [Token(Token = "0x60125C1")]
    public static void GetItemComponentsInChildrenNonAlloc<T>(
        this Item thisItem,
        [NotNull] List<T> preAllocatedList,
        bool onlyMerged = true
    )
        where T : ItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C1 token=0x60125C1 RVA=unavailable");
    }

    [Token(Token = "0x60125C2")]
    public static IEnumerable<T> GetItemComponentsInChildren<T>(this Item thisItem, bool onlyMerged = true)
        where T : class, IItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C2 token=0x60125C2 RVA=unavailable");
    }

    [Token(Token = "0x60125C3")]
    [Address(RVA = "0x11236E0", Offset = "0x11220E0", VA = "0x1811236E0")]
    public static bool CheckForLockable(this Item item, out LockableComponent lockable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C3 token=0x60125C3 RVA=0x11236E0");
    }

    [Token(Token = "0x60125C4")]
    [Address(RVA = "0x1123900", Offset = "0x1122300", VA = "0x181123900")]
    [CanBeNull]
    public static Item GetRootItem(this ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C4 token=0x60125C4 RVA=0x1123900");
    }

    [Token(Token = "0x60125C5")]
    [Address(RVA = "0x11239F0", Offset = "0x11223F0", VA = "0x1811239F0")]
    public static bool IsChildOf(this ItemAddress itemAddress, Item rootItem, bool notMergedWithThisItem = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C5 token=0x60125C5 RVA=0x11239F0");
    }

    [Token(Token = "0x60125C6")]
    [Address(RVA = "0x1123AF0", Offset = "0x11224F0", VA = "0x181123AF0")]
    public static Item GetRootItem(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C6 token=0x60125C6 RVA=0x1123AF0");
    }

    [Token(Token = "0x60125C7")]
    [Address(RVA = "0x1123B50", Offset = "0x1122550", VA = "0x181123B50")]
    [CanBeNull]
    public static Item GetNotMergedParent(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C7 token=0x60125C7 RVA=0x1123B50");
    }

    [Token(Token = "0x60125C8")]
    [Address(RVA = "0x1123C60", Offset = "0x1122660", VA = "0x181123C60")]
    public static Item GetRootMergedItem(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C8 token=0x60125C8 RVA=0x1123C60");
    }

    [Token(Token = "0x60125C9")]
    [Address(RVA = "0x1123D60", Offset = "0x1122760", VA = "0x181123D60")]
    public static bool TryGetRootMergedItem(this ItemAddress address, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125C9 token=0x60125C9 RVA=0x1123D60");
    }

    [Token(Token = "0x60125CA")]
    [Address(RVA = "0x1123E50", Offset = "0x1122850", VA = "0x181123E50")]
    [IteratorStateMachine(typeof(_003CGetAllParentLocations_003Ed__32))]
    public static IEnumerable<ItemAddress> GetAllParentLocations(this Item item, bool onlyMerged = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125CA token=0x60125CA RVA=0x1123E50");
    }

    [Token(Token = "0x60125CB")]
    [Address(RVA = "0x1123F10", Offset = "0x1122910", VA = "0x181123F10")]
    [IteratorStateMachine(typeof(_003CGetAllParentLocations_003Ed__33))]
    public static IEnumerable<ItemAddress> GetAllParentLocations(this ItemAddress location, bool onlyMerged = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125CB token=0x60125CB RVA=0x1123F10");
    }

    [Token(Token = "0x60125CC")]
    [Address(RVA = "0x1123FD0", Offset = "0x11229D0", VA = "0x181123FD0")]
    [IteratorStateMachine(typeof(_003CGetAllParentItems_003Ed__34))]
    public static IEnumerable<Item> GetAllParentItems(this ItemAddress location, bool onlyMerged = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125CC token=0x60125CC RVA=0x1123FD0");
    }

    [Token(Token = "0x60125CD")]
    [Address(RVA = "0x1124090", Offset = "0x1122A90", VA = "0x181124090")]
    [IteratorStateMachine(typeof(_003CGetAllParentItemsAndSelf_003Ed__35))]
    public static IEnumerable<Item> GetAllParentItemsAndSelf(this Item item, bool onlyMerged = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125CD token=0x60125CD RVA=0x1124090");
    }

    [Token(Token = "0x60125CE")]
    [Address(RVA = "0x1124150", Offset = "0x1122B50", VA = "0x181124150")]
    public static IEnumerable<Item> GetAllParentItems(this Item item, bool onlyMerged = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125CE token=0x60125CE RVA=0x1124150");
    }

    [Token(Token = "0x60125CF")]
    [Address(RVA = "0x1124200", Offset = "0x1122C00", VA = "0x181124200")]
    public static bool IsEquipmentAddress(this Inventory inventory, ItemAddress to, out InventoryEquipment parentEquipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125CF token=0x60125CF RVA=0x1124200");
    }

    [Token(Token = "0x60125D0")]
    public static T CloneVisibleItem<T>(this T originalItem)
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D0 token=0x60125D0 RVA=unavailable");
    }

    [Token(Token = "0x60125D1")]
    public static T CloneItem<T>(this T originalItem, [Optional] IDatabaseIdGenerator idGenerator)
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D1 token=0x60125D1 RVA=unavailable");
    }

    [Token(Token = "0x60125D2")]
    public static T CloneItemWithSameId<T>(this T originalItem)
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D2 token=0x60125D2 RVA=unavailable");
    }

    [Token(Token = "0x60125D3")]
    public static T CloneBodyItem<T>(this T originalItem)
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D3 token=0x60125D3 RVA=unavailable");
    }

    [Token(Token = "0x60125D4")]
    [Address(RVA = "0x11247D0", Offset = "0x11231D0", VA = "0x1811247D0")]
    public static IEnumerable<string> GetPrefabPathsWithChildren(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D4 token=0x60125D4 RVA=0x11247D0");
    }

    [Token(Token = "0x60125D5")]
    [Address(RVA = "0x1124C80", Offset = "0x1123680", VA = "0x181124C80")]
    public static DependencyGraph<Diz.Resources.IEasyBundle>.Token GetAllBundleTokens(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D5 token=0x60125D5 RVA=0x1124C80");
    }

    [Token(Token = "0x60125D6")]
    [Address(RVA = "0x1124D60", Offset = "0x1123760", VA = "0x181124D60")]
    public static string GetTruncatedWeightString(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D6 token=0x60125D6 RVA=0x1124D60");
    }

    [Token(Token = "0x60125D7")]
    [Address(RVA = "0x1124E20", Offset = "0x1123820", VA = "0x181124E20")]
    public static string GetSingleItemWeightString(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D7 token=0x60125D7 RVA=0x1124E20");
    }

    [Token(Token = "0x60125D8")]
    [Address(RVA = "0x1124F30", Offset = "0x1123930", VA = "0x181124F30")]
    public static int GetRandomAnimationVariant(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D8 token=0x60125D8 RVA=0x1124F30");
    }

    [Token(Token = "0x60125D9")]
    [Address(RVA = "0x1125030", Offset = "0x1123A30", VA = "0x181125030")]
    public static bool IsChildOf(this Item item, Item possibleParent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125D9 token=0x60125D9 RVA=0x1125030");
    }

    [Token(Token = "0x60125DA")]
    [Address(RVA = "0x1125190", Offset = "0x1123B90", VA = "0x181125190")]
    public static bool ParentRecursiveCheck(this Item item, [NotNull] Item containerItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125DA token=0x60125DA RVA=0x1125190");
    }

    [Token(Token = "0x60125DB")]
    [Address(RVA = "0x1125280", Offset = "0x1123C80", VA = "0x181125280")]
    public static bool Contains(this CompoundItem container, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125DB token=0x60125DB RVA=0x1125280");
    }

    [Token(Token = "0x60125DC")]
    [Address(RVA = "0x1125410", Offset = "0x1123E10", VA = "0x181125410")]
    public static bool IncompatibleByMalfunction(this Weapon weapon, Item mod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125DC token=0x60125DC RVA=0x1125410");
    }

    [Token(Token = "0x60125DD")]
    [Address(RVA = "0x1125540", Offset = "0x1123F40", VA = "0x181125540")]
    private static bool IsUnderbarrelPayload(Item mod, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125DD token=0x60125DD RVA=0x1125540");
    }

    [Token(Token = "0x60125DE")]
    private static T CloneItemInternal<T>(
        T originalItem,
        [Optional] IDatabaseIdGenerator idGenerator,
        bool skipInvisibleContent = false,
        bool resetSpawnedInSession = false
    )
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125DE token=0x60125DE RVA=unavailable");
    }
}
