// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Utilities;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x200175A")]
public class ServiceRequirements
{
    [Token(Token = "0x4008B9D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private GlobalsArray<string> CompletedQuests__BackingField;

    [Token(Token = "0x4008B9E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private GlobalsDictionary<float> Standings__BackingField;

    [Token(Token = "0x4008B9F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ESideType SideType__BackingField;

    [Token(Token = "0x170016FE")]
    [JsonProperty("CompletedQuests")]
    public GlobalsArray<string> CompletedQuests
    {
        [Token(Token = "0x6009828")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009828 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompletedQuests__BackingField;
        }
        [Token(Token = "0x6009829")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009829 token=0x6009829 RVA=0x700780"); }
    }

    [Token(Token = "0x170016FF")]
    [JsonProperty("Standings")]
    public GlobalsDictionary<float> Standings
    {
        [Token(Token = "0x600982A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600982A nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Standings__BackingField;
        }
        [Token(Token = "0x600982B")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600982B token=0x600982B RVA=0x759C30"); }
    }

    [Token(Token = "0x17001700")]
    [JsonProperty("Side")]
    public ESideType SideType
    {
        [Token(Token = "0x600982C")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600982C nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SideType__BackingField;
        }
        [Token(Token = "0x600982D")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600982D nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SideType__BackingField = value;
        }
    }

    [Token(Token = "0x600982E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ServiceRequirements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600982E token=0x600982E RVA=0x6C2000");
    }
}
