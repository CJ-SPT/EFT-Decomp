// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003751")]
public sealed class LocationPoolHeroButton : HeroActionButton<bool>
{
    [Token(Token = "0x4011BE9")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private readonly Dictionary<bool, HeroActionButtonData> _stateData;

    [Token(Token = "0x4011BEA")]
    [FieldOffset(Offset = "0x168")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x4011BEB")]
    [FieldOffset(Offset = "0x170")]
    private Action<RaidSettings> _onPoolChanged;

    [Token(Token = "0x4011BEC")]
    [FieldOffset(Offset = "0x178")]
    private bool _pointerOnButton;

    [Token(Token = "0x17003770")]
    protected override Dictionary<bool, HeroActionButtonData> StateData
    {
        [Token(Token = "0x6015344")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "32")]
        get
        {
            // Reimplemented token=0x06015344 nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateData;
        }
    }

    [Token(Token = "0x6015345")]
    [Address(RVA = "0x148D930", Offset = "0x148C330", VA = "0x18148D930")]
    public void Show(RaidSettings raidSettings, ESideType side, Action<RaidSettings> onPoolChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015345 token=0x6015345 RVA=0x148D930");
    }

    [Token(Token = "0x6015346")]
    [Address(RVA = "0x148DAE0", Offset = "0x148C4E0", VA = "0x18148DAE0", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015346 token=0x6015346 RVA=0x148DAE0");
    }

    [Token(Token = "0x6015347")]
    [Address(RVA = "0x148DC90", Offset = "0x148C690", VA = "0x18148DC90", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015347 token=0x6015347 RVA=0x148DC90");
    }

    [Token(Token = "0x6015348")]
    [Address(RVA = "0x148DD20", Offset = "0x148C720", VA = "0x18148DD20", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015348 token=0x6015348 RVA=0x148DD20");
    }

    [Token(Token = "0x6015349")]
    [Address(RVA = "0x148DDC0", Offset = "0x148C7C0", VA = "0x18148DDC0")]
    private void ApplyPressedState(bool pressed, bool hoverState, bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015349 token=0x6015349 RVA=0x148DDC0");
    }

    [Token(Token = "0x601534A")]
    [Address(RVA = "0x148DF20", Offset = "0x148C920", VA = "0x18148DF20")]
    private void ApplyPmcSprites(bool pressed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601534A token=0x601534A RVA=0x148DF20");
    }

    [Token(Token = "0x601534B")]
    [Address(RVA = "0x148E010", Offset = "0x148CA10", VA = "0x18148E010")]
    public LocationPoolHeroButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601534B token=0x601534B RVA=0x148E010");
    }
}
