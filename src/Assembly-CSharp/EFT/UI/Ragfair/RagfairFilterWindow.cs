// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200403D")]
[UsedImplicitly]
public sealed class RagfairFilterWindow : Window<WindowContext>
{
    [Token(Token = "0x200403E")]
    private enum EManageInputFieldType
    {
        [Token(Token = "0x4014DAE")]
        InfinityOverflow,

        [Token(Token = "0x4014DAF")]
        HundredOverflow,

        [Token(Token = "0x4014DB0")]
        DependencyClamp,
    }

    [Serializable]
    [Token(Token = "0x200403F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014DB1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014DB2")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__24_0;

        [Token(Token = "0x60187EE")]
        [Address(RVA = "0x193AD00", Offset = "0x1939700", VA = "0x18193AD00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187EE token=0x60187EE RVA=0x193AD00");
        }

        [Token(Token = "0x60187EF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187EF token=0x60187EF RVA=0x6C2000");
        }

        [Token(Token = "0x60187F0")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CShow_003Eb__24_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187F0 token=0x60187F0 RVA=0x1455930");
        }
    }

    [Token(Token = "0x2004040")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4014DB3")]
        [FieldOffset(Offset = "0x10")]
        public TMP_InputField currentField;

        [Token(Token = "0x4014DB4")]
        [FieldOffset(Offset = "0x18")]
        public TMP_InputField dependField;

        [Token(Token = "0x4014DB5")]
        [FieldOffset(Offset = "0x20")]
        public EManageInputFieldType type;

        [Token(Token = "0x60187F1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187F1 token=0x60187F1 RVA=0x6C2000");
        }

        [Token(Token = "0x60187F2")]
        [Address(RVA = "0x193ADA0", Offset = "0x19397A0", VA = "0x18193ADA0")]
        internal void _003CManageInputField_003Eb__0(string arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187F2 token=0x60187F2 RVA=0x193ADA0");
        }
    }

    [Token(Token = "0x4014D9A")]
    private const string INFINITY_CHAR = "∞";

    [Token(Token = "0x4014D9B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DropDownBox _currencyDropdown;

    [Token(Token = "0x4014D9C")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TMP_InputField _estimatedPriceFrom;

    [Token(Token = "0x4014D9D")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TMP_InputField _estimatedPriceTo;

    [Token(Token = "0x4014D9E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CanvasGroup _priceFromGroup;

    [Token(Token = "0x4014D9F")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CanvasGroup _priceToGroup;

    [Token(Token = "0x4014DA0")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TMP_InputField _quantityFrom;

    [Token(Token = "0x4014DA1")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TMP_InputField _quantityTo;

    [Token(Token = "0x4014DA2")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TMP_InputField _conditionFrom;

    [Token(Token = "0x4014DA3")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TMP_InputField _conditionTo;

    [Token(Token = "0x4014DA4")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Image _currencyImage;

    [Token(Token = "0x4014DA5")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private UpdatableToggle _hourExpiration;

    [Token(Token = "0x4014DA6")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private UpdatableToggle _removeBartering;

    [Token(Token = "0x4014DA7")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private DropDownBox _displayOwnerDropdown;

    [Token(Token = "0x4014DA8")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private UpdatableToggle _onlyFunctional;

    [Token(Token = "0x4014DA9")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private UpdatableToggle _rememberSelected;

    [Token(Token = "0x4014DAA")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private DefaultUIButton _applyButton;

    [Token(Token = "0x4014DAB")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private DefaultUIButton _resetButton;

    [Token(Token = "0x4014DAC")]
    [FieldOffset(Offset = "0x148")]
    private RagFair _ragfair;

    [Token(Token = "0x17003D34")]
    protected override RectTransform RectTransform
    {
        [Token(Token = "0x60187E1")]
        [Address(RVA = "0x1938B00", Offset = "0x1937500", VA = "0x181938B00", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E1 token=0x60187E1 RVA=0x1938B00"); }
    }

    [Token(Token = "0x60187E2")]
    [Address(RVA = "0x1938B50", Offset = "0x1937550", VA = "0x181938B50", Slot = "36")]
    [UsedImplicitly]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E2 token=0x60187E2 RVA=0x1938B50");
    }

    [Token(Token = "0x60187E3")]
    [Address(RVA = "0x1938D30", Offset = "0x1937730", VA = "0x181938D30")]
    public WindowContext Show(RagFair ragfair, RectTransform anchorTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E3 token=0x60187E3 RVA=0x1938D30");
    }

    [Token(Token = "0x60187E4")]
    [Address(RVA = "0x1938E30", Offset = "0x1937830", VA = "0x181938E30")]
    private WindowContext Show(RagFair ragfair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E4 token=0x60187E4 RVA=0x1938E30");
    }

    [Token(Token = "0x60187E5")]
    [Address(RVA = "0x1939AE0", Offset = "0x19384E0", VA = "0x181939AE0")]
    private void PositionUnderAnchor(RectTransform anchorTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E5 token=0x60187E5 RVA=0x1939AE0");
    }

    [Token(Token = "0x60187E6")]
    [Address(RVA = "0x1939EA0", Offset = "0x19388A0", VA = "0x181939EA0")]
    private void SetPriceFilterActive(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E6 token=0x60187E6 RVA=0x1939EA0");
    }

    [Token(Token = "0x60187E7")]
    [Address(RVA = "0x1939FD0", Offset = "0x19389D0", VA = "0x181939FD0")]
    private static void ManageInputField(TMP_InputField currentField, TMP_InputField dependField, EManageInputFieldType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E7 token=0x60187E7 RVA=0x1939FD0");
    }

    [Token(Token = "0x60187E8")]
    [Address(RVA = "0x193A180", Offset = "0x1938B80", VA = "0x18193A180")]
    private static void HandleInputFieldEndEdit(
        TMP_InputField currentField,
        TMP_InputField dependField,
        EManageInputFieldType type,
        string arg
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E8 token=0x60187E8 RVA=0x193A180");
    }

    [Token(Token = "0x60187E9")]
    [Address(RVA = "0x193A3D0", Offset = "0x1938DD0", VA = "0x18193A3D0")]
    private static int GetClampedValue(int inputValue, TMP_InputField dependField, EManageInputFieldType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187E9 token=0x60187E9 RVA=0x193A3D0");
    }

    [Token(Token = "0x60187EA")]
    [Address(RVA = "0x193A580", Offset = "0x1938F80", VA = "0x18193A580")]
    public RagfairFilterWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187EA token=0x60187EA RVA=0x193A580");
    }

    [Token(Token = "0x60187EB")]
    [Address(RVA = "0x193A5C0", Offset = "0x1938FC0", VA = "0x18193A5C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187EB token=0x60187EB RVA=0x193A5C0");
    }

    [Token(Token = "0x60187EC")]
    [Address(RVA = "0x193A8F0", Offset = "0x19392F0", VA = "0x18193A8F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187EC token=0x60187EC RVA=0x193A8F0");
    }

    [Token(Token = "0x60187ED")]
    [Address(RVA = "0x193AB00", Offset = "0x1939500", VA = "0x18193AB00")]
    [CompilerGenerated]
    private void _003CShow_003Eb__24_1(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187ED token=0x60187ED RVA=0x193AB00");
    }
}
