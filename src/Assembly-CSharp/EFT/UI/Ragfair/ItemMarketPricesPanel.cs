// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004057")]
public sealed class ItemMarketPricesPanel : UIElement
{
    [Token(Token = "0x4014E67")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ClickableUIText _lowestLabel;

    [Token(Token = "0x4014E68")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ClickableUIText _averageLabel;

    [Token(Token = "0x4014E69")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ClickableUIText _maximumLabel;

    [Token(Token = "0x4014E6A")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4014E6B")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _pricesPanel;

    [Token(Token = "0x4014E6C")]
    [FieldOffset(Offset = "0x98")]
    private RagFair _ragfair;

    [Token(Token = "0x4014E6D")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<float> m_OnPriceClick;

    [Token(Token = "0x4014E6E")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private float Minimum__BackingField;

    [Token(Token = "0x4014E6F")]
    [FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private float Average__BackingField;

    [Token(Token = "0x4014E70")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private float Maximum__BackingField;

    [Token(Token = "0x17003D53")]
    public float Minimum
    {
        [Token(Token = "0x6018894")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018894 nativeRVA=0x72C2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Minimum__BackingField;
        }
        [Token(Token = "0x6018895")]
        [Address(RVA = "0x72C2E0", Offset = "0x72ACE0", VA = "0x18072C2E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018895 nativeRVA=0x72C2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Minimum__BackingField = value;
        }
    }

    [Token(Token = "0x17003D54")]
    public float Average
    {
        [Token(Token = "0x6018896")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018896 nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Average__BackingField;
        }
        [Token(Token = "0x6018897")]
        [Address(RVA = "0x72C2F0", Offset = "0x72ACF0", VA = "0x18072C2F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018897 nativeRVA=0x72C2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Average__BackingField = value;
        }
    }

    [Token(Token = "0x17003D55")]
    public float Maximum
    {
        [Token(Token = "0x6018898")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018898 nativeRVA=0x71BCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Maximum__BackingField;
        }
        [Token(Token = "0x6018899")]
        [Address(RVA = "0x194A660", Offset = "0x1949060", VA = "0x18194A660")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018899 nativeRVA=0x194A660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Maximum__BackingField = value;
        }
    }

    [Token(Token = "0x140004FC")]
    public event Action<float> OnPriceClick
    {
        [Token(Token = "0x6018892")]
        [Address(RVA = "0x194A420", Offset = "0x1948E20", VA = "0x18194A420")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018892 token=0x6018892 RVA=0x194A420"); }
        [Token(Token = "0x6018893")]
        [Address(RVA = "0x194A540", Offset = "0x1948F40", VA = "0x18194A540")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018893 token=0x6018893 RVA=0x194A540"); }
    }

    [Token(Token = "0x601889A")]
    [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
    public void Show(RagFair ragfair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601889A token=0x601889A RVA=0x722AA0");
    }

    [Token(Token = "0x601889B")]
    [Address(RVA = "0x194A670", Offset = "0x1949070", VA = "0x18194A670")]
    public void UpdatePrices(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601889B token=0x601889B RVA=0x194A670");
    }

    [Token(Token = "0x601889C")]
    [Address(RVA = "0x194A750", Offset = "0x1949150", VA = "0x18194A750")]
    private void PriceClickInvoke(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601889C token=0x601889C RVA=0x194A750");
    }

    [Token(Token = "0x601889D")]
    [Address(RVA = "0x194A770", Offset = "0x1949170", VA = "0x18194A770")]
    private static string FormatValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601889D token=0x601889D RVA=0x194A770");
    }

    [Token(Token = "0x601889E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ItemMarketPricesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601889E token=0x601889E RVA=0xBD6320");
    }

    [Token(Token = "0x601889F")]
    [Address(RVA = "0x194A8D0", Offset = "0x19492D0", VA = "0x18194A8D0")]
    [CompilerGenerated]
    private void _003CUpdatePrices_003Eb__22_0(ItemMarketPrices result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601889F token=0x601889F RVA=0x194A8D0");
    }

    [Token(Token = "0x60188A0")]
    [Address(RVA = "0x194AC10", Offset = "0x1949610", VA = "0x18194AC10")]
    [CompilerGenerated]
    private void _003CUpdatePrices_003Eb__22_1(string _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A0 token=0x60188A0 RVA=0x194AC10");
    }

    [Token(Token = "0x60188A1")]
    [Address(RVA = "0x194AC40", Offset = "0x1949640", VA = "0x18194AC40")]
    [CompilerGenerated]
    private void _003CUpdatePrices_003Eb__22_2(string _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A1 token=0x60188A1 RVA=0x194AC40");
    }

    [Token(Token = "0x60188A2")]
    [Address(RVA = "0x194AC70", Offset = "0x1949670", VA = "0x18194AC70")]
    [CompilerGenerated]
    private void _003CUpdatePrices_003Eb__22_3(string _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A2 token=0x60188A2 RVA=0x194AC70");
    }
}
