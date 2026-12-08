// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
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

namespace EFT.UI;

[Token(Token = "0x2003C34")]
public sealed class TypeWriterComponent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x2003C35")]
    private struct RichTextChar
    {
        [Token(Token = "0x401378D")]
        [FieldOffset(Offset = "0x0")]
        public readonly char character;

        [Token(Token = "0x401378E")]
        [FieldOffset(Offset = "0x2")]
        public readonly bool isTag;

        [Token(Token = "0x6016E61")]
        [Address(RVA = "0x173E260", Offset = "0x173CC60", VA = "0x18173E260")]
        public RichTextChar(char character, bool isTag)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E61 token=0x6016E61 RVA=0x173E260");
        }
    }

    [Token(Token = "0x2003C36")]
    [CompilerGenerated]
    private sealed class _003CCo_TypeText_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401378F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013790")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013791")]
        [FieldOffset(Offset = "0x20")]
        public TypeWriterComponent _003C_003E4__this;

        [Token(Token = "0x4013792")]
        [FieldOffset(Offset = "0x28")]
        public string text;

        [Token(Token = "0x4013793")]
        [FieldOffset(Offset = "0x30")]
        private List<RichTextChar> _003CparsedText_003E5__2;

        [Token(Token = "0x4013794")]
        [FieldOffset(Offset = "0x38")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x17003A41")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6016E65")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E65 token=0x6016E65 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003A42")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016E67")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E67 token=0x6016E67 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016E62")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_TypeText_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E62 token=0x6016E62 RVA=0x6C2010");
        }

        [Token(Token = "0x6016E63")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E63 token=0x6016E63 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E64")]
        [Address(RVA = "0x173E270", Offset = "0x173CC70", VA = "0x18173E270", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E64 token=0x6016E64 RVA=0x173E270");
        }

        [Token(Token = "0x6016E66")]
        [Address(RVA = "0x173E770", Offset = "0x173D170", VA = "0x18173E770", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E66 token=0x6016E66 RVA=0x173E770");
        }
    }

    [Token(Token = "0x4013782")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _textComponent;

    [Token(Token = "0x4013783")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private float charTypeDelay;

    [Token(Token = "0x4013784")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float punctuationDelay;

    [Token(Token = "0x4013785")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool playOnEnable;

    [Token(Token = "0x4013786")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    private bool skipOnClick;

    [Token(Token = "0x4013787")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float minSkipTime;

    [Token(Token = "0x4013788")]
    [FieldOffset(Offset = "0x38")]
    private string _fullText;

    [Token(Token = "0x4013789")]
    [FieldOffset(Offset = "0x40")]
    private Coroutine _typeCoroutine;

    [Token(Token = "0x401378A")]
    [FieldOffset(Offset = "0x48")]
    private bool _isTyping;

    [Token(Token = "0x401378B")]
    [FieldOffset(Offset = "0x50")]
    private DateTime _typingStartTime;

    [Token(Token = "0x401378C")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnTypeComplete;

    [Token(Token = "0x17003A40")]
    public bool IsTyping
    {
        [Token(Token = "0x6016E54")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x06016E54 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isTyping;
        }
    }

    [Token(Token = "0x14000492")]
    public event Action OnTypeComplete
    {
        [Token(Token = "0x6016E55")]
        [Address(RVA = "0x173D830", Offset = "0x173C230", VA = "0x18173D830")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E55 token=0x6016E55 RVA=0x173D830"); }
        [Token(Token = "0x6016E56")]
        [Address(RVA = "0x173D920", Offset = "0x173C320", VA = "0x18173D920")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E56 token=0x6016E56 RVA=0x173D920"); }
    }

    [Token(Token = "0x6016E57")]
    [Address(RVA = "0x173DA10", Offset = "0x173C410", VA = "0x18173DA10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E57 token=0x6016E57 RVA=0x173DA10");
    }

    [Token(Token = "0x6016E58")]
    [Address(RVA = "0x173DB50", Offset = "0x173C550", VA = "0x18173DB50")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E58 token=0x6016E58 RVA=0x173DB50");
    }

    [Token(Token = "0x6016E59")]
    [Address(RVA = "0x173DBD0", Offset = "0x173C5D0", VA = "0x18173DBD0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E59 token=0x6016E59 RVA=0x173DBD0");
    }

    [Token(Token = "0x6016E5A")]
    [Address(RVA = "0x173DBE0", Offset = "0x173C5E0", VA = "0x18173DBE0", Slot = "4")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E5A token=0x6016E5A RVA=0x173DBE0");
    }

    [Token(Token = "0x6016E5B")]
    [Address(RVA = "0x173DCC0", Offset = "0x173C6C0", VA = "0x18173DCC0")]
    public void StartTypingText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E5B token=0x6016E5B RVA=0x173DCC0");
    }

    [Token(Token = "0x6016E5C")]
    [Address(RVA = "0x173DEA0", Offset = "0x173C8A0", VA = "0x18173DEA0")]
    private void StopTyping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E5C token=0x6016E5C RVA=0x173DEA0");
    }

    [Token(Token = "0x6016E5D")]
    [Address(RVA = "0x173DF30", Offset = "0x173C930", VA = "0x18173DF30")]
    public void CompleteTyping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E5D token=0x6016E5D RVA=0x173DF30");
    }

    [Token(Token = "0x6016E5E")]
    [Address(RVA = "0x173DFD0", Offset = "0x173C9D0", VA = "0x18173DFD0")]
    [IteratorStateMachine(typeof(_003CCo_TypeText_003Ed__22))]
    private IEnumerator Co_TypeText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E5E token=0x6016E5E RVA=0x173DFD0");
    }

    [Token(Token = "0x6016E5F")]
    [Address(RVA = "0x173E0D0", Offset = "0x173CAD0", VA = "0x18173E0D0")]
    private static List<RichTextChar> ParseRichText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E5F token=0x6016E5F RVA=0x173E0D0");
    }

    [Token(Token = "0x6016E60")]
    [Address(RVA = "0x173E200", Offset = "0x173CC00", VA = "0x18173E200")]
    public TypeWriterComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E60 token=0x6016E60 RVA=0x173E200");
    }
}
