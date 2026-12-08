// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT;
using EFT.Quests;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x2000CBE")]
public sealed class TraderCard : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x2000CBF")]
    public enum ETraderCardState
    {
        [Token(Token = "0x4004C25")]
        Locked,

        [Token(Token = "0x4004C26")]
        Available,

        [Token(Token = "0x4004C27")]
        Selected,
    }

    [Serializable]
    [Token(Token = "0x2000CC0")]
    private class TraderCardState
    {
        [Token(Token = "0x4004C28")]
        [FieldOffset(Offset = "0x10")]
        public ETraderCardState State;

        [Token(Token = "0x4004C29")]
        [FieldOffset(Offset = "0x18")]
        public TraderCardStateStyle[] SetStyles;

        [Token(Token = "0x4004C2A")]
        [FieldOffset(Offset = "0x20")]
        public GameObject[] Enable;

        [Token(Token = "0x4004C2B")]
        [FieldOffset(Offset = "0x28")]
        public GameObject[] Disable;

        [Token(Token = "0x600585A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraderCardState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600585A token=0x600585A RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000CC1")]
    private class TraderCardStateStyle
    {
        [Token(Token = "0x4004C2C")]
        [FieldOffset(Offset = "0x10")]
        public Color Color;

        [Token(Token = "0x4004C2D")]
        [FieldOffset(Offset = "0x20")]
        public Graphic[] Graphic;

        [Token(Token = "0x600585B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraderCardStateStyle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600585B token=0x600585B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000CC2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4004C2E")]
        [FieldOffset(Offset = "0x10")]
        public Profile.TraderInfo trader;

        [Token(Token = "0x4004C2F")]
        [FieldOffset(Offset = "0x18")]
        public TraderCard _003C_003E4__this;

        [Token(Token = "0x600585C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600585C token=0x600585C RVA=0x6C2000");
        }

        [Token(Token = "0x600585D")]
        [Address(RVA = "0x1F2ADA0", Offset = "0x1F297A0", VA = "0x181F2ADA0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600585D token=0x600585D RVA=0x1F2ADA0");
        }

        [Token(Token = "0x600585E")]
        [Address(RVA = "0x1F2AE40", Offset = "0x1F29840", VA = "0x181F2AE40")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600585E token=0x600585E RVA=0x1F2AE40");
        }

        [Token(Token = "0x600585F")]
        [Address(RVA = "0x1F2AEE0", Offset = "0x1F298E0", VA = "0x181F2AEE0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600585F token=0x600585F RVA=0x1F2AEE0");
        }
    }

    [Token(Token = "0x2000CC3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4004C30")]
        [FieldOffset(Offset = "0x10")]
        public ETraderCardState state;

        [Token(Token = "0x6005860")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005860 token=0x6005860 RVA=0x6C2000");
        }

        [Token(Token = "0x6005861")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CApplyState_003Eb__0(TraderCardState currentState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005861 token=0x6005861 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x4004C17")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TraderCardState[] _states;

    [Token(Token = "0x4004C18")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TraderAvatar _traderAvatar;

    [Token(Token = "0x4004C19")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LocalizedText _nickName;

    [Token(Token = "0x4004C1A")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _standing;

    [Token(Token = "0x4004C1B")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _timeLeft;

    [Token(Token = "0x4004C1C")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RankPanel _rankPanel;

    [Token(Token = "0x4004C1D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _mouseOver;

    [Token(Token = "0x4004C1E")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _borderOver;

    [Token(Token = "0x4004C1F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _questionMark;

    [Token(Token = "0x4004C20")]
    [FieldOffset(Offset = "0xB8")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x4004C21")]
    [FieldOffset(Offset = "0xC0")]
    private TraderTooltip _tooltip;

    [Token(Token = "0x4004C22")]
    [FieldOffset(Offset = "0xC8")]
    private Profile.TraderInfo _trader;

    [Token(Token = "0x4004C23")]
    [FieldOffset(Offset = "0xD0")]
    private readonly BindableEvent _onClick;

    [Token(Token = "0x17000D66")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x6005849")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005849 token=0x6005849 RVA=0x702D70"); }
    }

    [Token(Token = "0x600584A")]
    [Address(RVA = "0x1F296C0", Offset = "0x1F280C0", VA = "0x181F296C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600584A token=0x600584A RVA=0x1F296C0");
    }

    [Token(Token = "0x600584B")]
    [Address(RVA = "0x1F297D0", Offset = "0x1F281D0", VA = "0x181F297D0")]
    public void Show(Profile.TraderInfo trader, QuestController questController, TraderTooltip tooltip, bool traderHasDialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600584B token=0x600584B RVA=0x1F297D0");
    }

    [Token(Token = "0x600584C")]
    [Address(RVA = "0x1F29DA0", Offset = "0x1F287A0", VA = "0x181F29DA0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600584C token=0x600584C RVA=0x1F29DA0");
    }

    [Token(Token = "0x600584D")]
    [Address(RVA = "0x1F2A040", Offset = "0x1F28A40", VA = "0x181F2A040")]
    private void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600584D token=0x600584D RVA=0x1F2A040");
    }

    [Token(Token = "0x600584E")]
    [Address(RVA = "0x1F2A1D0", Offset = "0x1F28BD0", VA = "0x181F2A1D0", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600584E token=0x600584E RVA=0x1F2A1D0");
    }

    [Token(Token = "0x600584F")]
    [Address(RVA = "0x1F2A210", Offset = "0x1F28C10", VA = "0x181F2A210", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600584F token=0x600584F RVA=0x1F2A210");
    }

    [Token(Token = "0x6005850")]
    [Address(RVA = "0x1F2A430", Offset = "0x1F28E30", VA = "0x181F2A430", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005850 token=0x6005850 RVA=0x1F2A430");
    }

    [Token(Token = "0x6005851")]
    [Address(RVA = "0x1F2A670", Offset = "0x1F29070", VA = "0x181F2A670")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005851 token=0x6005851 RVA=0x1F2A670");
    }

    [Token(Token = "0x6005852")]
    [Address(RVA = "0x1F2A8F0", Offset = "0x1F292F0", VA = "0x181F2A8F0")]
    public void SetCardState(Profile.TraderInfo selectedTraderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005852 token=0x6005852 RVA=0x1F2A8F0");
    }

    [Token(Token = "0x6005853")]
    [Address(RVA = "0x1F2A940", Offset = "0x1F29340", VA = "0x181F2A940")]
    public void ApplyState(ETraderCardState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005853 token=0x6005853 RVA=0x1F2A940");
    }

    [Token(Token = "0x6005854")]
    [Address(RVA = "0x1F2AC60", Offset = "0x1F29660", VA = "0x181F2AC60")]
    private void DebugLocked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005854 token=0x6005854 RVA=0x1F2AC60");
    }

    [Token(Token = "0x6005855")]
    [Address(RVA = "0x1F2AC70", Offset = "0x1F29670", VA = "0x181F2AC70")]
    private void DebugAvailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005855 token=0x6005855 RVA=0x1F2AC70");
    }

    [Token(Token = "0x6005856")]
    [Address(RVA = "0x1F2AC80", Offset = "0x1F29680", VA = "0x181F2AC80")]
    private void DebugSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005856 token=0x6005856 RVA=0x1F2AC80");
    }

    [Token(Token = "0x6005857")]
    [Address(RVA = "0x1F2AC90", Offset = "0x1F29690", VA = "0x181F2AC90")]
    public TraderCard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005857 token=0x6005857 RVA=0x1F2AC90");
    }

    [Token(Token = "0x6005858")]
    [Address(RVA = "0x1F2AD30", Offset = "0x1F29730", VA = "0x181F2AD30")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_0(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005858 token=0x6005858 RVA=0x1F2AD30");
    }

    [Token(Token = "0x6005859")]
    [Address(RVA = "0x1F2AD60", Offset = "0x1F29760", VA = "0x181F2AD60")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_1(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005859 token=0x6005859 RVA=0x1F2AD60");
    }
}
