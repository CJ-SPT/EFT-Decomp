// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003708")]
public sealed class CarouselView : UIElement
{
    [Serializable]
    [Token(Token = "0x2003709")]
    public sealed class PageData
    {
        [Token(Token = "0x40119FA")]
        [FieldOffset(Offset = "0x10")]
        [TextArea(3, 10)]
        [SerializeField]
        private string _text;

        [Token(Token = "0x40119FB")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Sprite _background;

        [Token(Token = "0x1700373D")]
        public string TextLocalized
        {
            [Token(Token = "0x6015173")]
            [Address(RVA = "0x1034BC0", Offset = "0x10335C0", VA = "0x181034BC0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015173 token=0x6015173 RVA=0x1034BC0"); }
        }

        [Token(Token = "0x1700373E")]
        public Sprite Background
        {
            [Token(Token = "0x6015174")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            get
            {
                // Reimplemented token=0x06015174 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._background;
            }
        }

        [Token(Token = "0x6015175")]
        [Address(RVA = "0xF167D0", Offset = "0xF151D0", VA = "0x180F167D0")]
        public PageData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015175 token=0x6015175 RVA=0xF167D0");
        }
    }

    [Token(Token = "0x200370A")]
    private enum EAnimationType : byte
    {
        [Token(Token = "0x40119FD")]
        None,

        [Token(Token = "0x40119FE")]
        Fade,
    }

    [Token(Token = "0x40119E5")]
    [FieldOffset(Offset = "0x70")]
    [Header("Active page")]
    [SerializeField]
    private CanvasGroup _activePageCanvasGroup;

