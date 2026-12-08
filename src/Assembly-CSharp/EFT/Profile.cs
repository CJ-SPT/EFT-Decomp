// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Diz.Binding;
using EFT.BinarySerialization;
using EFT.Counters;
using EFT.InventoryLogic;
using EFT.Notes;
using EFT.Prestige;
using EFT.Quests;
using EFT.SeasonalPerks;
using EFT.SeasonalRewards;
using EFT.SeasonBP;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C4A")]
public class Profile : IPlayerProfileDataContainer, IProfileDataContainer, IInventoryProfileInfo
{
    [Token(Token = "0x2001C4B")]
    [GenerateBinarySerialization]
    public sealed class HealthInfo
    {
        [Token(Token = "0x2001C4C")]
        [GenerateBinarySerialization]
        public sealed class ValueInfo
        {
            [Token(Token = "0x400A581")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("Current")]
            public float Current;

            [Token(Token = "0x400A582")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
            [JsonProperty("Minimum")]
            public float Minimum;

            [Token(Token = "0x400A583")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("Maximum")]
            public float Maximum;

            [Token(Token = "0x400A584")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            [JsonProperty("OverDamageReceivedMultiplier")]
            public float OverDamageReceivedMultiplier;

            [Token(Token = "0x400A585")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            [JsonProperty("EnvironmentDamageMultiplier")]
            public float EnvironmentDamageMultiplier;

            [Token(Token = "0x600BBAD")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public ValueInfo()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBAD token=0x600BBAD RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001C4D")]
        [GenerateBinarySerialization]
        public sealed class EffectInfo
        {
            [Token(Token = "0x400A586")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("Time")]
            public float Time;

            [Token(Token = "0x600BBAE")]
            [Address(RVA = "0x8EFD60", Offset = "0x8EE760", VA = "0x1808EFD60")]
            public EffectInfo()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBAE token=0x600BBAE RVA=0x8EFD60");
            }
        }

        [Token(Token = "0x2001C4E")]
        [GenerateBinarySerialization]
        public sealed class BodyPartInfo
        {
            [Token(Token = "0x400A587")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [JsonProperty("Health")]
            public ValueInfo Health;

            [Token(Token = "0x400A588")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("Effects")]
            public Dictionary<string, EffectInfo> Effects;

            [Token(Token = "0x600BBAF")]
            [Address(RVA = "0x8EFD70", Offset = "0x8EE770", VA = "0x1808EFD70")]
            public BodyPartInfo()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBAF token=0x600BBAF RVA=0x8EFD70");
            }
        }

        [Token(Token = "0x400A57B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("BodyParts")]
        public Dictionary<EBodyPart, BodyPartInfo> BodyParts;

        [Token(Token = "0x400A57C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Energy")]
        public ValueInfo Energy;

        [Token(Token = "0x400A57D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Hydration")]
        public ValueInfo Hydration;

        [Token(Token = "0x400A57E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("Temperature")]
        public ValueInfo Temperature;

        [Token(Token = "0x400A57F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("Poison")]
        public ValueInfo Poison;

        [Token(Token = "0x400A580")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("UpdateTime")]
        public int? UpdateTime;

        [Token(Token = "0x600BBAC")]
        [Address(RVA = "0x8EFAF0", Offset = "0x8EE4F0", VA = "0x1808EFAF0")]
        public HealthInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBAC token=0x600BBAC RVA=0x8EFAF0");
        }
    }

    [Token(Token = "0x2001C4F")]
    public enum ETraderType
    {
        [Token(Token = "0x400A58A")]
        None = -1,

        [Token(Token = "0x400A58B")]
        Lightkeeper,

        [Token(Token = "0x400A58C")]
        Btr,

        [Token(Token = "0x400A58D")]
        Ragman,

        [Token(Token = "0x400A58E")]
        ArenaManager,

        [Token(Token = "0x400A58F")]
        Prapor,

        [Token(Token = "0x400A590")]
        Terapevt,

        [Token(Token = "0x400A591")]
        Fence,

        [Token(Token = "0x400A592")]
        Mechanic,

        [Token(Token = "0x400A593")]
        Skier,

        [Token(Token = "0x400A594")]
        Peacekeeper,

        [Token(Token = "0x400A595")]
        MrKerman,

        [Token(Token = "0x400A596")]
        Voivode,

        [Token(Token = "0x400A597")]
        Jaeger,

        [Token(Token = "0x400A598")]
        Taran,

        [Token(Token = "0x400A599")]
        Radio,

        [Token(Token = "0x400A59A")]
        Scientist,
    }

    [Token(Token = "0x2001C50")]
    public class TraderInfo : GlobalConfiguration.ITraderInfo
    {
        [Serializable]
        [Token(Token = "0x2001C51")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400A5CA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400A5CB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<Item, bool> _003C_003E9__108_0;

            [Token(Token = "0x600BBEF")]
            [Address(RVA = "0x8F31C0", Offset = "0x8F1BC0", VA = "0x1808F31C0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBEF token=0x600BBEF RVA=0x8F31C0");
            }

            [Token(Token = "0x600BBF0")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF0 token=0x600BBF0 RVA=0x6C2000");
            }

            [Token(Token = "0x600BBF1")]
            [Address(RVA = "0x8F3260", Offset = "0x8F1C60", VA = "0x1808F3260")]
            internal bool _003CCanBuyItem_003Eb__108_0(Item subItem)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF1 token=0x600BBF1 RVA=0x8F3260");
            }

            [Token(Token = "0x600BBF2")]
            [Address(RVA = "0x8F32E0", Offset = "0x8F1CE0", VA = "0x1808F32E0")]
            internal ETraderType _003C_002Ecctor_003Eb__121_0(KeyValuePair<MongoID, ETraderType> kvp)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF2 token=0x600BBF2 RVA=0x8F32E0");
            }

            [Token(Token = "0x600BBF3")]
            [Address(RVA = "0x8F3320", Offset = "0x8F1D20", VA = "0x1808F3320")]
            internal MongoID _003C_002Ecctor_003Eb__121_1(KeyValuePair<MongoID, ETraderType> kvp)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF3 token=0x600BBF3 RVA=0x8F3320");
            }
        }

        [Token(Token = "0x400A59B")]
        public const string LIGHT_KEEPER_TRADER_ID = "638f541a29ffd1183d187f57";

        [Token(Token = "0x400A59C")]
        public const string BTR_TRADER_ID = "656f0f98d80a697f855d34b1";

        [Token(Token = "0x400A59D")]
        public const string RAGMAN_TRADER_ID = "5ac3b934156ae10c4430e83c";

        [Token(Token = "0x400A59E")]
        public const string ARENA_MANAGER_TRADER_ID = "6617beeaa9cfa777ca915b7c";

        [Token(Token = "0x400A59F")]
        public const string FENCE_ID = "579dc571d53a0658a154fbec";

        [Token(Token = "0x400A5A0")]
        public const string PEACEKEEPER_ID = "5935c25fb3acc3127c3d8cd9";

        [Token(Token = "0x400A5A1")]
        public const string SKIER_ID = "58330581ace78e27b8b10cee";

        [Token(Token = "0x400A5A2")]
        public const string PRAPOR_TRADER_ID = "54cb50c76803fa8b248b4571";

        [Token(Token = "0x400A5A3")]
        public const string TERAPEVT_TRADER_ID = "54cb57776803fa99248b456e";

        [Token(Token = "0x400A5A4")]
        public const string STORYTELLER_TRADER_ID = "6864e812f9fe664cb8b8e152";

        [Token(Token = "0x400A5A5")]
        public const string MRKERMAN_TRADER_ID = "688246518448b05efd61d461";

        [Token(Token = "0x400A5A6")]
        public const string VOIVODE_TRADER_ID = "688246958448b05efd61d462";

        [Token(Token = "0x400A5A7")]
        public const string JAEGER_TRADER_ID = "5c0647fdd443bc2504c2d371";

        [Token(Token = "0x400A5A8")]
        public const string MECHANIC_TRADER_ID = "5a7c2eca46aef81a7ca2145d";

        [Token(Token = "0x400A5A9")]
        public const string TARAN_TRADER_ID = "68fe15910f29ba3fdbba9d54";

        [Token(Token = "0x400A5AA")]
        public const string RADIO_TRADER_ID = "68fe15990f29ba3fdbba9d55";

        [Token(Token = "0x400A5AB")]
        public const string PLAYER_TRADER_ID = "67f7af56c117b6140af2a607";

        [Token(Token = "0x400A5AC")]
        public const string SCIENTIST_ID = "69e0d6cc77b63940375b9173";

        [Token(Token = "0x400A5AD")]
        public const float LIGHTHOUSE_KEEPER_SERVICES_SCREW_UP_STANDING = 0.01f;

        [Token(Token = "0x400A5AE")]
        public const float DEFAULT_MAX_STANDING_LEVEL = 6f;

        [Token(Token = "0x400A5AF")]
        private const int DEFAULT_MAX_LOYALTY_LEVEL = 4;

        [Token(Token = "0x400A5B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly IReadOnlyDictionary<MongoID, ETraderType> TraderIdToType;

        [Token(Token = "0x400A5B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static readonly IReadOnlyDictionary<ETraderType, MongoID> TraderTypeToId;

        [Token(Token = "0x400A5B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_OnStandingChanged;

        [Token(Token = "0x400A5B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Action m_OnSalesSumChanged;

        [Token(Token = "0x400A5B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private Action m_OnLoyaltyChanged;

        [Token(Token = "0x400A5B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private Action m_OnAvailabilityChanged;

        [Token(Token = "0x400A5B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private Action m_OnResupplyTimeChanged;

        [Token(Token = "0x400A5B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private Action m_OnTraderServicesUpdated;

        [Token(Token = "0x400A5B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private Action<string, int> m_OnSoldToTrader;

        [Token(Token = "0x400A5B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private Action<bool> m_OnDialogAvailabilityChanged;

        [Token(Token = "0x400A5BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private int LoyaltyLevel__BackingField;

        [Token(Token = "0x400A5BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private long SalesSum__BackingField;

        [Token(Token = "0x400A5BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private double Standing__BackingField;

        [Token(Token = "0x400A5BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private int NextResupply__BackingField;

        [Token(Token = "0x400A5BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        [CompilerGenerated]
        private bool Unlocked__BackingField;

        [Token(Token = "0x400A5BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6D")]
        [CompilerGenerated]
        private bool Disabled__BackingField;

        [Token(Token = "0x400A5C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6E")]
        [CompilerGenerated]
        private bool DialogAvailable__BackingField;

        [Token(Token = "0x400A5C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private readonly ProfileInfo _profileInfo;

        [Token(Token = "0x400A5C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private readonly Profile _profile;

        [Token(Token = "0x400A5C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private bool _banned;

        [Token(Token = "0x400A5C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private readonly HashSet<ETraderServiceType> _availableServices;

        [Token(Token = "0x400A5C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private readonly HashSet<ETraderServiceType> _availableForPurchaseServices;

        [Token(Token = "0x400A5C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private readonly HashSet<ETraderServiceType> _alreadyPurchasedServices;

        [Token(Token = "0x400A5C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public readonly string Id;

        [Token(Token = "0x400A5C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        [CompilerGenerated]
        private GlobalConfiguration.TraderSettings Settings__BackingField;

        [Token(Token = "0x400A5C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        [CompilerGenerated]
        private GlobalConfiguration.TraderLoyaltyLevel CurrentLoyalty__BackingField;

        [Token(Token = "0x17001C2F")]
        public int LoyaltyLevel
        {
            [Token(Token = "0x600BBC0")]
            [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBC0 nativeRVA=0x73EC80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LoyaltyLevel__BackingField;
            }
            [Token(Token = "0x600BBC1")]
            [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600BBC1 nativeRVA=0x8F0E30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.LoyaltyLevel__BackingField = value;
            }
        }

        [Token(Token = "0x17001C30")]
        public long SalesSum
        {
            [Token(Token = "0x600BBC2")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "5")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBC2 token=0x600BBC2 RVA=0x722750"); }
            [Token(Token = "0x600BBC3")]
            [Address(RVA = "0x8F0E40", Offset = "0x8EF840", VA = "0x1808F0E40")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBC3 token=0x600BBC3 RVA=0x8F0E40"); }
        }

        [Token(Token = "0x17001C31")]
        public double Standing
        {
            [Token(Token = "0x600BBC4")]
            [Address(RVA = "0x8F0E50", Offset = "0x8EF850", VA = "0x1808F0E50", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBC4 nativeRVA=0x8F0E50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Standing__BackingField;
            }
            [Token(Token = "0x600BBC5")]
            [Address(RVA = "0x8F0E60", Offset = "0x8EF860", VA = "0x1808F0E60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600BBC5 nativeRVA=0x8F0E60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Standing__BackingField = value;
            }
        }

        [Token(Token = "0x17001C32")]
        public int NextResupply
        {
            [Token(Token = "0x600BBC6")]
            [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBC6 nativeRVA=0x739D10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.NextResupply__BackingField;
            }
            [Token(Token = "0x600BBC7")]
            [Address(RVA = "0x8F0E70", Offset = "0x8EF870", VA = "0x1808F0E70")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600BBC7 nativeRVA=0x8F0E70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.NextResupply__BackingField = value;
            }
        }

        [Token(Token = "0x17001C33")]
        public bool Unlocked
        {
            [Token(Token = "0x600BBC8")]
            [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBC8 nativeRVA=0x8F0E80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Unlocked__BackingField;
            }
            [Token(Token = "0x600BBC9")]
            [Address(RVA = "0x8F0E90", Offset = "0x8EF890", VA = "0x1808F0E90")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600BBC9 nativeRVA=0x8F0E90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Unlocked__BackingField = value;
            }
        }

        [Token(Token = "0x17001C34")]
        public bool Disabled
        {
            [Token(Token = "0x600BBCA")]
            [Address(RVA = "0x8F0EA0", Offset = "0x8EF8A0", VA = "0x1808F0EA0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBCA nativeRVA=0x8F0EA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Disabled__BackingField;
            }
            [Token(Token = "0x600BBCB")]
            [Address(RVA = "0x8F0EB0", Offset = "0x8EF8B0", VA = "0x1808F0EB0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600BBCB nativeRVA=0x8F0EB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Disabled__BackingField = value;
            }
        }

        [Token(Token = "0x17001C35")]
        public bool DialogAvailable
        {
            [Token(Token = "0x600BBCC")]
            [Address(RVA = "0x8F0EC0", Offset = "0x8EF8C0", VA = "0x1808F0EC0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBCC nativeRVA=0x8F0EC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DialogAvailable__BackingField;
            }
            [Token(Token = "0x600BBCD")]
            [Address(RVA = "0x8F0ED0", Offset = "0x8EF8D0", VA = "0x1808F0ED0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600BBCD nativeRVA=0x8F0ED0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.DialogAvailable__BackingField = value;
            }
        }

        [Token(Token = "0x17001C36")]
        public bool Available
        {
            [Token(Token = "0x600BBCE")]
            [Address(RVA = "0x8F0EE0", Offset = "0x8EF8E0", VA = "0x1808F0EE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBCE token=0x600BBCE RVA=0x8F0EE0"); }
        }

        [Token(Token = "0x17001C37")]
        public int ProfileLevel
        {
            [Token(Token = "0x600BBCF")]
            [Address(RVA = "0x8F0F00", Offset = "0x8EF900", VA = "0x1808F0F00", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBCF token=0x600BBCF RVA=0x8F0F00"); }
        }

        [Token(Token = "0x17001C38")]
        public string GameVersion
        {
            [Token(Token = "0x600BBD0")]
            [Address(RVA = "0x8F0F30", Offset = "0x8EF930", VA = "0x1808F0F30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD0 token=0x600BBD0 RVA=0x8F0F30"); }
        }

        [Token(Token = "0x17001C39")]
        public GlobalConfiguration.TraderSettings Settings
        {
            [Token(Token = "0x600BBD1")]
            [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBD1 nativeRVA=0x702D20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Settings__BackingField;
            }
            [Token(Token = "0x600BBD2")]
            [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD2 token=0x600BBD2 RVA=0x722B60"); }
        }

        [Token(Token = "0x17001C3A")]
        public GlobalConfiguration.TraderLoyaltyLevel CurrentLoyalty
        {
            [Token(Token = "0x600BBD3")]
            [Address(RVA = "0x8F0F50", Offset = "0x8EF950", VA = "0x1808F0F50")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD3 token=0x600BBD3 RVA=0x8F0F50"); }
            [Token(Token = "0x600BBD4")]
            [Address(RVA = "0x8F0F80", Offset = "0x8EF980", VA = "0x1808F0F80")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD4 token=0x600BBD4 RVA=0x8F0F80"); }
        }

        [Token(Token = "0x17001C3B")]
        public int MaxLoyaltyLevel
        {
            [Token(Token = "0x600BBD5")]
            [Address(RVA = "0x8F0FB0", Offset = "0x8EF9B0", VA = "0x1808F0FB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD5 token=0x600BBD5 RVA=0x8F0FB0"); }
        }

        [Token(Token = "0x17001C3C")]
        protected virtual double SellToTraderPriceModifier
        {
            [Token(Token = "0x600BBD6")]
            [Address(RVA = "0x8F1040", Offset = "0x8EFA40", VA = "0x1808F1040", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD6 token=0x600BBD6 RVA=0x8F1040"); }
        }

        [Token(Token = "0x1400021C")]
        public event Action OnStandingChanged
        {
            [Token(Token = "0x600BBB0")]
            [Address(RVA = "0x8EFEB0", Offset = "0x8EE8B0", VA = "0x1808EFEB0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB0 token=0x600BBB0 RVA=0x8EFEB0"); }
            [Token(Token = "0x600BBB1")]
            [Address(RVA = "0x8EFFA0", Offset = "0x8EE9A0", VA = "0x1808EFFA0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB1 token=0x600BBB1 RVA=0x8EFFA0"); }
        }

        [Token(Token = "0x1400021D")]
        public event Action OnSalesSumChanged
        {
            [Token(Token = "0x600BBB2")]
            [Address(RVA = "0x8F0090", Offset = "0x8EEA90", VA = "0x1808F0090")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB2 token=0x600BBB2 RVA=0x8F0090"); }
            [Token(Token = "0x600BBB3")]
            [Address(RVA = "0x8F0180", Offset = "0x8EEB80", VA = "0x1808F0180")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB3 token=0x600BBB3 RVA=0x8F0180"); }
        }

        [Token(Token = "0x1400021E")]
        public event Action OnLoyaltyChanged
        {
            [Token(Token = "0x600BBB4")]
            [Address(RVA = "0x8F0270", Offset = "0x8EEC70", VA = "0x1808F0270")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB4 token=0x600BBB4 RVA=0x8F0270"); }
            [Token(Token = "0x600BBB5")]
            [Address(RVA = "0x8F0360", Offset = "0x8EED60", VA = "0x1808F0360")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB5 token=0x600BBB5 RVA=0x8F0360"); }
        }

        [Token(Token = "0x1400021F")]
        public event Action OnAvailabilityChanged
        {
            [Token(Token = "0x600BBB6")]
            [Address(RVA = "0x8F0450", Offset = "0x8EEE50", VA = "0x1808F0450")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB6 token=0x600BBB6 RVA=0x8F0450"); }
            [Token(Token = "0x600BBB7")]
            [Address(RVA = "0x8F0540", Offset = "0x8EEF40", VA = "0x1808F0540")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB7 token=0x600BBB7 RVA=0x8F0540"); }
        }

        [Token(Token = "0x14000220")]
        public event Action OnResupplyTimeChanged
        {
            [Token(Token = "0x600BBB8")]
            [Address(RVA = "0x8F0630", Offset = "0x8EF030", VA = "0x1808F0630")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB8 token=0x600BBB8 RVA=0x8F0630"); }
            [Token(Token = "0x600BBB9")]
            [Address(RVA = "0x8F0720", Offset = "0x8EF120", VA = "0x1808F0720")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBB9 token=0x600BBB9 RVA=0x8F0720"); }
        }

        [Token(Token = "0x14000221")]
        public event Action OnTraderServicesUpdated
        {
            [Token(Token = "0x600BBBA")]
            [Address(RVA = "0x8F0810", Offset = "0x8EF210", VA = "0x1808F0810")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBBA token=0x600BBBA RVA=0x8F0810"); }
            [Token(Token = "0x600BBBB")]
            [Address(RVA = "0x8F0900", Offset = "0x8EF300", VA = "0x1808F0900")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBBB token=0x600BBBB RVA=0x8F0900"); }
        }

        [Token(Token = "0x14000222")]
        public event Action<string, int> OnSoldToTrader
        {
            [Token(Token = "0x600BBBC")]
            [Address(RVA = "0x8F09F0", Offset = "0x8EF3F0", VA = "0x1808F09F0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBBC token=0x600BBBC RVA=0x8F09F0"); }
            [Token(Token = "0x600BBBD")]
            [Address(RVA = "0x8F0B00", Offset = "0x8EF500", VA = "0x1808F0B00")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBBD token=0x600BBBD RVA=0x8F0B00"); }
        }

        [Token(Token = "0x14000223")]
        public event Action<bool> OnDialogAvailabilityChanged
        {
            [Token(Token = "0x600BBBE")]
            [Address(RVA = "0x8F0C10", Offset = "0x8EF610", VA = "0x1808F0C10")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBBE token=0x600BBBE RVA=0x8F0C10"); }
            [Token(Token = "0x600BBBF")]
            [Address(RVA = "0x8F0D20", Offset = "0x8EF720", VA = "0x1808F0D20")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBBF token=0x600BBBF RVA=0x8F0D20"); }
        }

        [Token(Token = "0x600BBD7")]
        [Address(RVA = "0x8F1070", Offset = "0x8EFA70", VA = "0x1808F1070")]
        public TraderInfo(MongoID id, TraderInfoDescriptor descriptor, Profile profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD7 token=0x600BBD7 RVA=0x8F1070");
        }

        [Token(Token = "0x600BBD8")]
        [Address(RVA = "0x8F1670", Offset = "0x8F0070", VA = "0x1808F1670")]
        public void SetSoldToTraderItem(string templateId, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD8 token=0x600BBD8 RVA=0x8F1670");
        }

        [Token(Token = "0x600BBD9")]
        [Address(RVA = "0x8F1690", Offset = "0x8F0090", VA = "0x1808F1690")]
        public float GetTraderPriceMultiplier(EPerkTradeAction tradeAction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBD9 token=0x600BBD9 RVA=0x8F1690");
        }

        [Token(Token = "0x600BBDA")]
        [Address(RVA = "0x8F16D0", Offset = "0x8F00D0", VA = "0x1808F16D0", Slot = "8")]
        public virtual double ApplyPriceModifier(double basePrice)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBDA token=0x600BBDA RVA=0x8F16D0");
        }

        [Token(Token = "0x600BBDB")]
        [Address(RVA = "0x8F17A0", Offset = "0x8F01A0", VA = "0x1808F17A0")]
        public bool IsServiceAvailable(ETraderServiceType serviceType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBDB token=0x600BBDB RVA=0x8F17A0");
        }

        [Token(Token = "0x600BBDC")]
        [Address(RVA = "0x8F1800", Offset = "0x8F0200", VA = "0x1808F1800")]
        public bool IsServiceAvailableForPurchase(ETraderServiceType serviceType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBDC token=0x600BBDC RVA=0x8F1800");
        }

        [Token(Token = "0x600BBDD")]
        [Address(RVA = "0x8F1860", Offset = "0x8F0260", VA = "0x1808F1860")]
        public bool IsServiceAlreadyPurchased(ETraderServiceType serviceType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBDD token=0x600BBDD RVA=0x8F1860");
        }

        [Token(Token = "0x600BBDE")]
        [Address(RVA = "0x8F18C0", Offset = "0x8F02C0", VA = "0x1808F18C0")]
        public void SetServiceAvailability(ETraderServiceType serviceType, bool availabilityState, bool wasPurchasedInRaid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBDE token=0x600BBDE RVA=0x8F18C0");
        }

        [Token(Token = "0x600BBDF")]
        [Address(RVA = "0x8F1A10", Offset = "0x8F0410", VA = "0x1808F1A10")]
        public bool CanBuyItem(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBDF token=0x600BBDF RVA=0x8F1A10");
        }

        [Token(Token = "0x600BBE0")]
        [Address(RVA = "0x8F1BF0", Offset = "0x8F05F0", VA = "0x1808F1BF0")]
        public bool CanBuyItem(ItemTemplate itemTemplate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE0 token=0x600BBE0 RVA=0x8F1BF0");
        }

        [Token(Token = "0x600BBE1")]
        [Address(RVA = "0x8F1C80", Offset = "0x8F0680", VA = "0x1808F1C80")]
        public bool CanTransferItem(ItemTemplate itemTemplate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE1 token=0x600BBE1 RVA=0x8F1C80");
        }

        [Token(Token = "0x600BBE2")]
        [Address(RVA = "0x8F1D10", Offset = "0x8F0710", VA = "0x1808F1D10")]
        public bool CanBuyRootItem(Item item, out IReadOnlyList<Item> unsellableParts)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE2 token=0x600BBE2 RVA=0x8F1D10");
        }

        [Token(Token = "0x600BBE3")]
        [Address(RVA = "0x8F1FA0", Offset = "0x8F09A0", VA = "0x1808F1FA0")]
        public bool TryGetNextLoyalty(out GlobalConfiguration.TraderLoyaltyLevel nextLoyalty)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE3 token=0x600BBE3 RVA=0x8F1FA0");
        }

        [Token(Token = "0x600BBE4")]
        [Address(RVA = "0x8F20A0", Offset = "0x8F0AA0", VA = "0x1808F20A0", Slot = "9")]
        protected virtual void UpdateLevel()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE4 token=0x600BBE4 RVA=0x8F20A0");
        }

        [Token(Token = "0x600BBE5")]
        [Address(RVA = "0x8F22C0", Offset = "0x8F0CC0", VA = "0x1808F22C0")]
        private void BanChangedHandler([Optional] [MetadataOffset(Offset = "0x10CBE4")] EBanType banType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE5 token=0x600BBE5 RVA=0x8F22C0");
        }

        [Token(Token = "0x600BBE6")]
        [Address(RVA = "0x8F2320", Offset = "0x8F0D20", VA = "0x1808F2320", Slot = "10")]
        public virtual void SetStanding(double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE6 token=0x600BBE6 RVA=0x8F2320");
        }

        [Token(Token = "0x600BBE7")]
        [Address(RVA = "0x8F25B0", Offset = "0x8F0FB0", VA = "0x1808F25B0")]
        public void SetSalesSum(long value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE7 token=0x600BBE7 RVA=0x8F25B0");
        }

        [Token(Token = "0x600BBE8")]
        [Address(RVA = "0x8F2600", Offset = "0x8F1000", VA = "0x1808F2600")]
        public void SetUnlocked(bool unlocked)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE8 token=0x600BBE8 RVA=0x8F2600");
        }

        [Token(Token = "0x600BBE9")]
        [Address(RVA = "0x8F2650", Offset = "0x8F1050", VA = "0x1808F2650")]
        public void SetDisabled(bool disabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBE9 token=0x600BBE9 RVA=0x8F2650");
        }

        [Token(Token = "0x600BBEA")]
        [Address(RVA = "0x8F2680", Offset = "0x8F1080", VA = "0x1808F2680")]
        public void SetResupplyTime(int resupplyTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBEA token=0x600BBEA RVA=0x8F2680");
        }

        [Token(Token = "0x600BBEB")]
        [Address(RVA = "0x8F26B0", Offset = "0x8F10B0", VA = "0x1808F26B0")]
        public void SetDialogAvailable(bool available)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBEB token=0x600BBEB RVA=0x8F26B0");
        }

        [Token(Token = "0x600BBEC")]
        [Address(RVA = "0x8F26E0", Offset = "0x8F10E0", VA = "0x1808F26E0")]
        static TraderInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBEC token=0x600BBEC RVA=0x8F26E0");
        }

        [Token(Token = "0x600BBED")]
        [Address(RVA = "0x8F3160", Offset = "0x8F1B60", VA = "0x1808F3160")]
        [CompilerGenerated]
        private void _003C_002Ector_003Eb__100_0(int _, int __)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBED token=0x600BBED RVA=0x8F3160");
        }

        [Token(Token = "0x600BBEE")]
        [Address(RVA = "0x8F3180", Offset = "0x8F1B80", VA = "0x1808F3180")]
        [CompilerGenerated]
        private bool _003CCanBuyItem_003Eb__108_1(Item subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBEE token=0x600BBEE RVA=0x8F3180");
        }
    }

    [Token(Token = "0x2001C52")]
    public sealed class FenceTraderInfo : TraderInfo
    {
        [Token(Token = "0x400A5CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        [CompilerGenerated]
        private FenceLoyaltyLevel FenceLoyalty__BackingField;

        [Token(Token = "0x400A5CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
        private readonly CountersCollection _sessionCounters;

        [Token(Token = "0x400A5CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
        private readonly float _charismaFenceDiscount;

        [Token(Token = "0x17001C3D")]
        public FenceLoyaltyLevel FenceLoyalty
        {
            [Token(Token = "0x600BBF4")]
            [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600BBF4 nativeRVA=0x722F30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.FenceLoyalty__BackingField;
            }
            [Token(Token = "0x600BBF5")]
            [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF5 token=0x600BBF5 RVA=0x722F40"); }
        }

        [Token(Token = "0x17001C3E")]
        public int AvailableExitsCount
        {
            [Token(Token = "0x600BBF6")]
            [Address(RVA = "0x8F3370", Offset = "0x8F1D70", VA = "0x1808F3370")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF6 token=0x600BBF6 RVA=0x8F3370"); }
        }

        [Token(Token = "0x17001C3F")]
        public double FenceLoyaltyPriceModifier
        {
            [Token(Token = "0x600BBF7")]
            [Address(RVA = "0x8F3390", Offset = "0x8F1D90", VA = "0x1808F3390")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF7 token=0x600BBF7 RVA=0x8F3390"); }
        }

        [Token(Token = "0x600BBF8")]
        [Address(RVA = "0x8F33C0", Offset = "0x8F1DC0", VA = "0x1808F33C0", Slot = "8")]
        public override double ApplyPriceModifier(double basePrice)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF8 token=0x600BBF8 RVA=0x8F33C0");
        }

        [Token(Token = "0x600BBF9")]
        [Address(RVA = "0x8F3500", Offset = "0x8F1F00", VA = "0x1808F3500")]
        public FenceTraderInfo(MongoID id, TraderInfoDescriptor descriptor, Profile profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBF9 token=0x600BBF9 RVA=0x8F3500");
        }

        [Token(Token = "0x600BBFA")]
        [Address(RVA = "0x8F3630", Offset = "0x8F2030", VA = "0x1808F3630", Slot = "9")]
        protected override void UpdateLevel()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBFA token=0x600BBFA RVA=0x8F3630");
        }

        [Token(Token = "0x600BBFB")]
        [Address(RVA = "0x8F3710", Offset = "0x8F2110", VA = "0x1808F3710")]
        public int NewExfiltrationPrice(int price)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBFB token=0x600BBFB RVA=0x8F3710");
        }

        [Token(Token = "0x600BBFC")]
        [Address(RVA = "0x8F3740", Offset = "0x8F2140", VA = "0x1808F3740")]
        public void AddStanding(double dif, EFenceStandingSource standingSource, bool charismaFenceDiscount = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBFC token=0x600BBFC RVA=0x8F3740");
        }

        [Token(Token = "0x600BBFD")]
        [Address(RVA = "0x8F3A80", Offset = "0x8F2480", VA = "0x1808F3A80", Slot = "10")]
        public override void SetStanding(double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBFD token=0x600BBFD RVA=0x8F3A80");
        }
    }

    [Token(Token = "0x2001C53")]
    [GenerateBinarySerialization]
    public sealed class UnlockedInfo
    {
        [Token(Token = "0x400A5CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("unlockedProductionRecipe")]
        public List<MongoID> unlockedSchemeList;

        [Token(Token = "0x600BBFE")]
        [Address(RVA = "0x8F3A90", Offset = "0x8F2490", VA = "0x1808F3A90")]
        public UnlockedInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBFE token=0x600BBFE RVA=0x8F3A90");
        }
    }

    [Token(Token = "0x2001C54")]
    [GenerateBinarySerialization]
    public sealed class MoneyTransferLimitData
    {
        [Token(Token = "0x400A5D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("nextResetTime")]
        public int nextResetTime;

        [Token(Token = "0x400A5D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [JsonProperty("remainingLimit")]
        public int remainingLimit;

        [Token(Token = "0x400A5D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("totalLimit")]
        public int totalLimit;

        [Token(Token = "0x400A5D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [JsonProperty("resetInterval")]
        public int resetInterval;

        [Token(Token = "0x600BBFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MoneyTransferLimitData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBFF token=0x600BBFF RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001C55")]
    [GenerateBinarySerialization]
    public sealed class BattlePassDocumentLimitData
    {
        [Token(Token = "0x400A5D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("nextResetTime")]
        public int NextResetTime;

        [Token(Token = "0x400A5D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [JsonProperty("remainingLimit")]
        public int RemainingLimit;

        [Token(Token = "0x400A5D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("totalLimit")]
        public int TotalLimit;

        [Token(Token = "0x400A5D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [JsonProperty("resetInterval")]
        public int ResetInterval;

        [Token(Token = "0x600BC00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BattlePassDocumentLimitData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC00 token=0x600BC00 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001C56")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A5D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A5D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<ECustomizationType, MongoID?>, ECustomizationType> _003C_003E9__0_0;

        [Token(Token = "0x400A5DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<ECustomizationType, MongoID?>, MongoID> _003C_003E9__0_1;

        [Token(Token = "0x400A5DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<MongoID, int>, PrestigeStatusData> _003C_003E9__0_2;

        [Token(Token = "0x400A5DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, MongoID> _003C_003E9__0_3;

        [Token(Token = "0x400A5DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, TaskConditionCounter> _003C_003E9__0_4;

        [Token(Token = "0x400A5DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<BonusDescriptor, Bonus> _003C_003E9__0_5;

        [Token(Token = "0x600BC01")]
        [Address(RVA = "0x8F3B50", Offset = "0x8F2550", VA = "0x1808F3B50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC01 token=0x600BC01 RVA=0x8F3B50");
        }

        [Token(Token = "0x600BC02")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC02 token=0x600BC02 RVA=0x6C2000");
        }

        [Token(Token = "0x600BC03")]
        [Address(RVA = "0x8F3BF0", Offset = "0x8F25F0", VA = "0x1808F3BF0")]
        internal ECustomizationType _003C_002Ector_003Eb__0_0(KeyValuePair<ECustomizationType, MongoID?> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC03 token=0x600BC03 RVA=0x8F3BF0");
        }

        [Token(Token = "0x600BC04")]
        [Address(RVA = "0x8F3C30", Offset = "0x8F2630", VA = "0x1808F3C30")]
        internal MongoID _003C_002Ector_003Eb__0_1(KeyValuePair<ECustomizationType, MongoID?> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC04 token=0x600BC04 RVA=0x8F3C30");
        }

        [Token(Token = "0x600BC05")]
        [Address(RVA = "0x8F3CC0", Offset = "0x8F26C0", VA = "0x1808F3CC0")]
        internal PrestigeStatusData _003C_002Ector_003Eb__0_2(KeyValuePair<MongoID, int> data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC05 token=0x600BC05 RVA=0x8F3CC0");
        }

        [Token(Token = "0x600BC06")]
        [Address(RVA = "0x8F3DA0", Offset = "0x8F27A0", VA = "0x1808F3DA0")]
        internal MongoID _003C_002Ector_003Eb__0_3(KeyValuePair<MongoID, TaskConditionCounterDescriptor> counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC06 token=0x600BC06 RVA=0x8F3DA0");
        }

        [Token(Token = "0x600BC07")]
        [Address(RVA = "0x8F3DF0", Offset = "0x8F27F0", VA = "0x1808F3DF0")]
        internal TaskConditionCounter _003C_002Ector_003Eb__0_4(KeyValuePair<MongoID, TaskConditionCounterDescriptor> counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC07 token=0x600BC07 RVA=0x8F3DF0");
        }

        [Token(Token = "0x600BC08")]
        [Address(RVA = "0x8F3FB0", Offset = "0x8F29B0", VA = "0x1808F3FB0")]
        internal Bonus _003C_002Ector_003Eb__0_5(BonusDescriptor bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC08 token=0x600BC08 RVA=0x8F3FB0");
        }
    }

    [Token(Token = "0x2001C57")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x400A5DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TraderInfo traderInfo;

        [Token(Token = "0x400A5E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Profile _003C_003E4__this;

        [Token(Token = "0x600BC09")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC09 token=0x600BC09 RVA=0x6C2000");
        }

        [Token(Token = "0x600BC0A")]
        [Address(RVA = "0x8F3FD0", Offset = "0x8F29D0", VA = "0x1808F3FD0")]
        internal void _003C_002Ector_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC0A token=0x600BC0A RVA=0x8F3FD0");
        }

        [Token(Token = "0x600BC0B")]
        [Address(RVA = "0x8F4010", Offset = "0x8F2A10", VA = "0x1808F4010")]
        internal void _003C_002Ector_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC0B token=0x600BC0B RVA=0x8F4010");
        }
    }

    [Token(Token = "0x2001C58")]
    [CompilerGenerated]
    private sealed class _003CGetAllPrefabPaths_003Ed__141
        : IEnumerable<ResourceKey>,
            IEnumerable,
            IEnumerator<ResourceKey>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400A5E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A5E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private ResourceKey _003C_003E2__current;

        [Token(Token = "0x400A5E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400A5E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile _003C_003E4__this;

        [Token(Token = "0x400A5E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private bool allCustomization;

        [Token(Token = "0x400A5E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
        public bool _003C_003E3__allCustomization;

        [Token(Token = "0x400A5E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CustomizationSolver _003CcustomizationSolver_003E5__2;

        [Token(Token = "0x400A5E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private BodyCustomization _003Ccustomization_003E5__3;

        [Token(Token = "0x400A5E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Dictionary<EBodyModelPart, MongoID>.Enumerator _003C_003E7__wrap3;

        [Token(Token = "0x400A5EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private IEnumerator<Item> _003C_003E7__wrap4;

        [Token(Token = "0x400A5EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private IEnumerator<ResourceKey> _003C_003E7__wrap5;

        [Token(Token = "0x17001C40")]
        private ResourceKey System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EResourceKey_003E_002ECurrent
        {
            [Token(Token = "0x600BC14")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC14 token=0x600BC14 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001C41")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600BC16")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC16 token=0x600BC16 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600BC0C")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllPrefabPaths_003Ed__141(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC0C token=0x600BC0C RVA=0x76B320");
        }

        [Token(Token = "0x600BC0D")]
        [Address(RVA = "0x8F4050", Offset = "0x8F2A50", VA = "0x1808F4050", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC0D token=0x600BC0D RVA=0x8F4050");
        }

        [Token(Token = "0x600BC0E")]
        [Address(RVA = "0x8F4480", Offset = "0x8F2E80", VA = "0x1808F4480", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC0E token=0x600BC0E RVA=0x8F4480");
        }

        [Token(Token = "0x600BC0F")]
        [Address(RVA = "0x8F5450", Offset = "0x8F3E50", VA = "0x1808F5450")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC0F token=0x600BC0F RVA=0x8F5450");
        }

        [Token(Token = "0x600BC10")]
        [Address(RVA = "0x8F54A0", Offset = "0x8F3EA0", VA = "0x1808F54A0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC10 token=0x600BC10 RVA=0x8F54A0");
        }

        [Token(Token = "0x600BC11")]
        [Address(RVA = "0x8F5500", Offset = "0x8F3F00", VA = "0x1808F5500")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC11 token=0x600BC11 RVA=0x8F5500");
        }

        [Token(Token = "0x600BC12")]
        [Address(RVA = "0x8F5560", Offset = "0x8F3F60", VA = "0x1808F5560")]
        private void _003C_003Em__Finally4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC12 token=0x600BC12 RVA=0x8F5560");
        }

        [Token(Token = "0x600BC13")]
        [Address(RVA = "0x8F55C0", Offset = "0x8F3FC0", VA = "0x1808F55C0")]
        private void _003C_003Em__Finally5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC13 token=0x600BC13 RVA=0x8F55C0");
        }

        [Token(Token = "0x600BC15")]
        [Address(RVA = "0x8F5620", Offset = "0x8F4020", VA = "0x1808F5620", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC15 token=0x600BC15 RVA=0x8F5620");
        }

        [Token(Token = "0x600BC17")]
        [Address(RVA = "0x8F5660", Offset = "0x8F4060", VA = "0x1808F5660", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ResourceKey> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EResourceKey_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC17 token=0x600BC17 RVA=0x8F5660");
        }

        [Token(Token = "0x600BC18")]
        [Address(RVA = "0x8F5660", Offset = "0x8F4060", VA = "0x1808F5660", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC18 token=0x600BC18 RVA=0x8F5660");
        }
    }

    [Token(Token = "0x400A54E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x400A54F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly string AccountId;

    [Token(Token = "0x400A550")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly MongoID? PetId;

    [Token(Token = "0x400A551")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public readonly float KarmaValue;

    [Token(Token = "0x400A552")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly ProfileInfo Info;

    [Token(Token = "0x400A553")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public BodyCustomization Customization;

    [Token(Token = "0x400A554")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly HashSet<string> UnlockedLocations;

    [Token(Token = "0x400A555")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly Encyclopedia Encyclopedia;

    [Token(Token = "0x400A556")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public HealthInfo Health;

    [Token(Token = "0x400A557")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public Inventory Inventory;

    [Token(Token = "0x400A558")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public InsuredProfileItems[] InsuredItems;

    [Token(Token = "0x400A559")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public SkillManager Skills;

    [Token(Token = "0x400A55A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly NotesManager Notes;

    [Token(Token = "0x400A55B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public readonly Dictionary<MongoID, TaskConditionCounter> TaskConditionCounters;

    [Token(Token = "0x400A55C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public List<QuestStatusData> QuestsData;

    [Token(Token = "0x400A55D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public readonly Dictionary<MongoID, int> AchievementsData;

    [Token(Token = "0x400A55E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public readonly IReadOnlyList<PrestigeStatusData> PrestigeData;

    [Token(Token = "0x400A55F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public readonly SeasonalRewardsContainer SeasonalRewards;

    [Token(Token = "0x400A560")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public readonly ProfileVariablesStorage ProfileVariables;

    [Token(Token = "0x400A561")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public readonly PerkManager Perks;

    [Token(Token = "0x400A562")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public readonly EndingInfo Ending;

    [Token(Token = "0x400A563")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private readonly Dictionary<MongoID, TraderInfo> TradersInfo__BackingField;

    [Token(Token = "0x400A564")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public readonly UnlockedInfo UnlockedRecipeInfo;

    [Token(Token = "0x400A565")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public readonly MoneyTransferLimitData TransferLimitData;

    [Token(Token = "0x400A566")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public readonly IReadOnlyDictionary<MongoID, BattlePassDocumentLimitData> BattlePassDocumentLimits;

    [Token(Token = "0x400A567")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private readonly HashSet<MongoID> _battlePassDocumentsPickedInRaid;

    [Token(Token = "0x400A568")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private readonly Dictionary<MongoID, bool> _completableItems;

    [Token(Token = "0x400A569")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public readonly QuestNotesData QuestNotes;

    [Token(Token = "0x400A56A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private readonly BindableList<MongoID> _readQuestData;

    [Token(Token = "0x400A56B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public Bonus[] Bonuses;

    [Token(Token = "0x400A56C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public readonly BattlePassController BattlePass;

    [Token(Token = "0x400A56D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public readonly HideoutInfo Hideout;

    [Token(Token = "0x400A56E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public readonly ProfileRagfairInfo RagfairInfo;

    [Token(Token = "0x400A56F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public readonly Dictionary<ECustomizationType, MongoID> MetaCustomization;

    [Token(Token = "0x400A570")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    public readonly WishlistManager WishlistManager;

    [Token(Token = "0x400A571")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private BonusController BonusController__BackingField;

    [Token(Token = "0x400A572")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private readonly Dictionary<MongoID, int> _profileVariables;

    [Token(Token = "0x400A573")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private FenceTraderInfo FenceInfo__BackingField;

    [Token(Token = "0x400A574")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private Action<string, string> m_OnItemZoneDropped;

    [Token(Token = "0x400A575")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private Action<TraderInfo> m_OnTraderStandingChanged;

    [Token(Token = "0x400A576")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action<TraderInfo> m_OnTraderLoyaltyChanged;

    [Token(Token = "0x400A577")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Action<MongoID, bool> m_OnCompletableItemValueChanged;

    [Token(Token = "0x400A578")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public readonly ProfileStatsSeparator Stats;

    [Token(Token = "0x400A579")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    public readonly Dictionary<MongoID, int> CheckedMagazines;

    [Token(Token = "0x400A57A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    public readonly List<MongoID> CheckedChambers;

    [Token(Token = "0x17001C1B")]
    public bool IsStreamerModeAvailable
    {
        [Token(Token = "0x600BB64")]
        [Address(RVA = "0x8EC450", Offset = "0x8EAE50", VA = "0x1808EC450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB64 token=0x600BB64 RVA=0x8EC450"); }
    }

    [Token(Token = "0x17001C1C")]
    public string CorrectedNickname
    {
        [Token(Token = "0x600BB65")]
        [Address(RVA = "0x8EC470", Offset = "0x8EAE70", VA = "0x1808EC470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB65 token=0x600BB65 RVA=0x8EC470"); }
    }

    [Token(Token = "0x17001C1D")]
    public Dictionary<MongoID, TraderInfo> TradersInfo
    {
        [Token(Token = "0x600BB6B")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BB6B nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TradersInfo__BackingField;
        }
    }

    [Token(Token = "0x17001C1E")]
    public IReadOnlyDictionary<MongoID, bool> CompletableItems
    {
        [Token(Token = "0x600BB6C")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB6C token=0x600BB6C RVA=0x722FA0"); }
    }

    [Token(Token = "0x17001C1F")]
    public IBindableList<MongoID> ReadQuestData
    {
        [Token(Token = "0x600BB6D")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB6D token=0x600BB6D RVA=0x723080"); }
    }

    [Token(Token = "0x17001C20")]
    public BonusController BonusController
    {
        [Token(Token = "0x600BB6F")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BB6F nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BonusController__BackingField;
        }
        [Token(Token = "0x600BB70")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB70 token=0x600BB70 RVA=0x809550"); }
    }

    [Token(Token = "0x17001C21")]
    public string Nickname
    {
        [Token(Token = "0x600BB71")]
        [Address(RVA = "0x8ECAF0", Offset = "0x8EB4F0", VA = "0x1808ECAF0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB71 token=0x600BB71 RVA=0x8ECAF0"); }
    }

    [Token(Token = "0x17001C22")]
    public string ProfileId
    {
        [Token(Token = "0x600BB72")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "13")]
        get
        {
            // Reimplemented token=0x0600BB72 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Token(Token = "0x17001C23")]
    public IInventoryProfileSkillInfo SkillsInfo
    {
        [Token(Token = "0x600BB73")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB73 token=0x600BB73 RVA=0x702D60"); }
    }

    [Token(Token = "0x17001C24")]
    public Inventory InventoryInfo
    {
        [Token(Token = "0x600BB74")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "12")]
        get
        {
            // Reimplemented token=0x0600BB74 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inventory;
        }
    }

    [Token(Token = "0x17001C25")]
    public int Experience
    {
        [Token(Token = "0x600BB75")]
        [Address(RVA = "0x8ECB10", Offset = "0x8EB510", VA = "0x1808ECB10", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB75 token=0x600BB75 RVA=0x8ECB10"); }
        [Token(Token = "0x600BB76")]
        [Address(RVA = "0x8ECB30", Offset = "0x8EB530", VA = "0x1808ECB30", Slot = "18")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB76 token=0x600BB76 RVA=0x8ECB30"); }
    }

    [Token(Token = "0x17001C26")]
    public EPlayerSide Side
    {
        [Token(Token = "0x600BB85")]
        [Address(RVA = "0x8ED5D0", Offset = "0x8EBFD0", VA = "0x1808ED5D0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB85 token=0x600BB85 RVA=0x8ED5D0"); }
    }

    [Token(Token = "0x17001C27")]
    public int PrestigeLevel
    {
        [Token(Token = "0x600BB86")]
        [Address(RVA = "0x8ED5F0", Offset = "0x8EBFF0", VA = "0x1808ED5F0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB86 token=0x600BB86 RVA=0x8ED5F0"); }
    }

    [Token(Token = "0x17001C28")]
    private EGameMode EFT_002EIPlayerProfileDataContainer_002EPrestigeGameMode
    {
        [Token(Token = "0x600BB87")]
        [Address(RVA = "0x8ED620", Offset = "0x8EC020", VA = "0x1808ED620", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB87 token=0x600BB87 RVA=0x8ED620"); }
    }

    [Token(Token = "0x17001C29")]
    private EndingInfo EFT_002EIPlayerProfileDataContainer_002EEnding
    {
        [Token(Token = "0x600BB88")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600BB88 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Ending;
        }
    }

    [Token(Token = "0x17001C2A")]
    private string EFT_002EIProfileDataContainer_002EProfileId
    {
        [Token(Token = "0x600BB89")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600BB89 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Token(Token = "0x17001C2B")]
    public FenceTraderInfo FenceInfo
    {
        [Token(Token = "0x600BB8A")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BB8A nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FenceInfo__BackingField;
        }
        [Token(Token = "0x600BB8B")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB8B token=0x600BB8B RVA=0x809630"); }
    }

    [Token(Token = "0x17001C2C")]
    public int MagDrillsMastering
    {
        [Token(Token = "0x600BB8E")]
        [Address(RVA = "0x8EDA40", Offset = "0x8EC440", VA = "0x1808EDA40", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB8E token=0x600BB8E RVA=0x8EDA40"); }
    }

    [Token(Token = "0x17001C2D")]
    public ProfileStats EftStats
    {
        [Token(Token = "0x600BB9B")]
        [Address(RVA = "0x8EE6E0", Offset = "0x8ED0E0", VA = "0x1808EE6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB9B token=0x600BB9B RVA=0x8EE6E0"); }
        [Token(Token = "0x600BB9C")]
        [Address(RVA = "0x8EE7F0", Offset = "0x8ED1F0", VA = "0x1808EE7F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB9C token=0x600BB9C RVA=0x8EE7F0"); }
    }

    [Token(Token = "0x17001C2E")]
    public ProfileStats.ESurvivorClass SurvivorClass
    {
        [Token(Token = "0x600BBA3")]
        [Address(RVA = "0x8EF120", Offset = "0x8EDB20", VA = "0x1808EF120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA3 token=0x600BBA3 RVA=0x8EF120"); }
    }

    [Token(Token = "0x14000218")]
    public event Action<string, string> OnItemZoneDropped
    {
        [Token(Token = "0x600BB8F")]
        [Address(RVA = "0x8EDAB0", Offset = "0x8EC4B0", VA = "0x1808EDAB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB8F token=0x600BB8F RVA=0x8EDAB0"); }
        [Token(Token = "0x600BB90")]
        [Address(RVA = "0x8EDBD0", Offset = "0x8EC5D0", VA = "0x1808EDBD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB90 token=0x600BB90 RVA=0x8EDBD0"); }
    }

    [Token(Token = "0x14000219")]
    public event Action<TraderInfo> OnTraderStandingChanged
    {
        [Token(Token = "0x600BB91")]
        [Address(RVA = "0x8EDCF0", Offset = "0x8EC6F0", VA = "0x1808EDCF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB91 token=0x600BB91 RVA=0x8EDCF0"); }
        [Token(Token = "0x600BB92")]
        [Address(RVA = "0x8EDE10", Offset = "0x8EC810", VA = "0x1808EDE10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB92 token=0x600BB92 RVA=0x8EDE10"); }
    }

    [Token(Token = "0x1400021A")]
    public event Action<TraderInfo> OnTraderLoyaltyChanged
    {
        [Token(Token = "0x600BB93")]
        [Address(RVA = "0x8EDF30", Offset = "0x8EC930", VA = "0x1808EDF30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB93 token=0x600BB93 RVA=0x8EDF30"); }
        [Token(Token = "0x600BB94")]
        [Address(RVA = "0x8EE050", Offset = "0x8ECA50", VA = "0x1808EE050")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB94 token=0x600BB94 RVA=0x8EE050"); }
    }

    [Token(Token = "0x1400021B")]
    public event Action<MongoID, bool> OnCompletableItemValueChanged
    {
        [Token(Token = "0x600BB95")]
        [Address(RVA = "0x8EE170", Offset = "0x8ECB70", VA = "0x1808EE170", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB95 token=0x600BB95 RVA=0x8EE170"); }
        [Token(Token = "0x600BB96")]
        [Address(RVA = "0x8EE290", Offset = "0x8ECC90", VA = "0x1808EE290", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB96 token=0x600BB96 RVA=0x8EE290"); }
    }

    [Token(Token = "0x600BB63")]
    [Address(RVA = "0x8EA3B0", Offset = "0x8E8DB0", VA = "0x1808EA3B0")]
    public Profile(ProfileDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB63 token=0x600BB63 RVA=0x8EA3B0");
    }

    [Token(Token = "0x600BB66")]
    [Address(RVA = "0x8EC560", Offset = "0x8EAF60", VA = "0x1808EC560", Slot = "35")]
    protected virtual ProfileInfo ProfileInfoFactory(ProfileInfoDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB66 token=0x600BB66 RVA=0x8EC560");
    }

    [Token(Token = "0x600BB67")]
    [Address(RVA = "0x8EC5C0", Offset = "0x8EAFC0", VA = "0x1808EC5C0")]
    private void PerksChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB67 token=0x600BB67 RVA=0x8EC5C0");
    }

    [Token(Token = "0x600BB68")]
    [Address(RVA = "0x8EC680", Offset = "0x8EB080", VA = "0x1808EC680")]
    private void SyncPerkBonuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB68 token=0x600BB68 RVA=0x8EC680");
    }

    [Token(Token = "0x600BB69")]
    [Address(RVA = "0x8EC6D0", Offset = "0x8EB0D0", VA = "0x1808EC6D0")]
    public Profile Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB69 token=0x600BB69 RVA=0x8EC6D0");
    }

    [Token(Token = "0x600BB6A")]
    [Address(RVA = "0x8EC7A0", Offset = "0x8EB1A0", VA = "0x1808EC7A0")]
    public Profile CloneForSaveOfflinePVEWithDonor(Profile donorProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB6A token=0x600BB6A RVA=0x8EC7A0");
    }

    [Token(Token = "0x600BB6E")]
    [Address(RVA = "0x8EC890", Offset = "0x8EB290", VA = "0x1808EC890", Slot = "34")]
    public IResult SetCompletableItemValue(MongoID completableItem, bool completed, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB6E token=0x600BB6E RVA=0x8EC890");
    }

    [Token(Token = "0x600BB77")]
    [Address(RVA = "0x8ECB50", Offset = "0x8EB550", VA = "0x1808ECB50")]
    public void SetUpDogTagSlot(MongoID dogTagId, [Optional] ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB77 token=0x600BB77 RVA=0x8ECB50");
    }

    [Token(Token = "0x600BB78")]
    [Address(RVA = "0x8ED040", Offset = "0x8EBA40", VA = "0x1808ED040", Slot = "21")]
    public bool ForgetInEncyclopedia(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB78 token=0x600BB78 RVA=0x8ED040");
    }

    [Token(Token = "0x600BB79")]
    [Address(RVA = "0x8ED080", Offset = "0x8EBA80", VA = "0x1808ED080", Slot = "22")]
    public void LearnInEncyclopedia(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB79 token=0x600BB79 RVA=0x8ED080");
    }

    [Token(Token = "0x600BB7A")]
    [Address(RVA = "0x8ED0C0", Offset = "0x8EBAC0", VA = "0x1808ED0C0")]
    public void MarkQuestDataAsRead(MongoID dataId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB7A token=0x600BB7A RVA=0x8ED0C0");
    }

    [Token(Token = "0x600BB7B")]
    [Address(RVA = "0x8ED110", Offset = "0x8EBB10", VA = "0x1808ED110")]
    public void MarkQuestDataAsUnread(MongoID dataId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB7B token=0x600BB7B RVA=0x8ED110");
    }

    [Token(Token = "0x600BB7C")]
    [Address(RVA = "0x8ED160", Offset = "0x8EBB60", VA = "0x1808ED160")]
    public void MarkQuestNoteAsRead(QuestNote noteId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB7C token=0x600BB7C RVA=0x8ED160");
    }

    [Token(Token = "0x600BB7D")]
    [Address(RVA = "0x8ED190", Offset = "0x8EBB90", VA = "0x1808ED190", Slot = "23")]
    public bool IsCheckedChambers(MongoID weaponId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB7D token=0x600BB7D RVA=0x8ED190");
    }

    [Token(Token = "0x600BB7E")]
    [Address(RVA = "0x8ED230", Offset = "0x8EBC30", VA = "0x1808ED230", Slot = "24")]
    public void CheckChamber(MongoID weaponId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB7E token=0x600BB7E RVA=0x8ED230");
    }

    [Token(Token = "0x600BB7F")]
    [Address(RVA = "0x8ED2B0", Offset = "0x8EBCB0", VA = "0x1808ED2B0", Slot = "25")]
    public void UnCheckChamber(MongoID weaponId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB7F token=0x600BB7F RVA=0x8ED2B0");
    }

    [Token(Token = "0x600BB80")]
    [Address(RVA = "0x8ED350", Offset = "0x8EBD50", VA = "0x1808ED350", Slot = "26")]
    public bool IsCheckedMagazines(MongoID magazineId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB80 token=0x600BB80 RVA=0x8ED350");
    }

    [Token(Token = "0x600BB81")]
    [Address(RVA = "0x8ED3E0", Offset = "0x8EBDE0", VA = "0x1808ED3E0", Slot = "27")]
    public void CheckMagazines(MongoID magazineId, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB81 token=0x600BB81 RVA=0x8ED3E0");
    }

    [Token(Token = "0x600BB82")]
    [Address(RVA = "0x8ED480", Offset = "0x8EBE80", VA = "0x1808ED480", Slot = "28")]
    public void UnCheckMagazines(MongoID magazineId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB82 token=0x600BB82 RVA=0x8ED480");
    }

    [Token(Token = "0x600BB83")]
    [Address(RVA = "0x8ED500", Offset = "0x8EBF00", VA = "0x1808ED500", Slot = "29")]
    public int CheckMagazinesValue(MongoID magazineId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB83 token=0x600BB83 RVA=0x8ED500");
    }

    [Token(Token = "0x600BB84")]
    [Address(RVA = "0x8ED570", Offset = "0x8EBF70", VA = "0x1808ED570")]
    public void AddSessionCounterLong(int examineExperience, CountersCollection.Identifier identifier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB84 token=0x600BB84 RVA=0x8ED570");
    }

    [Token(Token = "0x600BB8C")]
    [Address(RVA = "0x8ED640", Offset = "0x8EC040", VA = "0x1808ED640")]
    public PlayerVisualRepresentation GetVisualEquipmentState(bool firstLevelItemsOnly = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB8C token=0x600BB8C RVA=0x8ED640");
    }

    [Token(Token = "0x600BB8D")]
    [Address(RVA = "0x8ED970", Offset = "0x8EC370", VA = "0x1808ED970")]
    public bool TryGetTraderInfo(string traderId, out TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB8D token=0x600BB8D RVA=0x8ED970");
    }

    [Token(Token = "0x600BB97")]
    [Address(RVA = "0x8EE3B0", Offset = "0x8ECDB0", VA = "0x1808EE3B0")]
    public double GetTraderStanding(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB97 token=0x600BB97 RVA=0x8EE3B0");
    }

    [Token(Token = "0x600BB98")]
    [Address(RVA = "0x8EE400", Offset = "0x8ECE00", VA = "0x1808EE400")]
    public int GetTraderLoyalty(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB98 token=0x600BB98 RVA=0x8EE400");
    }

    [Token(Token = "0x600BB99")]
    [Address(RVA = "0x8EE440", Offset = "0x8ECE40", VA = "0x1808EE440")]
    public int GetExfiltrationPrice(int price, MarkOfUnknown markOfUnknown)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB99 token=0x600BB99 RVA=0x8EE440");
    }

    [Token(Token = "0x600BB9A")]
    [Address(RVA = "0x8EE530", Offset = "0x8ECF30", VA = "0x1808EE530")]
    public TaskConditionCounter GetTaskConditionCounter(IConditional source, MongoID conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB9A token=0x600BB9A RVA=0x8EE530");
    }

    [Token(Token = "0x600BB9D")]
    [Address(RVA = "0x8EE860", Offset = "0x8ED260", VA = "0x1808EE860")]
    public int CheckedMagazineSkillLevel(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB9D token=0x600BB9D RVA=0x8EE860");
    }

    [Token(Token = "0x600BB9E")]
    [Address(RVA = "0x8EE920", Offset = "0x8ED320", VA = "0x1808EE920", Slot = "30")]
    public void AddToCarriedQuestItems(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB9E token=0x600BB9E RVA=0x8EE920");
    }

    [Token(Token = "0x600BB9F")]
    [Address(RVA = "0x8EEAA0", Offset = "0x8ED4A0", VA = "0x1808EEAA0")]
    public int GetBattlePassDocumentLimitRemainingForRaid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB9F token=0x600BB9F RVA=0x8EEAA0");
    }

    [Token(Token = "0x600BBA0")]
    [Address(RVA = "0x8EEBB0", Offset = "0x8ED5B0", VA = "0x1808EEBB0")]
    public IResult CanPickUpBattlePassDocumentInRaid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA0 token=0x600BBA0 RVA=0x8EEBB0");
    }

    [Token(Token = "0x600BBA1")]
    [Address(RVA = "0x8EED50", Offset = "0x8ED750", VA = "0x1808EED50")]
    public void RegisterBattlePassDocumentPickedInRaid(BattlePassItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA1 token=0x600BBA1 RVA=0x8EED50");
    }

    [Token(Token = "0x600BBA2")]
    [Address(RVA = "0x8EEE30", Offset = "0x8ED830", VA = "0x1808EEE30")]
    private IResult ValidateBattlePassDocumentLimitData(out BattlePassDocumentLimitData limitData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA2 token=0x600BBA2 RVA=0x8EEE30");
    }

    [Token(Token = "0x600BBA4")]
    [Address(RVA = "0x8EF170", Offset = "0x8EDB70", VA = "0x1808EF170", Slot = "31")]
    public bool Examined(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA4 token=0x600BBA4 RVA=0x8EF170");
    }

    [Token(Token = "0x600BBA5")]
    [Address(RVA = "0x8EF1C0", Offset = "0x8EDBC0", VA = "0x1808EF1C0", Slot = "32")]
    public bool Examined(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA5 token=0x600BBA5 RVA=0x8EF1C0");
    }

    [Token(Token = "0x600BBA6")]
    [Address(RVA = "0x8EF2A0", Offset = "0x8EDCA0", VA = "0x1808EF2A0")]
    public void LearnAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA6 token=0x600BBA6 RVA=0x8EF2A0");
    }

    [Token(Token = "0x600BBA7")]
    [Address(RVA = "0x8EF630", Offset = "0x8EE030", VA = "0x1808EF630")]
    public void ItemDroppedAtPlace(string itemId, string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA7 token=0x600BBA7 RVA=0x8EF630");
    }

    [Token(Token = "0x600BBA8")]
    [Address(RVA = "0x8EF650", Offset = "0x8EE050", VA = "0x1808EF650")]
    [IteratorStateMachine(typeof(_003CGetAllPrefabPaths_003Ed__141))]
    public IEnumerable<ResourceKey> GetAllPrefabPaths(bool allCustomization = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA8 token=0x600BBA8 RVA=0x8EF650");
    }

    [Token(Token = "0x600BBA9")]
    [Address(RVA = "0x8EF710", Offset = "0x8EE110", VA = "0x1808EF710")]
    public void SetSpawnedInSession(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBA9 token=0x600BBA9 RVA=0x8EF710");
    }

    [Token(Token = "0x600BBAA")]
    [Address(RVA = "0x8EF930", Offset = "0x8EE330", VA = "0x1808EF930")]
    public void SetDefaultFenceInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBAA token=0x600BBAA RVA=0x8EF930");
    }

    [Token(Token = "0x600BBAB")]
    [Address(RVA = "0x8EFAA0", Offset = "0x8EE4A0", VA = "0x1808EFAA0")]
    [CompilerGenerated]
    private bool _003CLearnAll_003Eb__139_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BBAB token=0x600BBAB RVA=0x8EFAA0");
    }
}
