// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Repairing;

[Token(Token = "0x200244F")]
public sealed class RepairController
{
    [Token(Token = "0x2002450")]
    private sealed class RepairParameters
    {
        [Token(Token = "0x400CDDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly EBonusType UnlockBonus;

        [Token(Token = "0x400CDE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public readonly EBonusType EfficiencyBonus;

        [Token(Token = "0x400CDE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly ESkillId SkillType;

        [Token(Token = "0x400CDE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly SkillManager _skillManager;

        [Token(Token = "0x400CDE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private readonly double _getWearReducePerLevel;

        [Token(Token = "0x400CDE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CanBeNull]
        private readonly GlobalConfiguration.BuffSettings _buffSettings;

        [Token(Token = "0x400CDE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly SkillManager.BooleanBuff _noWearEliteRepair;

        [Token(Token = "0x17002123")]
        public double GetWearReduce
        {
            [Token(Token = "0x600E552")]
            [Address(RVA = "0xCBFA70", Offset = "0xCBE470", VA = "0x180CBFA70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E552 token=0x600E552 RVA=0xCBFA70"); }
        }

        [Token(Token = "0x17002124")]
        public double GetMaxWearReduce
        {
            [Token(Token = "0x600E553")]
            [Address(RVA = "0xCBFAA0", Offset = "0xCBE4A0", VA = "0x180CBFAA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E553 token=0x600E553 RVA=0xCBFAA0"); }
        }

        [Token(Token = "0x17002125")]
        public bool HasBuffs
        {
            [Token(Token = "0x600E554")]
            [Address(RVA = "0xA53B80", Offset = "0xA52580", VA = "0x180A53B80")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E554 token=0x600E554 RVA=0xA53B80"); }
        }

        [Token(Token = "0x17002126")]
        public int GetSkillLevel
        {
            [Token(Token = "0x600E555")]
            [Address(RVA = "0xCBFAB0", Offset = "0xCBE4B0", VA = "0x180CBFAB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E555 token=0x600E555 RVA=0xCBFAB0"); }
        }

        [Token(Token = "0x17002127")]
        public bool HasEliteNoWearRepair
        {
            [Token(Token = "0x600E556")]
            [Address(RVA = "0xCBFB40", Offset = "0xCBE540", VA = "0x180CBFB40")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E556 token=0x600E556 RVA=0xCBFB40"); }
        }

        [Token(Token = "0x600E557")]
        [Address(RVA = "0xCBFB50", Offset = "0xCBE550", VA = "0x180CBFB50")]
        public RepairParameters(
            SkillManager skillManager,
            EBonusType unlockBonus,
            EBonusType efficiencyBonus,
            ESkillId skillType,
            double getWearReducePerLevel,
            [CanBeNull] GlobalConfiguration.BuffSettings buffSettings,
            SkillManager.BooleanBuff noWearEliteRepair
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E557 token=0x600E557 RVA=0xCBFB50");
        }

        [Token(Token = "0x600E558")]
        [Address(RVA = "0xCBFC70", Offset = "0xCBE670", VA = "0x180CBFC70")]
        public double GetEnhancementBonus(float durabilityToRestorePercent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E558 token=0x600E558 RVA=0xCBFC70");
        }

        [Token(Token = "0x600E559")]
        [Address(RVA = "0xCBFD60", Offset = "0xCBE760", VA = "0x180CBFD60")]
        private double GetHValue(float receiveDurabilityMaxPercent, float receiveDurabilityPercent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E559 token=0x600E559 RVA=0xCBFD60");
        }
    }

    [Token(Token = "0x2002451")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x400CDE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item itemToRepair;

        [Token(Token = "0x600E55A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E55A token=0x600E55A RVA=0x6C2000");
        }

        [Token(Token = "0x600E55B")]
        [Address(RVA = "0xCBFDB0", Offset = "0xCBE7B0", VA = "0x180CBFDB0")]
        internal bool _003CGetSuitableRepairersCollections_003Eb__0(RepairKit repairKit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E55B token=0x600E55B RVA=0xCBFDB0");
        }
    }

    [Token(Token = "0x2002452")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x400CDE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IEnumerable<Item> itemsToRepair;

        [Token(Token = "0x600E55C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E55C token=0x600E55C RVA=0x6C2000");
        }

        [Token(Token = "0x600E55D")]
        [Address(RVA = "0xCBFDE0", Offset = "0xCBE7E0", VA = "0x180CBFDE0")]
        internal bool _003CGetSuitableRepairersCollections_003Eb__0(RepairKit repairKit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E55D token=0x600E55D RVA=0xCBFDE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002453")]
    [CompilerGenerated]
    private struct _003CRepairItemsByRepairKit_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x400CDE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CDE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CDEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RepairController _003C_003E4__this;

        [Token(Token = "0x400CDEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RepairItem[] repairKitsInfo;

        [Token(Token = "0x400CDEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string targetItem;

        [Token(Token = "0x400CDED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E55E")]
        [Address(RVA = "0xCBFE90", Offset = "0xCBE890", VA = "0x180CBFE90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E55E token=0x600E55E RVA=0xCBFE90");
        }

        [Token(Token = "0x600E55F")]
        [Address(RVA = "0xCC0220", Offset = "0xCBEC20", VA = "0x180CC0220", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E55F token=0x600E55F RVA=0xCC0220");
        }
    }

    [Token(Token = "0x400CDCA")]
    private const string WEAPON_TEMPLATE_ID = "5422acb9af1c889c16000029";

    [Token(Token = "0x400CDCB")]
    private const string VEST_TEMPLATE_ID = "57bef4c42459772e8d35a53b";

    [Token(Token = "0x400CDCC")]
    private const string ARMORED_EQUIPMENT_TEMPLATE = "5448e5284bdc2dcb718b4567";

    [Token(Token = "0x400CDCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnSuccessfulRepairChangedEvent;

    [Token(Token = "0x400CDCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly GlobalConfiguration.GlobalSkillsSettings SkillsSettings;

    [Token(Token = "0x400CDCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static readonly float IntellectWearChanceReducePerLevel;

    [Token(Token = "0x400CDD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    public static readonly float WeaponTreatmentWearChanceReducePerLevel;

    [Token(Token = "0x400CDD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly float MinimumLevelToApplyBuff;

    [Token(Token = "0x400CDD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    public static readonly float LightVestWearChanceReducePerLevel;

    [Token(Token = "0x400CDD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static readonly float HeavyVestWearChanceReducePerLevel;

    [Token(Token = "0x400CDD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly RepairParameters _weaponRepairParameters;

    [Token(Token = "0x400CDD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly RepairParameters _lightVestRepairParameters;

    [Token(Token = "0x400CDD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly RepairParameters _heavyVestRepairParameters;

    [Token(Token = "0x400CDD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly RepairParameters _intellectRepairParameters;

    [Token(Token = "0x400CDD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Profile _profile;

    [Token(Token = "0x400CDD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly Inventory _profileInventory;

    [Token(Token = "0x400CDDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Dictionary<string, bool> _profileEncyclopedia;

    [Token(Token = "0x400CDDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly IEftSession _backEndSession;

    [Token(Token = "0x400CDDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private SkillManager _skillManager;

    [Token(Token = "0x400CDDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private List<RepairKit> _preallocatedRepairKits;

    [Token(Token = "0x400CDDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly IEnumerable<Trader> TraderRepairers__BackingField;

    [Token(Token = "0x17002120")]
    public IEnumerable<Trader> TraderRepairers
    {
        [Token(Token = "0x600E53F")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E53F nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TraderRepairers__BackingField;
        }
    }

    [Token(Token = "0x17002121")]
    public bool HasRepairers
    {
        [Token(Token = "0x600E540")]
        [Address(RVA = "0xCBD370", Offset = "0xCBBD70", VA = "0x180CBD370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E540 token=0x600E540 RVA=0xCBD370"); }
    }

    [Token(Token = "0x17002122")]
    private HideoutRepresentation Hideout
    {
        [Token(Token = "0x600E541")]
        [Address(RVA = "0xCBD410", Offset = "0xCBBE10", VA = "0x180CBD410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E541 token=0x600E541 RVA=0xCBD410"); }
    }

    [Token(Token = "0x14000293")]
    public event Action OnSuccessfulRepairChangedEvent
    {
        [Token(Token = "0x600E53D")]
        [Address(RVA = "0xCBD190", Offset = "0xCBBB90", VA = "0x180CBD190")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E53D token=0x600E53D RVA=0xCBD190"); }
        [Token(Token = "0x600E53E")]
        [Address(RVA = "0xCBD280", Offset = "0xCBBC80", VA = "0x180CBD280")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E53E token=0x600E53E RVA=0xCBD280"); }
    }

    [Token(Token = "0x600E542")]
    [Address(RVA = "0xCBD470", Offset = "0xCBBE70", VA = "0x180CBD470")]
    public RepairController(Profile profile, IEftSession backEndSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E542 token=0x600E542 RVA=0xCBD470");
    }

    [Token(Token = "0x600E543")]
    [Address(RVA = "0xCBDCA0", Offset = "0xCBC6A0", VA = "0x180CBDCA0")]
    public bool HasEliteNoWearRepair(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E543 token=0x600E543 RVA=0xCBDCA0");
    }

    [Token(Token = "0x600E544")]
    [Address(RVA = "0xCBDCF0", Offset = "0xCBC6F0", VA = "0x180CBDCF0")]
    private bool HasRepairBonus(Item item, out RepairParameters repairParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E544 token=0x600E544 RVA=0xCBDCF0");
    }

    [Token(Token = "0x600E545")]
    [Address(RVA = "0xCBE120", Offset = "0xCBCB20", VA = "0x180CBE120")]
    public bool IsRepairUnlocked(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E545 token=0x600E545 RVA=0xCBE120");
    }

    [Token(Token = "0x600E546")]
    [Address(RVA = "0xCBE180", Offset = "0xCBCB80", VA = "0x180CBE180")]
    public bool IsEligibleForBuff(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E546 token=0x600E546 RVA=0xCBE180");
    }

    [Token(Token = "0x600E547")]
    [Address(RVA = "0xCBE260", Offset = "0xCBCC60", VA = "0x180CBE260")]
    public IEnumerable<RepairKitsCollection> GetSuitableRepairersCollections(Item itemToRepair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E547 token=0x600E547 RVA=0xCBE260");
    }

    [Token(Token = "0x600E548")]
    [Address(RVA = "0xCBE370", Offset = "0xCBCD70", VA = "0x180CBE370")]
    public IEnumerable<RepairKitsCollection> GetSuitableRepairersCollections(IEnumerable<Item> itemsToRepair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E548 token=0x600E548 RVA=0xCBE370");
    }

    [Token(Token = "0x600E549")]
    [Address(RVA = "0xCBE480", Offset = "0xCBCE80", VA = "0x180CBE480")]
    public double GetRepairPrice(RepairKitTemplate repairKitTemplate, double repairValue, Item itemToRepair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E549 token=0x600E549 RVA=0xCBE480");
    }

    [Token(Token = "0x600E54A")]
    [Address(RVA = "0xCBE8D0", Offset = "0xCBD2D0", VA = "0x180CBE8D0")]
    [AsyncStateMachine(typeof(_003CRepairItemsByRepairKit_003Ed__38))]
    public Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E54A token=0x600E54A RVA=0xCBE8D0");
    }

    [Token(Token = "0x600E54B")]
    [Address(RVA = "0xCBEB10", Offset = "0xCBD510", VA = "0x180CBEB10")]
    public double GetBaseRepairQuality(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E54B token=0x600E54B RVA=0xCBEB10");
    }

    [Token(Token = "0x600E54C")]
    [Address(RVA = "0xCBEC30", Offset = "0xCBD630", VA = "0x180CBEC30")]
    public double GetBaseRepairQualityForDisplay(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E54C token=0x600E54C RVA=0xCBEC30");
    }

    [Token(Token = "0x600E54D")]
    [Address(RVA = "0xCBEDB0", Offset = "0xCBD7B0", VA = "0x180CBEDB0")]
    public double GetBaseRepairPriceCoefficient(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E54D token=0x600E54D RVA=0xCBEDB0");
    }

    [Token(Token = "0x600E54E")]
    [Address(RVA = "0xCBF090", Offset = "0xCBDA90", VA = "0x180CBF090")]
    public bool TryGetEnhancementChance(Item item, float durabilityToRestorePercent, out double enhancementChance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E54E token=0x600E54E RVA=0xCBF090");
    }

    [Token(Token = "0x600E54F")]
    [Address(RVA = "0xCBF280", Offset = "0xCBDC80", VA = "0x180CBF280")]
    public RepairKitsCollection CreateRepairKitsCollection(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E54F token=0x600E54F RVA=0xCBF280");
    }

    [Token(Token = "0x600E550")]
    [Address(RVA = "0xCBF460", Offset = "0xCBDE60", VA = "0x180CBF460")]
    private IEnumerable<RepairKitsCollection> FormRepairKitsCollection(Predicate<RepairKit> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E550 token=0x600E550 RVA=0xCBF460");
    }

    [Token(Token = "0x600E551")]
    [Address(RVA = "0xCBF860", Offset = "0xCBE260", VA = "0x180CBF860")]
    static RepairController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E551 token=0x600E551 RVA=0xCBF860");
    }
}
