// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x2000CA2")]
public class StatItemRow : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x2000CA3")]
    [CompilerGenerated]
    private sealed class _003CSet_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004B7E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004B7F")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004B80")]
        [FieldOffset(Offset = "0x20")]
        public StatItemRow _003C_003E4__this;

        [Token(Token = "0x4004B81")]
        [FieldOffset(Offset = "0x28")]
        public Sprite iconSprite;

        [Token(Token = "0x4004B82")]
        [FieldOffset(Offset = "0x30")]
        public MonoBehaviour monoContext;

        [Token(Token = "0x4004B83")]
        [FieldOffset(Offset = "0x38")]
        public string statValue;

        [Token(Token = "0x4004B84")]
        [FieldOffset(Offset = "0x40")]
        public string statName;

        [Token(Token = "0x17000D5A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60057D5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D5 token=0x60057D5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D5B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60057D7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D7 token=0x60057D7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60057D2")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSet_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D2 token=0x60057D2 RVA=0x6C2010");
        }

        [Token(Token = "0x60057D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D3 token=0x60057D3 RVA=0x6C2000");
        }

        [Token(Token = "0x60057D4")]
        [Address(RVA = "0x1F1FD40", Offset = "0x1F1E740", VA = "0x181F1FD40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D4 token=0x60057D4 RVA=0x1F1FD40");
        }

        [Token(Token = "0x60057D6")]
        [Address(RVA = "0x1F20190", Offset = "0x1F1EB90", VA = "0x181F20190", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D6 token=0x60057D6 RVA=0x1F20190");
        }
    }

    [Token(Token = "0x4004B79")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _statNameLabel;

    [Token(Token = "0x4004B7A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TMP_Text _statValueLabel;

    [Token(Token = "0x4004B7B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Image _statImage;

    [Token(Token = "0x4004B7C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4004B7D")]
    private const float TEXT_ANIMATION_DURATION_BASE = 0.2f;

    [Token(Token = "0x17000D59")]
    private static float TextAnimationDuration
    {
        [Token(Token = "0x60057C9")]
        [Address(RVA = "0x14BB4D0", Offset = "0x14B9ED0", VA = "0x1814BB4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057C9 token=0x60057C9 RVA=0x14BB4D0"); }
    }

    [Token(Token = "0x60057CA")]
    [Address(RVA = "0x1F1F820", Offset = "0x1F1E220", VA = "0x181F1F820")]
    public void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057CA token=0x60057CA RVA=0x1F1F820");
    }

    [Token(Token = "0x60057CB")]
    [Address(RVA = "0x1F1F8B0", Offset = "0x1F1E2B0", VA = "0x181F1F8B0")]
    public void SetVisible(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057CB token=0x60057CB RVA=0x1F1F8B0");
    }

    [Token(Token = "0x60057CC")]
    [Address(RVA = "0x1F1F8E0", Offset = "0x1F1E2E0", VA = "0x181F1F8E0")]
    [IteratorStateMachine(typeof(_003CSet_003Ed__9))]
    public IEnumerator Set(string statName, string statValue, Sprite iconSprite, MonoBehaviour monoContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057CC token=0x60057CC RVA=0x1F1F8E0");
    }

    [Token(Token = "0x60057CD")]
    [Address(RVA = "0x1F1FAF0", Offset = "0x1F1E4F0", VA = "0x181F1FAF0", Slot = "4")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057CD token=0x60057CD RVA=0x1F1FAF0");
    }

    [Token(Token = "0x60057CE")]
    [Address(RVA = "0x1F1FC00", Offset = "0x1F1E600", VA = "0x181F1FC00", Slot = "5")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057CE token=0x60057CE RVA=0x1F1FC00");
    }

    [Token(Token = "0x60057CF")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public StatItemRow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057CF token=0x60057CF RVA=0x6C3700");
    }

    [Token(Token = "0x60057D0")]
    [Address(RVA = "0x178AB10", Offset = "0x1789510", VA = "0x18178AB10")]
    [CompilerGenerated]
    private void _003CSet_003Eb__9_0(string v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D0 token=0x60057D0 RVA=0x178AB10");
    }

    [Token(Token = "0x60057D1")]
    [Address(RVA = "0x1F1FD10", Offset = "0x1F1E710", VA = "0x181F1FD10")]
    [CompilerGenerated]
    private void _003CSet_003Eb__9_1(string v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057D1 token=0x60057D1 RVA=0x1F1FD10");
    }
}
