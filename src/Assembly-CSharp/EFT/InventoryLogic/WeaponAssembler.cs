// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003109")]
public static class WeaponAssembler
{
    [Token(Token = "0x200310A")]
    private sealed class AbortException : Exception
    {
        [Token(Token = "0x400FFE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly Error Error;

        [Token(Token = "0x6012B6D")]
        [Address(RVA = "0x1187A10", Offset = "0x1186410", VA = "0x181187A10")]
        public AbortException(Error error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B6D token=0x6012B6D RVA=0x1187A10");
        }
    }

    [Token(Token = "0x200310B")]
    private sealed class ModWithSlot
    {
        [Token(Token = "0x400FFE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Mod Mod;

        [Token(Token = "0x400FFE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Slot Slot;

        [Token(Token = "0x6012B6E")]
        [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
        public ModWithSlot(Mod mod, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B6E token=0x6012B6E RVA=0x6FF8D0");
        }

        [Token(Token = "0x6012B6F")]
        [Address(RVA = "0x1187AC0", Offset = "0x11864C0", VA = "0x181187AC0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B6F token=0x6012B6F RVA=0x1187AC0");
        }
    }

    [Serializable]
    [Token(Token = "0x200310C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FFE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FFE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Mod, Slot, ModWithSlot> _003C_003E9__9_0;

        [Token(Token = "0x400FFE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Mod, bool> _003C_003E9__9_1;

        [Token(Token = "0x400FFEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Mod, Slot, Mod> _003C_003E9__9_2;

        [Token(Token = "0x6012B70")]
        [Address(RVA = "0x1187BE0", Offset = "0x11865E0", VA = "0x181187BE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B70 token=0x6012B70 RVA=0x1187BE0");
        }

        [Token(Token = "0x6012B71")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B71 token=0x6012B71 RVA=0x6C2000");
        }

        [Token(Token = "0x6012B72")]
        [Address(RVA = "0x1187C80", Offset = "0x1186680", VA = "0x181187C80")]
        internal ModWithSlot _003CAssembleAsync_003Eb__9_0(Mod mod, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B72 token=0x6012B72 RVA=0x1187C80");
        }

        [Token(Token = "0x6012B73")]
        [Address(RVA = "0x1187CF0", Offset = "0x11866F0", VA = "0x181187CF0")]
        internal bool _003CAssembleAsync_003Eb__9_1(Mod item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B73 token=0x6012B73 RVA=0x1187CF0");
        }

        [Token(Token = "0x6012B74")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal Mod _003CAssembleAsync_003Eb__9_2(Mod mod, Slot _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B74 token=0x6012B74 RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x200310D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400FFEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Weapon itemBody;

        [Token(Token = "0x400FFEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Weapon buildWeapon;

        [Token(Token = "0x400FFED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x400FFEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<Item> playerItems;

        [Token(Token = "0x6012B75")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B75 token=0x6012B75 RVA=0x6C2000");
        }

        [Token(Token = "0x6012B76")]
        [Address(RVA = "0x1187D90", Offset = "0x1186790", VA = "0x181187D90")]
        internal Option<IEnumerable<MoveResult>> _003CAssemble_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B76 token=0x6012B76 RVA=0x1187D90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200310E")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400FFEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public List<ModWithSlot> modsToInstall;

        [Token(Token = "0x400FFF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public List<Mod> playerMods;

        [Token(Token = "0x400FFF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<ModWithSlot> modsWithSlots;

        [Token(Token = "0x400FFF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Grid sortingTableGrid;

        [Token(Token = "0x400FFF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x400FFF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<MoveResult> moveOperations;
    }

    [Token(Token = "0x200310F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_1
    {
        [Token(Token = "0x400FFF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Mod item;

        [Token(Token = "0x400FFF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Slot itemSlot;

        [Token(Token = "0x6012B77")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B77 token=0x6012B77 RVA=0x6C2000");
        }

        [Token(Token = "0x6012B78")]
        [Address(RVA = "0x1187DE0", Offset = "0x11867E0", VA = "0x181187DE0")]
        internal bool _003CAssembleAsync_003Eb__4(ModWithSlot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B78 token=0x6012B78 RVA=0x1187DE0");
        }
    }

    [Token(Token = "0x2003110")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_2
    {
        [Token(Token = "0x400FFF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Mod item;

        [Token(Token = "0x6012B79")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B79 token=0x6012B79 RVA=0x6C2000");
        }

        [Token(Token = "0x6012B7A")]
        [Address(RVA = "0x1187F30", Offset = "0x1186930", VA = "0x181187F30")]
        internal bool _003CAssembleAsync_003Eb__5(ModWithSlot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B7A token=0x6012B7A RVA=0x1187F30");
        }
    }

    [Token(Token = "0x2003111")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_3
    {
        [Token(Token = "0x400FFF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ModWithSlot slot;

        [Token(Token = "0x6012B7B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B7B token=0x6012B7B RVA=0x6C2000");
        }

        [Token(Token = "0x6012B7C")]
        [Address(RVA = "0x1188070", Offset = "0x1186A70", VA = "0x181188070")]
        internal bool _003CAssembleAsync_003Eb__6(Mod playerItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B7C token=0x6012B7C RVA=0x1188070");
        }
    }

    [Token(Token = "0x2003112")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_4
    {
        [Token(Token = "0x400FFF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Mod innerMod;

        [Token(Token = "0x6012B7D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B7D token=0x6012B7D RVA=0x6C2000");
        }

        [Token(Token = "0x6012B7E")]
        [Address(RVA = "0x11881B0", Offset = "0x1186BB0", VA = "0x1811881B0")]
        internal bool _003CAssembleAsync_003Eb__8(ModWithSlot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B7E token=0x6012B7E RVA=0x11881B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003113")]
    [CompilerGenerated]
    private struct _003CAssemble_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400FFFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FFFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400FFFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Weapon itemBody;

        [Token(Token = "0x400FFFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Weapon buildWeapon;

        [Token(Token = "0x400FFFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InventoryController inventoryController;

        [Token(Token = "0x400FFFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IEnumerable<Item> playerItems;

        [Token(Token = "0x4010000")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

        [Token(Token = "0x4010001")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Option<IEnumerable<MoveResult>>> _003C_003Eu__1;

        [Token(Token = "0x4010002")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private IEnumerator<MoveResult> _003C_003E7__wrap1;

        [Token(Token = "0x4010003")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private MoveResult _003CmoveOption_003E5__3;

        [Token(Token = "0x4010004")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6012B7F")]
        [Address(RVA = "0x11882F0", Offset = "0x1186CF0", VA = "0x1811882F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B7F token=0x6012B7F RVA=0x11882F0");
        }

        [Token(Token = "0x6012B80")]
        [Address(RVA = "0x11892F0", Offset = "0x1187CF0", VA = "0x1811892F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B80 token=0x6012B80 RVA=0x11892F0");
        }
    }

    [Token(Token = "0x2003114")]
    [CompilerGenerated]
    private sealed class _003CAssembleOperationsList_003Ed__11
        : IEnumerable<OperationResult<MoveResult>>,
            IEnumerable,
            IEnumerator<OperationResult<MoveResult>>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010005")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010006")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private OperationResult<MoveResult> _003C_003E2__current;

        [Token(Token = "0x4010007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Item item;

        [Token(Token = "0x4010009")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Item _003C_003E3__item;

        [Token(Token = "0x401000A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<ModWithSlot> modsWithSlots;

        [Token(Token = "0x401000B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public List<ModWithSlot> _003C_003E3__modsWithSlots;

        [Token(Token = "0x401000C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ItemController itemController;

        [Token(Token = "0x401000D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public ItemController _003C_003E3__itemController;

        [Token(Token = "0x401000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Weapon _003Cweapon_003E5__2;

        [Token(Token = "0x401000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private List<ModWithSlot> _003Coriginal_003E5__3;

        [Token(Token = "0x4010010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private List<Mod> _003Cmoved_003E5__4;

        [Token(Token = "0x4010011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private int _003Ci_003E5__5;

        [Token(Token = "0x4010012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private List<ModWithSlot>.Enumerator _003C_003E7__wrap5;

        [Token(Token = "0x4010013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private Mod _003CcurrentMod_003E5__7;

        [Token(Token = "0x4010014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private Slot _003CbuildSlot_003E5__8;

        [Token(Token = "0x4010015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private IEnumerator<Slot> _003C_003E7__wrap8;

        [Token(Token = "0x4010016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private OperationResult<MoveResult> _003CoperationResult_003E5__10;

        [Token(Token = "0x1700301B")]
        private OperationResult<MoveResult> System_002ECollections_002EGeneric_002EIEnumerator_003CDiz_002ELanguageExtensions_002EOperationResult_003CEFT_002EInventoryLogic_002EMoveResult_003E_003E_002ECurrent
        {
            [Token(Token = "0x6012B86")]
            [Address(RVA = "0x76CF50", Offset = "0x76B950", VA = "0x18076CF50", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B86 token=0x6012B86 RVA=0x76CF50"); }
        }

        [Token(Token = "0x1700301C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012B88")]
            [Address(RVA = "0x118A390", Offset = "0x1188D90", VA = "0x18118A390", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B88 token=0x6012B88 RVA=0x118A390"); }
        }

        [Token(Token = "0x6012B81")]
        [Address(RVA = "0x76C530", Offset = "0x76AF30", VA = "0x18076C530")]
        [DebuggerHidden]
        public _003CAssembleOperationsList_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B81 token=0x6012B81 RVA=0x76C530");
        }

        [Token(Token = "0x6012B82")]
        [Address(RVA = "0x1189360", Offset = "0x1187D60", VA = "0x181189360", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B82 token=0x6012B82 RVA=0x1189360");
        }

        [Token(Token = "0x6012B83")]
        [Address(RVA = "0x1189520", Offset = "0x1187F20", VA = "0x181189520", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B83 token=0x6012B83 RVA=0x1189520");
        }

        [Token(Token = "0x6012B84")]
        [Address(RVA = "0x118A2A0", Offset = "0x1188CA0", VA = "0x18118A2A0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B84 token=0x6012B84 RVA=0x118A2A0");
        }

        [Token(Token = "0x6012B85")]
        [Address(RVA = "0x118A2F0", Offset = "0x1188CF0", VA = "0x18118A2F0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B85 token=0x6012B85 RVA=0x118A2F0");
        }

        [Token(Token = "0x6012B87")]
        [Address(RVA = "0x118A350", Offset = "0x1188D50", VA = "0x18118A350", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B87 token=0x6012B87 RVA=0x118A350");
        }

        [Token(Token = "0x6012B89")]
        [Address(RVA = "0x118A3E0", Offset = "0x1188DE0", VA = "0x18118A3E0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<
            OperationResult<MoveResult>
        > System_002ECollections_002EGeneric_002EIEnumerable_003CDiz_002ELanguageExtensions_002EOperationResult_003CEFT_002EInventoryLogic_002EMoveResult_003E_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B89 token=0x6012B89 RVA=0x118A3E0");
        }

        [Token(Token = "0x6012B8A")]
        [Address(RVA = "0x118A3E0", Offset = "0x1188DE0", VA = "0x18118A3E0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B8A token=0x6012B8A RVA=0x118A3E0");
        }
    }

    [Token(Token = "0x6012B60")]
    [Address(RVA = "0x1184D80", Offset = "0x1183780", VA = "0x181184D80")]
    public static List<Mod> GetInstalledMods(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B60 token=0x6012B60 RVA=0x1184D80");
    }

    [Token(Token = "0x6012B61")]
    [Address(RVA = "0x1184EA0", Offset = "0x11838A0", VA = "0x181184EA0")]
    public static bool CheckIfAlreadyBuilt(Weapon weapon, Weapon assemblingWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B61 token=0x6012B61 RVA=0x1184EA0");
    }

    [Token(Token = "0x6012B62")]
    [Address(RVA = "0x1184EC0", Offset = "0x11838C0", VA = "0x181184EC0")]
    public static bool IsSameBuild(CompoundItem first, CompoundItem second, bool ignoreMagazines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B62 token=0x6012B62 RVA=0x1184EC0");
    }

    [Token(Token = "0x6012B63")]
    [Address(RVA = "0x11850C0", Offset = "0x1183AC0", VA = "0x1811850C0")]
    private static Mod GetBuildMod(Slot slot, bool ignoreMagazines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B63 token=0x6012B63 RVA=0x11850C0");
    }

    [Token(Token = "0x6012B64")]
    [Address(RVA = "0x11851C0", Offset = "0x1183BC0", VA = "0x1811851C0")]
    private static Slot GetParentSlot(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B64 token=0x6012B64 RVA=0x11851C0");
    }

    [Token(Token = "0x6012B65")]
    [Address(RVA = "0x11852E0", Offset = "0x1183CE0", VA = "0x1811852E0")]
    private static bool IsSameSlotPath(Slot first, Slot second)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B65 token=0x6012B65 RVA=0x11852E0");
    }

    [Token(Token = "0x6012B66")]
    [Address(RVA = "0x11854D0", Offset = "0x1183ED0", VA = "0x1811854D0")]
    [AsyncStateMachine(typeof(_003CAssemble_003Ed__8))]
    public static Task<bool> Assemble(
        Weapon itemBody,
        Weapon buildWeapon,
        InventoryController inventoryController,
        IEnumerable<Item> playerItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B66 token=0x6012B66 RVA=0x11854D0");
    }

    [Token(Token = "0x6012B67")]
    [Address(RVA = "0x1185790", Offset = "0x1184190", VA = "0x181185790")]
    private static Option<IEnumerable<MoveResult>> AssembleAsync(
        Weapon itemBody,
        Weapon buildWeapon,
        InventoryController inventoryController,
        IEnumerable<Item> playerItems,
        bool simulate = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B67 token=0x6012B67 RVA=0x1185790");
    }

    [Token(Token = "0x6012B68")]
    [Address(RVA = "0x11871F0", Offset = "0x1185BF0", VA = "0x1811871F0")]
    private static bool CheckError(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B68 token=0x6012B68 RVA=0x11871F0");
    }

    [Token(Token = "0x6012B69")]
    [Address(RVA = "0x11873C0", Offset = "0x1185DC0", VA = "0x1811873C0")]
    [IteratorStateMachine(typeof(_003CAssembleOperationsList_003Ed__11))]
    private static IEnumerable<OperationResult<MoveResult>> AssembleOperationsList(
        Item item,
        List<ModWithSlot> modsWithSlots,
        ItemController itemController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B69 token=0x6012B69 RVA=0x11873C0");
    }

    [Token(Token = "0x6012B6A")]
    private static List<T> ConvertSlotsLayerByLayer<T>(Stack<Slot> slots, Func<Mod, Slot, T> selector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B6A token=0x6012B6A RVA=unavailable");
    }

    [Token(Token = "0x6012B6B")]
    [Address(RVA = "0x1187540", Offset = "0x1185F40", VA = "0x181187540")]
    [CompilerGenerated]
    private static void _003CAssembleAsync_003Eg__ProcessItemForSlot_007C9_7(
        Mod processingItem,
        ModWithSlot processingSlot,
        ref _003C_003Ec__DisplayClass9_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B6B token=0x6012B6B RVA=0x1187540");
    }

    [Token(Token = "0x6012B6C")]
    [Address(RVA = "0x11878E0", Offset = "0x11862E0", VA = "0x1811878E0")]
    [CompilerGenerated]
    private static void _003CAssembleAsync_003Eg__TryAddOperation_007C9_3(
        OperationResult<MoveResult> moveResult,
        ref _003C_003Ec__DisplayClass9_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B6C token=0x6012B6C RVA=0x11878E0");
    }
}
