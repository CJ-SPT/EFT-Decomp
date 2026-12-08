// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002504")]
public abstract class HideoutCustomizationOffer : IConditional
{
    [Serializable]
    [Token(Token = "0x2002505")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D0EA")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D0EB")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<Condition>> _003C_003E9__45_0;

        [Token(Token = "0x400D0EC")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<Condition>> _003C_003E9__46_0;

        [Token(Token = "0x400D0ED")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Condition, IEnumerable<Condition>> _003C_003E9__46_1;

        [Token(Token = "0x600E8CD")]
        [Address(RVA = "0xD01800", Offset = "0xD00200", VA = "0x180D01800")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8CD token=0x600E8CD RVA=0xD01800");
        }

        [Token(Token = "0x600E8CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8CE token=0x600E8CE RVA=0x6C2000");
        }

        [Token(Token = "0x600E8CF")]
        [Address(RVA = "0xD018A0", Offset = "0xD002A0", VA = "0x180D018A0")]
        internal IEnumerable<Condition> _003CGetCondition_003Eb__45_0(KeyValuePair<EQuestStatus, ConditionCollection> collection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8CF token=0x600E8CF RVA=0xD018A0");
        }

        [Token(Token = "0x600E8D0")]
        [Address(RVA = "0xD018E0", Offset = "0xD002E0", VA = "0x180D018E0")]
        internal IEnumerable<Condition> _003CGetVisibilityCondition_003Eb__46_0(KeyValuePair<EQuestStatus, ConditionCollection> collection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D0 token=0x600E8D0 RVA=0xD018E0");
        }

        [Token(Token = "0x600E8D1")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal IEnumerable<Condition> _003CGetVisibilityCondition_003Eb__46_1(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D1 token=0x600E8D1 RVA=0x76A280");
        }
    }

    [Token(Token = "0x2002506")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x400D0EE")]
        [FieldOffset(Offset = "0x10")]
        public MongoID conditionId;

        [Token(Token = "0x600E8D2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D2 token=0x600E8D2 RVA=0x6C2000");
        }

        [Token(Token = "0x600E8D3")]
        [Address(RVA = "0xD01920", Offset = "0xD00320", VA = "0x180D01920")]
        internal bool _003CGetCondition_003Eb__1(Condition cond)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D3 token=0x600E8D3 RVA=0xD01920");
        }
    }

    [Token(Token = "0x2002507")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x400D0EF")]
        [FieldOffset(Offset = "0x10")]
        public MongoID conditionId;

        [Token(Token = "0x600E8D4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D4 token=0x600E8D4 RVA=0x6C2000");
        }

        [Token(Token = "0x600E8D5")]
        [Address(RVA = "0xD01A10", Offset = "0xD00410", VA = "0x180D01A10")]
        internal bool _003CGetVisibilityCondition_003Eb__2(Condition cond)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D5 token=0x600E8D5 RVA=0xD01A10");
        }
    }

    [Token(Token = "0x400D0DE")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("type")]
    public EHideoutCustomizationType Type;

    [Token(Token = "0x400D0DF")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("systemName")]
    public string SystemName;

    [Token(Token = "0x400D0E0")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("conditions")]
    private ConditionCollection _conditionCollection;

