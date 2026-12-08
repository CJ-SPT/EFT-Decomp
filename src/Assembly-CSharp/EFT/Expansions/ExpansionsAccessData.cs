// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Expansions;

[Token(Token = "0x200235D")]
public sealed class ExpansionsAccessData
{
    [Token(Token = "0x400CAE1")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public string AccessToken;

    [Token(Token = "0x400CAE2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ExpansionsPageUrl__BackingField;

    [Token(Token = "0x1700200C")]
    public string ExpansionsPageUrl
    {
        [Token(Token = "0x600E180")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E180 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExpansionsPageUrl__BackingField;
        }
        [Token(Token = "0x600E181")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E181 token=0x600E181 RVA=0x759C30"); }
    }

    [Token(Token = "0x600E182")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExpansionsAccessData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E182 token=0x600E182 RVA=0x6C2000");
    }
}
