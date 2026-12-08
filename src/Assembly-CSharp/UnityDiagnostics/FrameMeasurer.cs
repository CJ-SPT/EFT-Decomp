// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x2001415")]
public class FrameMeasurer : IDisposable
{
    [Token(Token = "0x2001416")]
    public class FrameMeasurerLogger : AbstractLogger
    {
        [Token(Token = "0x2001417")]
        public class Config
        {
            [Token(Token = "0x4007A6E")]
            [FieldOffset(Offset = "0x10")]
            public float AvgStatisticsLogInterval;

            [Token(Token = "0x4007A6F")]
            [FieldOffset(Offset = "0x14")]
            public float NetworkQualityLogInterval;

            [Token(Token = "0x4007A70")]
            [FieldOffset(Offset = "0x18")]
            public float BadFrame;

            [Token(Token = "0x4007A71")]
            [FieldOffset(Offset = "0x1C")]
            public float BadFixedUpdate;

            [Token(Token = "0x4007A72")]
            [FieldOffset(Offset = "0x20")]
            public float BadFrameWithoutFixedUpdates;

            [Token(Token = "0x60082CE")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Config()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082CE token=0x60082CE RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4007A68")]
        [FieldOffset(Offset = "0x48")]
        private BadValueLogTracker<double> _badFrameTracker;

        [Token(Token = "0x4007A69")]
        [FieldOffset(Offset = "0x50")]
        private BadValueLogTracker<double> _badFixedUpdateTracker;

        [Token(Token = "0x4007A6A")]
        [FieldOffset(Offset = "0x58")]
        private BadValueLogTracker<double> _badFrameWithoutFixedUpdatesTracker;

        [Token(Token = "0x4007A6B")]
        [FieldOffset(Offset = "0x60")]
        private Config _config;

        [Token(Token = "0x4007A6C")]
        [FieldOffset(Offset = "0x68")]
        private float _lastAvgStatisticsLogTime;

        [Token(Token = "0x4007A6D")]
        [FieldOffset(Offset = "0x6C")]
        private float _lastNetworkQualityLogTime;

        [Token(Token = "0x60082C8")]
        [Address(RVA = "0x2355790", Offset = "0x2354190", VA = "0x182355790")]
        public FrameMeasurerLogger(Config config)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C8 token=0x60082C8 RVA=0x2355790");
        }

        [Token(Token = "0x60082C9")]
        [Address(RVA = "0x2355AB0", Offset = "0x23544B0", VA = "0x182355AB0")]
        public void TrackFixedUpdate(FrameMeasurer frameMeasurer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C9 token=0x60082C9 RVA=0x2355AB0");
        }

        [Token(Token = "0x60082CA")]
        [Address(RVA = "0x2355B40", Offset = "0x2354540", VA = "0x182355B40")]
        public void TrackUpdate(FrameMeasurer frameMeasurer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082CA token=0x60082CA RVA=0x2355B40");
        }

        [Token(Token = "0x60082CB")]
        [Address(RVA = "0x2355C10", Offset = "0x2354610", VA = "0x182355C10", Slot = "6")]
        public override void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082CB token=0x60082CB RVA=0x2355C10");
        }

        [Token(Token = "0x60082CC")]
        [Address(RVA = "0x2355CC0", Offset = "0x23546C0", VA = "0x182355CC0")]
        public void TryToLogAvgStatistics(FrameMeasurer frameMeasurer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082CC token=0x60082CC RVA=0x2355CC0");
        }

