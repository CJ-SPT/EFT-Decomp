// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Prestige;

[Token(Token = "0x200281B")]
public sealed class PrestigeTemplate
{
    [Token(Token = "0x200281C")]
    public sealed class ItemsTransferConfig
    {
        [Token(Token = "0x200281D")]
        public sealed class TransferStashConfig
        {
            [Token(Token = "0x200281E")]
            public sealed class ItemFilter
            {
                [Token(Token = "0x200281F")]
                [JsonArray]
                public sealed class UnifiedHandbookEntities : GlobalConfiguration.TraderSettings.HandbookEntities
                {
                    [Token(Token = "0x600FA8E")]
                    [Address(RVA = "0xE7D6F0", Offset = "0xE7C0F0", VA = "0x180E7D6F0")]
                    [JsonConstructor]
                    private UnifiedHandbookEntities([JsonProperty("$value")] IEnumerable<object> entities)
                    {
                        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA8E token=0x600FA8E RVA=0xE7D6F0");
                    }

                    [Token(Token = "0x600FA8F")]
                    [Address(RVA = "0xE7D7C0", Offset = "0xE7C1C0", VA = "0x180E7D7C0")]
                    private static IReadOnlyCollection<MongoID> ConvertIds(IEnumerable<object> entities)
                    {
                        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA8F token=0x600FA8F RVA=0xE7D7C0");
                    }
                }

                [Token(Token = "0x400E058")]
                [FieldOffset(Offset = "0x10")]
                private readonly UnifiedHandbookEntities _includedItems;

                [Token(Token = "0x400E059")]
                [FieldOffset(Offset = "0x18")]
                private readonly UnifiedHandbookEntities _excludedItems;

                [Token(Token = "0x600FA8C")]
                [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
                [JsonConstructor]
                private ItemFilter(
                    [JsonProperty("includedItems")] UnifiedHandbookEntities includedItems,
                    [JsonProperty("excludedItems")] UnifiedHandbookEntities excludedItems
                )
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA8C token=0x600FA8C RVA=0x6FF8D0");
                }

                [Token(Token = "0x600FA8D")]
                [Address(RVA = "0xE7D680", Offset = "0xE7C080", VA = "0x180E7D680")]
                public bool Contains(ItemTemplate item)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA8D token=0x600FA8D RVA=0xE7D680");
                }
            }

