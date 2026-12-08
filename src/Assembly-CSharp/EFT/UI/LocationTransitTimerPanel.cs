// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036F9")]
public sealed class LocationTransitTimerPanel : BattleUITimerPanel
{
    [Token(Token = "0x401199D")]
    private const string TRANSITION_TEXT_KEY = "Transition in {0:F1}";

    [Token(Token = "0x401199E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _extractionLabel;

    [Token(Token = "0x401199F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x1700372F")]
    protected override TMP_Text TimerLabel
    {
        [Token(Token = "0x60150F9")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150F9 token=0x60150F9 RVA=0x7229D0"); }
    }

    [Token(Token = "0x17003730")]
    protected override LayoutElement LayoutElement
    {
        [Token(Token = "0x60150FA")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "20")]
        get
        {
            // Reimplemented token=0x060150FA nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._layoutElement;
        }
    }

    [Token(Token = "0x60150FB")]
    [Address(RVA = "0x14639C0", Offset = "0x14623C0", VA = "0x1814639C0")]
    public void Show(float time, [Optional] string overrideLocalizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150FB token=0x60150FB RVA=0x14639C0");
    }

    [Token(Token = "0x60150FC")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public LocationTransitTimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150FC token=0x60150FC RVA=0xBD6320");
    }
}
