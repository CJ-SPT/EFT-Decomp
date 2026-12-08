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
[Token(Token = "0x2002593")]
public class QteData
{
    [Token(Token = "0x2002594")]
    public enum EQteActivityType
    {
        [Token(Token = "0x400D39B")]
        Gym,
    }

    [Token(Token = "0x2002595")]
    public enum EQteEffectType
    {
        [Token(Token = "0x400D39D")]
        FinishEffect,

        [Token(Token = "0x400D39E")]
        SingleSuccessEffect,

        [Token(Token = "0x400D39F")]
        SingleFailEffect,
    }

    [Token(Token = "0x400D393")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x400D394")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EQteActivityType Type__BackingField;

    [Token(Token = "0x400D395")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private EAreaType AreaType__BackingField;

    [Token(Token = "0x400D396")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int AreaLevel__BackingField;

    [Token(Token = "0x400D397")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private QuickTimeEvent[] QuickTimeEvents__BackingField;

    [Token(Token = "0x400D398")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Requirement[] Requirements__BackingField;

    [Token(Token = "0x400D399")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Dictionary<EQteEffectType, QteResult> Results__BackingField;

    [Token(Token = "0x1700222C")]
    [JsonProperty("Id")]
    public string Id
    {
        [Token(Token = "0x600EC7E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC7E nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x600EC7F")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC7F token=0x600EC7F RVA=0x700780"); }
    }

    [Token(Token = "0x1700222D")]
    [JsonProperty("Type")]
    public EQteActivityType Type
    {
        [Token(Token = "0x600EC80")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC80 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x600EC81")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC81 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x1700222E")]
    [JsonProperty("Area")]
    public EAreaType AreaType
    {
        [Token(Token = "0x600EC82")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC82 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaType__BackingField;
        }
        [Token(Token = "0x600EC83")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC83 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AreaType__BackingField = value;
        }
    }

    [Token(Token = "0x1700222F")]
    [JsonProperty("AreaLevel")]
    public int AreaLevel
    {
        [Token(Token = "0x600EC84")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC84 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaLevel__BackingField;
        }
        [Token(Token = "0x600EC85")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC85 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AreaLevel__BackingField = value;
        }
    }

    [Token(Token = "0x17002230")]
    [JsonProperty("QuickTimeEvents")]
    public QuickTimeEvent[] QuickTimeEvents
    {
        [Token(Token = "0x600EC86")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC86 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuickTimeEvents__BackingField;
        }
        [Token(Token = "0x600EC87")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC87 token=0x600EC87 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002231")]
    [JsonProperty("Requirements")]
    public Requirement[] Requirements
    {
        [Token(Token = "0x600EC88")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC88 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Requirements__BackingField;
        }
        [Token(Token = "0x600EC89")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC89 token=0x600EC89 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17002232")]
    [JsonProperty("Results")]
    public Dictionary<EQteEffectType, QteResult> Results
    {
        [Token(Token = "0x600EC8A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC8A nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Results__BackingField;
        }
        [Token(Token = "0x600EC8B")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC8B token=0x600EC8B RVA=0x72C160"); }
    }

    [Token(Token = "0x600EC8C")]
    [Address(RVA = "0xD4A0C0", Offset = "0xD48AC0", VA = "0x180D4A0C0")]
    public void Update(QteData backendData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC8C token=0x600EC8C RVA=0xD4A0C0");
    }

    [Token(Token = "0x600EC8D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QteData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC8D token=0x600EC8D RVA=0x6C2000");
    }
}
