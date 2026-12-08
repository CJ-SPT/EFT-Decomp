// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002669")]
public sealed class AreaRequirement : Requirement
{
    [Token(Token = "0x400D747")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("areaType")]
    public EAreaType AreaType;

    [Token(Token = "0x400D748")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("requiredLevel")]
    public int RequiredLevel;

    [Token(Token = "0x400D749")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private AreaData AreaData__BackingField;

    [Token(Token = "0x170022E5")]
    [JsonIgnore]
    public AreaData AreaData
    {
        [Token(Token = "0x600F0B3")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0B3 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaData__BackingField;
        }
        [Token(Token = "0x600F0B4")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0B4 token=0x600F0B4 RVA=0x7397B0"); }
    }

    [Token(Token = "0x170022E6")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0B5")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0B5 token=0x600F0B5 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600F0B6")]
    [Address(RVA = "0xDBE1F0", Offset = "0xDBCBF0", VA = "0x180DBE1F0")]
    public void Test(Dictionary<EAreaType, AreaData> areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0B6 token=0x600F0B6 RVA=0xDBE1F0");
    }

    [Token(Token = "0x600F0B7")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public AreaRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0B7 token=0x600F0B7 RVA=0xDBE1E0");
    }
}
