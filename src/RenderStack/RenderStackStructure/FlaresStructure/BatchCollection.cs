// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000291")]
public class BatchCollection : IEnumerable<FlareBatch>, IEnumerable
{
    [Token(Token = "0x2000292")]
    [CompilerGenerated]
    private sealed class _003CGetEnumerator_003Ed__10 : IEnumerator<FlareBatch>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4001152")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4001153")]
        [FieldOffset(Offset = "0x18")]
        private FlareBatch _003C_003E2__current;

        [Token(Token = "0x4001154")]
        [FieldOffset(Offset = "0x20")]
        public BatchCollection _003C_003E4__this;

        [Token(Token = "0x4001155")]
        [FieldOffset(Offset = "0x28")]
        private Dictionary<FlareType, FlareBatch>.ValueCollection.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x170006E6")]
        private FlareBatch System_002ECollections_002EGeneric_002EIEnumerator_003CRenderStackStructure_002EFlaresStructure_002EFlareBatch_003E_002ECurrent
        {
            [Token(Token = "0x600115A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115A token=0x600115A RVA=0x765DD0"); }
        }

        [Token(Token = "0x170006E7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600115C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115C token=0x600115C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6001156")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CGetEnumerator_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001156 token=0x6001156 RVA=0x6C2010");
        }

        [Token(Token = "0x6001157")]
        [Address(RVA = "0x4B62A10", Offset = "0x4B61410", VA = "0x184B62A10", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001157 token=0x6001157 RVA=0x4B62A10");
        }

        [Token(Token = "0x6001158")]
        [Address(RVA = "0x4B62AE0", Offset = "0x4B614E0", VA = "0x184B62AE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001158 token=0x6001158 RVA=0x4B62AE0");
        }

        [Token(Token = "0x6001159")]
        [Address(RVA = "0x4B62DF0", Offset = "0x4B617F0", VA = "0x184B62DF0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001159 token=0x6001159 RVA=0x4B62DF0");
        }

        [Token(Token = "0x600115B")]
        [Address(RVA = "0x4B62E40", Offset = "0x4B61840", VA = "0x184B62E40", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600115B token=0x600115B RVA=0x4B62E40");
        }
    }

    [Token(Token = "0x400114F")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<FlareType, FlareBatch> _batches;

    [Token(Token = "0x4001150")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<FlareBatch> _defaultBatches;

    [Token(Token = "0x4001151")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<FlareBatch> _instantBatches;

    [Token(Token = "0x170006E3")]
    public FlareBatch this[FlareType flareType]
    {
        [Token(Token = "0x600114E")]
        [Address(RVA = "0x4B625A0", Offset = "0x4B60FA0", VA = "0x184B625A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600114E token=0x600114E RVA=0x4B625A0"); }
    }

    [Token(Token = "0x170006E4")]
    public IReadOnlyList<FlareBatch> DefaultBatches
    {
        [Token(Token = "0x600114F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600114F token=0x600114F RVA=0x765DD0"); }
    }

    [Token(Token = "0x170006E5")]
    public IReadOnlyList<FlareBatch> InstantBatches
    {
        [Token(Token = "0x6001150")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001150 token=0x6001150 RVA=0x710A10"); }
    }

    [Token(Token = "0x6001151")]
    [Address(RVA = "0x4B62600", Offset = "0x4B61000", VA = "0x184B62600")]
    public void Register(FlareType flareType, FlareBatch batch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001151 token=0x6001151 RVA=0x4B62600");
    }

    [Token(Token = "0x6001152")]
    [Address(RVA = "0x4B626D0", Offset = "0x4B610D0", VA = "0x184B626D0", Slot = "4")]
    [IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__10))]
    public IEnumerator<FlareBatch> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001152 token=0x6001152 RVA=0x4B626D0");
    }

    [Token(Token = "0x6001153")]
    [Address(RVA = "0x4B62770", Offset = "0x4B61170", VA = "0x184B62770")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001153 token=0x6001153 RVA=0x4B62770");
    }

    [Token(Token = "0x6001154")]
    [Address(RVA = "0x4B62830", Offset = "0x4B61230", VA = "0x184B62830", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001154 token=0x6001154 RVA=0x4B62830");
    }

    [Token(Token = "0x6001155")]
    [Address(RVA = "0x4B62840", Offset = "0x4B61240", VA = "0x184B62840")]
    public BatchCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001155 token=0x6001155 RVA=0x4B62840");
    }
}
