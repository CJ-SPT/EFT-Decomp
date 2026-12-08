// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004039")]
public sealed class CancellableFiltersPanel : UIElement
{
    [Token(Token = "0x200403A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4014D7F")]
        [FieldOffset(Offset = "0x10")]
        public RagFair ragfair;

        [Token(Token = "0x60187D1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D1 token=0x60187D1 RVA=0x6C2000");
        }

        [Token(Token = "0x60187D2")]
        [Address(RVA = "0x1937B10", Offset = "0x1936510", VA = "0x181937B10")]
        internal void _003CShow_003Eb__0(CancellableFilter item, CancellableFilterPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D2 token=0x60187D2 RVA=0x1937B10");
        }

        [Token(Token = "0x60187D3")]
        [Address(RVA = "0x1937B10", Offset = "0x1936510", VA = "0x181937B10")]
        internal void _003CShow_003Eb__1(CancellableFilter item, CancellableFilterPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D3 token=0x60187D3 RVA=0x1937B10");
        }
    }

    [Token(Token = "0x200403B")]
    [CompilerGenerated]
    private sealed class _003CCo_Wait_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4014D80")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4014D81")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4014D82")]
        [FieldOffset(Offset = "0x20")]
        public CancellableFiltersPanel _003C_003E4__this;

        [Token(Token = "0x17003D2F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60187D7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D7 token=0x60187D7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003D30")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60187D9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D9 token=0x60187D9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60187D4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_Wait_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D4 token=0x60187D4 RVA=0x6C2010");
        }

        [Token(Token = "0x60187D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D5 token=0x60187D5 RVA=0x6C2000");
        }

        [Token(Token = "0x60187D6")]
        [Address(RVA = "0x1937B40", Offset = "0x1936540", VA = "0x181937B40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D6 token=0x60187D6 RVA=0x1937B40");
        }

        [Token(Token = "0x60187D8")]
        [Address(RVA = "0x1937DE0", Offset = "0x19367E0", VA = "0x181937DE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D8 token=0x60187D8 RVA=0x1937DE0");
        }
    }

    [Token(Token = "0x4014D76")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _verticalPanel;

    [Token(Token = "0x4014D77")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _expandButton;

    [Token(Token = "0x4014D78")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CancellableFilterPanel _horizontalFilterPanel;

    [Token(Token = "0x4014D79")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _horizontalContainer;

    [Token(Token = "0x4014D7A")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CancellableFilterPanel _verticalFilterPanel;

    [Token(Token = "0x4014D7B")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RectTransform _verticalContainer;

    [Token(Token = "0x4014D7C")]
    [FieldOffset(Offset = "0xA0")]
    private CancellableFilters _filters;

    [Token(Token = "0x4014D7D")]
    [FieldOffset(Offset = "0xA8")]
    private bool _expandedStatus;

    [Token(Token = "0x4014D7E")]
    [FieldOffset(Offset = "0xB0")]
    private Coroutine _waitCoroutine;

    [Token(Token = "0x60187C8")]
    [Address(RVA = "0x1936FB0", Offset = "0x19359B0", VA = "0x181936FB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C8 token=0x60187C8 RVA=0x1936FB0");
    }

    [Token(Token = "0x60187C9")]
    [Address(RVA = "0x1937060", Offset = "0x1935A60", VA = "0x181937060")]
    public void Show(RagFair ragfair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187C9 token=0x60187C9 RVA=0x1937060");
    }

    [Token(Token = "0x60187CA")]
    [Address(RVA = "0x1937670", Offset = "0x1936070", VA = "0x181937670")]
    private void SetExpandedStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187CA token=0x60187CA RVA=0x1937670");
    }

    [Token(Token = "0x60187CB")]
    [Address(RVA = "0x19376C0", Offset = "0x19360C0", VA = "0x1819376C0")]
    private void SetVerticalContainerStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187CB token=0x60187CB RVA=0x19376C0");
    }

    [Token(Token = "0x60187CC")]
    [Address(RVA = "0x1937770", Offset = "0x1936170", VA = "0x181937770")]
    private void SetHorizontalContainerStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187CC token=0x60187CC RVA=0x1937770");
    }

    [Token(Token = "0x60187CD")]
    [Address(RVA = "0x1937800", Offset = "0x1936200", VA = "0x181937800")]
    private void SetVerticalPanelPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187CD token=0x60187CD RVA=0x1937800");
    }

    [Token(Token = "0x60187CE")]
    [Address(RVA = "0x1937A10", Offset = "0x1936410", VA = "0x181937A10")]
    [IteratorStateMachine(typeof(_003CCo_Wait_003Ed__15))]
    private IEnumerator Co_Wait()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187CE token=0x60187CE RVA=0x1937A10");
    }

    [Token(Token = "0x60187CF")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public CancellableFiltersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187CF token=0x60187CF RVA=0xBD6320");
    }

    [Token(Token = "0x60187D0")]
    [Address(RVA = "0x1937AB0", Offset = "0x19364B0", VA = "0x181937AB0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187D0 token=0x60187D0 RVA=0x1937AB0");
    }
}