    [Token(Token = "0x40119E6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _activeBackground;

    [Token(Token = "0x40119E7")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _body;

    [Token(Token = "0x40119E8")]
    [FieldOffset(Offset = "0x88")]
    [Header("Incoming page")]
    [SerializeField]
    private CanvasGroup _incomingPageCanvasGroup;

    [Token(Token = "0x40119E9")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _incomingBackground;

    [Token(Token = "0x40119EA")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _incomingBody;

    [Token(Token = "0x40119EB")]
    [FieldOffset(Offset = "0xA0")]
    [Header("Controls")]
    [SerializeField]
    private TextMeshProUGUI _pageCounter;

    [Token(Token = "0x40119EC")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _previousPageButton;

    [Token(Token = "0x40119ED")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Button _nextPageButton;

    [Token(Token = "0x40119EE")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ButtonShortcutInputNode _previousPageShortcut;

    [Token(Token = "0x40119EF")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ButtonShortcutInputNode _nextPageShortcut;

    [Token(Token = "0x40119F0")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private bool _loop;

    [Token(Token = "0x40119F1")]
    [FieldOffset(Offset = "0xC9")]
    [Header("Animation")]
    [SerializeField]
    private EAnimationType _animationType;

    [Token(Token = "0x40119F2")]
    [FieldOffset(Offset = "0xCC")]
    [SerializeField]
    private float _switchDuration;

    [Token(Token = "0x40119F3")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Ease _switchEase;

    [Token(Token = "0x40119F4")]
    [FieldOffset(Offset = "0xD8")]
    private IReadOnlyList<PageData> _pages;

    [Token(Token = "0x40119F5")]
    [FieldOffset(Offset = "0xE0")]
    private Tween _switchTween;

    [Token(Token = "0x40119F6")]
    [FieldOffset(Offset = "0xE8")]
    private int _currentPageIndex;

    [Token(Token = "0x40119F7")]
    [FieldOffset(Offset = "0xEC")]
    private bool _navigationLocked;

    [Token(Token = "0x40119F8")]
    [FieldOffset(Offset = "0xF0")]
    private Sprite _defaultActiveBackground;

    [Token(Token = "0x40119F9")]
    [FieldOffset(Offset = "0xF8")]
    private Sprite _defaultIncomingBackground;

    [Token(Token = "0x6015162")]
    [Address(RVA = "0x1467820", Offset = "0x1466220", VA = "0x181467820")]
    public void Show(IReadOnlyList<PageData> pages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015162 token=0x6015162 RVA=0x1467820");
    }

    [Token(Token = "0x6015163")]
    [Address(RVA = "0x1467B80", Offset = "0x1466580", VA = "0x181467B80", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015163 token=0x6015163 RVA=0x1467B80");
    }

    [Token(Token = "0x6015164")]
    [Address(RVA = "0x1467BD0", Offset = "0x14665D0", VA = "0x181467BD0")]
    private void BindNavigation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015164 token=0x6015164 RVA=0x1467BD0");
    }

    [Token(Token = "0x6015165")]
    [Address(RVA = "0x14680A0", Offset = "0x1466AA0", VA = "0x1814680A0")]
    private void ShowPreviousPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015165 token=0x6015165 RVA=0x14680A0");
    }

    [Token(Token = "0x6015166")]
    [Address(RVA = "0x14680E0", Offset = "0x1466AE0", VA = "0x1814680E0")]
    private void ShowNextPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015166 token=0x6015166 RVA=0x14680E0");
    }

    [Token(Token = "0x6015167")]
    [Address(RVA = "0x1468120", Offset = "0x1466B20", VA = "0x181468120")]
    private void ShowPage(int pageIndex, int direction, bool immediate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015167 token=0x6015167 RVA=0x1468120");
    }

    [Token(Token = "0x6015168")]
    [Address(RVA = "0x1468670", Offset = "0x1467070", VA = "0x181468670")]
    private void ApplyImmediateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015168 token=0x6015168 RVA=0x1468670");
    }

    [Token(Token = "0x6015169")]
    [Address(RVA = "0x14688D0", Offset = "0x14672D0", VA = "0x1814688D0")]
    private void AnimateFadeSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015169 token=0x6015169 RVA=0x14688D0");
    }

    [Token(Token = "0x601516A")]
    [Address(RVA = "0x1468ED0", Offset = "0x14678D0", VA = "0x181468ED0")]
    private void CompleteSwitchAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601516A token=0x601516A RVA=0x1468ED0");
    }

    [Token(Token = "0x601516B")]
    [Address(RVA = "0x1469190", Offset = "0x1467B90", VA = "0x181469190")]
    private void ResetTextLayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601516B token=0x601516B RVA=0x1469190");
    }

    [Token(Token = "0x601516C")]
    [Address(RVA = "0x1469330", Offset = "0x1467D30", VA = "0x181469330")]
    private void PrepareAnimatedSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601516C token=0x601516C RVA=0x1469330");
    }

    [Token(Token = "0x601516D")]
    [Address(RVA = "0x14694E0", Offset = "0x1467EE0", VA = "0x1814694E0")]
    private void UpdateNavigationState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601516D token=0x601516D RVA=0x14694E0");
    }

    [Token(Token = "0x601516E")]
    [Address(RVA = "0x1469500", Offset = "0x1467F00", VA = "0x181469500")]
    private void SetButtonsInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601516E token=0x601516E RVA=0x1469500");
    }

    [Token(Token = "0x601516F")]
    [Address(RVA = "0x1469770", Offset = "0x1468170", VA = "0x181469770")]
    private void UpdatePageCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601516F token=0x601516F RVA=0x1469770");
    }

    [Token(Token = "0x6015170")]
    [Address(RVA = "0x1469940", Offset = "0x1468340", VA = "0x181469940")]
    private void KillSwitchTween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015170 token=0x6015170 RVA=0x1469940");
    }

    [Token(Token = "0x6015171")]
    [Address(RVA = "0x14699D0", Offset = "0x14683D0", VA = "0x1814699D0")]
    private static void ApplyBackground(Image image, Sprite fallback, PageData page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015171 token=0x6015171 RVA=0x14699D0");
    }

    [Token(Token = "0x6015172")]
    [Address(RVA = "0x1469C10", Offset = "0x1468610", VA = "0x181469C10")]
    public CarouselView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015172 token=0x6015172 RVA=0x1469C10");
    }
}
