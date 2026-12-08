// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036E2")]
public sealed class BattleUIPanelExtraction : BattleUITimerPanel
{
    [Token(Token = "0x401192F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _extractionLabel;

    [Token(Token = "0x4011930")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x170036FE")]
    protected override TMP_Text TimerLabel
    {
        [Token(Token = "0x6015021")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015021 token=0x6015021 RVA=0x7229D0"); }
    }

    [Token(Token = "0x170036FF")]
    protected override LayoutElement LayoutElement
    {
        [Token(Token = "0x6015022")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "20")]
        get
        {
            // Reimplemented token=0x06015022 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._layoutElement;
        }
    }

    [Token(Token = "0x6015023")]
    [Address(RVA = "0x145BB80", Offset = "0x145A580", VA = "0x18145BB80")]
    public void Show(string textKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015023 token=0x6015023 RVA=0x145BB80");
    }

    [Token(Token = "0x6015024")]
    [Address(RVA = "0x145BC40", Offset = "0x145A640", VA = "0x18145BC40")]
    public void Show(string textKey, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015024 token=0x6015024 RVA=0x145BC40");
    }

    [Token(Token = "0x6015025")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BattleUIPanelExtraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015025 token=0x6015025 RVA=0xBD6320");
    }
}
