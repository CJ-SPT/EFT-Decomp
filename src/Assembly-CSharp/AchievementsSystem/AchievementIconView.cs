// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT;
using EFT.Achievements;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AchievementsSystem;

[Token(Token = "0x20012D2")]
public sealed class AchievementIconView : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20012D3")]
    [CompilerGenerated]
    private struct _003CLoadIconSprite_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4007212")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4007213")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4007214")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AchievementTemplate template;

        [Token(Token = "0x4007215")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader session;

        [Token(Token = "0x4007216")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AchievementIconView _003C_003E4__this;

        [Token(Token = "0x4007217")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6007A80")]
        [Address(RVA = "0x226A950", Offset = "0x2269350", VA = "0x18226A950", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A80 token=0x6007A80 RVA=0x226A950");
        }

        [Token(Token = "0x6007A81")]
        [Address(RVA = "0x226ADE0", Offset = "0x22697E0", VA = "0x18226ADE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A81 token=0x6007A81 RVA=0x226ADE0");
        }
    }

    [Token(Token = "0x4007204")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Sprite _commonIconBorder;

    [Token(Token = "0x4007205")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _rareIconBorder;

    [Token(Token = "0x4007206")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _legendaryIconBorder;

    [Token(Token = "0x4007207")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _seasonalIconBorder;

    [Token(Token = "0x4007208")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _commonIconBackground;

    [Token(Token = "0x4007209")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _rareIconBackground;

    [Token(Token = "0x400720A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Sprite _legendaryIconBackground;

    [Token(Token = "0x400720B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Sprite _seasonalIconBackground;

    [Token(Token = "0x400720C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private HoverTrigger _iconHoverTrigger;

    [Token(Token = "0x400720D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _iconImage;

    [Token(Token = "0x400720E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _iconBorder;

    [Token(Token = "0x400720F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _iconBackground;

    [Token(Token = "0x4007210")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _iconCanvasGroup;

    [Token(Token = "0x4007211")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [Space]
    [SerializeField]
    private float _notCompletedAlpha;

    [Token(Token = "0x6007A7C")]
    [Address(RVA = "0x226A340", Offset = "0x2268D40", VA = "0x18226A340")]
    public void Show(
        bool unlocked,
        AchievementTemplate template,
        IImageLoader session,
        [Optional] Action<PointerEventData> onHoverStart,
        [Optional] Action<PointerEventData> onHoverEnd
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A7C token=0x6007A7C RVA=0x226A340");
    }

    [Token(Token = "0x6007A7D")]
    [Address(RVA = "0x226A3E0", Offset = "0x2268DE0", VA = "0x18226A3E0")]
    private void SetupImages(bool unlocked, AchievementTemplate template, IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A7D token=0x6007A7D RVA=0x226A3E0");
    }

    [Token(Token = "0x6007A7E")]
    [Address(RVA = "0x226A6C0", Offset = "0x22690C0", VA = "0x18226A6C0")]
    [AsyncStateMachine(typeof(_003CLoadIconSprite_003Ed__16))]
    private Task LoadIconSprite(AchievementTemplate template, IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A7E token=0x6007A7E RVA=0x226A6C0");
    }

    [Token(Token = "0x6007A7F")]
    [Address(RVA = "0x226A930", Offset = "0x2269330", VA = "0x18226A930")]
    public AchievementIconView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A7F token=0x6007A7F RVA=0x226A930");
    }
}
