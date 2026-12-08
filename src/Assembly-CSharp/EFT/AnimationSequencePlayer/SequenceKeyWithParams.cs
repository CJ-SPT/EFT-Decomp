// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042E0")]
public abstract class SequenceKeyWithParams : SequenceParams
{
    [Token(Token = "0x4015928")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string Key__BackingField;

    [Token(Token = "0x17003F4E")]
    [JsonProperty("key")]
    public virtual string Key
    {
        [Token(Token = "0x60195A3")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195A3 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Key__BackingField;
        }
        [Token(Token = "0x60195A4")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195A4 token=0x60195A4 RVA=0x759C30"); }
    }

    [Token(Token = "0x60195A5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected SequenceKeyWithParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195A5 token=0x60195A5 RVA=0x6C2000");
    }
}
