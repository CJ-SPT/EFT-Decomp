// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042DF")]
[JsonObject(MemberSerialization.OptIn)]
public abstract class SequenceParams
{
    [Token(Token = "0x4015926")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Start__BackingField;

    [Token(Token = "0x4015927")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float End__BackingField;

    [Token(Token = "0x17003F4C")]
    [JsonProperty("start")]
    public float Start
    {
        [Token(Token = "0x601959E")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601959E nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Start__BackingField;
        }
        [Token(Token = "0x601959F")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601959F nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Start__BackingField = value;
        }
    }

    [Token(Token = "0x17003F4D")]
    [JsonProperty("end")]
    public float End
    {
        [Token(Token = "0x60195A0")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195A0 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.End__BackingField;
        }
        [Token(Token = "0x60195A1")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060195A1 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.End__BackingField = value;
        }
    }

    [Token(Token = "0x60195A2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected SequenceParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195A2 token=0x60195A2 RVA=0x6C2000");
    }
}
