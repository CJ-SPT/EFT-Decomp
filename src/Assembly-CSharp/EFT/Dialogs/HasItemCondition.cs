// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200342A")]
public sealed class HasItemCondition : DialogCondition
{
    [Token(Token = "0x4010AEA")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string QuestId__BackingField;

    [Token(Token = "0x4010AEB")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private MongoID? ConditionId__BackingField;

    [Token(Token = "0x4010AEC")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool PartialHandover__BackingField;

    [Token(Token = "0x170033C9")]
    [JsonProperty("questId")]
    public string QuestId
    {
        [Token(Token = "0x6013C83")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C83 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestId__BackingField;
        }
        [Token(Token = "0x6013C84")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C84 token=0x6013C84 RVA=0x700780"); }
    }

    [Token(Token = "0x170033CA")]
    [JsonProperty("conditionId")]
    public MongoID? ConditionId
    {
        [Token(Token = "0x6013C85")]
        [Address(RVA = "0x129BD10", Offset = "0x129A710", VA = "0x18129BD10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C85 token=0x6013C85 RVA=0x129BD10"); }
        [Token(Token = "0x6013C86")]
        [Address(RVA = "0x129BD30", Offset = "0x129A730", VA = "0x18129BD30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C86 token=0x6013C86 RVA=0x129BD30"); }
    }

    [Token(Token = "0x170033CB")]
    [JsonProperty("partial")]
    public bool PartialHandover
    {
        [Token(Token = "0x6013C87")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C87 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PartialHandover__BackingField;
        }
        [Token(Token = "0x6013C88")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C88 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PartialHandover__BackingField = value;
        }
    }

    [Token(Token = "0x170033CC")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C89")]
        [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C89 token=0x6013C89 RVA=0xDBA9E0"); }
    }

    [Token(Token = "0x6013C81")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HasItemCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C81 token=0x6013C81 RVA=0x6C2000");
    }

    [Token(Token = "0x6013C82")]
    [Address(RVA = "0x129BC40", Offset = "0x129A640", VA = "0x18129BC40")]
    public HasItemCondition(string questId, MongoID? conditionId, bool partialHandover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C82 token=0x6013C82 RVA=0x129BC40");
    }

    [Token(Token = "0x6013C8A")]
    [Address(RVA = "0x129BD90", Offset = "0x129A790", VA = "0x18129BD90", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C8A token=0x6013C8A RVA=0x129BD90");
    }
}
