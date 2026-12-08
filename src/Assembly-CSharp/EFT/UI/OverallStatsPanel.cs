// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Counters;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B03")]
public class OverallStatsPanel : UIElement
{
    [Token(Token = "0x2003B04")]
    public enum EStatType
    {
        [Token(Token = "0x40130D3")]
        Overall,

        [Token(Token = "0x40130D4")]
        Pmc,

        [Token(Token = "0x40130D5")]
        Scav,

        [Token(Token = "0x40130D6")]
        Arena,
    }

    [Serializable]
    [Token(Token = "0x2003B05")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40130D7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40130D8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Profile, bool> _003C_003E9__21_0;

        [Token(Token = "0x40130D9")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Profile, bool> _003C_003E9__21_1;

        [Token(Token = "0x60167CF")]
        [Address(RVA = "0x166C210", Offset = "0x166AC10", VA = "0x18166C210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167CF token=0x60167CF RVA=0x166C210");
        }

        [Token(Token = "0x60167D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D0 token=0x60167D0 RVA=0x6C2000");
        }

        [Token(Token = "0x60167D1")]
        [Address(RVA = "0xAD7350", Offset = "0xAD5D50", VA = "0x180AD7350")]
        internal bool _003CShow_003Eb__21_0(Profile p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D1 token=0x60167D1 RVA=0xAD7350");
        }

        [Token(Token = "0x60167D2")]
        [Address(RVA = "0xAB4E90", Offset = "0xAB3890", VA = "0x180AB4E90")]
        internal bool _003CShow_003Eb__21_1(Profile p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D2 token=0x60167D2 RVA=0xAB4E90");
        }
    }

    [Token(Token = "0x40130BE")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _raidsLabel;

    [Token(Token = "0x40130BF")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _runsLabel;

    [Token(Token = "0x40130C0")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _survivedLabel;

    [Token(Token = "0x40130C1")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _survivalRate;

    [Token(Token = "0x40130C2")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _kiaLabel;

    [Token(Token = "0x40130C3")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _averageLifetimeLabel;

    [Token(Token = "0x40130C4")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _miaLabel;

    [Token(Token = "0x40130C5")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _rowSLabel;

    [Token(Token = "0x40130C6")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI _awolLabel;

    [Token(Token = "0x40130C7")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _leaveRateLabel;

    [Token(Token = "0x40130C8")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CustomTextMeshProUGUI _killsLabel;

    [Token(Token = "0x40130C9")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CustomTextMeshProUGUI _kdRatioLabel;

    [Token(Token = "0x40130CA")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private LocalizedText _onlineTimeLabel;

    [Token(Token = "0x40130CB")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private LocalizedText _overallLifetimeLabel;

    [Token(Token = "0x40130CC")]
    [FieldOffset(Offset = "0xE0")]
    private CountersCollection _pmcStats;

    [Token(Token = "0x40130CD")]
    [FieldOffset(Offset = "0xE8")]
    private CountersCollection _scavStats;

    [Token(Token = "0x40130CE")]
    [FieldOffset(Offset = "0xF0")]
    private CountersCollection _overallStats;

    [Token(Token = "0x40130CF")]
    [FieldOffset(Offset = "0xF8")]
    private int _registrationDate;

    [Token(Token = "0x40130D0")]
    [FieldOffset(Offset = "0x100")]
    private long _totalInGameTime;

    [Token(Token = "0x40130D1")]
    [FieldOffset(Offset = "0x108")]
    private bool _selfStats;

    [Token(Token = "0x60167C8")]
    [Address(RVA = "0x166A130", Offset = "0x1668B30", VA = "0x18166A130")]
    public void Show(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C8 token=0x60167C8 RVA=0x166A130");
    }

    [Token(Token = "0x60167C9")]
    [Address(RVA = "0x166A5F0", Offset = "0x1668FF0", VA = "0x18166A5F0")]
    public void Show(
        CountersCollection pmcStats,
        CountersCollection scavStats,
        CountersCollection overallStats,
        int regDate,
        long totalTime,
        bool selfStats
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167C9 token=0x60167C9 RVA=0x166A5F0");
    }

    [Token(Token = "0x60167CA")]
    [Address(RVA = "0x166A760", Offset = "0x1669160", VA = "0x18166A760")]
    public void ToggleChangedHandler(EStatType statType, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167CA token=0x60167CA RVA=0x166A760");
    }

    [Token(Token = "0x60167CB")]
    [Address(RVA = "0x166A7A0", Offset = "0x16691A0", VA = "0x18166A7A0")]
    private void FillStats(CountersCollection counters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167CB token=0x60167CB RVA=0x166A7A0");
    }

    [Token(Token = "0x60167CC")]
    [Address(RVA = "0x166B9A0", Offset = "0x166A3A0", VA = "0x18166B9A0")]
    private static string AvgLifeTimeText(long seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167CC token=0x60167CC RVA=0x166B9A0");
    }

    [Token(Token = "0x60167CD")]
    [Address(RVA = "0x166BB60", Offset = "0x166A560", VA = "0x18166BB60")]
    private void SetOverallLifetime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167CD token=0x60167CD RVA=0x166BB60");
    }

    [Token(Token = "0x60167CE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public OverallStatsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167CE token=0x60167CE RVA=0xBD6320");
    }
}
