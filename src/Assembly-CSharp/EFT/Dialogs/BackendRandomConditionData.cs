// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D0")]
public sealed class BackendRandomConditionData
{
    [Token(Token = "0x40109D4")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private uint Weight__BackingField;

    [Token(Token = "0x17003317")]
    [JsonProperty("weight")]
    public uint Weight
    {
        [Token(Token = "0x6013A66")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A66 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Weight__BackingField;
        }
        [Token(Token = "0x6013A67")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A67 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Weight__BackingField = value;
        }
    }

    [Token(Token = "0x6013A68")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendRandomConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A68 token=0x6013A68 RVA=0x6C2000");
    }
}