        [Token(Token = "0x60082CD")]
        [Address(RVA = "0x23565A0", Offset = "0x2354FA0", VA = "0x1823565A0")]
        public void TryToLogAvgNetworkQuality(NetworkQuality networkQuality)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082CD token=0x60082CD RVA=0x23565A0");
        }
    }

    [Token(Token = "0x4007A49")]
    [FieldOffset(Offset = "0x0")]
    public static readonly string FIXED_UPDATE;

    [Token(Token = "0x4007A4A")]
    [FieldOffset(Offset = "0x8")]
    public static readonly string SINGLE_FIXED_UPDATE;

    [Token(Token = "0x4007A4B")]
    [FieldOffset(Offset = "0x10")]
    public static readonly string UPDATE;

    [Token(Token = "0x4007A4C")]
    [FieldOffset(Offset = "0x18")]
    public static readonly string GAME_UPDATE;

    [Token(Token = "0x4007A4D")]
    [FieldOffset(Offset = "0x20")]
    public static readonly string RENDER;

    [Token(Token = "0x4007A4E")]
    [FieldOffset(Offset = "0x28")]
    public static readonly string FRAME;

    [Token(Token = "0x4007A4F")]
    [FieldOffset(Offset = "0x30")]
    public static readonly string NET_OUTGOINIG;

    [Token(Token = "0x4007A50")]
    [FieldOffset(Offset = "0x38")]
    public static readonly string PACKETS_OUTGOINIG;

    [Token(Token = "0x4007A51")]
    [FieldOffset(Offset = "0x40")]
    public static readonly string PACKETS_INGOINIG;

    [Token(Token = "0x4007A52")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<double> m_OnFrameLengthReceived;

    [Token(Token = "0x4007A53")]
    [FieldOffset(Offset = "0x18")]
    private double _currentFixedUpdatesBetweenUpdate;

    [Token(Token = "0x4007A54")]
    [FieldOffset(Offset = "0x20")]
    private float _lastUpdateMetricsTime;

    [Token(Token = "0x4007A55")]
    [FieldOffset(Offset = "0x24")]
    private float _updateMetricsInterval;

    [Token(Token = "0x4007A56")]
    [FieldOffset(Offset = "0x28")]
    private float _lastUpdateTimeStamp;

    [Token(Token = "0x4007A57")]
    [FieldOffset(Offset = "0x30")]
    private IMetricsHandler _metrics;

    [Token(Token = "0x4007A58")]
    [FieldOffset(Offset = "0x38")]
    private FrameMeasurerLogger _logger;

    [Token(Token = "0x4007A59")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private int PlayerRTT__BackingField;

    [Token(Token = "0x4007A5A")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private int ServerFixedUpdateTime__BackingField;

    [Token(Token = "0x4007A5B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private int ServerTime__BackingField;

    [Token(Token = "0x4007A5C")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private TimeMeasurer FixedUpdatesBetweenUpdateMeasurer__BackingField;

    [Token(Token = "0x4007A5D")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private TimeMeasurer SingleFixedUpdatesMeasurer__BackingField;

    [Token(Token = "0x4007A5E")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private TimeMeasurer UpdateMeasurer__BackingField;

    [Token(Token = "0x4007A5F")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private TimeMeasurer GameUpdateMeasurer__BackingField;

    [Token(Token = "0x4007A60")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private TimeMeasurer RenderMeasurer__BackingField;

    [Token(Token = "0x4007A61")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private TimeMeasurer GameFrameMeasurer__BackingField;

    [Token(Token = "0x4007A62")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private ValueDiffStatisticsMeasurer NetOutgoingMeasurer__BackingField;

    [Token(Token = "0x4007A63")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private ValueDiffStatisticsMeasurer PacketsOutgoingMeasurer__BackingField;

    [Token(Token = "0x4007A64")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ValueDiffStatisticsMeasurer PacketsIngoingMeasurer__BackingField;

    [Token(Token = "0x4007A65")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private IncrementalMeasurer UpdateCountMeasurer__BackingField;

    [Token(Token = "0x4007A66")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private IncrementalMeasurer FixedUpdateCountMeasurer__BackingField;

    [Token(Token = "0x4007A67")]
    [FieldOffset(Offset = "0xA8")]
    public readonly NetworkQuality NetworkQuality;

    [Token(Token = "0x17001335")]
    public int PlayerRTT
    {
        [Token(Token = "0x60082A4")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082A4 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRTT__BackingField;
        }
        [Token(Token = "0x60082A5")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060082A5 nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRTT__BackingField = value;
        }
    }

    [Token(Token = "0x17001336")]
    public int ServerFixedUpdateTime
    {
        [Token(Token = "0x60082A6")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082A6 nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServerFixedUpdateTime__BackingField;
        }
        [Token(Token = "0x60082A7")]
        [Address(RVA = "0x954C00", Offset = "0x953600", VA = "0x180954C00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060082A7 nativeRVA=0x954C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServerFixedUpdateTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001337")]
    public int ServerTime
    {
        [Token(Token = "0x60082A8")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082A8 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServerTime__BackingField;
        }
        [Token(Token = "0x60082A9")]
        [Address(RVA = "0xE486C0", Offset = "0xE470C0", VA = "0x180E486C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060082A9 nativeRVA=0xE486C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServerTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001338")]
    public TimeMeasurer FixedUpdatesBetweenUpdateMeasurer
    {
        [Token(Token = "0x60082AA")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082AA nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FixedUpdatesBetweenUpdateMeasurer__BackingField;
        }
        [Token(Token = "0x60082AB")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082AB token=0x60082AB RVA=0x7226F0"); }
    }

    [Token(Token = "0x17001339")]
    public TimeMeasurer SingleFixedUpdatesMeasurer
    {
        [Token(Token = "0x60082AC")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082AC nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SingleFixedUpdatesMeasurer__BackingField;
        }
        [Token(Token = "0x60082AD")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082AD token=0x60082AD RVA=0x722760"); }
    }

    [Token(Token = "0x1700133A")]
    public TimeMeasurer UpdateMeasurer
    {
        [Token(Token = "0x60082AE")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082AE nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateMeasurer__BackingField;
        }
        [Token(Token = "0x60082AF")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082AF token=0x60082AF RVA=0x7227D0"); }
    }

    [Token(Token = "0x1700133B")]
    public TimeMeasurer GameUpdateMeasurer
    {
        [Token(Token = "0x60082B0")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082B0 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameUpdateMeasurer__BackingField;
        }
        [Token(Token = "0x60082B1")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082B1 token=0x60082B1 RVA=0x722840"); }
    }

    [Token(Token = "0x1700133C")]
    public TimeMeasurer RenderMeasurer
    {
        [Token(Token = "0x60082B2")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082B2 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RenderMeasurer__BackingField;
        }
        [Token(Token = "0x60082B3")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082B3 token=0x60082B3 RVA=0x7228A0"); }
    }

    [Token(Token = "0x1700133D")]
    public TimeMeasurer GameFrameMeasurer
    {
        [Token(Token = "0x60082B4")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082B4 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameFrameMeasurer__BackingField;
        }
        [Token(Token = "0x60082B5")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082B5 token=0x60082B5 RVA=0x722910"); }
    }

    [Token(Token = "0x1700133E")]
    public ValueDiffStatisticsMeasurer NetOutgoingMeasurer
    {
        [Token(Token = "0x60082B6")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082B6 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NetOutgoingMeasurer__BackingField;
        }
        [Token(Token = "0x60082B7")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082B7 token=0x60082B7 RVA=0x722970"); }
    }

    [Token(Token = "0x1700133F")]
    public ValueDiffStatisticsMeasurer PacketsOutgoingMeasurer
    {
        [Token(Token = "0x60082B8")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082B8 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PacketsOutgoingMeasurer__BackingField;
        }
        [Token(Token = "0x60082B9")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082B9 token=0x60082B9 RVA=0x7229E0"); }
    }

    [Token(Token = "0x17001340")]
    public ValueDiffStatisticsMeasurer PacketsIngoingMeasurer
    {
        [Token(Token = "0x60082BA")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082BA nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PacketsIngoingMeasurer__BackingField;
        }
        [Token(Token = "0x60082BB")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082BB token=0x60082BB RVA=0x722A40"); }
    }

    [Token(Token = "0x17001341")]
    public IncrementalMeasurer UpdateCountMeasurer
    {
        [Token(Token = "0x60082BC")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082BC nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateCountMeasurer__BackingField;
        }
        [Token(Token = "0x60082BD")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082BD token=0x60082BD RVA=0x722AA0"); }
    }

    [Token(Token = "0x17001342")]
    public IncrementalMeasurer FixedUpdateCountMeasurer
    {
        [Token(Token = "0x60082BE")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060082BE nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FixedUpdateCountMeasurer__BackingField;
        }
        [Token(Token = "0x60082BF")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082BF token=0x60082BF RVA=0x722B00"); }
    }

    [Token(Token = "0x17001343")]
    public double CurrentFrameWithoutFixedUpdates
    {
        [Token(Token = "0x60082C0")]
        [Address(RVA = "0x2354700", Offset = "0x2353100", VA = "0x182354700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C0 token=0x60082C0 RVA=0x2354700"); }
    }

    [Token(Token = "0x14000159")]
    public event Action<double> OnFrameLengthReceived
    {
        [Token(Token = "0x6008299")]
        [Address(RVA = "0x2352900", Offset = "0x2351300", VA = "0x182352900")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008299 token=0x6008299 RVA=0x2352900"); }
        [Token(Token = "0x600829A")]
        [Address(RVA = "0x2352A10", Offset = "0x2351410", VA = "0x182352A10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600829A token=0x600829A RVA=0x2352A10"); }
    }

    [Token(Token = "0x600829B")]
    [Address(RVA = "0x2352B20", Offset = "0x2351520", VA = "0x182352B20")]
    public static FrameMeasurer Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600829B token=0x600829B RVA=0x2352B20");
    }

    [Token(Token = "0x600829C")]
    [Address(RVA = "0x2353400", Offset = "0x2351E00", VA = "0x182353400", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600829C token=0x600829C RVA=0x2353400");
    }

    [Token(Token = "0x600829D")]
    [Address(RVA = "0x2353A40", Offset = "0x2352440", VA = "0x182353A40")]
    private void OnStartOfFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600829D token=0x600829D RVA=0x2353A40");
    }

    [Token(Token = "0x600829E")]
    [Address(RVA = "0x2353CE0", Offset = "0x23526E0", VA = "0x182353CE0")]
    private void OnEndOfFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600829E token=0x600829E RVA=0x2353CE0");
    }

    [Token(Token = "0x600829F")]
    [Address(RVA = "0x2353FF0", Offset = "0x23529F0", VA = "0x182353FF0")]
    private void OnStartOfFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600829F token=0x600829F RVA=0x2353FF0");
    }

    [Token(Token = "0x60082A0")]
    [Address(RVA = "0x2354220", Offset = "0x2352C20", VA = "0x182354220")]
    private void OnEndOfFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082A0 token=0x60082A0 RVA=0x2354220");
    }

    [Token(Token = "0x60082A1")]
    [Address(RVA = "0x2354410", Offset = "0x2352E10", VA = "0x182354410")]
    private void OnStartOfUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082A1 token=0x60082A1 RVA=0x2354410");
    }

    [Token(Token = "0x60082A2")]
    [Address(RVA = "0x23545D0", Offset = "0x2352FD0", VA = "0x1823545D0")]
    private void OnEndOfUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082A2 token=0x60082A2 RVA=0x23545D0");
    }

    [Token(Token = "0x60082A3")]
    [Address(RVA = "0x2354600", Offset = "0x2353000", VA = "0x182354600")]
    private void OnStartOfPostLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082A3 token=0x60082A3 RVA=0x2354600");
    }

    [Token(Token = "0x60082C1")]
    [Address(RVA = "0x2354790", Offset = "0x2353190", VA = "0x182354790")]
    private FrameMeasurer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C1 token=0x60082C1 RVA=0x2354790");
    }

    [Token(Token = "0x60082C2")]
    [Address(RVA = "0x2354950", Offset = "0x2353350", VA = "0x182354950")]
    private void CreateMeasurers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C2 token=0x60082C2 RVA=0x2354950");
    }

    [Token(Token = "0x60082C3")]
    [Address(RVA = "0x2354FD0", Offset = "0x23539D0", VA = "0x182354FD0")]
    public double GetCurrentFrameTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C3 token=0x60082C3 RVA=0x2354FD0");
    }

    [Token(Token = "0x60082C4")]
    [Address(RVA = "0x2355030", Offset = "0x2353A30", VA = "0x182355030")]
    public double GetRealCurrentFrameTimeRightNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C4 token=0x60082C4 RVA=0x2355030");
    }

    [Token(Token = "0x60082C5")]
    [Address(RVA = "0x23550D0", Offset = "0x2353AD0", VA = "0x1823550D0")]
    private void TryToUpdateMetrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C5 token=0x60082C5 RVA=0x23550D0");
    }

    [Token(Token = "0x60082C6")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetMetricsHandler(IMetricsHandler metrics)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C6 token=0x60082C6 RVA=0x7D5EE0");
    }

    [Token(Token = "0x60082C7")]
    [Address(RVA = "0x23552D0", Offset = "0x2353CD0", VA = "0x1823552D0")]
    static FrameMeasurer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082C7 token=0x60082C7 RVA=0x23552D0");
    }
}
