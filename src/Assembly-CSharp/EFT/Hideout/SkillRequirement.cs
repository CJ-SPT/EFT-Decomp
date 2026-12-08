// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200266D")]
public sealed class SkillRequirement : Requirement
{
    [Token(Token = "0x400D755")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("skillName")]
    public string SkillName;

    [Token(Token = "0x400D756")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("skillLevel")]
    public int SkillLevel;

    [Token(Token = "0x400D757")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private FakeSkill FakeSkill__BackingField;

    [Token(Token = "0x400D758")]
    [FieldOffset(Offset = "0x50")]
    private SkillManager _skillManager;

    [Token(Token = "0x400D759")]
    [FieldOffset(Offset = "0x58")]
    private Skill _realSkill;

    [Token(Token = "0x170022F5")]
    [JsonIgnore]
    public FakeSkill FakeSkill
    {
        [Token(Token = "0x600F0D4")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0D4 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FakeSkill__BackingField;
        }
        [Token(Token = "0x600F0D5")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D5 token=0x600F0D5 RVA=0x718790"); }
    }

    [Token(Token = "0x170022F6")]
    private ESkillId SkillId
    {
        [Token(Token = "0x600F0D6")]
        [Address(RVA = "0xDBED80", Offset = "0xDBD780", VA = "0x180DBED80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D6 token=0x600F0D6 RVA=0xDBED80"); }
    }

    [Token(Token = "0x170022F7")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0D7")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D7 token=0x600F0D7 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x600F0D8")]
    [Address(RVA = "0xDBEDE0", Offset = "0xDBD7E0", VA = "0x180DBEDE0")]
    public void Test(SkillManager value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D8 token=0x600F0D8 RVA=0xDBEDE0");
    }

    [Token(Token = "0x600F0D9")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public SkillRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D9 token=0x600F0D9 RVA=0xDBE1E0");
    }
}
