// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.Communications;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039C8")]
[Obfuscation(Exclude = true)]
public class BaseNotificationView : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x4012A2F")]
    private const float ANIMATION_PREPARE_TIME = 0.3f;

    [Token(Token = "0x4012A30")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _speed;

    [Token(Token = "0x4012A31")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _autoComplete;

    [Token(Token = "0x4012A32")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _forcedComplete;

    [Token(Token = "0x4012A33")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected Image _icon;

    [Token(Token = "0x4012A34")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _text;

    [Token(Token = "0x4012A35")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LayoutElement _layout;

    [Token(Token = "0x4012A36")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4012A37")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected RectTransform _container;

    [Token(Token = "0x4012A38")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    protected Image _background;

    [Token(Token = "0x4012A39")]
    [FieldOffset(Offset = "0xA0")]
    [FormerlySerializedAs("_defaultColor")]
    [SerializeField]
    private Color _defaultTextColor;

    [Token(Token = "0x4012A3A")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Color _defaultBackgroundColor;

    [Token(Token = "0x4012A3B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x4012A3C")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action<Notification, BaseNotificationView> m_OnHideComplete;

    [Token(Token = "0x4012A3D")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private bool IsHiding__BackingField;

    [Token(Token = "0x4012A3E")]
    [FieldOffset(Offset = "0xD8")]
    private Notification _notification;

    [Token(Token = "0x4012A3F")]
    [FieldOffset(Offset = "0xE0")]
    private float _height;

    [Token(Token = "0x1700392F")]
    public bool IsHiding
    {
        [Token(Token = "0x60161B1")]
        [Address(RVA = "0x7D23B0", Offset = "0x7D0DB0", VA = "0x1807D23B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060161B1 nativeRVA=0x7D23B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsHiding__BackingField;
        }
        [Token(Token = "0x60161B2")]
        [Address(RVA = "0x7D23C0", Offset = "0x7D0DC0", VA = "0x1807D23C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060161B2 nativeRVA=0x7D23C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsHiding__BackingField = value;
        }
    }

    [Token(Token = "0x17003930")]
    public virtual bool ReturnToPool
    {
        [Token(Token = "0x60161B3")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "20")]
        get
        {
            // Reimplemented token=0x060161B3 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1400046E")]
    public event Action<Notification, BaseNotificationView> OnHideComplete
    {
        [Token(Token = "0x60161AF")]
        [Address(RVA = "0x15E2090", Offset = "0x15E0A90", VA = "0x1815E2090")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161AF token=0x60161AF RVA=0x15E2090"); }
        [Token(Token = "0x60161B0")]
        [Address(RVA = "0x15E21B0", Offset = "0x15E0BB0", VA = "0x1815E21B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B0 token=0x60161B0 RVA=0x15E21B0"); }
    }

    [Token(Token = "0x60161B4")]
    [Address(RVA = "0x15E22D0", Offset = "0x15E0CD0", VA = "0x1815E22D0")]
    public void Init(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B4 token=0x60161B4 RVA=0x15E22D0");
    }

    [Token(Token = "0x60161B5")]
    [Address(RVA = "0x15E2AC0", Offset = "0x15E14C0", VA = "0x1815E2AC0", Slot = "21")]
    protected virtual float GetHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B5 token=0x60161B5 RVA=0x15E2AC0");
    }

    [Token(Token = "0x60161B6")]
    [Address(RVA = "0x15E2BC0", Offset = "0x15E15C0", VA = "0x1815E2BC0")]
    [UsedImplicitly]
    public void OnAnimationDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B6 token=0x60161B6 RVA=0x15E2BC0");
    }

    [Token(Token = "0x60161B7")]
    [Address(RVA = "0x15E2BD0", Offset = "0x15E15D0", VA = "0x1815E2BD0", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B7 token=0x60161B7 RVA=0x15E2BD0");
    }

    [Token(Token = "0x60161B8")]
    [Address(RVA = "0x15E2C00", Offset = "0x15E1600", VA = "0x1815E2C00")]
    public bool HasSameNotification(Notification other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B8 token=0x60161B8 RVA=0x15E2C00");
    }

    [Token(Token = "0x60161B9")]
    [Address(RVA = "0x15E2C30", Offset = "0x15E1630", VA = "0x1815E2C30")]
    [UsedImplicitly]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161B9 token=0x60161B9 RVA=0x15E2C30");
    }

    [Token(Token = "0x60161BA")]
    [Address(RVA = "0x15E2C90", Offset = "0x15E1690", VA = "0x1815E2C90")]
    private void StartAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161BA token=0x60161BA RVA=0x15E2C90");
    }

    [Token(Token = "0x60161BB")]
    [Address(RVA = "0x15E2E20", Offset = "0x15E1820", VA = "0x1815E2E20")]
    private void StopAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161BB token=0x60161BB RVA=0x15E2E20");
    }

    [Token(Token = "0x60161BC")]
    [Address(RVA = "0x15E3040", Offset = "0x15E1A40", VA = "0x1815E3040")]
    private void HideNotification(bool invokeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161BC token=0x60161BC RVA=0x15E3040");
    }

    [Token(Token = "0x60161BD")]
    [Address(RVA = "0x15E3230", Offset = "0x15E1C30", VA = "0x1815E3230")]
    public BaseNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161BD token=0x60161BD RVA=0x15E3230");
    }

    [Token(Token = "0x60161BE")]
    [Address(RVA = "0x15E32D0", Offset = "0x15E1CD0", VA = "0x1815E32D0")]
    static BaseNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161BE token=0x60161BE RVA=0x15E32D0");
    }

    [Token(Token = "0x60161BF")]
    [Address(RVA = "0x15E3390", Offset = "0x15E1D90", VA = "0x1815E3390")]
    [CompilerGenerated]
    private void _003CInit_003Eb__24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161BF token=0x60161BF RVA=0x15E3390");
    }

    [Token(Token = "0x60161C0")]
    [Address(RVA = "0x15E3390", Offset = "0x15E1D90", VA = "0x1815E3390")]
    [CompilerGenerated]
    private void _003CInit_003Eb__24_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161C0 token=0x60161C0 RVA=0x15E3390");
    }

    [Token(Token = "0x60161C1")]
    [Address(RVA = "0x15E33A0", Offset = "0x15E1DA0", VA = "0x1815E33A0")]
    [CompilerGenerated]
    private void _003CStopAnimation_003Eb__31_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161C1 token=0x60161C1 RVA=0x15E33A0");
    }
}
