// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x2004269")]
public class QuestTemplate
{
    [Token(Token = "0x200426A")]
    public enum EQuestType
    {
        [Token(Token = "0x4015786")]
        [JsonEnumName("PickUp")]
        PickUp,

        [Token(Token = "0x4015787")]
        [JsonEnumName("Elimination")]
        Elimination,

        [Token(Token = "0x4015788")]
        [JsonEnumName("Discover")]
        Discover,

        [Token(Token = "0x4015789")]
        [JsonEnumName("Completion")]
        Completion,

        [Token(Token = "0x401578A")]
        [JsonEnumName("Exploration")]
        Exploration,

        [Token(Token = "0x401578B")]
        [JsonEnumName("Levelling")]
        Levelling,

        [Token(Token = "0x401578C")]
        [JsonEnumName("Experience")]
        Experience,

        [Token(Token = "0x401578D")]
        [JsonEnumName("Standing")]
        Standing,

        [Token(Token = "0x401578E")]
        [JsonEnumName("Loyalty")]
        Loyalty,

        [Token(Token = "0x401578F")]
        [JsonEnumName("Merchant")]
        Merchant,

        [Token(Token = "0x4015790")]
        [JsonEnumName("Skill")]
        Skill,

        [Token(Token = "0x4015791")]
        [JsonEnumName("Multi")]
        Multi,

        [Token(Token = "0x4015792")]
        [JsonEnumName("WeaponAssembly")]
        WeaponAssembly,

        [Token(Token = "0x4015793")]
        [JsonEnumName("ArenaWinMatch")]
        ArenaWinMatch,

        [Token(Token = "0x4015794")]
        [JsonEnumName("ArenaWinRound")]
        ArenaWinRound,
    }

    [Token(Token = "0x200426B")]
    public enum EStatQuestType
    {
        [Token(Token = "0x4015796")]
        BringItemToTrader,

        [Token(Token = "0x4015797")]
        Eliminate,

        [Token(Token = "0x4015798")]
        SurviveOnLocation,

        [Token(Token = "0x4015799")]
        PickUp,

