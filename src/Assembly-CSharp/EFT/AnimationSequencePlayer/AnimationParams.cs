// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042E1")]
public sealed class AnimationParams : SequenceKeyWithParams
{
    [Token(Token = "0x4015929")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string Key__BackingField;

    [Token(Token = "0x401592A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float AnimSpeed__BackingField;

    [Token(Token = "0x17003F4F")]
    [JsonProperty("animationId")]
    public override string Key
    {
        [Token(Token = "0x60195A6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195A6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Key__BackingField;
        }
        [Token(Token = "0x60195A7")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195A7 token=0x60195A7 RVA=0x710A20"); }
    }

    [Token(Token = "0x17003F50")]
    [JsonProperty("speed")]
    public float AnimSpeed
    {
        [Token(Token = "0x60195A8")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195A8 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AnimSpeed__BackingField;
        }
        [Token(Token = "0x60195A9")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060195A9 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AnimSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x60195AA")]
    [Address(RVA = "0x1396CA0", Offset = "0x13956A0", VA = "0x181396CA0")]
    public AnimationParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195AA token=0x60195AA RVA=0x1396CA0");
    }
}
