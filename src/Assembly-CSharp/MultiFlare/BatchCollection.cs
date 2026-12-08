// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace MultiFlare;

[Token(Token = "0x2000F44")]
public class BatchCollection : IEnumerable<FlareBatch>, IEnumerable
{
    [Token(Token = "0x2000F45")]
    [CompilerGenerated]
    private sealed class _003CGetEnumerator_003Ed__10 : IEnumerator<FlareBatch>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005F2C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005F2D")]
        [FieldOffset(Offset = "0x18")]
        private FlareBatch _003C_003E2__current;

        [Token(Token = "0x4005F2E")]
        [FieldOffset(Offset = "0x20")]
        public BatchCollection _003C_003E4__this;

        [Token(Token = "0x4005F2F")]
        [FieldOffset(Offset = "0x28")]
        private Dictionary<FlareType, FlareBatch>.ValueCollection.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x17000FFB")]
        private FlareBatch System_002ECollections_002EGeneric_002EIEnumerator_003CMultiFlare_002EFlareBatch_003E_002ECurrent
        {
            [Token(Token = "0x600675A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600675A token=0x600675A RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000FFC")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600675C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600675C token=0x600675C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006756")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CGetEnumerator_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006756 token=0x6006756 RVA=0x6C2010");
        }

        [Token(Token = "0x6006757")]
        [Address(RVA = "0x20D6BF0", Offset = "0x20D55F0", VA = "0x1820D6BF0", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006757 token=0x6006757 RVA=0x20D6BF0");
        }

        [Token(Token = "0x6006758")]
        [Address(RVA = "0x20D6CC0", Offset = "0x20D56C0", VA = "0x1820D6CC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006758 token=0x6006758 RVA=0x20D6CC0");
        }

        [Token(Token = "0x6006759")]
        [Address(RVA = "0x20D6FD0", Offset = "0x20D59D0", VA = "0x1820D6FD0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006759 token=0x6006759 RVA=0x20D6FD0");
        }

        [Token(Token = "0x600675B")]
        [Address(RVA = "0x20D7020", Offset = "0x20D5A20", VA = "0x1820D7020", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600675B token=0x600675B RVA=0x20D7020");
        }
    }

    [Token(Token = "0x4005F29")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<FlareType, FlareBatch> _batches;

    [Token(Token = "0x4005F2A")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<FlareBatch> _defaultBatches;

    [Token(Token = "0x4005F2B")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<FlareBatch> _instantBatches;

    [Token(Token = "0x17000FF8")]
    public FlareBatch this[FlareType flareType]
    {
        [Token(Token = "0x600674E")]
        [Address(RVA = "0x20D6780", Offset = "0x20D5180", VA = "0x1820D6780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600674E token=0x600674E RVA=0x20D6780"); }
    }

    [Token(Token = "0x17000FF9")]
    public IReadOnlyList<FlareBatch> DefaultBatches
    {
        [Token(Token = "0x600674F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600674F token=0x600674F RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000FFA")]
    public IReadOnlyList<FlareBatch> InstantBatches
    {
        [Token(Token = "0x6006750")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006750 token=0x6006750 RVA=0x710A10"); }
    }

    [Token(Token = "0x6006751")]
    [Address(RVA = "0x20D67E0", Offset = "0x20D51E0", VA = "0x1820D67E0")]
    public void Register(FlareType flareType, FlareBatch batch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006751 token=0x6006751 RVA=0x20D67E0");
    }

    [Token(Token = "0x6006752")]
    [Address(RVA = "0x20D68B0", Offset = "0x20D52B0", VA = "0x1820D68B0", Slot = "4")]
    [IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__10))]
    public IEnumerator<FlareBatch> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006752 token=0x6006752 RVA=0x20D68B0");
    }

    [Token(Token = "0x6006753")]
    [Address(RVA = "0x20D6950", Offset = "0x20D5350", VA = "0x1820D6950")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006753 token=0x6006753 RVA=0x20D6950");
    }

    [Token(Token = "0x6006754")]
    [Address(RVA = "0x20D6A10", Offset = "0x20D5410", VA = "0x1820D6A10", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006754 token=0x6006754 RVA=0x20D6A10");
    }

    [Token(Token = "0x6006755")]
    [Address(RVA = "0x20D6A20", Offset = "0x20D5420", VA = "0x1820D6A20")]
    public BatchCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006755 token=0x6006755 RVA=0x20D6A20");
    }
}