        [Token(Token = "0x401579A")]
        ArenaWinMatch,
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200426C")]
    [CompilerGenerated]
    private struct _003CLoadIconSprite_003Ed__143 : IAsyncStateMachine
    {
        [Token(Token = "0x401579B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401579C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401579D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestTemplate _003C_003E4__this;

        [Token(Token = "0x401579E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader session;

        [Token(Token = "0x401579F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task<Sprite> _003CloadIconTask_003E5__2;

        [Token(Token = "0x40157A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x60193D6")]
        [Address(RVA = "0x1A09490", Offset = "0x1A07E90", VA = "0x181A09490", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D6 token=0x60193D6 RVA=0x1A09490");
        }

        [Token(Token = "0x60193D7")]
        [Address(RVA = "0x1A09B70", Offset = "0x1A08570", VA = "0x181A09B70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D7 token=0x60193D7 RVA=0x1A09B70");
        }
    }

    [Token(Token = "0x401575C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x401575D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string LocationId__BackingField;

    [Token(Token = "0x401575E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int Level__BackingField;

    [Token(Token = "0x401575F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool Restartable__BackingField;

    [Token(Token = "0x4015760")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string TraderId__BackingField;

    [Token(Token = "0x4015761")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private string Image__BackingField;

    [Token(Token = "0x4015762")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private string IconURL__BackingField;

    [Token(Token = "0x4015763")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private EQuestType QuestType__BackingField;

    [Token(Token = "0x4015764")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private string TemplateId__BackingField;

    [Token(Token = "0x4015765")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private EQuestStatus AppearStatus__BackingField;

    [Token(Token = "0x4015766")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private bool KeyQuest__BackingField;

    [Token(Token = "0x4015767")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards__BackingField;

    [Token(Token = "0x4015768")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private IReadOnlyList<QuestReward> RewardsInfo__BackingField;

    [Token(Token = "0x4015769")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private ConditionsDict Conditions__BackingField;

    [Token(Token = "0x401576A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private bool CanShowNotificationsInGame__BackingField;

    [Token(Token = "0x401576B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
    [CompilerGenerated]
    private bool InstantComplete__BackingField;

    [Token(Token = "0x401576C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private EPlayerGroup PlayerGroup__BackingField;

    [Token(Token = "0x401576D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private ETierAccessoryType Tier__BackingField;

    [Token(Token = "0x401576E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private bool ServerOnly__BackingField;

    [Token(Token = "0x401576F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [JsonProperty("dialogueId")]
    public MongoID? DialogId;

    [Token(Token = "0x4015770")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private DialogInvitationMessageSettings DialogInvitationMessageSettings__BackingField;

    [Token(Token = "0x4015771")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private bool InBufferZoneOnly__BackingField;

    [Token(Token = "0x4015772")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    [CompilerGenerated]
    private bool IsInvisible__BackingField;

    [Token(Token = "0x4015773")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Dictionary<string, Dictionary<string, string>> Localization__BackingField;

    [Token(Token = "0x4015774")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Sprite Sprite__BackingField;

    [Token(Token = "0x4015775")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Sprite IconSprite__BackingField;

    [Token(Token = "0x4015776")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Sprite Icon__BackingField;

    [Token(Token = "0x4015777")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [JsonProperty("name")]
    public string _questName;

    [Token(Token = "0x4015778")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [JsonProperty("successMessageText")]
    public string QuestSuccessMessageKey;

    [Token(Token = "0x4015779")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [JsonProperty("changeQuestMessageText")]
    public string _changeQuestMessageText;

    [Token(Token = "0x401577A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [JsonProperty("description")]
    public string _description;

    [Token(Token = "0x401577B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [JsonProperty("acceptPlayerMessage")]
    public string AcceptPlayerMessageKey;

    [Token(Token = "0x401577C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [JsonProperty("declinePlayerMessage")]
    public string DeclinePlayerMessageKey;

    [Token(Token = "0x401577D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [JsonProperty("completePlayerMessage")]
    public string CompletePlayerMessageKey;

    [Token(Token = "0x401577E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [JsonProperty("acceptanceAndFinishingSource")]
    public EProfileType acceptanceAndFinishingSource;

    [Token(Token = "0x401577F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
    [JsonProperty("progressSource")]
    public EProfileType progressSource;

    [Token(Token = "0x4015780")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [JsonProperty("rankingModes")]
    public string[] rankingModes;

    [Token(Token = "0x4015781")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [JsonProperty("gameModes")]
    public string[] gameModes;

    [Token(Token = "0x4015782")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [JsonProperty("arenaLocations")]
    public string[] arenaLocationIds;

    [Token(Token = "0x4015783")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private bool IsMainQuest__BackingField;

    [Token(Token = "0x4015784")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Dictionary<EQuestStatus, MongoID?> Notes__BackingField;

    [Token(Token = "0x17003EF3")]
    [JsonProperty("_id")]
    public string Id
    {
        [Token(Token = "0x6019394")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019394 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x6019395")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019395 token=0x6019395 RVA=0x700780"); }
    }

    [Token(Token = "0x17003EF4")]
    [JsonProperty("location")]
    public string LocationId
    {
        [Token(Token = "0x6019396")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019396 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LocationId__BackingField;
        }
        [Token(Token = "0x6019397")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019397 token=0x6019397 RVA=0x759C30"); }
    }

    [Token(Token = "0x17003EF5")]
    [JsonProperty("min_level")]
    public int Level
    {
        [Token(Token = "0x6019398")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019398 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Level__BackingField;
        }
        [Token(Token = "0x6019399")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019399 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Level__BackingField = value;
        }
    }

    [Token(Token = "0x17003EF6")]
    [JsonProperty("restartable")]
    public bool Restartable
    {
        [Token(Token = "0x601939A")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601939A nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Restartable__BackingField;
        }
        [Token(Token = "0x601939B")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601939B nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Restartable__BackingField = value;
        }
    }

    [Token(Token = "0x17003EF7")]
    [JsonProperty("traderId")]
    public string TraderId
    {
        [Token(Token = "0x601939C")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601939C nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TraderId__BackingField;
        }
        [Token(Token = "0x601939D")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601939D token=0x601939D RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003EF8")]
    [JsonProperty("image")]
    public string Image
    {
        [Token(Token = "0x601939E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601939E nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Image__BackingField;
        }
        [Token(Token = "0x601939F")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601939F token=0x601939F RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17003EF9")]
    [JsonProperty("icon")]
    public string IconURL
    {
        [Token(Token = "0x60193A0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193A0 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IconURL__BackingField;
        }
        [Token(Token = "0x60193A1")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193A1 token=0x60193A1 RVA=0x72C160"); }
    }

    [Token(Token = "0x17003EFA")]
    [JsonProperty("type")]
    public EQuestType QuestType
    {
        [Token(Token = "0x60193A2")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193A2 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestType__BackingField;
        }
        [Token(Token = "0x60193A3")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193A3 nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.QuestType__BackingField = value;
        }
    }

    [Token(Token = "0x17003EFB")]
    [JsonProperty("templateId")]
    public string TemplateId
    {
        [Token(Token = "0x60193A4")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193A4 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TemplateId__BackingField;
        }
        [Token(Token = "0x60193A5")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193A5 token=0x60193A5 RVA=0x718790"); }
    }

    [Token(Token = "0x17003EFC")]
    [JsonProperty("status")]
    public EQuestStatus AppearStatus
    {
        [Token(Token = "0x60193A6")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193A6 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AppearStatus__BackingField;
        }
        [Token(Token = "0x60193A7")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193A7 nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AppearStatus__BackingField = value;
        }
    }

    [Token(Token = "0x17003EFD")]
    [JsonProperty("KeyQuest")]
    public bool KeyQuest
    {
        [Token(Token = "0x60193A8")]
        [Address(RVA = "0x1A08CF0", Offset = "0x1A076F0", VA = "0x181A08CF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193A8 nativeRVA=0x1A08CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KeyQuest__BackingField;
        }
        [Token(Token = "0x60193A9")]
        [Address(RVA = "0x1A08D00", Offset = "0x1A07700", VA = "0x181A08D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193A9 nativeRVA=0x1A08D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.KeyQuest__BackingField = value;
        }
    }

    [Token(Token = "0x17003EFE")]
    [JsonProperty("rewards")]
    public Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards
    {
        [Token(Token = "0x60193AA")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193AA nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rewards__BackingField;
        }
        [Token(Token = "0x60193AB")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193AB token=0x60193AB RVA=0x722760"); }
    }

    [Token(Token = "0x17003EFF")]
    [JsonProperty("rewardsInfo")]
    public IReadOnlyList<QuestReward> RewardsInfo
    {
        [Token(Token = "0x60193AC")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193AC nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RewardsInfo__BackingField;
        }
        [Token(Token = "0x60193AD")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193AD token=0x60193AD RVA=0x7227D0"); }
    }

    [Token(Token = "0x17003F00")]
    [JsonProperty("conditions")]
    public ConditionsDict Conditions
    {
        [Token(Token = "0x60193AE")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193AE nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
        [Token(Token = "0x60193AF")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193AF token=0x60193AF RVA=0x722840"); }
    }

    [Token(Token = "0x17003F01")]
    [JsonProperty("canShowNotificationsInGame")]
    public bool CanShowNotificationsInGame
    {
        [Token(Token = "0x60193B0")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193B0 nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanShowNotificationsInGame__BackingField;
        }
        [Token(Token = "0x60193B1")]
        [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193B1 nativeRVA=0xE26990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanShowNotificationsInGame__BackingField = value;
        }
    }

    [Token(Token = "0x17003F02")]
    [JsonProperty("instantComplete")]
    public bool InstantComplete
    {
        [Token(Token = "0x60193B2")]
        [Address(RVA = "0x16D2BA0", Offset = "0x16D15A0", VA = "0x1816D2BA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193B2 nativeRVA=0x16D2BA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InstantComplete__BackingField;
        }
        [Token(Token = "0x60193B3")]
        [Address(RVA = "0x12B11C0", Offset = "0x12AFBC0", VA = "0x1812B11C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193B3 nativeRVA=0x12B11C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InstantComplete__BackingField = value;
        }
    }

    [Token(Token = "0x17003F03")]
    [JsonProperty("side")]
    public EPlayerGroup PlayerGroup
    {
        [Token(Token = "0x60193B4")]
        [Address(RVA = "0x1A08D10", Offset = "0x1A07710", VA = "0x181A08D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193B4 nativeRVA=0x1A08D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerGroup__BackingField;
        }
        [Token(Token = "0x60193B5")]
        [Address(RVA = "0x1A08D20", Offset = "0x1A07720", VA = "0x181A08D20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193B5 nativeRVA=0x1A08D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerGroup__BackingField = value;
        }
    }

    [Token(Token = "0x17003F04")]
    [JsonProperty("tierAccessory")]
    public ETierAccessoryType Tier
    {
        [Token(Token = "0x60193B6")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193B6 nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tier__BackingField;
        }
        [Token(Token = "0x60193B7")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193B7 nativeRVA=0xBBFAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Tier__BackingField = value;
        }
    }

    [Token(Token = "0x17003F05")]
    [JsonProperty("secretQuest")]
    public bool ServerOnly
    {
        [Token(Token = "0x60193B8")]
        [Address(RVA = "0x1A08D30", Offset = "0x1A07730", VA = "0x181A08D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193B8 nativeRVA=0x1A08D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServerOnly__BackingField;
        }
        [Token(Token = "0x60193B9")]
        [Address(RVA = "0x1A08D40", Offset = "0x1A07740", VA = "0x181A08D40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193B9 nativeRVA=0x1A08D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServerOnly__BackingField = value;
        }
    }

    [Token(Token = "0x17003F06")]
    [JsonProperty("mailSettings")]
    public DialogInvitationMessageSettings DialogInvitationMessageSettings
    {
        [Token(Token = "0x60193BA")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193BA nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogInvitationMessageSettings__BackingField;
        }
        [Token(Token = "0x60193BB")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193BB token=0x60193BB RVA=0x722B00"); }
    }

    [Token(Token = "0x17003F07")]
    [JsonProperty("inBufferZoneOnly")]
    public bool InBufferZoneOnly
    {
        [Token(Token = "0x60193BC")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193BC nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InBufferZoneOnly__BackingField;
        }
        [Token(Token = "0x60193BD")]
        [Address(RVA = "0x8C3F20", Offset = "0x8C2920", VA = "0x1808C3F20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193BD nativeRVA=0x8C3F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InBufferZoneOnly__BackingField = value;
        }
    }

    [Token(Token = "0x17003F08")]
    [JsonProperty("notDisplayedQuest")]
    public bool IsInvisible
    {
        [Token(Token = "0x60193BE")]
        [Address(RVA = "0x8D4310", Offset = "0x8D2D10", VA = "0x1808D4310")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193BE nativeRVA=0x8D4310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInvisible__BackingField;
        }
        [Token(Token = "0x60193BF")]
        [Address(RVA = "0xAFFBE0", Offset = "0xAFE5E0", VA = "0x180AFFBE0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193BF nativeRVA=0xAFFBE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInvisible__BackingField = value;
        }
    }

    [Token(Token = "0x17003F09")]
    [JsonProperty("localization")]
    public Dictionary<string, Dictionary<string, string>> Localization
    {
        [Token(Token = "0x60193C0")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193C0 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Localization__BackingField;
        }
        [Token(Token = "0x60193C1")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C1 token=0x60193C1 RVA=0x722BD0"); }
    }

    [Token(Token = "0x17003F0A")]
    [JsonIgnore]
    public string Name
    {
        [Token(Token = "0x60193C2")]
        [Address(RVA = "0x1A08D50", Offset = "0x1A07750", VA = "0x181A08D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C2 token=0x60193C2 RVA=0x1A08D50"); }
    }

    [Token(Token = "0x17003F0B")]
    [JsonIgnore]
    public virtual string NameLocaleKey
    {
        [Token(Token = "0x60193C3")]
        [Address(RVA = "0x1A08DE0", Offset = "0x1A077E0", VA = "0x181A08DE0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C3 token=0x60193C3 RVA=0x1A08DE0"); }
    }

    [Token(Token = "0x17003F0C")]
    [JsonIgnore]
    public string Description
    {
        [Token(Token = "0x60193C4")]
        [Address(RVA = "0x1A08E40", Offset = "0x1A07840", VA = "0x181A08E40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C4 token=0x60193C4 RVA=0x1A08E40"); }
    }

    [Token(Token = "0x17003F0D")]
    [JsonIgnore]
    public string DescriptionKey
    {
        [Token(Token = "0x60193C5")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        get
        {
            // Reimplemented token=0x060193C5 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._description;
        }
    }

    [Token(Token = "0x17003F0E")]
    [JsonIgnore]
    public string ChangeQuestText
    {
        [Token(Token = "0x60193C6")]
        [Address(RVA = "0x1A08EC0", Offset = "0x1A078C0", VA = "0x181A08EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C6 token=0x60193C6 RVA=0x1A08EC0"); }
    }

    [Token(Token = "0x17003F0F")]
    [JsonIgnore]
    public string SuccessMessageText
    {
        [Token(Token = "0x60193C7")]
        [Address(RVA = "0x1A08F40", Offset = "0x1A07940", VA = "0x181A08F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C7 token=0x60193C7 RVA=0x1A08F40"); }
    }

    [Token(Token = "0x17003F10")]
    [JsonIgnore]
    public Sprite Sprite
    {
        [Token(Token = "0x60193C8")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193C8 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sprite__BackingField;
        }
        [Token(Token = "0x60193C9")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193C9 token=0x60193C9 RVA=0x722C40"); }
    }

    [Token(Token = "0x17003F11")]
    [JsonIgnore]
    public Sprite IconSprite
    {
        [Token(Token = "0x60193CA")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193CA nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IconSprite__BackingField;
        }
        [Token(Token = "0x60193CB")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193CB token=0x60193CB RVA=0x722CB0"); }
    }

    [Token(Token = "0x17003F12")]
    [JsonIgnore]
    public Sprite Icon
    {
        [Token(Token = "0x60193CC")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193CC nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icon__BackingField;
        }
        [Token(Token = "0x60193CD")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193CD token=0x60193CD RVA=0x722D20"); }
    }

    [Token(Token = "0x17003F13")]
    [JsonProperty("isStoryQuest")]
    public bool IsMainQuest
    {
        [Token(Token = "0x60193CE")]
        [Address(RVA = "0x16A35A0", Offset = "0x16A1FA0", VA = "0x1816A35A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193CE nativeRVA=0x16A35A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMainQuest__BackingField;
        }
        [Token(Token = "0x60193CF")]
        [Address(RVA = "0x1A08FC0", Offset = "0x1A079C0", VA = "0x181A08FC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060193CF nativeRVA=0x1A08FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMainQuest__BackingField = value;
        }
    }

    [Token(Token = "0x17003F14")]
    [JsonProperty("notes")]
    public Dictionary<EQuestStatus, MongoID?> Notes
    {
        [Token(Token = "0x60193D0")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193D0 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Notes__BackingField;
        }
        [Token(Token = "0x60193D1")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D1 token=0x60193D1 RVA=0x7232A0"); }
    }

    [Token(Token = "0x6019392")]
    [Address(RVA = "0x1A08B00", Offset = "0x1A07500", VA = "0x181A08B00")]
    public QuestTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019392 token=0x6019392 RVA=0x1A08B00");
    }

    [Token(Token = "0x6019393")]
    [Address(RVA = "0x1A08BC0", Offset = "0x1A075C0", VA = "0x181A08BC0")]
    public QuestTemplate(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019393 token=0x6019393 RVA=0x1A08BC0");
    }

    [Token(Token = "0x60193D2")]
    [Address(RVA = "0x1A08FD0", Offset = "0x1A079D0", VA = "0x181A08FD0")]
    public ETaskPlayerSide GetPlayerSide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D2 token=0x60193D2 RVA=0x1A08FD0");
    }

    [Token(Token = "0x60193D3")]
    [Address(RVA = "0x1A08FE0", Offset = "0x1A079E0", VA = "0x181A08FE0", Slot = "5")]
    public virtual Quest CreateNewQuest(
        QuestBook questBook,
        QuestStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D3 token=0x60193D3 RVA=0x1A08FE0");
    }

    [Token(Token = "0x60193D4")]
    [Address(RVA = "0x1A09280", Offset = "0x1A07C80", VA = "0x181A09280")]
    [AsyncStateMachine(typeof(_003CLoadIconSprite_003Ed__143))]
    public Task LoadIconSprite(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D4 token=0x60193D4 RVA=0x1A09280");
    }

    [Token(Token = "0x60193D5")]
    [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
    public void SetIconSprite(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193D5 token=0x60193D5 RVA=0x722CB0");
    }
}
