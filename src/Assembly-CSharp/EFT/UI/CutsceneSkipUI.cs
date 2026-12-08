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

[Token(Token = "0x20037E9")]
public sealed class CutsceneSkipUI : UIElement
{
    [Token(Token = "0x4011FC7")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _skipProgressFill;

    [Token(Token = "0x4011FC8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CanvasGroup _skipCanvas;

    [Token(Token = "0x4011FC9")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _skipButtonCanvas;

    [Token(Token = "0x4011FCA")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _skipInfoLabel;

    [Token(Token = "0x4011FCB")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private float _timeToSkip;

    [Token(Token = "0x4011FCC")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    private float _skipShowTime;

    [Token(Token = "0x4011FCD")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _backwardTimeMul;

    [Token(Token = "0x4011FCE")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private float _skipButtonAlpha;

    [Token(Token = "0x4011FCF")]
    private const string SINGLE_PLAYER_SKIP_TEXT = "Tutorial/SkipVideo";

    [Token(Token = "0x4011FD0")]
    private const string MULTIPLAYER_SKIP_TEXT_FORMAT = "{0}/{1} players want to skip";

    [Token(Token = "0x4011FD1")]
    [FieldOffset(Offset = "0xA0")]
    private float _currentSkipTime;

    [Token(Token = "0x4011FD2")]
    [FieldOffset(Offset = "0xA4")]
    private int _playersCount;

    [Token(Token = "0x4011FD3")]
    [FieldOffset(Offset = "0xA8")]
    private int _remoteSkippingPlayersCount;

    [Token(Token = "0x4011FD4")]
    [FieldOffset(Offset = "0xAC")]
    private bool _canSkip;

    [Token(Token = "0x4011FD5")]
    [FieldOffset(Offset = "0xAD")]
    private bool _skipActive;

    [Token(Token = "0x4011FD6")]
    [FieldOffset(Offset = "0xAE")]
    private bool _skipCompleted;

    [Token(Token = "0x4011FD7")]
    [FieldOffset(Offset = "0xAF")]
    private bool _localSkipIntentionActive;

    [Token(Token = "0x4011FD8")]
    [FieldOffset(Offset = "0xB0")]
    private Tween _skipShowTween;

    [Token(Token = "0x4011FD9")]
    [FieldOffset(Offset = "0xB8")]
    private Tween _skipButtonShowTween;

    [Token(Token = "0x4011FDA")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action m_LocalSkipHoldCompleted;

    [Token(Token = "0x4011FDB")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action m_SkipRequested;

    [Token(Token = "0x170037DC")]
    private int SkippingPlayersCount
    {
        [Token(Token = "0x60156D2")]
        [Address(RVA = "0x14D6140", Offset = "0x14D4B40", VA = "0x1814D6140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D2 token=0x60156D2 RVA=0x14D6140"); }
    }

    [Token(Token = "0x170037DD")]
    private bool IsMultiplayer
    {
        [Token(Token = "0x60156D3")]
        [Address(RVA = "0x14D6170", Offset = "0x14D4B70", VA = "0x1814D6170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D3 token=0x60156D3 RVA=0x14D6170"); }
    }

    [Token(Token = "0x14000448")]
    public event Action LocalSkipHoldCompleted
    {
        [Token(Token = "0x60156CE")]
        [Address(RVA = "0x14D5D40", Offset = "0x14D4740", VA = "0x1814D5D40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156CE token=0x60156CE RVA=0x14D5D40"); }
        [Token(Token = "0x60156CF")]
        [Address(RVA = "0x14D5E40", Offset = "0x14D4840", VA = "0x1814D5E40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156CF token=0x60156CF RVA=0x14D5E40"); }
    }

    [Token(Token = "0x14000449")]
    public event Action SkipRequested
    {
        [Token(Token = "0x60156D0")]
        [Address(RVA = "0x14D5F40", Offset = "0x14D4940", VA = "0x1814D5F40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D0 token=0x60156D0 RVA=0x14D5F40"); }
        [Token(Token = "0x60156D1")]
        [Address(RVA = "0x14D6040", Offset = "0x14D4A40", VA = "0x1814D6040")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D1 token=0x60156D1 RVA=0x14D6040"); }
    }

    [Token(Token = "0x60156D4")]
    [Address(RVA = "0x14D6180", Offset = "0x14D4B80", VA = "0x1814D6180")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D4 token=0x60156D4 RVA=0x14D6180");
    }

    [Token(Token = "0x60156D5")]
    [Address(RVA = "0x14D6190", Offset = "0x14D4B90", VA = "0x1814D6190")]
    public void Show(int playersCount, bool canSkip = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D5 token=0x60156D5 RVA=0x14D6190");
    }

    [Token(Token = "0x60156D6")]
    [Address(RVA = "0x14D6200", Offset = "0x14D4C00", VA = "0x1814D6200")]
    public void SetCanSkip(bool canSkip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D6 token=0x60156D6 RVA=0x14D6200");
    }

    [Token(Token = "0x60156D7")]
    [Address(RVA = "0x14D6260", Offset = "0x14D4C60", VA = "0x1814D6260")]
    public void SetPlayersCount(int playersCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D7 token=0x60156D7 RVA=0x14D6260");
    }

    [Token(Token = "0x60156D8")]
    [Address(RVA = "0x14D62B0", Offset = "0x14D4CB0", VA = "0x1814D62B0")]
    public void SetRemoteSkippingPlayersCount(int remoteSkippingPlayersCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D8 token=0x60156D8 RVA=0x14D62B0");
    }

    [Token(Token = "0x60156D9")]
    [Address(RVA = "0x14D6300", Offset = "0x14D4D00", VA = "0x1814D6300")]
    public void SetSkipState(int playersCount, int remoteSkippingPlayersCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156D9 token=0x60156D9 RVA=0x14D6300");
    }

    [Token(Token = "0x60156DA")]
    [Address(RVA = "0x14D6350", Offset = "0x14D4D50", VA = "0x1814D6350", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156DA token=0x60156DA RVA=0x14D6350");
    }

    [Token(Token = "0x60156DB")]
    [Address(RVA = "0x14D63D0", Offset = "0x14D4DD0", VA = "0x1814D63D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156DB token=0x60156DB RVA=0x14D63D0");
    }

    [Token(Token = "0x60156DC")]
    [Address(RVA = "0x14D66A0", Offset = "0x14D50A0", VA = "0x1814D66A0")]
    private void ProcessSkipInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156DC token=0x60156DC RVA=0x14D66A0");
    }

    [Token(Token = "0x60156DD")]
    [Address(RVA = "0x14D67C0", Offset = "0x14D51C0", VA = "0x1814D67C0")]
    private void ProcessSkipRelease()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156DD token=0x60156DD RVA=0x14D67C0");
    }

    [Token(Token = "0x60156DE")]
    [Address(RVA = "0x14D68D0", Offset = "0x14D52D0", VA = "0x1814D68D0")]
    private void SetDefaultState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156DE token=0x60156DE RVA=0x14D68D0");
    }

    [Token(Token = "0x60156DF")]
    [Address(RVA = "0x14D6990", Offset = "0x14D5390", VA = "0x1814D6990")]
    private void ResetSkipProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156DF token=0x60156DF RVA=0x14D6990");
    }

    [Token(Token = "0x60156E0")]
    [Address(RVA = "0x14D69E0", Offset = "0x14D53E0", VA = "0x1814D69E0")]
    private void SetLocalSkipIntention(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E0 token=0x60156E0 RVA=0x14D69E0");
    }

    [Token(Token = "0x60156E1")]
    [Address(RVA = "0x14D6A00", Offset = "0x14D5400", VA = "0x1814D6A00")]
    private void ValidateSkipPanelVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E1 token=0x60156E1 RVA=0x14D6A00");
    }

    [Token(Token = "0x60156E2")]
    [Address(RVA = "0x14D6AD0", Offset = "0x14D54D0", VA = "0x1814D6AD0")]
    private void RefreshSkipInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E2 token=0x60156E2 RVA=0x14D6AD0");
    }

    [Token(Token = "0x60156E3")]
    [Address(RVA = "0x14D6D50", Offset = "0x14D5750", VA = "0x1814D6D50")]
    private void SetProgress(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E3 token=0x60156E3 RVA=0x14D6D50");
    }

    [Token(Token = "0x60156E4")]
    [Address(RVA = "0x14D6E60", Offset = "0x14D5860", VA = "0x1814D6E60")]
    private void SetSkipPanelVisible(bool visible, bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E4 token=0x60156E4 RVA=0x14D6E60");
    }

    [Token(Token = "0x60156E5")]
    [Address(RVA = "0x14D6EC0", Offset = "0x14D58C0", VA = "0x1814D6EC0")]
    private void SetSkipButtonVisible(bool visible, bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E5 token=0x60156E5 RVA=0x14D6EC0");
    }

    [Token(Token = "0x60156E6")]
    [Address(RVA = "0x14D6F20", Offset = "0x14D5920", VA = "0x1814D6F20")]
    private void SetCanvasVisible(CanvasGroup canvasGroup, bool visible, bool instant, ref Tween tween, float targetAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E6 token=0x60156E6 RVA=0x14D6F20");
    }

    [Token(Token = "0x60156E7")]
    [Address(RVA = "0x14D70A0", Offset = "0x14D5AA0", VA = "0x1814D70A0")]
    public CutsceneSkipUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156E7 token=0x60156E7 RVA=0x14D70A0");
    }
}
