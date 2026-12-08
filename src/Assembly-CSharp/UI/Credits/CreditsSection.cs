// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace UI.Credits;

[Token(Token = "0x2000FF8")]
public sealed class CreditsSection
{
    [Token(Token = "0x4006364")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Name__BackingField;

    [Token(Token = "0x4006365")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private List<CreditsEntry> Entries__BackingField;

    [Token(Token = "0x17001069")]
    public string Name
    {
        [Token(Token = "0x6006B4D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006B4D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
        [Token(Token = "0x6006B4E")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B4E token=0x6006B4E RVA=0x700780"); }
    }

    [Token(Token = "0x1700106A")]
    public List<CreditsEntry> Entries
    {
        [Token(Token = "0x6006B4F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006B4F nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Entries__BackingField;
        }
        [Token(Token = "0x6006B50")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B50 token=0x6006B50 RVA=0x759C30"); }
    }

    [Token(Token = "0x6006B51")]
    [Address(RVA = "0x2147370", Offset = "0x2145D70", VA = "0x182147370")]
    public CreditsSection(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B51 token=0x6006B51 RVA=0x2147370");
    }
}
