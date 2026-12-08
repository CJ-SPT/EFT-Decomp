// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041A3")]
[Obfuscation(Exclude = true)]
public sealed class ConditionCounterCreator : Condition
{
    [Token(Token = "0x20041A4")]
    private sealed class ConditionCounterTemplate
    {
        [Token(Token = "0x40154D1")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("conditions")]
        public ConditionCollection Conditions;

        [Token(Token = "0x6019023")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ConditionCounterTemplate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019023 token=0x6019023 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40154C8")]
    [FieldOffset(Offset = "0xE0")]
    [JsonProperty("counter")]
    private ConditionCounterTemplate _templateConditions;

    [Token(Token = "0x40154C9")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private ConditionCollection Conditions__BackingField;

    [Token(Token = "0x40154CA")]
    [FieldOffset(Offset = "0xF0")]
    public QuestTemplate.EQuestType type;

    [Token(Token = "0x40154CB")]
    [FieldOffset(Offset = "0xF4")]
    public bool doNotResetIfCounterCompleted;

    [Token(Token = "0x40154CC")]
    [FieldOffset(Offset = "0xF5")]
    public bool isResetOnConditionFailed;

    [Token(Token = "0x40154CD")]
    [FieldOffset(Offset = "0xF6")]
    public bool isNotGroupProgress;

    [Token(Token = "0x40154CE")]
    private const string RESET_ON_CONDITION_FAILED_KEY = "{resetOnConditionFailed{0}}";

    [Token(Token = "0x40154CF")]
    private const string RESET_ON_SESSION_END_KEY = "{resetOnSessionEnd}";

    [Token(Token = "0x40154D0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Type, string> _localizationTypes;

    [Token(Token = "0x17003E73")]
    [JsonIgnore]
    public ConditionCollection Conditions
    {
        [Token(Token = "0x601901A")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601901A nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
        [Token(Token = "0x601901B")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601901B token=0x601901B RVA=0x722ED0"); }
    }

    [Token(Token = "0x17003E74")]
    public override string FormattedDescription
    {
        [Token(Token = "0x601901E")]
        [Address(RVA = "0x19D66B0", Offset = "0x19D50B0", VA = "0x1819D66B0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601901E token=0x601901E RVA=0x19D66B0"); }
    }

    [Token(Token = "0x601901C")]
    [Address(RVA = "0x19D65A0", Offset = "0x19D4FA0", VA = "0x1819D65A0")]
    [OnDeserialized]
    internal void OnDeserializedMethod(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601901C token=0x601901C RVA=0x19D65A0");
    }

    [Token(Token = "0x601901D")]
    [Address(RVA = "0x19D6610", Offset = "0x19D5010", VA = "0x1819D6610", Slot = "15")]
    protected override List<object> IdentityFields()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601901D token=0x601901D RVA=0x19D6610");
    }

    [Token(Token = "0x601901F")]
    [Address(RVA = "0x19D66D0", Offset = "0x19D50D0", VA = "0x1819D66D0")]
    private string LocalizeDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601901F token=0x601901F RVA=0x19D66D0");
    }

    [Token(Token = "0x6019020")]
    [Address(RVA = "0x19D6EC0", Offset = "0x19D58C0", VA = "0x1819D6EC0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019020 token=0x6019020 RVA=0x19D6EC0");
    }

    [Token(Token = "0x6019021")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionCounterCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019021 token=0x6019021 RVA=0x19D0F40");
    }

    [Token(Token = "0x6019022")]
    [Address(RVA = "0x19D6F50", Offset = "0x19D5950", VA = "0x1819D6F50")]
    static ConditionCounterCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019022 token=0x6019022 RVA=0x19D6F50");
    }
}
