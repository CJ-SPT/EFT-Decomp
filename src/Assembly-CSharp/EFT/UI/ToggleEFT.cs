// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x200378F")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
[UsedImplicitly]
public sealed class ToggleEFT
    : UIElement,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler
{
    [Token(Token = "0x2003790")]
    [UsedImplicitly]
    public enum EToggleInternalState
    {
        [Token(Token = "0x4011DDA")]
        Disabled,

        [Token(Token = "0x4011DDB")]
        On,

        [Token(Token = "0x4011DDC")]
        OnHover,

        [Token(Token = "0x4011DDD")]
        OnPressed,

        [Token(Token = "0x4011DDE")]
        Off,

        [Token(Token = "0x4011DDF")]
        OffHover,

        [Token(Token = "0x4011DE0")]
        OffPressed,
    }

    [Token(Token = "0x2003791")]
    [UsedImplicitly]
    public enum EToggleState
    {
        [Token(Token = "0x4011DE2")]
        Disabled,

        [Token(Token = "0x4011DE3")]
        On,

        [Token(Token = "0x4011DE4")]
        Off,
    }

    [Token(Token = "0x4011DCB")]
    [FieldOffset(Offset = "0x70")]
    private readonly BindableEvent<bool> _onStateChange;

    [Token(Token = "0x4011DCC")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleGroupEFT _toggleGroup;

    [Token(Token = "0x4011DCD")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _disabledStateObjects;

    [Token(Token = "0x4011DCE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _onStateObjects;

    [Token(Token = "0x4011DCF")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _onHoverStateObjects;

    [Token(Token = "0x4011DD0")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _onPressedStateObjects;

    [Token(Token = "0x4011DD1")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _offStateObjects;

    [Token(Token = "0x4011DD2")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _offHoverStateObjects;

    [Token(Token = "0x4011DD3")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private List<GameObject> _offPressedStateObjects;

    [Token(Token = "0x4011DD4")]
    [FieldOffset(Offset = "0xB8")]
    private Dictionary<EToggleInternalState, List<GameObject>> _states;

    [Token(Token = "0x4011DD5")]
    [FieldOffset(Offset = "0xC0")]
    private bool _enabled;

    [Token(Token = "0x4011DD6")]
    [FieldOffset(Offset = "0xC1")]
    private bool _isOn;

    [Token(Token = "0x4011DD7")]
    [FieldOffset(Offset = "0xC2")]
    private bool _hover;

    [Token(Token = "0x4011DD8")]
    [FieldOffset(Offset = "0xC3")]
    private bool _click;

    [Token(Token = "0x1700379B")]
    public IBindableEvent<bool> OnStateChange
    {
        [Token(Token = "0x60154DA")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154DA token=0x60154DA RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x1700379C")]
    private Dictionary<EToggleInternalState, List<GameObject>> States
    {
        [Token(Token = "0x60154DB")]
        [Address(RVA = "0x14B2A10", Offset = "0x14B1410", VA = "0x1814B2A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154DB token=0x60154DB RVA=0x14B2A10"); }
    }

    [Token(Token = "0x1700379D")]
    public bool IsOn
    {
        [Token(Token = "0x60154DC")]
        [Address(RVA = "0x14B2C70", Offset = "0x14B1670", VA = "0x1814B2C70")]
        get
        {
            // Reimplemented token=0x060154DC nativeRVA=0x14B2C70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isOn;
        }
    }

    [Token(Token = "0x1700379E")]
    private EToggleInternalState CurrentState
    {
        [Token(Token = "0x60154DD")]
        [Address(RVA = "0x14B2C80", Offset = "0x14B1680", VA = "0x1814B2C80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154DD token=0x60154DD RVA=0x14B2C80"); }
    }

    [Token(Token = "0x60154DE")]
    [Address(RVA = "0x14B3330", Offset = "0x14B1D30", VA = "0x1814B3330")]
    public void Show(EToggleState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154DE token=0x60154DE RVA=0x14B3330");
    }

    [Token(Token = "0x60154DF")]
    [Address(RVA = "0x14B35A0", Offset = "0x14B1FA0", VA = "0x1814B35A0")]
    private void UpdateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154DF token=0x60154DF RVA=0x14B35A0");
    }

    [Token(Token = "0x60154E0")]
    [Address(RVA = "0x14B3610", Offset = "0x14B2010", VA = "0x1814B3610")]
    private void SetHover(bool hoverState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E0 token=0x60154E0 RVA=0x14B3610");
    }

    [Token(Token = "0x60154E1")]
    [Address(RVA = "0x14B3620", Offset = "0x14B2020", VA = "0x1814B3620")]
    private void SetClick(bool clickState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E1 token=0x60154E1 RVA=0x14B3620");
    }

    [Token(Token = "0x60154E2")]
    [Address(RVA = "0x14B37B0", Offset = "0x14B21B0", VA = "0x1814B37B0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E2 token=0x60154E2 RVA=0x14B37B0");
    }

    [Token(Token = "0x60154E3")]
    [Address(RVA = "0x14B38D0", Offset = "0x14B22D0", VA = "0x1814B38D0", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E3 token=0x60154E3 RVA=0x14B38D0");
    }

    [Token(Token = "0x60154E4")]
    [Address(RVA = "0x14B3910", Offset = "0x14B2310", VA = "0x1814B3910", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E4 token=0x60154E4 RVA=0x14B3910");
    }

    [Token(Token = "0x60154E5")]
    [Address(RVA = "0x14B3970", Offset = "0x14B2370", VA = "0x1814B3970", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E5 token=0x60154E5 RVA=0x14B3970");
    }

    [Token(Token = "0x60154E6")]
    [Address(RVA = "0x14B39D0", Offset = "0x14B23D0", VA = "0x1814B39D0", Slot = "22")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E6 token=0x60154E6 RVA=0x14B39D0");
    }

    [Token(Token = "0x60154E7")]
    [Address(RVA = "0x14B39E0", Offset = "0x14B23E0", VA = "0x1814B39E0")]
    [UsedImplicitly]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E7 token=0x60154E7 RVA=0x14B39E0");
    }

    [Token(Token = "0x60154E8")]
    [Address(RVA = "0x14B3C10", Offset = "0x14B2610", VA = "0x1814B3C10")]
    [UsedImplicitly]
    private void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E8 token=0x60154E8 RVA=0x14B3C10");
    }

    [Token(Token = "0x60154E9")]
    [Address(RVA = "0x14B3E40", Offset = "0x14B2840", VA = "0x1814B3E40")]
    public ToggleEFT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154E9 token=0x60154E9 RVA=0x14B3E40");
    }
}
