// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E69")]
public static class MenuLoadProfiler
{
    [Token(Token = "0x2001E6A")]
    private struct Record
    {
        [Token(Token = "0x400B24F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string Name;

        [Token(Token = "0x400B250")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public double StartMs;

        [Token(Token = "0x400B251")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public double EndMs;

        [Token(Token = "0x400B252")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool IsMark;
    }

    [Token(Token = "0x2001E6B")]
    private sealed class ScopeToken : IDisposable
    {
        [Token(Token = "0x400B253")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly int _index;

        [Token(Token = "0x400B254")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        private bool _disposed;

        [Token(Token = "0x600C556")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        public ScopeToken(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C556 token=0x600C556 RVA=0x6C2010");
        }

        [Token(Token = "0x600C557")]
        [Address(RVA = "0xA157F0", Offset = "0xA141F0", VA = "0x180A157F0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C557 token=0x600C557 RVA=0xA157F0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001E6C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B255")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B256")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Record, int, (Record r, int i)> _003C_003E9__21_0;

        [Token(Token = "0x400B257")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<(Record r, int i), double> _003C_003E9__21_1;

        [Token(Token = "0x400B258")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<(Record r, int i), bool> _003C_003E9__21_2;

        [Token(Token = "0x400B259")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<(Record r, int i), bool> _003C_003E9__21_3;

        [Token(Token = "0x400B25A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<(Record r, int i), bool> _003C_003E9__21_4;

        [Token(Token = "0x400B25B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<(Record r, int i), bool> _003C_003E9__21_5;

        [Token(Token = "0x400B25C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<(Record r, int i), bool> _003C_003E9__21_6;

        [Token(Token = "0x400B25D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Record, bool> _003C_003E9__21_7;

        [Token(Token = "0x400B25E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<(string Name, double Duration, bool Unfinished), bool> _003C_003E9__21_9;

        [Token(Token = "0x400B25F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<(string Name, double Duration, bool Unfinished), double> _003C_003E9__21_10;

        [Token(Token = "0x400B260")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<Record, bool> _003C_003E9__21_11;

        [Token(Token = "0x400B261")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<(string Name, double Overlap), bool> _003C_003E9__21_13;

        [Token(Token = "0x400B262")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<(string Name, double Overlap), double> _003C_003E9__21_14;

        [Token(Token = "0x600C558")]
        [Address(RVA = "0xA15CA0", Offset = "0xA146A0", VA = "0x180A15CA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C558 token=0x600C558 RVA=0xA15CA0");
        }

        [Token(Token = "0x600C559")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C559 token=0x600C559 RVA=0x6C2000");
        }

        [Token(Token = "0x600C55A")]
        [Address(RVA = "0xA15D40", Offset = "0xA14740", VA = "0x180A15D40")]
        internal (Record, int) _003CBuildReport_003Eb__21_0(Record r, int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C55A token=0x600C55A RVA=0xA15D40");
        }

        [Token(Token = "0x600C55B")]
        [Address(RVA = "0xA15DF0", Offset = "0xA147F0", VA = "0x180A15DF0")]
        internal double _003CBuildReport_003Eb__21_1((Record r, int i) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C55B token=0x600C55B RVA=0xA15DF0");
        }

        [Token(Token = "0x600C55C")]
        [Address(RVA = "0xA15E00", Offset = "0xA14800", VA = "0x180A15E00")]
        internal bool _003CBuildReport_003Eb__21_2((Record r, int i) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C55C token=0x600C55C RVA=0xA15E00");
        }

        [Token(Token = "0x600C55D")]
        [Address(RVA = "0xA15E10", Offset = "0xA14810", VA = "0x180A15E10")]
        internal bool _003CBuildReport_003Eb__21_3((Record r, int i) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C55D token=0x600C55D RVA=0xA15E10");
        }

        [Token(Token = "0x600C55E")]
        [Address(RVA = "0xA15E90", Offset = "0xA14890", VA = "0x180A15E90")]
        internal bool _003CBuildReport_003Eb__21_4((Record r, int i) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C55E token=0x600C55E RVA=0xA15E90");
        }

        [Token(Token = "0x600C55F")]
        [Address(RVA = "0xA15F10", Offset = "0xA14910", VA = "0x180A15F10")]
        internal bool _003CBuildReport_003Eb__21_5((Record r, int i) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C55F token=0x600C55F RVA=0xA15F10");
        }

        [Token(Token = "0x600C560")]
        [Address(RVA = "0xA15F90", Offset = "0xA14990", VA = "0x180A15F90")]
        internal bool _003CBuildReport_003Eb__21_6((Record r, int i) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C560 token=0x600C560 RVA=0xA15F90");
        }

        [Token(Token = "0x600C561")]
        [Address(RVA = "0xA16010", Offset = "0xA14A10", VA = "0x180A16010")]
        internal bool _003CBuildReport_003Eb__21_7(Record r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C561 token=0x600C561 RVA=0xA16010");
        }

        [Token(Token = "0x600C562")]
        [Address(RVA = "0xA16020", Offset = "0xA14A20", VA = "0x180A16020")]
        internal bool _003CBuildReport_003Eb__21_9((string Name, double Duration, bool Unfinished) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C562 token=0x600C562 RVA=0xA16020");
        }

        [Token(Token = "0x600C563")]
        [Address(RVA = "0xA15DF0", Offset = "0xA147F0", VA = "0x180A15DF0")]
        internal double _003CBuildReport_003Eb__21_10((string Name, double Duration, bool Unfinished) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C563 token=0x600C563 RVA=0xA15DF0");
        }

        [Token(Token = "0x600C564")]
        [Address(RVA = "0xA16010", Offset = "0xA14A10", VA = "0x180A16010")]
        internal bool _003CBuildReport_003Eb__21_11(Record r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C564 token=0x600C564 RVA=0xA16010");
        }

        [Token(Token = "0x600C565")]
        [Address(RVA = "0xA16020", Offset = "0xA14A20", VA = "0x180A16020")]
        internal bool _003CBuildReport_003Eb__21_13((string Name, double Overlap) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C565 token=0x600C565 RVA=0xA16020");
        }

        [Token(Token = "0x600C566")]
        [Address(RVA = "0xA15DF0", Offset = "0xA147F0", VA = "0x180A15DF0")]
        internal double _003CBuildReport_003Eb__21_14((string Name, double Overlap) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C566 token=0x600C566 RVA=0xA15DF0");
        }
    }

    [Token(Token = "0x2001E6D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x400B263")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public double nowMs;

        [Token(Token = "0x600C567")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C567 token=0x600C567 RVA=0x6C2000");
        }

        [Token(Token = "0x600C568")]
        [Address(RVA = "0xA16040", Offset = "0xA14A40", VA = "0x180A16040")]
        internal (string, double, bool) _003CBuildReport_003Eb__8(Record r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C568 token=0x600C568 RVA=0xA16040");
        }
    }

    [Token(Token = "0x2001E6E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_1
    {
        [Token(Token = "0x400B264")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public double interactiveMs;

        [Token(Token = "0x400B265")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C569")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C569 token=0x600C569 RVA=0x6C2000");
        }

        [Token(Token = "0x600C56A")]
        [Address(RVA = "0xA16120", Offset = "0xA14B20", VA = "0x180A16120")]
        internal (string, double) _003CBuildReport_003Eb__12(Record r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C56A token=0x600C56A RVA=0xA16120");
        }
    }

    [Token(Token = "0x2001E6F")]
    [CompilerGenerated]
    private sealed class _003CCo_MarkEndOfFrame_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B266")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B267")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B268")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string name;

        [Token(Token = "0x17001CFA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C56E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C56E token=0x600C56E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001CFB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C570")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C570 token=0x600C570 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600C56B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_MarkEndOfFrame_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C56B token=0x600C56B RVA=0x6C2010");
        }

        [Token(Token = "0x600C56C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C56C token=0x600C56C RVA=0x6C2000");
        }

        [Token(Token = "0x600C56D")]
        [Address(RVA = "0xA16290", Offset = "0xA14C90", VA = "0x180A16290", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C56D token=0x600C56D RVA=0xA16290");
        }

        [Token(Token = "0x600C56F")]
        [Address(RVA = "0xA16380", Offset = "0xA14D80", VA = "0x180A16380", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C56F token=0x600C56F RVA=0xA16380");
        }
    }

    [Token(Token = "0x2001E70")]
    [CompilerGenerated]
    private sealed class _003CCo_MarkNextFrame_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B269")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B26A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B26B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string name;

        [Token(Token = "0x17001CFC")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C574")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C574 token=0x600C574 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001CFD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C576")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C576 token=0x600C576 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600C571")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_MarkNextFrame_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C571 token=0x600C571 RVA=0x6C2010");
        }

        [Token(Token = "0x600C572")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C572 token=0x600C572 RVA=0x6C2000");
        }

        [Token(Token = "0x600C573")]
        [Address(RVA = "0xA163C0", Offset = "0xA14DC0", VA = "0x180A163C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C573 token=0x600C573 RVA=0xA163C0");
        }

        [Token(Token = "0x600C575")]
        [Address(RVA = "0xA16490", Offset = "0xA14E90", VA = "0x180A16490", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C575 token=0x600C575 RVA=0xA16490");
        }
    }

    [Token(Token = "0x400B249")]
    private const double MIN_REPORTED_INTERVAL_MS = 100.0;

    [Token(Token = "0x400B24A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly object Sync;

    [Token(Token = "0x400B24B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Stopwatch _sw;

    [Token(Token = "0x400B24C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static List<Record> _entries;

    [Token(Token = "0x400B24D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static bool _reportRequested;

    [Token(Token = "0x400B24E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19")]
    private static bool _reportPrinted;

    [Token(Token = "0x600C545")]
    [Address(RVA = "0xA10B70", Offset = "0xA0F570", VA = "0x180A10B70")]
    public static void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C545 token=0x600C545 RVA=0xA10B70");
    }

    [Token(Token = "0x600C546")]
    [Address(RVA = "0xA10EC0", Offset = "0xA0F8C0", VA = "0x180A10EC0")]
    public static void StartFlow(string startMarkName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C546 token=0x600C546 RVA=0xA10EC0");
    }

    [Token(Token = "0x600C547")]
    [Address(RVA = "0xA11360", Offset = "0xA0FD60", VA = "0x180A11360")]
    public static IDisposable Begin(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C547 token=0x600C547 RVA=0xA11360");
    }

    [Token(Token = "0x600C548")]
    [Address(RVA = "0xA116A0", Offset = "0xA100A0", VA = "0x180A116A0")]
    public static void Mark(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C548 token=0x600C548 RVA=0xA116A0");
    }

    [Token(Token = "0x600C549")]
    [Address(RVA = "0xA11820", Offset = "0xA10220", VA = "0x180A11820")]
    public static void RequestReport([Optional] string milestoneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C549 token=0x600C549 RVA=0xA11820");
    }

    [Token(Token = "0x600C54A")]
    [Address(RVA = "0xA11A50", Offset = "0xA10450", VA = "0x180A11A50")]
    public static void MarkNextFrame(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C54A token=0x600C54A RVA=0xA11A50");
    }

    [Token(Token = "0x600C54B")]
    [Address(RVA = "0xA11B40", Offset = "0xA10540", VA = "0x180A11B40")]
    public static void MarkEndOfFrame(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C54B token=0x600C54B RVA=0xA11B40");
    }

    [Token(Token = "0x600C54C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void PrintReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C54C token=0x600C54C RVA=0x6C2000");
    }

    [Token(Token = "0x600C54D")]
    [Address(RVA = "0xA11C30", Offset = "0xA10630", VA = "0x180A11C30")]
    private static void EnsureInitializedNoLock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C54D token=0x600C54D RVA=0xA11C30");
    }

    [Token(Token = "0x600C54E")]
    [Address(RVA = "0xA11EB0", Offset = "0xA108B0", VA = "0x180A11EB0")]
    private static void AddMarkNoLock(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C54E token=0x600C54E RVA=0xA11EB0");
    }

    [Token(Token = "0x600C54F")]
    [Address(RVA = "0xA12040", Offset = "0xA10A40", VA = "0x180A12040")]
    private static string TryBuildRequestedReportNoLock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C54F token=0x600C54F RVA=0xA12040");
    }

    [Token(Token = "0x600C550")]
    [Address(RVA = "0xA12200", Offset = "0xA10C00", VA = "0x180A12200")]
    private static bool HasUnfinishedIntervalsNoLock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C550 token=0x600C550 RVA=0xA12200");
    }

    [Token(Token = "0x600C551")]
    [Address(RVA = "0xA123E0", Offset = "0xA10DE0", VA = "0x180A123E0")]
    private static bool HasMarkNoLock(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C551 token=0x600C551 RVA=0xA123E0");
    }

    [Token(Token = "0x600C552")]
    [Address(RVA = "0xA125F0", Offset = "0xA10FF0", VA = "0x180A125F0")]
    private static string BuildReport(List<Record> snapshot, double totalMs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C552 token=0x600C552 RVA=0xA125F0");
    }

    [Token(Token = "0x600C553")]
    [Address(RVA = "0xA15600", Offset = "0xA14000", VA = "0x180A15600")]
    [IteratorStateMachine(typeof(_003CCo_MarkNextFrame_003Ed__22))]
    private static IEnumerator Co_MarkNextFrame(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C553 token=0x600C553 RVA=0xA15600");
    }

    [Token(Token = "0x600C554")]
    [Address(RVA = "0xA156A0", Offset = "0xA140A0", VA = "0x180A156A0")]
    [IteratorStateMachine(typeof(_003CCo_MarkEndOfFrame_003Ed__23))]
    private static IEnumerator Co_MarkEndOfFrame(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C554 token=0x600C554 RVA=0xA156A0");
    }

    [Token(Token = "0x600C555")]
    [Address(RVA = "0xA15740", Offset = "0xA14140", VA = "0x180A15740")]
    static MenuLoadProfiler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C555 token=0x600C555 RVA=0xA15740");
    }
}
