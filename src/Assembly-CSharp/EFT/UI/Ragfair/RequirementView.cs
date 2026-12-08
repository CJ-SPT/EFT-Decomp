// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004081")]
public class RequirementView : UIElement
{
    [Token(Token = "0x4014FDA")]
    public const int MAX_QUANTITY = 100000000;

    [Token(Token = "0x4014FDB")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnQuantityChange;

    [Token(Token = "0x4014FDC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly NumberFormatInfo _formatInfo;

    [Token(Token = "0x4014FDD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _clearButton;

    [Token(Token = "0x4014FDE")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ValidationInputField _inputField;

    [Token(Token = "0x4014FDF")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ECurrencyType _currency;

    [Token(Token = "0x4014FE0")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private HandbookNode Node__BackingField;

    [Token(Token = "0x4014FE1")]
    [FieldOffset(Offset = "0x98")]
    private int _quantity;

    [Token(Token = "0x17003D77")]
    public ECurrencyType CurrencyType
    {
        [Token(Token = "0x60189CA")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        get
        {
            // Reimplemented token=0x060189CA nativeRVA=0xD02510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currency;
        }
    }

    [Token(Token = "0x17003D78")]
    public HandoverRequirement Requirement
    {
        [Token(Token = "0x60189CB")]
        [Address(RVA = "0x196AD20", Offset = "0x1969720", VA = "0x18196AD20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189CB token=0x60189CB RVA=0x196AD20"); }
    }

    [Token(Token = "0x17003D79")]
    public HandbookNode Node
    {
        [Token(Token = "0x60189CC")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060189CC nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Node__BackingField;
        }
        [Token(Token = "0x60189CD")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189CD token=0x60189CD RVA=0x722A40"); }
    }

    [Token(Token = "0x17003D7A")]
    private string Id
    {
        [Token(Token = "0x60189CE")]
        [Address(RVA = "0x196ADB0", Offset = "0x19697B0", VA = "0x18196ADB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189CE token=0x60189CE RVA=0x196ADB0"); }
    }

    [Token(Token = "0x140004FD")]
    public event Action OnQuantityChange
    {
        [Token(Token = "0x60189C8")]
        [Address(RVA = "0x196AB40", Offset = "0x1969540", VA = "0x18196AB40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C8 token=0x60189C8 RVA=0x196AB40"); }
        [Token(Token = "0x60189C9")]
        [Address(RVA = "0x196AC30", Offset = "0x1969630", VA = "0x18196AC30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C9 token=0x60189C9 RVA=0x196AC30"); }
    }

    [Token(Token = "0x60189CF")]
    [Address(RVA = "0x196AE90", Offset = "0x1969890", VA = "0x18196AE90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189CF token=0x60189CF RVA=0x196AE90");
    }

    [Token(Token = "0x60189D0")]
    [Address(RVA = "0x196AFC0", Offset = "0x19699C0", VA = "0x18196AFC0")]
    public void Show(Handbook handbook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189D0 token=0x60189D0 RVA=0x196AFC0");
    }

    [Token(Token = "0x60189D1")]
    [Address(RVA = "0x196B090", Offset = "0x1969A90", VA = "0x18196B090")]
    public void ResetRequirementInformation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189D1 token=0x60189D1 RVA=0x196B090");
    }

    [Token(Token = "0x60189D2")]
    [Address(RVA = "0x196B120", Offset = "0x1969B20", VA = "0x18196B120")]
    public void SetValue(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189D2 token=0x60189D2 RVA=0x196B120");
    }

    [Token(Token = "0x60189D3")]
    [Address(RVA = "0x196B130", Offset = "0x1969B30", VA = "0x18196B130")]
    private void AtInput(string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189D3 token=0x60189D3 RVA=0x196B130");
    }

    [Token(Token = "0x60189D4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RequirementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189D4 token=0x60189D4 RVA=0xBD6320");
    }

    [Token(Token = "0x60189D5")]
    [Address(RVA = "0x196B450", Offset = "0x1969E50", VA = "0x18196B450")]
    static RequirementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189D5 token=0x60189D5 RVA=0x196B450");
    }
}
