// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CAF")]
[UsedImplicitly]
public sealed class ValidationInputField : TMP_InputField
{
    [Token(Token = "0x2003CB0")]
    private readonly struct Pair
    {
        [Token(Token = "0x401398B")]
        [FieldOffset(Offset = "0x0")]
        public readonly EValidationType Type;

        [Token(Token = "0x401398C")]
        [FieldOffset(Offset = "0x8")]
        public readonly string Regex;

        [Token(Token = "0x6017118")]
        [Address(RVA = "0xBD8BE0", Offset = "0xBD75E0", VA = "0x180BD8BE0")]
        public Pair(EValidationType type, string regex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017118 token=0x6017118 RVA=0xBD8BE0");
        }
    }

    [Token(Token = "0x4013979")]
    private const float CHANGE_COLOR_DURATION = 0.2f;

    [Token(Token = "0x401397A")]
    private const string NO_START_WITH_SPACE_PATTERN = "^\\s";

    [Token(Token = "0x401397B")]
    private const string NO_END_WITH_SPACE_PATTERN = "\\s$";

    [Token(Token = "0x401397C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Pair[] _regexPairs;

    [Token(Token = "0x401397D")]
    [FieldOffset(Offset = "0x2F8")]
    private BindableEvent<string> _onValidatedTextChanged;

    [Token(Token = "0x401397E")]
    [FieldOffset(Offset = "0x300")]
    [SerializeField]
    private TextMeshProUGUI _errorLabel;

    [Token(Token = "0x401397F")]
    [FieldOffset(Offset = "0x308")]
    [SerializeField]
    private LocalizedText _usedSymbolsCount;

    [Token(Token = "0x4013980")]
    [FieldOffset(Offset = "0x310")]
    [SerializeField]
    private Color _usedSymbolsColor;

    [Token(Token = "0x4013981")]
    [FieldOffset(Offset = "0x320")]
    [SerializeField]
    private Color _outOfRangeColor;

    [Token(Token = "0x4013982")]
    [FieldOffset(Offset = "0x330")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4013983")]
    [FieldOffset(Offset = "0x340")]
    [SerializeField]
    private EValidationType _validationType;

    [Token(Token = "0x4013984")]
    [FieldOffset(Offset = "0x344")]
    [SerializeField]
    private int _minCharsCount;

    [Token(Token = "0x4013985")]
    [FieldOffset(Offset = "0x348")]
    [SerializeField]
    private int _maxDigitsCount;

    [Token(Token = "0x4013986")]
    [FieldOffset(Offset = "0x350")]
    private readonly Regex _digits;

    [Token(Token = "0x4013987")]
    [FieldOffset(Offset = "0x358")]
    private Regex _validator;

    [Token(Token = "0x4013988")]
    [FieldOffset(Offset = "0x360")]
    private Regex _replacer;

    [Token(Token = "0x4013989")]
    [FieldOffset(Offset = "0x368")]
    public readonly BindableState<bool> HasError;

    [Token(Token = "0x401398A")]
    [FieldOffset(Offset = "0x370")]
    public readonly BindableState<ENicknameError> CurrentErrorType;

    [Token(Token = "0x17003A95")]
    public IBindableEvent<string> OnValidatedTextChanged
    {
        [Token(Token = "0x6017106")]
        [Address(RVA = "0x80AC40", Offset = "0x809640", VA = "0x18080AC40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017106 token=0x6017106 RVA=0x80AC40"); }
    }

    [Token(Token = "0x6017107")]
    [Address(RVA = "0x175B5B0", Offset = "0x1759FB0", VA = "0x18175B5B0", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017107 token=0x6017107 RVA=0x175B5B0");
    }

    [Token(Token = "0x6017108")]
    [Address(RVA = "0x175B720", Offset = "0x175A120", VA = "0x18175B720", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017108 token=0x6017108 RVA=0x175B720");
    }

    [Token(Token = "0x6017109")]
    [Address(RVA = "0x175B740", Offset = "0x175A140", VA = "0x18175B740")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017109 token=0x6017109 RVA=0x175B740");
    }

    [Token(Token = "0x601710A")]
    [Address(RVA = "0x175BB70", Offset = "0x175A570", VA = "0x18175BB70")]
    public void ValidateCurrentInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601710A token=0x601710A RVA=0x175BB70");
    }

    [Token(Token = "0x601710B")]
    [Address(RVA = "0x175BC10", Offset = "0x175A610", VA = "0x18175BC10")]
    private void ValidateEnteredString(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601710B token=0x601710B RVA=0x175BC10");
    }

    [Token(Token = "0x601710C")]
    [Address(RVA = "0x175BCB0", Offset = "0x175A6B0", VA = "0x18175BCB0")]
    private void SetEnteredNicknameLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601710C token=0x601710C RVA=0x175BCB0");
    }

    [Token(Token = "0x601710D")]
    [Address(RVA = "0x175C0D0", Offset = "0x175AAD0", VA = "0x18175C0D0")]
    private ENicknameError ValidationError(string textValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601710D token=0x601710D RVA=0x175C0D0");
    }

    [Token(Token = "0x601710E")]
    [Address(RVA = "0x175C390", Offset = "0x175AD90", VA = "0x18175C390")]
    public void ShowErrorFromCode(int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601710E token=0x601710E RVA=0x175C390");
    }

    [Token(Token = "0x601710F")]
    [Address(RVA = "0x175C460", Offset = "0x175AE60", VA = "0x18175C460")]
    public void ShowError(ENicknameError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601710F token=0x601710F RVA=0x175C460");
    }

    [Token(Token = "0x6017110")]
    [Address(RVA = "0x175C4F0", Offset = "0x175AEF0", VA = "0x18175C4F0")]
    public void HideSymbolCountLabel(bool needHide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017110 token=0x6017110 RVA=0x175C4F0");
    }

    [Token(Token = "0x6017111")]
    [Address(RVA = "0x175C600", Offset = "0x175B000", VA = "0x18175C600")]
    public void ShowMessage(string message, bool isError, ENicknameError errorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017111 token=0x6017111 RVA=0x175C600");
    }

    [Token(Token = "0x6017112")]
    [Address(RVA = "0x175CAA0", Offset = "0x175B4A0", VA = "0x18175CAA0")]
    public void DeSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017112 token=0x6017112 RVA=0x175CAA0");
    }

    [Token(Token = "0x6017113")]
    [Address(RVA = "0x175CBF0", Offset = "0x175B5F0", VA = "0x18175CBF0")]
    private static string GetRegexStringFrom(EValidationType validationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017113 token=0x6017113 RVA=0x175CBF0");
    }

    [Token(Token = "0x6017114")]
    [Address(RVA = "0x175CD00", Offset = "0x175B700", VA = "0x18175CD00")]
    public ValidationInputField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017114 token=0x6017114 RVA=0x175CD00");
    }

    [Token(Token = "0x6017115")]
    [Address(RVA = "0x175D020", Offset = "0x175BA20", VA = "0x18175D020")]
    static ValidationInputField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017115 token=0x6017115 RVA=0x175D020");
    }

    [Token(Token = "0x6017116")]
    [Address(RVA = "0x175E240", Offset = "0x175CC40", VA = "0x18175E240")]
    [CompilerGenerated]
    private void _003CShowMessage_003Eb__31_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017116 token=0x6017116 RVA=0x175E240");
    }

    [Token(Token = "0x6017117")]
    [Address(RVA = "0x175E2A0", Offset = "0x175CCA0", VA = "0x18175E2A0")]
    [CompilerGenerated]
    private void _003CShowMessage_003Eb__31_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017117 token=0x6017117 RVA=0x175E2A0");
    }
}
