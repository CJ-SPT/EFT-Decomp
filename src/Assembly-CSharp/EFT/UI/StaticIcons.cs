// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Communications;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x20037F8")]
public sealed class StaticIcons : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x20037F9")]
    public sealed class ItemTypeToSpriteDictionary : SerializableEnumDictionary<EItemType, Sprite>
    {
        [Token(Token = "0x601573B")]
        [Address(RVA = "0x14DE250", Offset = "0x14DCC50", VA = "0x1814DE250")]
        public ItemTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601573B token=0x601573B RVA=0x14DE250");
        }
    }

    [Serializable]
    [Token(Token = "0x20037FA")]
    public sealed class QuestTypeToSpriteDictionary : SerializableEnumDictionary<QuestTemplate.EQuestType, Sprite>
    {
        [Token(Token = "0x601573C")]
        [Address(RVA = "0x14DE290", Offset = "0x14DCC90", VA = "0x1814DE290")]
        public QuestTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601573C token=0x601573C RVA=0x14DE290");
        }
    }

    [Serializable]
    [Token(Token = "0x20037FB")]
    public sealed class QuestIconTypeToSpriteDictionary : SerializableEnumDictionary<EQuestIconType, Sprite>
    {
        [Token(Token = "0x601573D")]
        [Address(RVA = "0x14DE2D0", Offset = "0x14DCCD0", VA = "0x1814DE2D0")]
        public QuestIconTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601573D token=0x601573D RVA=0x14DE2D0");
        }
    }

    [Serializable]
    [Token(Token = "0x20037FC")]
    public sealed class BuffIdToSpriteDictionary : SerializableEnumDictionary<EBuffId, Sprite>
    {
        [Token(Token = "0x601573E")]
        [Address(RVA = "0x14DE310", Offset = "0x14DCD10", VA = "0x1814DE310")]
        public BuffIdToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601573E token=0x601573E RVA=0x14DE310");
        }
    }

    [Serializable]
    [Token(Token = "0x20037FD")]
    public sealed class SkillIdToSpriteDictionary : SerializableEnumDictionary<ESkillId, Sprite>
    {
        [Token(Token = "0x601573F")]
        [Address(RVA = "0x14DE350", Offset = "0x14DCD50", VA = "0x1814DE350")]
        public SkillIdToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601573F token=0x601573F RVA=0x14DE350");
        }
    }

    [Serializable]
    [Token(Token = "0x20037FE")]
    public sealed class StatGroupIdToSpriteDictionary : SerializableEnumDictionary<EStatGroupId, Sprite>
    {
        [Token(Token = "0x6015740")]
        [Address(RVA = "0x14DE390", Offset = "0x14DCD90", VA = "0x1814DE390")]
        public StatGroupIdToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015740 token=0x6015740 RVA=0x14DE390");
        }
    }

    [Serializable]
    [Token(Token = "0x20037FF")]
    public sealed class DamageResultToSpriteDictionary : SerializableEnumDictionary<DamageStats.EDamageResult, Sprite>
    {
        [Token(Token = "0x6015741")]
        [Address(RVA = "0x14DE3D0", Offset = "0x14DCDD0", VA = "0x1814DE3D0")]
        public DamageResultToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015741 token=0x6015741 RVA=0x14DE3D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003800")]
    public sealed class NotificationIconTypeToSpriteDictionary : SerializableEnumDictionary<ENotificationIconType, Sprite>
    {
        [Token(Token = "0x6015742")]
        [Address(RVA = "0x14DE410", Offset = "0x14DCE10", VA = "0x1814DE410")]
        public NotificationIconTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015742 token=0x6015742 RVA=0x14DE410");
        }
    }

    [Serializable]
    [Token(Token = "0x2003801")]
    public sealed class GestureToSpriteDictionary : SerializableEnumDictionary<EInteraction, Sprite>
    {
        [Token(Token = "0x6015743")]
        [Address(RVA = "0x14DE450", Offset = "0x14DCE50", VA = "0x1814DE450")]
        public GestureToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015743 token=0x6015743 RVA=0x14DE450");
        }
    }

    [Serializable]
    [Token(Token = "0x2003802")]
    public sealed class ItemAttributeIdToSpriteDictionary : SerializableEnumDictionary<EItemAttributeId, Sprite>
    {
        [Token(Token = "0x6015744")]
        [Address(RVA = "0x14DE490", Offset = "0x14DCE90", VA = "0x1814DE490")]
        public ItemAttributeIdToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015744 token=0x6015744 RVA=0x14DE490");
        }
    }

    [Serializable]
    [Token(Token = "0x2003803")]
    public sealed class HealthFactorTypeToSpriteDictionary : SerializableEnumDictionary<EHealthFactorType, Sprite>
    {
        [Token(Token = "0x6015745")]
        [Address(RVA = "0x14DE4D0", Offset = "0x14DCED0", VA = "0x1814DE4D0")]
        public HealthFactorTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015745 token=0x6015745 RVA=0x14DE4D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003804")]
    public sealed class DamageEffectTypeToSpriteDictionary : SerializableEnumDictionary<EDamageEffectType, Sprite>
    {
        [Token(Token = "0x6015746")]
        [Address(RVA = "0x14DE510", Offset = "0x14DCF10", VA = "0x1814DE510")]
        public DamageEffectTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015746 token=0x6015746 RVA=0x14DE510");
        }
    }

    [Serializable]
    [Token(Token = "0x2003805")]
    public sealed class StimulatorBuffTypeToSpriteDictionary : SerializableEnumDictionary<EStimulatorBuffType, Sprite>
    {
        [Token(Token = "0x6015747")]
        [Address(RVA = "0x14DE550", Offset = "0x14DCF50", VA = "0x1814DE550")]
        public StimulatorBuffTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015747 token=0x6015747 RVA=0x14DE550");
        }
    }

    [Serializable]
    [Token(Token = "0x2003806")]
    public sealed class CurrencyTypeToSpriteDictionary : SerializableEnumDictionary<ECurrencyType, Sprite>
    {
        [Token(Token = "0x6015748")]
        [Address(RVA = "0x14DE590", Offset = "0x14DCF90", VA = "0x1814DE590")]
        public CurrencyTypeToSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015748 token=0x6015748 RVA=0x14DE590");
        }
    }

    [Serializable]
    [Token(Token = "0x2003807")]
    public sealed class TraderDialogLineSpriteDictionary : SerializableEnumDictionary<DialogLineTemplate.EDialogLineIconType, Sprite>
    {
        [Token(Token = "0x6015749")]
        [Address(RVA = "0x14DE5D0", Offset = "0x14DCFD0", VA = "0x1814DE5D0")]
        public TraderDialogLineSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015749 token=0x6015749 RVA=0x14DE5D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003808")]
    public sealed class WishlistIconSpriteDictionary : SerializableEnumDictionary<EWishlistGroup, Sprite>
    {
        [Token(Token = "0x601574A")]
        [Address(RVA = "0x14DE610", Offset = "0x14DD010", VA = "0x1814DE610")]
        public WishlistIconSpriteDictionary()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601574A token=0x601574A RVA=0x14DE610");
        }
    }

    [Serializable]
    [Token(Token = "0x2003809")]
    public sealed class FinalIconsDictionaryRegular : SerializableEnumDictionary<EFinalType, Sprite>
    {
        [Token(Token = "0x601574B")]
        [Address(RVA = "0x14DE650", Offset = "0x14DD050", VA = "0x1814DE650")]
        public FinalIconsDictionaryRegular()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601574B token=0x601574B RVA=0x14DE650");
        }
    }

    [Serializable]
    [Token(Token = "0x200380A")]
    public sealed class FinalIconsDictionaryPVE : SerializableEnumDictionary<EFinalType, Sprite>
    {
        [Token(Token = "0x601574C")]
        [Address(RVA = "0x14DE690", Offset = "0x14DD090", VA = "0x1814DE690")]
        public FinalIconsDictionaryPVE()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601574C token=0x601574C RVA=0x14DE690");
        }
    }

    [Serializable]
    [Token(Token = "0x200380B")]
    public sealed class EffectSprites : ISerializationCallbackReceiver
    {
        [Token(Token = "0x4012036")]
        [FieldOffset(Offset = "0x10")]
        public Sprite Painkiller;

        [Token(Token = "0x4012037")]
        [FieldOffset(Offset = "0x18")]
        public Sprite Tremor;

        [Token(Token = "0x4012038")]
        [FieldOffset(Offset = "0x20")]
        public Sprite Fracture;

        [Token(Token = "0x4012039")]
        [FieldOffset(Offset = "0x28")]
        public Sprite Exhaustion;

        [Token(Token = "0x401203A")]
        [FieldOffset(Offset = "0x30")]
        public Sprite TunnelVision;

        [Token(Token = "0x401203B")]
        [FieldOffset(Offset = "0x38")]
        public Sprite Dehydration;

        [Token(Token = "0x401203C")]
        [FieldOffset(Offset = "0x40")]
        public Sprite Contusion;

        [Token(Token = "0x401203D")]
        [FieldOffset(Offset = "0x48")]
        public Sprite Wound;

        [Token(Token = "0x401203E")]
        [FieldOffset(Offset = "0x50")]
        public Sprite LightBleeding;

        [Token(Token = "0x401203F")]
        [FieldOffset(Offset = "0x58")]
        public Sprite HeavyBleeding;

        [Token(Token = "0x4012040")]
        [FieldOffset(Offset = "0x60")]
        public Sprite Pain;

        [Token(Token = "0x4012041")]
        [FieldOffset(Offset = "0x68")]
        public Sprite Berserk;

        [Token(Token = "0x4012042")]
        [FieldOffset(Offset = "0x70")]
        public Sprite Stun;

        [Token(Token = "0x4012043")]
        [FieldOffset(Offset = "0x78")]
        public Sprite StimulatorBuff;

        [Token(Token = "0x4012044")]
        [FieldOffset(Offset = "0x80")]
        public Sprite StimulatorDebuff;

        [Token(Token = "0x4012045")]
        [FieldOffset(Offset = "0x88")]
        public Sprite ChronicStaminaFatigue;

        [Token(Token = "0x4012046")]
        [FieldOffset(Offset = "0x90")]
        public Sprite Encumbered;

        [Token(Token = "0x4012047")]
        [FieldOffset(Offset = "0x98")]
        public Sprite OverEncumbered;

        [Token(Token = "0x4012048")]
        [FieldOffset(Offset = "0xA0")]
        public Sprite Intoxication;

        [Token(Token = "0x4012049")]
        [FieldOffset(Offset = "0xA8")]
        public Sprite LethalIntoxication;

        [Token(Token = "0x401204A")]
        [FieldOffset(Offset = "0xB0")]
        public Sprite ImmunityPreventedContamination;

        [Token(Token = "0x401204B")]
        [FieldOffset(Offset = "0xB8")]
        public Sprite HalloweenBuff;

        [Token(Token = "0x401204C")]
        [FieldOffset(Offset = "0xC0")]
        public Sprite MisfireEffect;

        [Token(Token = "0x401204D")]
        [FieldOffset(Offset = "0xC8")]
        public Sprite PanicEffect;

        [Token(Token = "0x401204E")]
        [FieldOffset(Offset = "0xD0")]
        public Sprite MildMusclePain;

        [Token(Token = "0x401204F")]
        [FieldOffset(Offset = "0xD8")]
        public Sprite SevereMusclePain;

        [Token(Token = "0x4012050")]
        [FieldOffset(Offset = "0xE0")]
        public Sprite ZombieInfection;

        [Token(Token = "0x4012051")]
        [FieldOffset(Offset = "0xE8")]
        public Sprite Frostbite;

        [Token(Token = "0x4012052")]
        [FieldOffset(Offset = "0xF0")]
        public Sprite FrostbiteStrong;

        [Token(Token = "0x4012053")]
        [FieldOffset(Offset = "0xF8")]
        public Sprite TearGasWeak;

        [Token(Token = "0x4012054")]
        [FieldOffset(Offset = "0x100")]
        public Sprite TearGasStrong;

        [NonSerialized]
        [Token(Token = "0x4012055")]
        [FieldOffset(Offset = "0x108")]
        public readonly Dictionary<Type, Sprite> EffectIcons;

        [Token(Token = "0x601574D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601574D token=0x601574D RVA=0x6C2000");
        }

        [Token(Token = "0x601574E")]
        [Address(RVA = "0x14DE6D0", Offset = "0x14DD0D0", VA = "0x1814DE6D0", Slot = "5")]
        private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601574E token=0x601574E RVA=0x14DE6D0");
        }

        [Token(Token = "0x601574F")]
        [Address(RVA = "0x14DF890", Offset = "0x14DE290", VA = "0x1814DF890")]
        public EffectSprites()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601574F token=0x601574F RVA=0x14DF890");
        }
    }

    [Token(Token = "0x4012016")]
    public const string ASSET_NAME = "Static Icons";

    [Token(Token = "0x4012017")]
    [FieldOffset(Offset = "0x18")]
    public ItemTypeToSpriteDictionary ItemTypeSprites;

    [Token(Token = "0x4012018")]
    [FieldOffset(Offset = "0x20")]
    public QuestTypeToSpriteDictionary QuestTypeSprites;

    [Token(Token = "0x4012019")]
    [FieldOffset(Offset = "0x28")]
    public QuestIconTypeToSpriteDictionary QuestIconTypeSprites;

    [Token(Token = "0x401201A")]
    [FieldOffset(Offset = "0x30")]
    public BuffIdToSpriteDictionary BuffIdSprites;

    [Token(Token = "0x401201B")]
    [FieldOffset(Offset = "0x38")]
    public SkillIdToSpriteDictionary SkillIdSprites;

    [Token(Token = "0x401201C")]
    [FieldOffset(Offset = "0x40")]
    public StatGroupIdToSpriteDictionary StatGroupSprites;

    [Token(Token = "0x401201D")]
    [FieldOffset(Offset = "0x48")]
    public DamageResultToSpriteDictionary DamageResultSprites;

    [Token(Token = "0x401201E")]
    [FieldOffset(Offset = "0x50")]
    public NotificationIconTypeToSpriteDictionary NotificationSprites;

    [Token(Token = "0x401201F")]
    [FieldOffset(Offset = "0x58")]
    public GestureToSpriteDictionary GestureSprites;

    [Token(Token = "0x4012020")]
    [FieldOffset(Offset = "0x60")]
    public TraderDialogLineSpriteDictionary DialogLineSprites;

    [Token(Token = "0x4012021")]
    [FieldOffset(Offset = "0x68")]
    public WishlistIconSpriteDictionary WishlistSprites;

    [Token(Token = "0x4012022")]
    [FieldOffset(Offset = "0x70")]
    public WishlistIconSpriteDictionary WishlistSpritesOutline;

    [Token(Token = "0x4012023")]
    [FieldOffset(Offset = "0x78")]
    public FinalIconsDictionaryRegular FinalIconsRegular;

    [Token(Token = "0x4012024")]
    [FieldOffset(Offset = "0x80")]
    public FinalIconsDictionaryPVE FinalIconsPVE;

    [Token(Token = "0x4012025")]
    [FieldOffset(Offset = "0x88")]
    [Header("Attributes")]
    public ItemAttributeIdToSpriteDictionary ItemAttributeSprites;

    [Token(Token = "0x4012026")]
    [FieldOffset(Offset = "0x90")]
    public HealthFactorTypeToSpriteDictionary HealEffectSprites;

    [Token(Token = "0x4012027")]
    [FieldOffset(Offset = "0x98")]
    public DamageEffectTypeToSpriteDictionary DamageEffectSprites;

    [Token(Token = "0x4012028")]
    [FieldOffset(Offset = "0xA0")]
    public StimulatorBuffTypeToSpriteDictionary StimulatorBuffSprites;

    [Token(Token = "0x4012029")]
    [FieldOffset(Offset = "0xA8")]
    [Header("Currencies")]
    public CurrencyTypeToSpriteDictionary CurrencyTypeSmallSprites;

    [Token(Token = "0x401202A")]
    [FieldOffset(Offset = "0xB0")]
    public CurrencyTypeToSpriteDictionary CurrencyTypeBigSprites;

    [Token(Token = "0x401202B")]
    [FieldOffset(Offset = "0xB8")]
    public Sprite BarterSign;

    [Token(Token = "0x401202C")]
    [FieldOffset(Offset = "0xC0")]
    [Header("Misc")]
    public Sprite YesCheck;

    [Token(Token = "0x401202D")]
    [FieldOffset(Offset = "0xC8")]
    public Sprite NoCheck;

    [Token(Token = "0x401202E")]
    [FieldOffset(Offset = "0xD0")]
    public Sprite TogglableOn;

    [Token(Token = "0x401202F")]
    [FieldOffset(Offset = "0xD8")]
    public Sprite TogglableOff;

    [Token(Token = "0x4012030")]
    [FieldOffset(Offset = "0xE0")]
    public Sprite CompletableOn;

    [Token(Token = "0x4012031")]
    [FieldOffset(Offset = "0xE8")]
    public Sprite CompletableOff;

    [Token(Token = "0x4012032")]
    [FieldOffset(Offset = "0xF0")]
    public Sprite OpenHideoutArea;

    [Token(Token = "0x4012033")]
    [FieldOffset(Offset = "0xF8")]
    public Sprite PlayerIconPlaceholder;

    [Token(Token = "0x4012034")]
    [FieldOffset(Offset = "0x100")]
    [Header("Health Effects")]
    public EffectSprites EffectIcons;

    [Token(Token = "0x4012035")]
    [FieldOffset(Offset = "0x108")]
    private HideoutCustomizationIcons _hideoutCustomizationIcons;

    [Token(Token = "0x6015731")]
    [Address(RVA = "0x14DC330", Offset = "0x14DAD30", VA = "0x1814DC330")]
    public bool TryGetFinalSprite(EFinalType finalType, bool isPve, out Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015731 token=0x6015731 RVA=0x14DC330");
    }

    [Token(Token = "0x6015732")]
    [Address(RVA = "0x14DC3C0", Offset = "0x14DADC0", VA = "0x1814DC3C0")]
    public Sprite GetCompletableSprite(bool completed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015732 token=0x6015732 RVA=0x14DC3C0");
    }

    [Token(Token = "0x6015733")]
    [Address(RVA = "0x14DC3E0", Offset = "0x14DADE0", VA = "0x1814DC3E0")]
    [CanBeNull]
    public Sprite GetItemTypeIcon(EItemType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015733 token=0x6015733 RVA=0x14DC3E0");
    }

    [Token(Token = "0x6015734")]
    [Address(RVA = "0x14DC460", Offset = "0x14DAE60", VA = "0x1814DC460")]
    [CanBeNull]
    public Sprite GetSmallCurrencySign(MongoID? templateId, bool nullable = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015734 token=0x6015734 RVA=0x14DC460");
    }

    [Token(Token = "0x6015735")]
    [Address(RVA = "0x14DC560", Offset = "0x14DAF60", VA = "0x1814DC560")]
    public Sprite GetBigCurrencySign(MongoID? templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015735 token=0x6015735 RVA=0x14DC560");
    }

    [Token(Token = "0x6015736")]
    [Address(RVA = "0x14DC640", Offset = "0x14DB040", VA = "0x1814DC640")]
    [CanBeNull]
    public Sprite GetQuestIcon(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015736 token=0x6015736 RVA=0x14DC640");
    }

    [Token(Token = "0x6015737")]
    [Address(RVA = "0x14DCC00", Offset = "0x14DB600", VA = "0x1814DCC00")]
    public Sprite GetAttributeIcon(Enum id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015737 token=0x6015737 RVA=0x14DCC00");
    }

    [Token(Token = "0x6015738")]
    [Address(RVA = "0x14DCFA0", Offset = "0x14DB9A0", VA = "0x1814DCFA0")]
    public Sprite GetStatGroupIcon(EStatGroupId groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015738 token=0x6015738 RVA=0x14DCFA0");
    }

    [Token(Token = "0x6015739")]
    [Address(RVA = "0x14DD160", Offset = "0x14DBB60", VA = "0x1814DD160")]
    public Sprite GetHideoutCustomizationIcon(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015739 token=0x6015739 RVA=0x14DD160");
    }

    [Token(Token = "0x601573A")]
    [Address(RVA = "0x14DD3E0", Offset = "0x14DBDE0", VA = "0x1814DD3E0")]
    public StaticIcons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601573A token=0x601573A RVA=0x14DD3E0");
    }
}
