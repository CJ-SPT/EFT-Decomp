// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Counters;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B00")]
public sealed class OverallScreen : UIElement
{
    [Token(Token = "0x2003B01")]
    public sealed class OverallTabController : UIElementTabController<OverallScreen>
    {
        [Token(Token = "0x40130B4")]
        [FieldOffset(Offset = "0x18")]
        private readonly IEftSession _session;

        [Token(Token = "0x40130B5")]
        [FieldOffset(Offset = "0x20")]
        private readonly Profile _currentProfile;

        [Token(Token = "0x40130B6")]
        [FieldOffset(Offset = "0x28")]
        private readonly Profile[] _allProfiles;

        [Token(Token = "0x40130B7")]
        [FieldOffset(Offset = "0x30")]
        private readonly CountersCollection _overallAccountStats;

        [Token(Token = "0x40130B8")]
        [FieldOffset(Offset = "0x38")]
        [CanBeNull]
        private readonly InventoryController _inventoryController;

        [Token(Token = "0x40130B9")]
        [FieldOffset(Offset = "0x40")]
        private readonly bool _isInMatching;

        [Token(Token = "0x40130BA")]
        [FieldOffset(Offset = "0x41")]
        private readonly bool _canSelectPrestigeDisplay;

        [Token(Token = "0x60167C2")]
        [Address(RVA = "0x1669DD0", Offset = "0x16687D0", VA = "0x181669DD0")]
        public OverallTabController(
            OverallScreen overallTab,
            IEftSession session,
            Profile currentProfile,
            Profile[] allProfiles,
            CountersCollection overallAccountStats,
            [CanBeNull] InventoryController inventoryController,
            bool isInMatching,
            bool canSelectPrestigeDisplay
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C2 token=0x60167C2 RVA=0x1669DD0");
        }

        [Token(Token = "0x60167C3")]
        [Address(RVA = "0x166A030", Offset = "0x1668A30", VA = "0x18166A030", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C3 token=0x60167C3 RVA=0x166A030");
        }
    }

    [Serializable]
    [Token(Token = "0x2003B02")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40130BB")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40130BC")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Profile, bool> _003C_003E9__16_0;

        [Token(Token = "0x40130BD")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Profile, bool> _003C_003E9__16_1;

        [Token(Token = "0x60167C4")]
        [Address(RVA = "0x166A090", Offset = "0x1668A90", VA = "0x18166A090")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C4 token=0x60167C4 RVA=0x166A090");
        }

        [Token(Token = "0x60167C5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C5 token=0x60167C5 RVA=0x6C2000");
        }

        [Token(Token = "0x60167C6")]
        [Address(RVA = "0xAD7350", Offset = "0xAD5D50", VA = "0x180AD7350")]
        internal bool _003CShow_003Eb__16_0(Profile value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C6 token=0x60167C6 RVA=0xAD7350");
        }

        [Token(Token = "0x60167C7")]
        [Address(RVA = "0xAB4E90", Offset = "0xAB3890", VA = "0x180AB4E90")]
        internal bool _003CShow_003Eb__16_1(Profile value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C7 token=0x60167C7 RVA=0xAB4E90");
        }
    }

    [Token(Token = "0x40130A8")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnBackButtonClick;

    [Token(Token = "0x40130A9")]
    [FieldOffset(Offset = "0x78")]
    private Profile[] _profiles;

    [Token(Token = "0x40130AA")]
    [FieldOffset(Offset = "0x80")]
    private Profile _pmcProfile;

    [Token(Token = "0x40130AB")]
    [FieldOffset(Offset = "0x88")]
    private Profile _scavProfile;

    [Token(Token = "0x40130AC")]
    [FieldOffset(Offset = "0x90")]
    private CountersCollection _overallStats;

    [Token(Token = "0x40130AD")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x40130AE")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _overallToggle;

    [Token(Token = "0x40130AF")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _pmcToggle;

    [Token(Token = "0x40130B0")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _scavToggle;

    [Token(Token = "0x40130B1")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private StatisticsSpawn _statsSpawn;

    [Token(Token = "0x40130B2")]
    [FieldOffset(Offset = "0xC0")]
    public InventoryPlayerModelWithStatsWindow PlayerModelWithStatsWindow;

    [Token(Token = "0x40130B3")]
    [FieldOffset(Offset = "0xC8")]
    public OverallStatsPanel OverallStatsPanel;

    [Token(Token = "0x14000484")]
    public event Action OnBackButtonClick
    {
        [Token(Token = "0x60167B7")]
        [Address(RVA = "0x1668EA0", Offset = "0x16678A0", VA = "0x181668EA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167B7 token=0x60167B7 RVA=0x1668EA0"); }
        [Token(Token = "0x60167B8")]
        [Address(RVA = "0x1668F90", Offset = "0x1667990", VA = "0x181668F90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167B8 token=0x60167B8 RVA=0x1668F90"); }
    }

    [Token(Token = "0x60167B9")]
    [Address(RVA = "0x1669080", Offset = "0x1667A80", VA = "0x181669080")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167B9 token=0x60167B9 RVA=0x1669080");
    }

    [Token(Token = "0x60167BA")]
    [Address(RVA = "0x16692D0", Offset = "0x1667CD0", VA = "0x1816692D0")]
    private void Show(
        Profile currentProfile,
        IEftSession session,
        Profile[] allProfiles,
        CountersCollection overallAccountStats,
        [CanBeNull] InventoryController inventoryController,
        bool isInMatching,
        bool canSelectPrestigeDisplay
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167BA token=0x60167BA RVA=0x16692D0");
    }

    [Token(Token = "0x60167BB")]
    [Address(RVA = "0x1669980", Offset = "0x1668380", VA = "0x181669980")]
    private void UpdateStatistics(OverallStatsPanel.EStatType statType, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167BB token=0x60167BB RVA=0x1669980");
    }

    [Token(Token = "0x60167BC")]
    [Address(RVA = "0x1669B60", Offset = "0x1668560", VA = "0x181669B60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167BC token=0x60167BC RVA=0x1669B60");
    }

    [Token(Token = "0x60167BD")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public OverallScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167BD token=0x60167BD RVA=0xBD6320");
    }

    [Token(Token = "0x60167BE")]
    [Address(RVA = "0x1669BE0", Offset = "0x16685E0", VA = "0x181669BE0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_0(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167BE token=0x60167BE RVA=0x1669BE0");
    }

    [Token(Token = "0x60167BF")]
    [Address(RVA = "0x1669CC0", Offset = "0x16686C0", VA = "0x181669CC0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_1(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167BF token=0x60167BF RVA=0x1669CC0");
    }

    [Token(Token = "0x60167C0")]
    [Address(RVA = "0x1669CE0", Offset = "0x16686E0", VA = "0x181669CE0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_2(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C0 token=0x60167C0 RVA=0x1669CE0");
    }

    [Token(Token = "0x60167C1")]
    [Address(RVA = "0x14FDCC0", Offset = "0x14FC6C0", VA = "0x1814FDCC0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__15_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C1 token=0x60167C1 RVA=0x14FDCC0");
    }
}
