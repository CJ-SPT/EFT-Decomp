// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.SeasonBP;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FE9")]
public class BattlePassUITutorial : MonoBehaviour
{
    [Token(Token = "0x4014BCF")]
    public const string PREFS_KEY = "UITutorial/BattlePass";

    [Token(Token = "0x4014BD0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private UITutorialController _tutorialController;

    [Token(Token = "0x4014BD1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RectTransform[] _stepTargets;

    [Token(Token = "0x4014BD2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private UITutorialHintAnchor[] _hintAnchors;

    [Token(Token = "0x4014BD3")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private UITutorialFocusArea _step4FocusArea;

    [Token(Token = "0x4014BD4")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private UITutorialFocusArea _step8FocusArea;

    [Token(Token = "0x4014BD5")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private RectTransform _step4Tooltip;

    [Token(Token = "0x17003CDD")]
    public bool IsCompleted
    {
        [Token(Token = "0x60185C9")]
        [Address(RVA = "0x190AA80", Offset = "0x1909480", VA = "0x18190AA80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185C9 token=0x60185C9 RVA=0x190AA80"); }
    }

    [Token(Token = "0x60185CA")]
    [Address(RVA = "0x190AAF0", Offset = "0x19094F0", VA = "0x18190AAF0")]
    public Task Show(BattlePass battlePass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185CA token=0x60185CA RVA=0x190AAF0");
    }

    [Token(Token = "0x60185CB")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BattlePassUITutorial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185CB token=0x60185CB RVA=0x6C3700");
    }
}