            [Token(Token = "0x400E056")]
            [FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private readonly Vector2Int Size__BackingField;

            [Token(Token = "0x400E057")]
            [FieldOffset(Offset = "0x18")]
            public readonly ItemFilter Filters;

            [Token(Token = "0x170024B5")]
            public Vector2Int Size
            {
                [Token(Token = "0x600FA8A")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
                [CompilerGenerated]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA8A token=0x600FA8A RVA=0x747140"); }
            }

            [Token(Token = "0x600FA8B")]
            [Address(RVA = "0xE7D610", Offset = "0xE7C010", VA = "0x180E7D610")]
            [JsonConstructor]
            private TransferStashConfig(
                [JsonProperty("xCellCount")] int width,
                [JsonProperty("yCellCount")] int height,
                [JsonProperty("filters")] ItemFilter filters
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA8B token=0x600FA8B RVA=0xE7D610");
            }
        }

        [Token(Token = "0x2002820")]
        public sealed class AbilitiesConfig
        {
            [Token(Token = "0x400E05A")]
            [FieldOffset(Offset = "0x10")]
            public readonly float Multiplier;

            [Token(Token = "0x600FA90")]
            [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
            [JsonConstructor]
            private AbilitiesConfig([JsonProperty("transferMultiplier")] float multiplier)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA90 token=0x600FA90 RVA=0x7262C0");
            }
        }

        [Token(Token = "0x400E053")]
        [FieldOffset(Offset = "0x10")]
        public readonly TransferStashConfig StashConfig;

        [Token(Token = "0x400E054")]
        [FieldOffset(Offset = "0x18")]
        public readonly AbilitiesConfig Skills;

        [Token(Token = "0x400E055")]
        [FieldOffset(Offset = "0x20")]
        public readonly AbilitiesConfig Mastering;

        [Token(Token = "0x600FA89")]
        [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
        [JsonConstructor]
        private ItemsTransferConfig(
            [JsonProperty("stashConfig")] TransferStashConfig stashConfig,
            [JsonProperty("skillConfig")] AbilitiesConfig skills,
            [JsonProperty("masteringConfig")] AbilitiesConfig mastering
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA89 token=0x600FA89 RVA=0x8E6B80");
        }
    }

    [Serializable]
    [Token(Token = "0x2002821")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400E05B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400E05C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<Type, List<Condition>>, Type> _003C_003E9__12_0;

        [Token(Token = "0x400E05D")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<Type, List<Condition>>, IEnumerable<Condition>> _003C_003E9__12_1;

        [Token(Token = "0x600FA91")]
        [Address(RVA = "0xE7DB70", Offset = "0xE7C570", VA = "0x180E7DB70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA91 token=0x600FA91 RVA=0xE7DB70");
        }

        [Token(Token = "0x600FA92")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA92 token=0x600FA92 RVA=0x6C2000");
        }

        [Token(Token = "0x600FA93")]
        [Address(RVA = "0xE7DC10", Offset = "0xE7C610", VA = "0x180E7DC10")]
        internal Type _003C_002Ector_003Eb__12_0(KeyValuePair<Type, List<Condition>> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA93 token=0x600FA93 RVA=0xE7DC10");
        }

        [Token(Token = "0x600FA94")]
        [Address(RVA = "0xE7DC50", Offset = "0xE7C650", VA = "0x180E7DC50")]
        internal IEnumerable<Condition> _003C_002Ector_003Eb__12_1(KeyValuePair<Type, List<Condition>> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA94 token=0x600FA94 RVA=0xE7DC50");
        }
    }

    [Token(Token = "0x400E04C")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID Id;

    [Token(Token = "0x400E04D")]
    [FieldOffset(Offset = "0x28")]
    public readonly ImageData Icon;

    [Token(Token = "0x400E04E")]
    [FieldOffset(Offset = "0x30")]
    public readonly ImageData Image;

    [Token(Token = "0x400E04F")]
    [FieldOffset(Offset = "0x38")]
    public readonly IReadOnlyList<Condition> Conditions;

    [Token(Token = "0x400E050")]
    [FieldOffset(Offset = "0x40")]
    public readonly IReadOnlyList<PrestigeReward> Rewards;

    [Token(Token = "0x400E051")]
    [FieldOffset(Offset = "0x48")]
    public readonly ItemsTransferConfig TransferConfig;

    [Token(Token = "0x400E052")]
    [FieldOffset(Offset = "0x50")]
    public readonly IReadOnlyDictionary<Type, IEnumerable<Condition>> SortedConditions;

    [Token(Token = "0x170024B3")]
    public string Title
    {
        [Token(Token = "0x600FA86")]
        [Address(RVA = "0xE7CB00", Offset = "0xE7B500", VA = "0x180E7CB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA86 token=0x600FA86 RVA=0xE7CB00"); }
    }

    [Token(Token = "0x170024B4")]
    public string Description
    {
        [Token(Token = "0x600FA87")]
        [Address(RVA = "0xE7CC20", Offset = "0xE7B620", VA = "0x180E7CC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA87 token=0x600FA87 RVA=0xE7CC20"); }
    }

    [Token(Token = "0x600FA88")]
    [Address(RVA = "0xE7CD40", Offset = "0xE7B740", VA = "0x180E7CD40")]
    [JsonConstructor]
    private PrestigeTemplate(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("image")] string iconUrl,
        [JsonProperty("bigImage")] string imageUrl,
        [JsonProperty("conditions")] List<Condition> conditions,
        [JsonProperty("rewards")] List<PrestigeReward> rewards,
        [JsonProperty("transferConfigs")] ItemsTransferConfig transferConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA88 token=0x600FA88 RVA=0xE7CD40");
    }
}
