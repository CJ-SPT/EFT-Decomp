// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042E3")]
public class SubtitleParams : SequenceParams
{
    [Token(Token = "0x401592D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string Key__BackingField;

    [Token(Token = "0x17003F53")]
    [JsonProperty("id")]
    public string Key
    {
        [Token(Token = "0x60195B0")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195B0 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Key__BackingField;
        }
        [Token(Token = "0x60195B1")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195B1 token=0x60195B1 RVA=0x759C30"); }
    }

    [Token(Token = "0x60195B2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SubtitleParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195B2 token=0x60195B2 RVA=0x6C2000");
    }
}
