// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Arena.UI;

[Token(Token = "0x20016B1")]
public class NicknameField : UIElement
{
    [Token(Token = "0x20016B2")]
    private readonly struct Pair
    {
        [Token(Token = "0x40087BA")]
        [FieldOffset(Offset = "0x0")]
        public readonly EValidationType Type;

        [Token(Token = "0x40087BB")]
        [FieldOffset(Offset = "0x8")]
        public readonly string Regex;

        [Token(Token = "0x600933E")]
        [Address(RVA = "0xBD8BE0", Offset = "0xBD75E0", VA = "0x180BD8BE0")]
        public Pair(EValidationType type, string regex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600933E token=0x600933E RVA=0xBD8BE0");
        }
    }

    [Token(Token = "0x400879E")]
    private const float SUBMIT_DEBOUNCE = 1f;

    [Token(Token = "0x400879F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image[] _statusChangableImages;

    [Token(Token = "0x40087A0")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _statusLabel;

    [Token(Token = "0x40087A1")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Color _errorStatusColor;

    [Token(Token = "0x40087A2")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _approvedStatusColor;

    [Token(Token = "0x40087A3")]
    [FieldOffset(Offset = "0xA0")]
    [Space]
    [SerializeField]
    private TMP_InputField _inputField;

    [Token(Token = "0x40087A4")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private EValidationType _validationType;

    [Token(Token = "0x40087A5")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private LocalizedText _usedSymbolsCount;

    [Token(Token = "0x40087A6")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private int _minCharsCount;

    [Token(Token = "0x40087A7")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    private int _maxDigitsCount;

    [Token(Token = "0x40087A8")]
    [FieldOffset(Offset = "0xC0")]
    [Space]
    [SerializeField]
    private string _enterNicknameLocalizationKey;

    [Token(Token = "0x40087A9")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private string _validNicknameLocalizationKey;

    [Token(Token = "0x40087AA")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40087AB")]
    [FieldOffset(Offset = "0xD8")]
    private Color[] _defaultColors;

    [Token(Token = "0x40087AC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Pair[] _regexPairs;

    [Token(Token = "0x40087AD")]
    [FieldOffset(Offset = "0xE0")]
    private readonly Regex _digits;

    [Token(Token = "0x40087AE")]
    [FieldOffset(Offset = "0xE8")]
    private Regex _validator;

    [Token(Token = "0x40087AF")]
    [FieldOffset(Offset = "0xF0")]
    private Regex _replacer;

    [Token(Token = "0x40087B0")]
    [FieldOffset(Offset = "0xF8")]
    private bool _hasError;

    [Token(Token = "0x40087B1")]
    [FieldOffset(Offset = "0xF9")]
    private bool _isLastErrorFromBackend;

    [Token(Token = "0x40087B2")]
    [FieldOffset(Offset = "0xFC")]
    private ENicknameError _lastError;

    [Token(Token = "0x40087B3")]
    [FieldOffset(Offset = "0x100")]
    private bool _debouncePending;

    [Token(Token = "0x40087B4")]
    [FieldOffset(Offset = "0x104")]
    private float _debounceTicks;

    [Token(Token = "0x40087B5")]
    [FieldOffset(Offset = "0x108")]
    private string _submittedNickname;

    [Token(Token = "0x40087B6")]
    [FieldOffset(Offset = "0x110")]
    private string _validatedNickname;

    [Token(Token = "0x40087B7")]
    [FieldOffset(Offset = "0x118")]
    private bool _awaitingBackend;

    [Token(Token = "0x40087B8")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private Action<string> m_OnValueChanged;

    [Token(Token = "0x40087B9")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Action<string> m_OnNicknameSubmited;

    [Token(Token = "0x170015AD")]
    public bool IsLocallyValid
    {
        [Token(Token = "0x6009325")]
        [Address(RVA = "0x24D5340", Offset = "0x24D3D40", VA = "0x1824D5340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009325 token=0x6009325 RVA=0x24D5340"); }
    }

    [Token(Token = "0x170015AE")]
    public string ValidationTooltip
    {
        [Token(Token = "0x6009326")]
        [Address(RVA = "0x24D5350", Offset = "0x24D3D50", VA = "0x1824D5350")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009326 token=0x6009326 RVA=0x24D5350"); }
    }

    [Token(Token = "0x1400018D")]
    public event Action<string> OnValueChanged
    {
        [Token(Token = "0x6009321")]
        [Address(RVA = "0x24D4EC0", Offset = "0x24D38C0", VA = "0x1824D4EC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009321 token=0x6009321 RVA=0x24D4EC0"); }
        [Token(Token = "0x6009322")]
        [Address(RVA = "0x24D4FE0", Offset = "0x24D39E0", VA = "0x1824D4FE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009322 token=0x6009322 RVA=0x24D4FE0"); }
    }

    [Token(Token = "0x1400018E")]
    public event Action<string> OnNicknameSubmited
    {
        [Token(Token = "0x6009323")]
        [Address(RVA = "0x24D5100", Offset = "0x24D3B00", VA = "0x1824D5100")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009323 token=0x6009323 RVA=0x24D5100"); }
        [Token(Token = "0x6009324")]
        [Address(RVA = "0x24D5220", Offset = "0x24D3C20", VA = "0x1824D5220")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009324 token=0x6009324 RVA=0x24D5220"); }
    }

    [Token(Token = "0x6009327")]
    [Address(RVA = "0x24D5460", Offset = "0x24D3E60", VA = "0x1824D5460")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009327 token=0x6009327 RVA=0x24D5460");
    }

    [Token(Token = "0x6009328")]
    [Address(RVA = "0x24D5580", Offset = "0x24D3F80", VA = "0x1824D5580")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009328 token=0x6009328 RVA=0x24D5580");
    }

    [Token(Token = "0x6009329")]
    [Address(RVA = "0x24D5660", Offset = "0x24D4060", VA = "0x1824D5660")]
    private void TrySetDefaultColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009329 token=0x6009329 RVA=0x24D5660");
    }

    [Token(Token = "0x600932A")]
    [Address(RVA = "0x24D57D0", Offset = "0x24D41D0", VA = "0x1824D57D0")]
    public void Init(string reservedNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600932A token=0x600932A RVA=0x24D57D0");
    }

    [Token(Token = "0x600932B")]
    [Address(RVA = "0x24D5CA0", Offset = "0x24D46A0", VA = "0x1824D5CA0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600932B token=0x600932B RVA=0x24D5CA0");
    }

    [Token(Token = "0x600932C")]
    [Address(RVA = "0x24D5D80", Offset = "0x24D4780", VA = "0x1824D5D80")]
    public void InvalidateBackendValidation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600932C token=0x600932C RVA=0x24D5D80");
    }

    [Token(Token = "0x600932D")]
    [Address(RVA = "0x24D5E10", Offset = "0x24D4810", VA = "0x1824D5E10")]
    public void UpdateStatusLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600932D token=0x600932D RVA=0x24D5E10");
    }

    [Token(Token = "0x600932E")]
    [Address(RVA = "0x24D5E60", Offset = "0x24D4860", VA = "0x1824D5E60")]
    public void NicknameForceSubmit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600932E token=0x600932E RVA=0x24D5E60");
    }

    [Token(Token = "0x600932F")]
    [Address(RVA = "0x24D5EF0", Offset = "0x24D48F0", VA = "0x1824D5EF0")]
    private void NicknameValueChangedHandler(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600932F token=0x600932F RVA=0x24D5EF0");
    }

    [Token(Token = "0x6009330")]
    [Address(RVA = "0x24D5F90", Offset = "0x24D4990", VA = "0x1824D5F90")]
    private void NicknameSubmitedHandler(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009330 token=0x6009330 RVA=0x24D5F90");
    }

    [Token(Token = "0x6009331")]
    [Address(RVA = "0x24D6010", Offset = "0x24D4A10", VA = "0x1824D6010")]
    private void TrySubmitNickname(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009331 token=0x6009331 RVA=0x24D6010");
    }

    [Token(Token = "0x6009332")]
    [Address(RVA = "0x24D6100", Offset = "0x24D4B00", VA = "0x1824D6100")]
    public bool TryApplyBackendValidation(ENicknameError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009332 token=0x6009332 RVA=0x24D6100");
    }

    [Token(Token = "0x6009333")]
    [Address(RVA = "0x24D6250", Offset = "0x24D4C50", VA = "0x1824D6250")]
    private void StopDebounce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009333 token=0x6009333 RVA=0x24D6250");
    }

    [Token(Token = "0x6009334")]
    [Address(RVA = "0x24D6280", Offset = "0x24D4C80", VA = "0x1824D6280")]
    private void ValidateEnteredString(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009334 token=0x6009334 RVA=0x24D6280");
    }

    [Token(Token = "0x6009335")]
    [Address(RVA = "0x24D6390", Offset = "0x24D4D90", VA = "0x1824D6390")]
    private void ShowEmptyRequiredNickname()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009335 token=0x6009335 RVA=0x24D6390");
    }

    [Token(Token = "0x6009336")]
    [Address(RVA = "0x24D63E0", Offset = "0x24D4DE0", VA = "0x1824D63E0")]
    private void SetEnteredNicknameLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009336 token=0x6009336 RVA=0x24D63E0");
    }

    [Token(Token = "0x6009337")]
    [Address(RVA = "0x24D6760", Offset = "0x24D5160", VA = "0x1824D6760")]
    private ENicknameError ValidationError(string textValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009337 token=0x6009337 RVA=0x24D6760");
    }

    [Token(Token = "0x6009338")]
    [Address(RVA = "0x24D6950", Offset = "0x24D5350", VA = "0x1824D6950")]
    private void ShowNicknameError(ENicknameError error, bool isFromBackend = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009338 token=0x6009338 RVA=0x24D6950");
    }

    [Token(Token = "0x6009339")]
    [Address(RVA = "0x24D6A00", Offset = "0x24D5400", VA = "0x1824D6A00")]
    private void SetLoaderActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009339 token=0x6009339 RVA=0x24D6A00");
    }

    [Token(Token = "0x600933A")]
    [Address(RVA = "0x24D6B00", Offset = "0x24D5500", VA = "0x1824D6B00")]
    private void SetInfoStatuses(string message, bool isError, bool isFromBackend = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600933A token=0x600933A RVA=0x24D6B00");
    }

    [Token(Token = "0x600933B")]
    [Address(RVA = "0x24D6FB0", Offset = "0x24D59B0", VA = "0x1824D6FB0")]
    private static string GetRegexStringFrom(EValidationType validationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600933B token=0x600933B RVA=0x24D6FB0");
    }

    [Token(Token = "0x600933C")]
    [Address(RVA = "0x24D70C0", Offset = "0x24D5AC0", VA = "0x1824D70C0")]
    public NicknameField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600933C token=0x600933C RVA=0x24D70C0");
    }

    [Token(Token = "0x600933D")]
    [Address(RVA = "0x24D72B0", Offset = "0x24D5CB0", VA = "0x1824D72B0")]
    static NicknameField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600933D token=0x600933D RVA=0x24D72B0");
    }
}
