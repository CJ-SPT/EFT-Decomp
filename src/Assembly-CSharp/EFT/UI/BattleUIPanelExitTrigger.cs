// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036E1")]
public sealed class BattleUIPanelExitTrigger : BattleUITimerPanel
{
    [Token(Token = "0x4011927")]
    private const string EXTRACTION_TEXT_KEY = "Extraction in {0:F1}";

    [Token(Token = "0x4011928")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _extractionLabel;

    [Token(Token = "0x4011929")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x401192A")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _countdownColor;

    [Token(Token = "0x401192B")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _runnerCountdownColor;

    [Token(Token = "0x401192C")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _requirementsColor;

    [Token(Token = "0x401192D")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x401192E")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _glow;

    [Token(Token = "0x170036FC")]
    protected override TMP_Text TimerLabel
    {
        [Token(Token = "0x601501A")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601501A token=0x601501A RVA=0x7229D0"); }
    }

    [Token(Token = "0x170036FD")]
    protected override LayoutElement LayoutElement
    {
        [Token(Token = "0x601501B")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "20")]
        get
        {
            // Reimplemented token=0x0601501B nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._layoutElement;
        }
    }

    [Token(Token = "0x601501C")]
    [Address(RVA = "0x145B540", Offset = "0x1459F40", VA = "0x18145B540")]
    public void Show(float duration, bool isRunner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601501C token=0x601501C RVA=0x145B540");
    }

    [Token(Token = "0x601501D")]
    [Address(RVA = "0x145B5D0", Offset = "0x1459FD0", VA = "0x18145B5D0")]
    public void SetRunnerVisual(bool isRunner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601501D token=0x601501D RVA=0x145B5D0");
    }

    [Token(Token = "0x601501E")]
    [Address(RVA = "0x145B660", Offset = "0x145A060", VA = "0x18145B660")]
    public void ShowRequirements(string tip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601501E token=0x601501E RVA=0x145B660");
    }

    [Token(Token = "0x601501F")]
    [Address(RVA = "0x145B860", Offset = "0x145A260", VA = "0x18145B860")]
    public static void TryRefreshRunnerVisual(int sessionExp, float pastTime, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601501F token=0x601501F RVA=0x145B860");
    }

    [Token(Token = "0x6015020")]
    [Address(RVA = "0x145BB60", Offset = "0x145A560", VA = "0x18145BB60")]
    public BattleUIPanelExitTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015020 token=0x6015020 RVA=0x145BB60");
    }
}
