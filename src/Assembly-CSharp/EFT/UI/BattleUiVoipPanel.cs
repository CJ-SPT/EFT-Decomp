// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036EC")]
public sealed class BattleUiVoipPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x20036ED")]
    private sealed class BanContainer
    {
        [Token(Token = "0x4011966")]
        [FieldOffset(Offset = "0x10")]
        public CanvasGroup Group;

        [Token(Token = "0x4011967")]
        [FieldOffset(Offset = "0x18")]
        public CustomTextMeshProUGUI LeftTimeText;

        [Token(Token = "0x6015081")]
        [Address(RVA = "0x145EDE0", Offset = "0x145D7E0", VA = "0x18145EDE0")]
        public void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015081 token=0x6015081 RVA=0x145EDE0");
        }

        [Token(Token = "0x6015082")]
        [Address(RVA = "0x145EE10", Offset = "0x145D810", VA = "0x18145EE10")]
        public void Hide()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015082 token=0x6015082 RVA=0x145EE10");
        }

        [Token(Token = "0x6015083")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BanContainer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015083 token=0x6015083 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20036EE")]
    private sealed class StatusContainer
    {
        [Token(Token = "0x4011968")]
        [FieldOffset(Offset = "0x10")]
        public CanvasGroup Group;

        [Token(Token = "0x4011969")]
        [FieldOffset(Offset = "0x18")]
        public CustomTextMeshProUGUI LeftTimeText;

        [Token(Token = "0x401196A")]
        [FieldOffset(Offset = "0x20")]
        public Image StaticImage;

        [Token(Token = "0x401196B")]
        [FieldOffset(Offset = "0x28")]
        public Sprite BlockedSprite;

        [Token(Token = "0x401196C")]
        [FieldOffset(Offset = "0x30")]
        public Sprite BannedSprite;

        [Token(Token = "0x401196D")]
        [FieldOffset(Offset = "0x38")]
        public Sprite TalkDetectedSprite;

        [Token(Token = "0x401196E")]
        [FieldOffset(Offset = "0x40")]
        public Image[] TalkingStates;

        [Token(Token = "0x401196F")]
        [FieldOffset(Offset = "0x48")]
        public float TweenDuration;

        [Token(Token = "0x4011970")]
        [FieldOffset(Offset = "0x4C")]
        public Ease TweenEase;

        [Token(Token = "0x4011971")]
        [FieldOffset(Offset = "0x50")]
        private Sequence _talkingAnimation;

        [Token(Token = "0x4011972")]
        [FieldOffset(Offset = "0x58")]
        private Action _talkDetectionBinding;

        [Token(Token = "0x6015084")]
        [Address(RVA = "0x145EE40", Offset = "0x145D840", VA = "0x18145EE40")]
        public void StartTalkDetection(IPlayerVoipController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015084 token=0x6015084 RVA=0x145EE40");
        }

        [Token(Token = "0x6015085")]
        [Address(RVA = "0x145EFB0", Offset = "0x145D9B0", VA = "0x18145EFB0")]
        public void StartTalkingAnimation(float duration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015085 token=0x6015085 RVA=0x145EFB0");
        }

        [Token(Token = "0x6015086")]
        [Address(RVA = "0x145F0C0", Offset = "0x145DAC0", VA = "0x18145F0C0")]
        public void ShowBlock(float duration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015086 token=0x6015086 RVA=0x145F0C0");
        }

        [Token(Token = "0x6015087")]
        [Address(RVA = "0x145F120", Offset = "0x145DB20", VA = "0x18145F120")]
        public void ShowBan()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015087 token=0x6015087 RVA=0x145F120");
        }

        [Token(Token = "0x6015088")]
        [Address(RVA = "0x145F170", Offset = "0x145DB70", VA = "0x18145F170")]
        public void Hide(float duration = -1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015088 token=0x6015088 RVA=0x145F170");
        }

        [Token(Token = "0x6015089")]
        [Address(RVA = "0x145F2B0", Offset = "0x145DCB0", VA = "0x18145F2B0")]
        private void ShowStaticImage(Sprite sprite, float duration = -1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015089 token=0x6015089 RVA=0x145F2B0");
        }

        [Token(Token = "0x601508A")]
        [Address(RVA = "0x145F520", Offset = "0x145DF20", VA = "0x18145F520")]
        private void PlayTalkDetectedAnimation(bool detected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601508A token=0x601508A RVA=0x145F520");
        }

        [Token(Token = "0x601508B")]
        [Address(RVA = "0x145F6E0", Offset = "0x145E0E0", VA = "0x18145F6E0")]
        private Sequence GetTalkingAnimation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601508B token=0x601508B RVA=0x145F6E0");
        }

        [Token(Token = "0x601508C")]
        [Address(RVA = "0x145FA40", Offset = "0x145E440", VA = "0x18145FA40")]
        private void HideTalking()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601508C token=0x601508C RVA=0x145FA40");
        }

        [Token(Token = "0x601508D")]
        [Address(RVA = "0x145FBF0", Offset = "0x145E5F0", VA = "0x18145FBF0")]
        public void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601508D token=0x601508D RVA=0x145FBF0");
        }

        [Token(Token = "0x601508E")]
        [Address(RVA = "0x145FD90", Offset = "0x145E790", VA = "0x18145FD90")]
        public StatusContainer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601508E token=0x601508E RVA=0x145FD90");
        }
    }

    [Token(Token = "0x4011961")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private StatusContainer _status;

    [Token(Token = "0x4011962")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private BanContainer _ban;

    [Token(Token = "0x4011963")]
    [FieldOffset(Offset = "0x80")]
    public float ShowHideDuration;

    [Token(Token = "0x4011964")]
    [FieldOffset(Offset = "0x88")]
    private IPlayerVoipController _controller;

    [Token(Token = "0x4011965")]
    [FieldOffset(Offset = "0x90")]
    private int _cachedSeconds;

    [Token(Token = "0x601507B")]
    [Address(RVA = "0x145DF70", Offset = "0x145C970", VA = "0x18145DF70")]
    public void Show(IPlayerVoipController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601507B token=0x601507B RVA=0x145DF70");
    }

    [Token(Token = "0x601507C")]
    [Address(RVA = "0x145E130", Offset = "0x145CB30", VA = "0x18145E130")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601507C token=0x601507C RVA=0x145E130");
    }

    [Token(Token = "0x601507D")]
    [Address(RVA = "0x145E1C0", Offset = "0x145CBC0", VA = "0x18145E1C0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601507D token=0x601507D RVA=0x145E1C0");
    }

    [Token(Token = "0x601507E")]
    [Address(RVA = "0x145E430", Offset = "0x145CE30", VA = "0x18145E430")]
    private void SetStatus(EVoipControllerStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601507E token=0x601507E RVA=0x145E430");
    }

    [Token(Token = "0x601507F")]
    [Address(RVA = "0x145EB00", Offset = "0x145D500", VA = "0x18145EB00")]
    private void RefreshTime(bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601507F token=0x601507F RVA=0x145EB00");
    }

    [Token(Token = "0x6015080")]
    [Address(RVA = "0x145EDC0", Offset = "0x145D7C0", VA = "0x18145EDC0")]
    public BattleUiVoipPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015080 token=0x6015080 RVA=0x145EDC0");
    }
}
