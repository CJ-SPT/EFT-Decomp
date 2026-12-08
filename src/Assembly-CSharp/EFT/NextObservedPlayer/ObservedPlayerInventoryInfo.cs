// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B00")]
public sealed class ObservedPlayerInventoryInfo : IInventoryProfileInfo
{
    [Token(Token = "0x2002B01")]
    private class ObservedProfileSkillInfo : IInventoryProfileSkillInfo
    {
        [Token(Token = "0x1700289E")]
        public bool IsSearchDouble
        {
            [Token(Token = "0x6010CC0")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
            get
            {
                // Reimplemented token=0x06010CC0 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x1700289F")]
        public float AttentionExamineValue
        {
            [Token(Token = "0x6010CC1")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CC1 token=0x6010CC1 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x170028A0")]
        public float AttentionEliteLuckySearchValue
        {
            [Token(Token = "0x6010CC2")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CC2 token=0x6010CC2 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x170028A1")]
        public float AttentionLootSpeedValue
        {
            [Token(Token = "0x6010CC3")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CC3 token=0x6010CC3 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x170028A2")]
        public float SearchBuffSpeedValue
        {
            [Token(Token = "0x6010CC4")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "8")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CC4 token=0x6010CC4 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x170028A3")]
        public bool IsTroubleFixingExamineMalfElite
        {
            [Token(Token = "0x6010CC5")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
            get
            {
                // Reimplemented token=0x06010CC5 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170028A4")]
        public bool IsMagDrillsInstantCheck
        {
            [Token(Token = "0x6010CC6")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
            get
            {
                // Reimplemented token=0x06010CC6 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170028A5")]
        public int MagDrillsLevel
        {
            [Token(Token = "0x6010CC7")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
            get
            {
                // Reimplemented token=0x06010CC7 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return 0;
            }
        }

        [Token(Token = "0x6010CC8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ObservedProfileSkillInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CC8 token=0x6010CC8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400ED97")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<MongoID, bool> m_OnCompletableItemValueChanged;

    [Token(Token = "0x400ED98")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Inventory InventoryInfo__BackingField;

    [Token(Token = "0x400ED99")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly IInventoryProfileSkillInfo SkillsInfo__BackingField;

    [Token(Token = "0x400ED9A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int Experience__BackingField;

    [Token(Token = "0x400ED9B")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private readonly int MagDrillsMastering__BackingField;

    [Token(Token = "0x400ED9C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Dictionary<MongoID, Profile.TraderInfo> TradersInfo__BackingField;

    [Token(Token = "0x400ED9D")]
    [FieldOffset(Offset = "0x38")]
    private readonly ObservedPlayerInfoContainer _infoContainer;

    [Token(Token = "0x17002895")]
    public Inventory InventoryInfo
    {
        [Token(Token = "0x6010CA6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010CA6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryInfo__BackingField;
        }
        [Token(Token = "0x6010CA7")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA7 token=0x6010CA7 RVA=0x759C30"); }
    }

    [Token(Token = "0x17002896")]
    public string ProfileId
    {
        [Token(Token = "0x6010CA8")]
        [Address(RVA = "0xFBF9F0", Offset = "0xFBE3F0", VA = "0x180FBF9F0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA8 token=0x6010CA8 RVA=0xFBF9F0"); }
    }

    [Token(Token = "0x17002897")]
    public EPlayerSide Side
    {
        [Token(Token = "0x6010CA9")]
        [Address(RVA = "0xFBFA10", Offset = "0xFBE410", VA = "0x180FBFA10", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA9 token=0x6010CA9 RVA=0xFBFA10"); }
    }

    [Token(Token = "0x17002898")]
    public string Nickname
    {
        [Token(Token = "0x6010CAA")]
        [Address(RVA = "0xFBFA30", Offset = "0xFBE430", VA = "0x180FBFA30", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CAA token=0x6010CAA RVA=0xFBFA30"); }
    }

    [Token(Token = "0x17002899")]
    public IInventoryProfileSkillInfo SkillsInfo
    {
        [Token(Token = "0x6010CAB")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010CAB nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SkillsInfo__BackingField;
        }
    }

    [Token(Token = "0x1700289A")]
    public int Experience
    {
        [Token(Token = "0x6010CAC")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010CAC nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Experience__BackingField;
        }
        [Token(Token = "0x6010CAD")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0", Slot = "12")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010CAD nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Experience__BackingField = value;
        }
    }

    [Token(Token = "0x1700289B")]
    public int MagDrillsMastering
    {
        [Token(Token = "0x6010CAE")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010CAE nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MagDrillsMastering__BackingField;
        }
    }

    [Token(Token = "0x1700289C")]
    public Dictionary<MongoID, Profile.TraderInfo> TradersInfo
    {
        [Token(Token = "0x6010CAF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010CAF nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TradersInfo__BackingField;
        }
    }

    [Token(Token = "0x1700289D")]
    public IReadOnlyDictionary<MongoID, bool> CompletableItems
    {
        [Token(Token = "0x6010CBE")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "27")]
        get
        {
            // Reimplemented token=0x06010CBE nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x1400033B")]
    public event Action<MongoID, bool> OnCompletableItemValueChanged
    {
        [Token(Token = "0x6010CA4")]
        [Address(RVA = "0xFBF7D0", Offset = "0xFBE1D0", VA = "0x180FBF7D0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA4 token=0x6010CA4 RVA=0xFBF7D0"); }
        [Token(Token = "0x6010CA5")]
        [Address(RVA = "0xFBF8E0", Offset = "0xFBE2E0", VA = "0x180FBF8E0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA5 token=0x6010CA5 RVA=0xFBF8E0"); }
    }

    [Token(Token = "0x6010CB0")]
    [Address(RVA = "0xFBFA50", Offset = "0xFBE450", VA = "0x180FBFA50")]
    public ObservedPlayerInventoryInfo(ObservedPlayerInfoContainer infoContainer, Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB0 token=0x6010CB0 RVA=0xFBFA50");
    }

    [Token(Token = "0x6010CB1")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void ReplaceInventory(Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB1 token=0x6010CB1 RVA=0x759C30");
    }

    [Token(Token = "0x6010CB2")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "15")]
    public bool ForgetInEncyclopedia(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB2 token=0x6010CB2 RVA=0x746A10");
    }

    [Token(Token = "0x6010CB3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public void LearnInEncyclopedia(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB3 token=0x6010CB3 RVA=0x6C2000");
    }

    [Token(Token = "0x6010CB4")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
    public bool IsCheckedChambers(MongoID weaponId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB4 token=0x6010CB4 RVA=0x6C3680");
    }

    [Token(Token = "0x6010CB5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public void CheckChamber(MongoID weaponId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB5 token=0x6010CB5 RVA=0x6C2000");
    }

    [Token(Token = "0x6010CB6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void UnCheckChamber(MongoID weaponId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB6 token=0x6010CB6 RVA=0x6C2000");
    }

    [Token(Token = "0x6010CB7")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
    public bool IsCheckedMagazines(MongoID magazineId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB7 token=0x6010CB7 RVA=0x6C3680");
    }

    [Token(Token = "0x6010CB8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void CheckMagazines(MongoID magazineId, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB8 token=0x6010CB8 RVA=0x6C2000");
    }

    [Token(Token = "0x6010CB9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void UnCheckMagazines(MongoID magazineId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CB9 token=0x6010CB9 RVA=0x6C2000");
    }

    [Token(Token = "0x6010CBA")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "23")]
    public int CheckMagazinesValue(MongoID magazineId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CBA token=0x6010CBA RVA=0x6C36F0");
    }

    [Token(Token = "0x6010CBB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    public void AddToCarriedQuestItems(string itemTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CBB token=0x6010CBB RVA=0x6C2000");
    }

    [Token(Token = "0x6010CBC")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
    public bool Examined(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CBC token=0x6010CBC RVA=0x746A10");
    }

    [Token(Token = "0x6010CBD")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "26")]
    public bool Examined(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CBD token=0x6010CBD RVA=0x746A10");
    }

    [Token(Token = "0x6010CBF")]
    [Address(RVA = "0xFBFC50", Offset = "0xFBE650", VA = "0x180FBFC50", Slot = "28")]
    public IResult SetCompletableItemValue(MongoID itemId, bool completed, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CBF token=0x6010CBF RVA=0xFBFC50");
    }
}
