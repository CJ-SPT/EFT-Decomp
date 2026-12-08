// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x200373E")]
[UsedImplicitly]
[ExecuteInEditMode]
public class DefaultUiButtonNewStyle
    : UIElement,
        IPointerDownHandler,
        IEventSystemHandler,
        IPointerUpHandler,
        IPointerEnterHandler,
        IPointerExitHandler
{
    [Token(Token = "0x200373F")]
    [UsedImplicitly]
    public enum EButtonState
    {
        [Token(Token = "0x4011B70")]
        Normal,

        [Token(Token = "0x4011B71")]
        Hover,

        [Token(Token = "0x4011B72")]
        Pressed,

        [Token(Token = "0x4011B73")]
        Disabled,
    }

    [Token(Token = "0x4011B64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Dictionary<EButtonState, List<GameObject>> _states;

    [Token(Token = "0x4011B65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private List<TMP_Text> _labels;

    [Token(Token = "0x4011B66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _hover;

    [Token(Token = "0x4011B67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x81")]
    private bool _press;

    [Token(Token = "0x4011B68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x82")]
    private bool _enabled;

    [Token(Token = "0x4011B69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private string _tooltip;

    [Token(Token = "0x4011B6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private CancellationToken _tooltipToken;

    [Token(Token = "0x4011B6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4011B6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private BindableEvent _onClick;

    [Token(Token = "0x4011B6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private BindableEvent _onMouseOver;

    [Token(Token = "0x4011B6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private BindableEvent _onMouseOut;

    [Token(Token = "0x1700375F")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x60152CB")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152CB token=0x60152CB RVA=0x702D50"); }
    }

    [Token(Token = "0x17003760")]
    public IBindableEvent OnMouseOver
    {
        [Token(Token = "0x60152CC")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152CC token=0x60152CC RVA=0x702D20"); }
    }

    [Token(Token = "0x17003761")]
    public IBindableEvent OnMouseOut
    {
        [Token(Token = "0x60152CD")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152CD token=0x60152CD RVA=0x722BC0"); }
    }

    [Token(Token = "0x17003762")]
    public bool IsInteractive
    {
        [Token(Token = "0x60152CE")]
        [Address(RVA = "0x1486F10", Offset = "0x1485910", VA = "0x181486F10")]
        get
        {
            // Reimplemented token=0x060152CE nativeRVA=0x1486F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17003763")]
    private bool TooltipActive
    {
        [Token(Token = "0x60152CF")]
        [Address(RVA = "0x1486F20", Offset = "0x1485920", VA = "0x181486F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152CF token=0x60152CF RVA=0x1486F20"); }
    }

    [Token(Token = "0x17003764")]
    public CanvasGroup CanvasGroup
    {
        [Token(Token = "0x60152D0")]
        [Address(RVA = "0x1486F90", Offset = "0x1485990", VA = "0x181486F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D0 token=0x60152D0 RVA=0x1486F90"); }
    }

    [Token(Token = "0x60152D1")]
    [Address(RVA = "0x14870F0", Offset = "0x1485AF0", VA = "0x1814870F0")]
    public void SetLabel(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D1 token=0x60152D1 RVA=0x14870F0");
    }

    [Token(Token = "0x60152D2")]
    [Address(RVA = "0x1487260", Offset = "0x1485C60", VA = "0x181487260")]
    public void SetAvailability(bool interactive, [Optional] string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D2 token=0x60152D2 RVA=0x1487260");
    }

    [Token(Token = "0x60152D3")]
    [Address(RVA = "0x1487400", Offset = "0x1485E00", VA = "0x181487400")]
    private void UpdateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D3 token=0x60152D3 RVA=0x1487400");
    }

    [Token(Token = "0x60152D4")]
    [Address(RVA = "0x1487F20", Offset = "0x1486920", VA = "0x181487F20", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D4 token=0x60152D4 RVA=0x1487F20");
    }

    [Token(Token = "0x60152D5")]
    [Address(RVA = "0x1487F40", Offset = "0x1486940", VA = "0x181487F40", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D5 token=0x60152D5 RVA=0x1487F40");
    }

    [Token(Token = "0x60152D6")]
    [Address(RVA = "0x1487FA0", Offset = "0x14869A0", VA = "0x181487FA0", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D6 token=0x60152D6 RVA=0x1487FA0");
    }

    [Token(Token = "0x60152D7")]
    [Address(RVA = "0x1487FF0", Offset = "0x14869F0", VA = "0x181487FF0", Slot = "22")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D7 token=0x60152D7 RVA=0x1487FF0");
    }

    [Token(Token = "0x60152D8")]
    [Address(RVA = "0x1488040", Offset = "0x1486A40", VA = "0x181488040")]
    [UsedImplicitly]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D8 token=0x60152D8 RVA=0x1488040");
    }

    [Token(Token = "0x60152D9")]
    [Address(RVA = "0x1488050", Offset = "0x1486A50", VA = "0x181488050")]
    [UsedImplicitly]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152D9 token=0x60152D9 RVA=0x1488050");
    }

    [Token(Token = "0x60152DA")]
    [Address(RVA = "0x1488060", Offset = "0x1486A60", VA = "0x181488060")]
    public DefaultUiButtonNewStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152DA token=0x60152DA RVA=0x1488060");
    }
}
