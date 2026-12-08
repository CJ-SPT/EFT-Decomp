// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Weather;
using Il2CppDummyDll;

[Token(Token = "0x2000972")]
public sealed class SeasonsController : Seasons, ISeasonsController, IDisposable
{
    [Token(Token = "0x40037A0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ESeason Season__BackingField;

    [Token(Token = "0x40037A1")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private ESeasonStatus Status__BackingField;

    [Token(Token = "0x40037A2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<ESeasonStatus> m_StatusChangedEvent;

    [Token(Token = "0x17000AF3")]
    public ESeason Season
    {
        [Token(Token = "0x600444E")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600444E nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Season__BackingField;
        }
        [Token(Token = "0x600444F")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600444F nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Season__BackingField = value;
        }
    }

    [Token(Token = "0x17000AF4")]
    public ESeasonStatus Status
    {
        [Token(Token = "0x6004450")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004450 nativeRVA=0xDBB600.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x6004451")]
        [Address(RVA = "0xF0A6B0", Offset = "0xF090B0", VA = "0x180F0A6B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004451 nativeRVA=0xF0A6B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x140000CB")]
    public event Action<ESeasonStatus> StatusChangedEvent
    {
        [Token(Token = "0x6004452")]
        [Address(RVA = "0x1D85C50", Offset = "0x1D84650", VA = "0x181D85C50", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004452 token=0x6004452 RVA=0x1D85C50"); }
        [Token(Token = "0x6004453")]
        [Address(RVA = "0x1D85D60", Offset = "0x1D84760", VA = "0x181D85D60", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004453 token=0x6004453 RVA=0x1D85D60"); }
    }

    [Token(Token = "0x6004454")]
    [Address(RVA = "0x1D85E70", Offset = "0x1D84870", VA = "0x181D85E70")]
    public Task Run(ESeason season, SeasonsSettings seasonsSettings, bool snowWetRendererDisabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004454 token=0x6004454 RVA=0x1D85E70");
    }

    [Token(Token = "0x6004455")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004455 token=0x6004455 RVA=0x6C2000");
    }

    [Token(Token = "0x6004456")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SeasonsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004456 token=0x6004456 RVA=0x6C2000");
    }
}
