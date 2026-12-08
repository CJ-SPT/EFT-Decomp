// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042E2")]
public sealed class LipSyncParams : SequenceKeyWithParams
{
    [Token(Token = "0x401592B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string Key__BackingField;

    [Token(Token = "0x401592C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float Volume__BackingField;

    [Token(Token = "0x17003F51")]
    [JsonProperty("lipSyncId")]
    public override string Key
    {
        [Token(Token = "0x60195AB")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195AB nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Key__BackingField;
        }
        [Token(Token = "0x60195AC")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195AC token=0x60195AC RVA=0x710A20"); }
    }

    [Token(Token = "0x17003F52")]
    [JsonProperty("volume")]
    public float Volume
    {
        [Token(Token = "0x60195AD")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060195AD nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Volume__BackingField;
        }
        [Token(Token = "0x60195AE")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060195AE nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Volume__BackingField = value;
        }
    }

    [Token(Token = "0x60195AF")]
    [Address(RVA = "0x1997F80", Offset = "0x1996980", VA = "0x181997F80")]
    public LipSyncParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195AF token=0x60195AF RVA=0x1997F80");
    }
}
