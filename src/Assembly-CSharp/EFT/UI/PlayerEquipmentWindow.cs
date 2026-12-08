// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.Health;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CCD")]
public sealed class PlayerEquipmentWindow : Window<PlayerEquipmentWindowContext>
{
    [Token(Token = "0x2003CCE")]
    private sealed class PreviewInventoryProfileInfo : IInventoryProfileInfo
    {
        [Token(Token = "0x4013A43")]
        [FieldOffset(Offset = "0x10")]
        private readonly Profile _profile;

        [Token(Token = "0x4013A44")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Action<MongoID, bool> m_OnCompletableItemValueChanged;

        [Token(Token = "0x4013A45")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private Inventory InventoryInfo__BackingField;

        [Token(Token = "0x17003AA7")]
        public Inventory InventoryInfo
        {
            [Token(Token = "0x60171D4")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060171D4 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.InventoryInfo__BackingField;
            }
            [Token(Token = "0x60171D5")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D5 token=0x60171D5 RVA=0x710A20"); }
        }

        [Token(Token = "0x17003AA8")]
        public string ProfileId
        {
            [Token(Token = "0x60171D6")]
            [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D6 token=0x60171D6 RVA=0xC93B80"); }
        }

        [Token(Token = "0x17003AA9")]
        public EPlayerSide Side
        {
            [Token(Token = "0x60171D7")]
            [Address(RVA = "0x176DC20", Offset = "0x176C620", VA = "0x18176DC20", Slot = "8")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D7 token=0x60171D7 RVA=0x176DC20"); }
        }

        [Token(Token = "0x17003AAA")]
        public string Nickname
        {
            [Token(Token = "0x60171D8")]
            [Address(RVA = "0x176DC50", Offset = "0x176C650", VA = "0x18176DC50", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D8 token=0x60171D8 RVA=0x176DC50"); }
        }

        [Token(Token = "0x17003AAB")]
        public IInventoryProfileSkillInfo SkillsInfo
        {
            [Token(Token = "0x60171D9")]
            [Address(RVA = "0x8BE800", Offset = "0x8BD200", VA = "0x1808BE800", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D9 token=0x60171D9 RVA=0x8BE800"); }
        }

        [Token(Token = "0x17003AAC")]
        public int Experience
        {
            [Token(Token = "0x60171DA")]
            [Address(RVA = "0x176DC80", Offset = "0x176C680", VA = "0x18176DC80", Slot = "11")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171DA token=0x60171DA RVA=0x176DC80"); }
            [Token(Token = "0x60171DB")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171DB token=0x60171DB RVA=0x6C2000"); }
        }

        [Token(Token = "0x17003AAD")]
        public int MagDrillsMastering
        {
            [Token(Token = "0x60171DC")]
            [Address(RVA = "0x176DCB0", Offset = "0x176C6B0", VA = "0x18176DCB0", Slot = "13")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171DC token=0x60171DC RVA=0x176DCB0"); }
        }

        [Token(Token = "0x17003AAE")]
        public Dictionary<MongoID, Profile.TraderInfo> TradersInfo
        {
            [Token(Token = "0x60171DD")]
            [Address(RVA = "0x176DCD0", Offset = "0x176C6D0", VA = "0x18176DCD0", Slot = "14")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171DD token=0x60171DD RVA=0x176DCD0"); }
        }

        [Token(Token = "0x17003AAF")]
        public IReadOnlyDictionary<MongoID, bool> CompletableItems
        {
            [Token(Token = "0x60171EA")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "27")]
            get
            {
                // Reimplemented token=0x060171EA nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x140004A5")]
        public event Action<MongoID, bool> OnCompletableItemValueChanged
        {
            [Token(Token = "0x60171D2")]
            [Address(RVA = "0x176DA00", Offset = "0x176C400", VA = "0x18176DA00", Slot = "4")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D2 token=0x60171D2 RVA=0x176DA00"); }
            [Token(Token = "0x60171D3")]
            [Address(RVA = "0x176DB10", Offset = "0x176C510", VA = "0x18176DB10", Slot = "5")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D3 token=0x60171D3 RVA=0x176DB10"); }
        }

        [Token(Token = "0x60171D1")]
        [Address(RVA = "0x176D940", Offset = "0x176C340", VA = "0x18176D940")]
        public PreviewInventoryProfileInfo(Profile profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D1 token=0x60171D1 RVA=0x176D940");
        }

        [Token(Token = "0x60171DE")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "15")]
        public bool ForgetInEncyclopedia(MongoID itemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171DE token=0x60171DE RVA=0x746A10");
        }

        [Token(Token = "0x60171DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
        public void LearnInEncyclopedia(MongoID itemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171DF token=0x60171DF RVA=0x6C2000");
        }

        [Token(Token = "0x60171E0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        public bool IsCheckedChambers(MongoID weaponId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E0 token=0x60171E0 RVA=0x6C3680");
        }

        [Token(Token = "0x60171E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
        public void CheckChamber(MongoID weaponId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E1 token=0x60171E1 RVA=0x6C2000");
        }

        [Token(Token = "0x60171E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
        public void UnCheckChamber(MongoID weaponId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E2 token=0x60171E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60171E3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        public bool IsCheckedMagazines(MongoID magazineId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E3 token=0x60171E3 RVA=0x6C3680");
        }

        [Token(Token = "0x60171E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
        public void CheckMagazines(MongoID magazineId, int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E4 token=0x60171E4 RVA=0x6C2000");
        }

        [Token(Token = "0x60171E5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
        public void UnCheckMagazines(MongoID magazineId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E5 token=0x60171E5 RVA=0x6C2000");
        }

        [Token(Token = "0x60171E6")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "23")]
        public int CheckMagazinesValue(MongoID magazineId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E6 token=0x60171E6 RVA=0x6C36F0");
        }

        [Token(Token = "0x60171E7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
        public void AddToCarriedQuestItems(string itemTemplateId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E7 token=0x60171E7 RVA=0x6C2000");
        }

        [Token(Token = "0x60171E8")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
        public bool Examined(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E8 token=0x60171E8 RVA=0x746A10");
        }

        [Token(Token = "0x60171E9")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "26")]
        public bool Examined(MongoID templateId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171E9 token=0x60171E9 RVA=0x746A10");
        }

        [Token(Token = "0x60171EB")]
        [Address(RVA = "0x176DCF0", Offset = "0x176C6F0", VA = "0x18176DCF0", Slot = "28")]
        public IResult SetCompletableItemValue(MongoID completableItem, bool completed, bool force = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171EB token=0x60171EB RVA=0x176DCF0");
        }

        [Token(Token = "0x60171EC")]
        [Address(RVA = "0x176DD30", Offset = "0x176C730", VA = "0x18176DD30")]
        public void SetInventoryInfo(Inventory inventory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171EC token=0x60171EC RVA=0x176DD30");
        }
    }

    [Token(Token = "0x4013A39")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private EquipmentBuildGear _equipmentPanel;

    [Token(Token = "0x4013A3A")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ContainersPanel _containersPanel;

    [Token(Token = "0x4013A3B")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HealthParametersPanel _healthPanel;

    [Token(Token = "0x4013A3C")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private ChatSpecialIconSettings _iconSettings;

    [Token(Token = "0x4013A3D")]
    [FieldOffset(Offset = "0xE0")]
    private InventoryEquipment _currentEquipment;

    [Token(Token = "0x4013A3E")]
    [FieldOffset(Offset = "0xE8")]
    private DefaultItemContext _equipmentContext;

    [Token(Token = "0x4013A3F")]
    [FieldOffset(Offset = "0xF0")]
    private PlayerEquipmentWindowContext _windowContext;

    [Token(Token = "0x4013A40")]
    [FieldOffset(Offset = "0xF8")]
    private InventoryController _previewInventoryController;

    [Token(Token = "0x4013A41")]
    [FieldOffset(Offset = "0x100")]
    private PreviewInventoryProfileInfo _cachedPreviewProfileInfo;

    [Token(Token = "0x4013A42")]
    [FieldOffset(Offset = "0x108")]
    private Profile _cachedProfile;

    [Token(Token = "0x60171CE")]
    [Address(RVA = "0x176CAE0", Offset = "0x176B4E0", VA = "0x18176CAE0")]
    public PlayerEquipmentWindowContext Show(GroupPlayer groupPlayer, Profile currentPlayerProfile, InsuranceCompany insuranceCompany)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171CE token=0x60171CE RVA=0x176CAE0");
    }

    [Token(Token = "0x60171CF")]
    [Address(RVA = "0x176D6E0", Offset = "0x176C0E0", VA = "0x18176D6E0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171CF token=0x60171CF RVA=0x176D6E0");
    }

    [Token(Token = "0x60171D0")]
    [Address(RVA = "0x176D900", Offset = "0x176C300", VA = "0x18176D900")]
    public PlayerEquipmentWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171D0 token=0x60171D0 RVA=0x176D900");
    }
}
