// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x200087A")]
public class MineDirectionalManager
{
    [Token(Token = "0x200087B")]
    [CompilerGenerated]
    private sealed class _003CGetAffectedMines_003Ed__7
        : IEnumerable<MineDirectional>,
            IEnumerable,
            IEnumerator<MineDirectional>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4003134")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003135")]
        [FieldOffset(Offset = "0x18")]
        private MineDirectional _003C_003E2__current;

        [Token(Token = "0x4003136")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4003137")]
        [FieldOffset(Offset = "0x28")]
        private string tag;

        [Token(Token = "0x4003138")]
        [FieldOffset(Offset = "0x30")]
        public string _003C_003E3__tag;

        [Token(Token = "0x4003139")]
        [FieldOffset(Offset = "0x38")]
        public MineDirectionalManager _003C_003E4__this;

        [Token(Token = "0x400313A")]
        [FieldOffset(Offset = "0x40")]
        private List<MineDirectional>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x170009BE")]
        private MineDirectional System_002ECollections_002EGeneric_002EIEnumerator_003CMineDirectional_003E_002ECurrent
        {
            [Token(Token = "0x6003C28")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C28 token=0x6003C28 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009BF")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003C2A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C2A token=0x6003C2A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003C24")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAffectedMines_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C24 token=0x6003C24 RVA=0x76B320");
        }

        [Token(Token = "0x6003C25")]
        [Address(RVA = "0x1CC40A0", Offset = "0x1CC2AA0", VA = "0x181CC40A0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C25 token=0x6003C25 RVA=0x1CC40A0");
        }

        [Token(Token = "0x6003C26")]
        [Address(RVA = "0x1CC4170", Offset = "0x1CC2B70", VA = "0x181CC4170", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C26 token=0x6003C26 RVA=0x1CC4170");
        }

        [Token(Token = "0x6003C27")]
        [Address(RVA = "0x1CC45E0", Offset = "0x1CC2FE0", VA = "0x181CC45E0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C27 token=0x6003C27 RVA=0x1CC45E0");
        }

        [Token(Token = "0x6003C29")]
        [Address(RVA = "0x1CC4630", Offset = "0x1CC3030", VA = "0x181CC4630", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C29 token=0x6003C29 RVA=0x1CC4630");
        }

        [Token(Token = "0x6003C2B")]
        [Address(RVA = "0x1CC4670", Offset = "0x1CC3070", VA = "0x181CC4670", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<MineDirectional> System_002ECollections_002EGeneric_002EIEnumerable_003CMineDirectional_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C2B token=0x6003C2B RVA=0x1CC4670");
        }

        [Token(Token = "0x6003C2C")]
        [Address(RVA = "0x1CC4670", Offset = "0x1CC3070", VA = "0x181CC4670", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C2C token=0x6003C2C RVA=0x1CC4670");
        }
    }

    [Token(Token = "0x4003133")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<MineDirectional> m_OnExplosion;

    [Token(Token = "0x170009BD")]
    public List<MineDirectional> Mines
    {
        [Token(Token = "0x6003C1F")]
        [Address(RVA = "0x1CC3BC0", Offset = "0x1CC25C0", VA = "0x181CC3BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C1F token=0x6003C1F RVA=0x1CC3BC0"); }
    }

    [Token(Token = "0x140000A7")]
    public event Action<MineDirectional> OnExplosion
    {
        [Token(Token = "0x6003C1D")]
        [Address(RVA = "0x1CC39A0", Offset = "0x1CC23A0", VA = "0x181CC39A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C1D token=0x6003C1D RVA=0x1CC39A0"); }
        [Token(Token = "0x6003C1E")]
        [Address(RVA = "0x1CC3AB0", Offset = "0x1CC24B0", VA = "0x181CC3AB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C1E token=0x6003C1E RVA=0x1CC3AB0"); }
    }

    [Token(Token = "0x6003C20")]
    [Address(RVA = "0x1CC3C20", Offset = "0x1CC2620", VA = "0x181CC3C20")]
    public MineDirectionalManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C20 token=0x6003C20 RVA=0x1CC3C20");
    }

    [Token(Token = "0x6003C21")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    public void OnMineExplosion(MineDirectional mineDirectional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C21 token=0x6003C21 RVA=0x8E3730");
    }

    [Token(Token = "0x6003C22")]
    [Address(RVA = "0x1CC3CC0", Offset = "0x1CC26C0", VA = "0x181CC3CC0")]
    [IteratorStateMachine(typeof(_003CGetAffectedMines_003Ed__7))]
    private IEnumerable<MineDirectional> GetAffectedMines(string tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C22 token=0x6003C22 RVA=0x1CC3CC0");
    }

    [Token(Token = "0x6003C23")]
    [Address(RVA = "0x1CC3DD0", Offset = "0x1CC27D0", VA = "0x181CC3DD0")]
    public void SetArmedState(string tag, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C23 token=0x6003C23 RVA=0x1CC3DD0");
    }
}
