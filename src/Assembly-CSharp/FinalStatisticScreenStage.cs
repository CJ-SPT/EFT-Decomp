// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C8D")]
public abstract class FinalStatisticScreenStage : EftScreenState
{
    [Token(Token = "0x2000C8E")]
    [CompilerGenerated]
    private sealed class _003CBuildRows_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004AF4")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004AF5")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004AF6")]
        [FieldOffset(Offset = "0x20")]
        public List<(FinalStatisticsScreen.EFinalStatisticsIcon, string name, string value)> infos;

        [Token(Token = "0x4004AF7")]
        [FieldOffset(Offset = "0x28")]
        public FinalStatisticScreenStage _003C_003E4__this;

        [Token(Token = "0x4004AF8")]
        [FieldOffset(Offset = "0x30")]
        private List<StatItemRow> _003Cviews_003E5__2;

        [Token(Token = "0x4004AF9")]
        [FieldOffset(Offset = "0x38")]
        private int _003Cindex_003E5__3;

        [Token(Token = "0x17000D52")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600577F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600577F token=0x600577F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D53")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005781")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005781 token=0x6005781 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600577C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CBuildRows_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600577C token=0x600577C RVA=0x6C2010");
        }

        [Token(Token = "0x600577D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600577D token=0x600577D RVA=0x6C2000");
        }

        [Token(Token = "0x600577E")]
        [Address(RVA = "0x1F15F70", Offset = "0x1F14970", VA = "0x181F15F70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600577E token=0x600577E RVA=0x1F15F70");
        }

        [Token(Token = "0x6005780")]
        [Address(RVA = "0x1F16500", Offset = "0x1F14F00", VA = "0x181F16500", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005780 token=0x6005780 RVA=0x1F16500");
        }
    }

    [Token(Token = "0x4004AEE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected Transform _container;

    [Token(Token = "0x4004AEF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    protected CanvasGroup _nextBackAlphaGroup;

    [Token(Token = "0x4004AF0")]
    [FieldOffset(Offset = "0xA0")]
    protected FinalStatisticsScreen.FinalStatsArgs _args;

    [Token(Token = "0x4004AF1")]
    [FieldOffset(Offset = "0xA8")]
    protected UIParent _parentUI;

    [Token(Token = "0x4004AF2")]
    [FieldOffset(Offset = "0xB0")]
    protected MonoBehaviour _monoContext;

    [Token(Token = "0x4004AF3")]
    [FieldOffset(Offset = "0xB8")]
    protected bool _showDone;

    [Token(Token = "0x6005778")]
    [Address(RVA = "0x1F15A60", Offset = "0x1F14460", VA = "0x181F15A60")]
    public void Init(FinalStatisticsScreen.FinalStatsArgs args, UIParent parentUI, MonoBehaviour monoContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005778 token=0x6005778 RVA=0x1F15A60");
    }

    [Token(Token = "0x6005779")]
    [Address(RVA = "0x1F15B90", Offset = "0x1F14590", VA = "0x181F15B90")]
    protected void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005779 token=0x6005779 RVA=0x1F15B90");
    }

    [Token(Token = "0x600577A")]
    [Address(RVA = "0x1F15E70", Offset = "0x1F14870", VA = "0x181F15E70")]
    [IteratorStateMachine(typeof(_003CBuildRows_003Ed__8))]
    protected IEnumerator BuildRows(List<(FinalStatisticsScreen.EFinalStatisticsIcon, string name, string value)> infos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600577A token=0x600577A RVA=0x1F15E70");
    }

    [Token(Token = "0x600577B")]
    [Address(RVA = "0x14BC6A0", Offset = "0x14BB0A0", VA = "0x1814BC6A0")]
    protected FinalStatisticScreenStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600577B token=0x600577B RVA=0x14BC6A0");
    }
}
