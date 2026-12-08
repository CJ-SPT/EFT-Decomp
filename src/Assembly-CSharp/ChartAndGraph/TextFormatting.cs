// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
[Token(Token = "0x200169B")]
public class TextFormatting : IInternalSettings
{
    [Token(Token = "0x4008761")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string prefix;

    [Token(Token = "0x4008762")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private string suffix;

    [Token(Token = "0x4008763")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EventHandler m_OnDataUpdate;

    [Token(Token = "0x4008764")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private EventHandler m_OnDataChanged;

    [Token(Token = "0x1700159D")]
    public string Suffix
    {
        [Token(Token = "0x60092B5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060092B5 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.suffix;
        }
        [Token(Token = "0x60092B6")]
        [Address(RVA = "0x24CF2A0", Offset = "0x24CDCA0", VA = "0x1824CF2A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092B6 token=0x60092B6 RVA=0x24CF2A0"); }
    }

    [Token(Token = "0x1700159E")]
    public string Prefix
    {
        [Token(Token = "0x60092B7")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060092B7 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.prefix;
        }
        [Token(Token = "0x60092B8")]
        [Address(RVA = "0x24CF310", Offset = "0x24CDD10", VA = "0x1824CF310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092B8 token=0x60092B8 RVA=0x24CF310"); }
    }

    [Token(Token = "0x14000184")]
    private event EventHandler OnDataUpdate
    {
        [Token(Token = "0x60092B9")]
        [Address(RVA = "0x24CF380", Offset = "0x24CDD80", VA = "0x1824CF380")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092B9 token=0x60092B9 RVA=0x24CF380"); }
        [Token(Token = "0x60092BA")]
        [Address(RVA = "0x24CF470", Offset = "0x24CDE70", VA = "0x1824CF470")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092BA token=0x60092BA RVA=0x24CF470"); }
    }

    [Token(Token = "0x14000185")]
    private event EventHandler OnDataChanged
    {
        [Token(Token = "0x60092BB")]
        [Address(RVA = "0x24CF560", Offset = "0x24CDF60", VA = "0x1824CF560")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092BB token=0x60092BB RVA=0x24CF560"); }
        [Token(Token = "0x60092BC")]
        [Address(RVA = "0x24CF650", Offset = "0x24CE050", VA = "0x1824CF650")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092BC token=0x60092BC RVA=0x24CF650"); }
    }

    [Token(Token = "0x14000186")]
    private event EventHandler ChartAndGraph_002EIInternalSettings_002EInternalOnDataUpdate
    {
        [Token(Token = "0x60092BF")]
        [Address(RVA = "0x24CF380", Offset = "0x24CDD80", VA = "0x1824CF380", Slot = "4")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092BF token=0x60092BF RVA=0x24CF380"); }
        [Token(Token = "0x60092C0")]
        [Address(RVA = "0x24CF470", Offset = "0x24CDE70", VA = "0x1824CF470", Slot = "5")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C0 token=0x60092C0 RVA=0x24CF470"); }
    }

    [Token(Token = "0x14000187")]
    private event EventHandler ChartAndGraph_002EIInternalSettings_002EInternalOnDataChanged
    {
        [Token(Token = "0x60092C1")]
        [Address(RVA = "0x24CF560", Offset = "0x24CDF60", VA = "0x1824CF560", Slot = "6")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C1 token=0x60092C1 RVA=0x24CF560"); }
        [Token(Token = "0x60092C2")]
        [Address(RVA = "0x24CF650", Offset = "0x24CE050", VA = "0x1824CF650", Slot = "7")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C2 token=0x60092C2 RVA=0x24CF650"); }
    }

    [Token(Token = "0x60092BD")]
    [Address(RVA = "0x24CF740", Offset = "0x24CE140", VA = "0x1824CF740", Slot = "8")]
    protected virtual void RaiseOnChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092BD token=0x60092BD RVA=0x24CF740");
    }

    [Token(Token = "0x60092BE")]
    [Address(RVA = "0x24CF7C0", Offset = "0x24CE1C0", VA = "0x1824CF7C0", Slot = "9")]
    protected virtual void RaiseOnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092BE token=0x60092BE RVA=0x24CF7C0");
    }

    [Token(Token = "0x60092C3")]
    [Address(RVA = "0x24CF840", Offset = "0x24CE240", VA = "0x1824CF840")]
    private static string FormatKeywords(string str, string category, string group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C3 token=0x60092C3 RVA=0x24CF840");
    }

    [Token(Token = "0x60092C4")]
    [Address(RVA = "0x24CF960", Offset = "0x24CE360", VA = "0x1824CF960")]
    private static void FormatKeywords(StringBuilder builder, string category, string group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C4 token=0x60092C4 RVA=0x24CF960");
    }

    [Token(Token = "0x60092C5")]
    [Address(RVA = "0x24CFA70", Offset = "0x24CE470", VA = "0x1824CFA70")]
    private static string ValidString(string str)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C5 token=0x60092C5 RVA=0x24CFA70");
    }

    [Token(Token = "0x60092C6")]
    [Address(RVA = "0x24CFAC0", Offset = "0x24CE4C0", VA = "0x1824CFAC0")]
    public void Format(StringBuilder builder, string data, string category, string group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C6 token=0x60092C6 RVA=0x24CFAC0");
    }

    [Token(Token = "0x60092C7")]
    [Address(RVA = "0x24CFC80", Offset = "0x24CE680", VA = "0x1824CFC80")]
    public string Format(string data, string category, string group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C7 token=0x60092C7 RVA=0x24CFC80");
    }

    [Token(Token = "0x60092C8")]
    [Address(RVA = "0x24CFE40", Offset = "0x24CE840", VA = "0x1824CFE40")]
    public TextFormatting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092C8 token=0x60092C8 RVA=0x24CFE40");
    }
}
