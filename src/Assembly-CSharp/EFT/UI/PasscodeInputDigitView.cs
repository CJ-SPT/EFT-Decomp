// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039E6")]
public sealed class PasscodeInputDigitView : MonoBehaviour
{
    [Token(Token = "0x20039E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x4012AB5")]
        [FieldOffset(Offset = "0x10")]
        public PasscodeInputDigitView _003C_003E4__this;

        [Token(Token = "0x4012AB6")]
        [FieldOffset(Offset = "0x18")]
        public Action onCompleted;

        [Token(Token = "0x601625B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601625B token=0x601625B RVA=0x6C2000");
        }

        [Token(Token = "0x601625C")]
        [Address(RVA = "0x15EE180", Offset = "0x15ECB80", VA = "0x1815EE180")]
        internal void _003CPlayDeleteFadeOut_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601625C token=0x601625C RVA=0x15EE180");
        }
    }

    [Token(Token = "0x4012AAA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _symbolText;

    [Token(Token = "0x4012AAB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image _stateStripeImage;

    [Token(Token = "0x4012AAC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private char _emptySymbol;

    [Token(Token = "0x4012AAD")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _symbolFadeInDuration;

    [Token(Token = "0x4012AAE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _symbolFadeOutDuration;

    [Token(Token = "0x4012AAF")]
    [FieldOffset(Offset = "0x3C")]
    [Header("Symbol Colors")]
    [SerializeField]
    private Color _emptySymbolColor;

    [Token(Token = "0x4012AB0")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private Color _filledSymbolColor;

    [Token(Token = "0x4012AB1")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private Color _deletingSymbolColor;

    [Token(Token = "0x4012AB2")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private Color _errorSymbolColor;

    [Token(Token = "0x4012AB3")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private Color _successSymbolColor;

    [Token(Token = "0x4012AB4")]
    [FieldOffset(Offset = "0x90")]
    private Sequence _symbolTween;

    [Token(Token = "0x601624E")]
    [Address(RVA = "0x15ED020", Offset = "0x15EBA20", VA = "0x1815ED020")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601624E token=0x601624E RVA=0x15ED020");
    }

    [Token(Token = "0x601624F")]
    [Address(RVA = "0x15ED020", Offset = "0x15EBA20", VA = "0x1815ED020")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601624F token=0x601624F RVA=0x15ED020");
    }

    [Token(Token = "0x6016250")]
    [Address(RVA = "0x15ED030", Offset = "0x15EBA30", VA = "0x1815ED030")]
    public void SetEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016250 token=0x6016250 RVA=0x15ED030");
    }

    [Token(Token = "0x6016251")]
    [Address(RVA = "0x15ED070", Offset = "0x15EBA70", VA = "0x1815ED070")]
    public void SetSymbol(char symbol)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016251 token=0x6016251 RVA=0x15ED070");
    }

    [Token(Token = "0x6016252")]
    [Address(RVA = "0x15ED1B0", Offset = "0x15EBBB0", VA = "0x1815ED1B0")]
    public void SetFilledWithFadeIn(char symbol, EPasscodeSymbolState state = EPasscodeSymbolState.Filled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016252 token=0x6016252 RVA=0x15ED1B0");
    }

    [Token(Token = "0x6016253")]
    [Address(RVA = "0x15ED650", Offset = "0x15EC050", VA = "0x1815ED650")]
    public void PlayDeleteFadeOut(Action onCompleted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016253 token=0x6016253 RVA=0x15ED650");
    }

    [Token(Token = "0x6016254")]
    [Address(RVA = "0x15EDAD0", Offset = "0x15EC4D0", VA = "0x1815EDAD0")]
    public void SetState(EPasscodeSymbolState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016254 token=0x6016254 RVA=0x15EDAD0");
    }

    [Token(Token = "0x6016255")]
    [Address(RVA = "0x15EDD30", Offset = "0x15EC730", VA = "0x1815EDD30")]
    private void SetSymbolColor(EPasscodeSymbolState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016255 token=0x6016255 RVA=0x15EDD30");
    }

    [Token(Token = "0x6016256")]
    [Address(RVA = "0x15EDE70", Offset = "0x15EC870", VA = "0x1815EDE70")]
    private void ApplyStripeSprite(EPasscodeSymbolState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016256 token=0x6016256 RVA=0x15EDE70");
    }

    [Token(Token = "0x6016257")]
    [Address(RVA = "0x15EDFB0", Offset = "0x15EC9B0", VA = "0x1815EDFB0")]
    private Color ResolveStateColor(EPasscodeSymbolState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016257 token=0x6016257 RVA=0x15EDFB0");
    }

    [Token(Token = "0x6016258")]
    [Address(RVA = "0x15EE010", Offset = "0x15ECA10", VA = "0x1815EE010")]
    private void StopSymbolTween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016258 token=0x6016258 RVA=0x15EE010");
    }

    [Token(Token = "0x6016259")]
    [Address(RVA = "0x15EE090", Offset = "0x15ECA90", VA = "0x1815EE090")]
    public PasscodeInputDigitView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016259 token=0x6016259 RVA=0x15EE090");
    }

    [Token(Token = "0x601625A")]
    [Address(RVA = "0x15EE120", Offset = "0x15ECB20", VA = "0x1815EE120")]
    [CompilerGenerated]
    private void _003CSetFilledWithFadeIn_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601625A token=0x601625A RVA=0x15EE120");
    }
}
