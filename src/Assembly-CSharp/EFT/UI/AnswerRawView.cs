// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036C1")]
public sealed class AnswerRawView : UIElement
{
    [Token(Token = "0x401185B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Toggle _toggle;

    [Token(Token = "0x401185C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _text;

    [Token(Token = "0x401185D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x170036E9")]
    public Toggle Toggle
    {
        [Token(Token = "0x6014F5E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06014F5E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._toggle;
        }
    }

    [Token(Token = "0x6014F5F")]
    [Address(RVA = "0x144B7C0", Offset = "0x144A1C0", VA = "0x18144B7C0")]
    public void Show(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F5F token=0x6014F5F RVA=0x144B7C0");
    }

    [Token(Token = "0x6014F60")]
    [Address(RVA = "0x144B890", Offset = "0x144A290", VA = "0x18144B890")]
    public void MarkAsChosen(bool chosen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F60 token=0x6014F60 RVA=0x144B890");
    }

    [Token(Token = "0x6014F61")]
    [Address(RVA = "0x144B910", Offset = "0x144A310", VA = "0x18144B910")]
    public void SetInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F61 token=0x6014F61 RVA=0x144B910");
    }

    [Token(Token = "0x6014F62")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public AnswerRawView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F62 token=0x6014F62 RVA=0xBD6320");
    }
}
