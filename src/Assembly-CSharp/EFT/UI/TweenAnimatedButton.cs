// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003793")]
public sealed class TweenAnimatedButton
    : SerializedMonoBehaviour,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerUpHandler,
        IPointerClickHandler,
        IPointerDownHandler
{
    [Token(Token = "0x4011DE7")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private IButtonAnimation _animation;

    [Token(Token = "0x4011DE8")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private bool _interactable;

    [Token(Token = "0x4011DE9")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnClick;

    [Token(Token = "0x4011DEA")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnMouseEnter;

    [Token(Token = "0x4011DEB")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action m_OnMouseExit;

    [Token(Token = "0x4011DEC")]
    [FieldOffset(Offset = "0x88")]
    private bool _pointerDown;

    [Token(Token = "0x4011DED")]
    [FieldOffset(Offset = "0x89")]
    private bool _pointerEnter;

    [Token(Token = "0x1700379F")]
    public bool IsPointerOver
    {
        [Token(Token = "0x60154F4")]
        [Address(RVA = "0x14B4B30", Offset = "0x14B3530", VA = "0x1814B4B30")]
        get
        {
            // Reimplemented token=0x060154F4 nativeRVA=0x14B4B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pointerEnter;
        }
    }

    [Token(Token = "0x170037A0")]
    public bool Interactable
    {
        [Token(Token = "0x60154F5")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        get
        {
            // Reimplemented token=0x060154F5 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactable;
        }
        [Token(Token = "0x60154F6")]
        [Address(RVA = "0x14B4B40", Offset = "0x14B3540", VA = "0x1814B4B40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F6 token=0x60154F6 RVA=0x14B4B40"); }
    }

    [Token(Token = "0x14000430")]
    public event Action OnClick
    {
        [Token(Token = "0x60154EE")]
        [Address(RVA = "0x14B4570", Offset = "0x14B2F70", VA = "0x1814B4570")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154EE token=0x60154EE RVA=0x14B4570"); }
        [Token(Token = "0x60154EF")]
        [Address(RVA = "0x14B4660", Offset = "0x14B3060", VA = "0x1814B4660")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154EF token=0x60154EF RVA=0x14B4660"); }
    }

    [Token(Token = "0x14000431")]
    public event Action OnMouseEnter
    {
        [Token(Token = "0x60154F0")]
        [Address(RVA = "0x14B4750", Offset = "0x14B3150", VA = "0x1814B4750")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F0 token=0x60154F0 RVA=0x14B4750"); }
        [Token(Token = "0x60154F1")]
        [Address(RVA = "0x14B4840", Offset = "0x14B3240", VA = "0x1814B4840")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F1 token=0x60154F1 RVA=0x14B4840"); }
    }

    [Token(Token = "0x14000432")]
    public event Action OnMouseExit
    {
        [Token(Token = "0x60154F2")]
        [Address(RVA = "0x14B4930", Offset = "0x14B3330", VA = "0x1814B4930")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F2 token=0x60154F2 RVA=0x14B4930"); }
        [Token(Token = "0x60154F3")]
        [Address(RVA = "0x14B4A30", Offset = "0x14B3430", VA = "0x1814B4A30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F3 token=0x60154F3 RVA=0x14B4A30"); }
    }

    [Token(Token = "0x60154F7")]
    [Address(RVA = "0x14B4BE0", Offset = "0x14B35E0", VA = "0x1814B4BE0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F7 token=0x60154F7 RVA=0x14B4BE0");
    }

    [Token(Token = "0x60154F8")]
    [Address(RVA = "0x14B4C40", Offset = "0x14B3640", VA = "0x1814B4C40")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F8 token=0x60154F8 RVA=0x14B4C40");
    }

    [Token(Token = "0x60154F9")]
    [Address(RVA = "0x14B4CA0", Offset = "0x14B36A0", VA = "0x1814B4CA0")]
    private void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154F9 token=0x60154F9 RVA=0x14B4CA0");
    }

    [Token(Token = "0x60154FA")]
    [Address(RVA = "0x14B4D20", Offset = "0x14B3720", VA = "0x1814B4D20", Slot = "10")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154FA token=0x60154FA RVA=0x14B4D20");
    }

    [Token(Token = "0x60154FB")]
    [Address(RVA = "0x14B4DB0", Offset = "0x14B37B0", VA = "0x1814B4DB0", Slot = "11")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154FB token=0x60154FB RVA=0x14B4DB0");
    }

    [Token(Token = "0x60154FC")]
    [Address(RVA = "0x14B4E40", Offset = "0x14B3840", VA = "0x1814B4E40", Slot = "14")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154FC token=0x60154FC RVA=0x14B4E40");
    }

    [Token(Token = "0x60154FD")]
    [Address(RVA = "0x14B4EB0", Offset = "0x14B38B0", VA = "0x1814B4EB0", Slot = "12")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154FD token=0x60154FD RVA=0x14B4EB0");
    }

    [Token(Token = "0x60154FE")]
    [Address(RVA = "0x14B4F30", Offset = "0x14B3930", VA = "0x1814B4F30", Slot = "13")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154FE token=0x60154FE RVA=0x14B4F30");
    }

    [Token(Token = "0x60154FF")]
    [Address(RVA = "0x14B4F50", Offset = "0x14B3950", VA = "0x1814B4F50")]
    public TweenAnimatedButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154FF token=0x60154FF RVA=0x14B4F50");
    }
}