    [Token(Token = "0x400D0E1")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x400D0E2")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private ConditionsDict Conditions__BackingField;

    [Token(Token = "0x400D0E3")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ConditionCounterManager ConditionCountersManager__BackingField;

    [Token(Token = "0x400D0E4")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Dictionary<Condition, ConditionProgressChecker> ProgressCheckers__BackingField;

    [Token(Token = "0x400D0E5")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly CompletedConditionsCollection CompletedConditions__BackingField;

    [Token(Token = "0x400D0E6")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private EQuestStatus QuestStatus__BackingField;

    [Token(Token = "0x400D0E7")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly EQuestStatus[] CurrentStatusTransitions__BackingField;

    [Token(Token = "0x400D0E8")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly ETaskPlayerSide PlayerSide__BackingField;

    [Token(Token = "0x400D0E9")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private readonly bool InstantComplete__BackingField;

    [Token(Token = "0x1700219B")]
    [JsonProperty("id")]
    public string Id
    {
        [Token(Token = "0x600E8B3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8B3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x600E8B4")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8B4 token=0x600E8B4 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700219C")]
    public ConditionsDict Conditions
    {
        [Token(Token = "0x600E8B5")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8B5 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
        [Token(Token = "0x600E8B6")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8B6 token=0x600E8B6 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700219D")]
    public ConditionCounterManager ConditionCountersManager
    {
        [Token(Token = "0x600E8B7")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8B7 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConditionCountersManager__BackingField;
        }
    }

    [Token(Token = "0x1700219E")]
    public Dictionary<Condition, ConditionProgressChecker> ProgressCheckers
    {
        [Token(Token = "0x600E8B8")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8B8 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProgressCheckers__BackingField;
        }
        [Token(Token = "0x600E8B9")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8B9 token=0x600E8B9 RVA=0x7397B0"); }
    }

    [Token(Token = "0x1700219F")]
    public CompletedConditionsCollection CompletedConditions
    {
        [Token(Token = "0x600E8BA")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8BA nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompletedConditions__BackingField;
        }
    }

    [Token(Token = "0x170021A0")]
    public EQuestStatus QuestStatus
    {
        [Token(Token = "0x600E8BB")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8BB nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestStatus__BackingField;
        }
        [Token(Token = "0x600E8BC")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E8BC nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.QuestStatus__BackingField = value;
        }
    }

    [Token(Token = "0x170021A1")]
    public EQuestStatus[] CurrentStatusTransitions
    {
        [Token(Token = "0x600E8BD")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8BD nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentStatusTransitions__BackingField;
        }
    }

    [Token(Token = "0x170021A2")]
    public ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x600E8BE")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8BE nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerSide__BackingField;
        }
    }

    [Token(Token = "0x170021A3")]
    public bool InstantComplete
    {
        [Token(Token = "0x600E8BF")]
        [Address(RVA = "0xD004F0", Offset = "0xCFEEF0", VA = "0x180D004F0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8BF nativeRVA=0xD004F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InstantComplete__BackingField;
        }
    }

    [Token(Token = "0x170021A4")]
    [JsonIgnore]
    public string Title
    {
        [Token(Token = "0x600E8C1")]
        [Address(RVA = "0xD00510", Offset = "0xCFEF10", VA = "0x180D00510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C1 token=0x600E8C1 RVA=0xD00510"); }
    }

    [Token(Token = "0x170021A5")]
    [JsonIgnore]
    public string Description
    {
        [Token(Token = "0x600E8C2")]
        [Address(RVA = "0xD005C0", Offset = "0xCFEFC0", VA = "0x180D005C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C2 token=0x600E8C2 RVA=0xD005C0"); }
    }

    [Token(Token = "0x600E8C0")]
    [Address(RVA = "0xD00500", Offset = "0xCFEF00", VA = "0x180D00500", Slot = "13")]
    public bool IsDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C0 token=0x600E8C0 RVA=0xD00500");
    }

    [Token(Token = "0x600E8C3")]
    [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30", Slot = "14")]
    public void SetStatus(EQuestStatus status, bool notify, bool fromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C3 token=0x600E8C3 RVA=0x8F0E30");
    }

    [Token(Token = "0x600E8C4")]
    [Address(RVA = "0xD00670", Offset = "0xCFF070", VA = "0x180D00670", Slot = "15")]
    public void CheckForStatusChange(bool fromServer, bool canFail, bool notify = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C4 token=0x600E8C4 RVA=0xD00670");
    }

    [Token(Token = "0x600E8C5")]
    [Address(RVA = "0xD006C0", Offset = "0xCFF0C0", VA = "0x180D006C0")]
    protected void UpdateCompletedConditions(EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C5 token=0x600E8C5 RVA=0xD006C0");
    }

    [Token(Token = "0x600E8C6")]
    [Address(RVA = "0xD009D0", Offset = "0xCFF3D0", VA = "0x180D009D0", Slot = "20")]
    public bool IsConditionDone(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C6 token=0x600E8C6 RVA=0xD009D0");
    }

    [Token(Token = "0x600E8C7")]
    [Address(RVA = "0xD00A40", Offset = "0xCFF440", VA = "0x180D00A40", Slot = "16")]
    public bool CheckVisibilityStatus(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C7 token=0x600E8C7 RVA=0xD00A40");
    }

    [Token(Token = "0x600E8C8")]
    [Address(RVA = "0xD00A80", Offset = "0xCFF480", VA = "0x180D00A80", Slot = "17")]
    public void DisconnectConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C8 token=0x600E8C8 RVA=0xD00A80");
    }

    [Token(Token = "0x600E8C9")]
    [Address(RVA = "0xD00E10", Offset = "0xCFF810", VA = "0x180D00E10", Slot = "18")]
    public Condition GetCondition(MongoID conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8C9 token=0x600E8C9 RVA=0xD00E10");
    }

    [Token(Token = "0x600E8CA")]
    [Address(RVA = "0xD010A0", Offset = "0xCFFAA0", VA = "0x180D010A0", Slot = "19")]
    [CanBeNull]
    public Condition GetVisibilityCondition(MongoID conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8CA token=0x600E8CA RVA=0xD010A0");
    }

    [Token(Token = "0x600E8CB")]
    [Address(RVA = "0xD01460", Offset = "0xCFFE60", VA = "0x180D01460")]
    [OnDeserialized]
    private void OnDeserializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8CB token=0x600E8CB RVA=0xD01460");
    }

    [Token(Token = "0x600E8CC")]
    [Address(RVA = "0xD016A0", Offset = "0xD000A0", VA = "0x180D016A0")]
    protected HideoutCustomizationOffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8CC token=0x600E8CC RVA=0xD016A0");
    }
}
