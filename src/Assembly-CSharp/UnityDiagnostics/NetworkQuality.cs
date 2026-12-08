// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x2001414")]
public class NetworkQuality
{
    [Token(Token = "0x4007A3E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private AvgMeasurer PacketsQueueCount__BackingField;

    [Token(Token = "0x4007A3F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private AvgMeasurer ReceivedPacketsCount__BackingField;

    [Token(Token = "0x4007A40")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private AvgMeasurer ProcessedPacketsCount__BackingField;

    [Token(Token = "0x4007A41")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private AvgMeasurer SkippedPacketsCount__BackingField;

    [Token(Token = "0x4007A42")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private AvgMeasurer UnprocessedPacketsCount__BackingField;

    [Token(Token = "0x4007A43")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private MaxMeasurer MaxPacketsQueueCount__BackingField;

    [Token(Token = "0x4007A44")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private MaxMeasurer MaxPacketsQueueTime__BackingField;

    [Token(Token = "0x4007A45")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private MaxMeasurer MaxRtt__BackingField;

    [Token(Token = "0x4007A46")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private MaxMeasurer MaxLoss__BackingField;

    [Token(Token = "0x4007A47")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private MaxMeasurer MaxClientServerTimeDiff__BackingField;

    [Token(Token = "0x4007A48")]
    [FieldOffset(Offset = "0x60")]
    private Dictionary<string, uint> _maxClientServerTimeDiffByPlayer;

    [Token(Token = "0x1700132A")]
    public AvgMeasurer PacketsQueueCount
    {
        [Token(Token = "0x600827F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600827F nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PacketsQueueCount__BackingField;
        }
        [Token(Token = "0x6008280")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008280 token=0x6008280 RVA=0x700780"); }
    }

    [Token(Token = "0x1700132B")]
    public AvgMeasurer ReceivedPacketsCount
    {
        [Token(Token = "0x6008281")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008281 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReceivedPacketsCount__BackingField;
        }
        [Token(Token = "0x6008282")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008282 token=0x6008282 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700132C")]
    public AvgMeasurer ProcessedPacketsCount
    {
        [Token(Token = "0x6008283")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008283 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProcessedPacketsCount__BackingField;
        }
        [Token(Token = "0x6008284")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008284 token=0x6008284 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700132D")]
    public AvgMeasurer SkippedPacketsCount
    {
        [Token(Token = "0x6008285")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008285 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SkippedPacketsCount__BackingField;
        }
        [Token(Token = "0x6008286")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008286 token=0x6008286 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700132E")]
    public AvgMeasurer UnprocessedPacketsCount
    {
        [Token(Token = "0x6008287")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008287 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnprocessedPacketsCount__BackingField;
        }
        [Token(Token = "0x6008288")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008288 token=0x6008288 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700132F")]
    public MaxMeasurer MaxPacketsQueueCount
    {
        [Token(Token = "0x6008289")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008289 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxPacketsQueueCount__BackingField;
        }
        [Token(Token = "0x600828A")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600828A token=0x600828A RVA=0x72C160"); }
    }

    [Token(Token = "0x17001330")]
    public MaxMeasurer MaxPacketsQueueTime
    {
        [Token(Token = "0x600828B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600828B nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxPacketsQueueTime__BackingField;
        }
        [Token(Token = "0x600828C")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600828C token=0x600828C RVA=0x7397B0"); }
    }

    [Token(Token = "0x17001331")]
    public MaxMeasurer MaxRtt
    {
        [Token(Token = "0x600828D")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600828D nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRtt__BackingField;
        }
        [Token(Token = "0x600828E")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600828E token=0x600828E RVA=0x718790"); }
    }

    [Token(Token = "0x17001332")]
    public MaxMeasurer MaxLoss
    {
        [Token(Token = "0x600828F")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600828F nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxLoss__BackingField;
        }
        [Token(Token = "0x6008290")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008290 token=0x6008290 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17001333")]
    public MaxMeasurer MaxClientServerTimeDiff
    {
        [Token(Token = "0x6008291")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008291 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClientServerTimeDiff__BackingField;
        }
        [Token(Token = "0x6008292")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008292 token=0x6008292 RVA=0x722760"); }
    }

    [Token(Token = "0x17001334")]
    public uint[] MaxClientServerTimeDiffByPlayerValues
    {
        [Token(Token = "0x6008293")]
        [Address(RVA = "0x2351990", Offset = "0x2350390", VA = "0x182351990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008293 token=0x6008293 RVA=0x2351990"); }
    }

    [Token(Token = "0x6008294")]
    [Address(RVA = "0x2351A70", Offset = "0x2350470", VA = "0x182351A70")]
    public void CreateMeasurers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008294 token=0x6008294 RVA=0x2351A70");
    }

    [Token(Token = "0x6008295")]
    [Address(RVA = "0x2351FD0", Offset = "0x23509D0", VA = "0x182351FD0")]
    public void Commit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008295 token=0x6008295 RVA=0x2351FD0");
    }

    [Token(Token = "0x6008296")]
    [Address(RVA = "0x2352090", Offset = "0x2350A90", VA = "0x182352090")]
    public void TrackMaxClientServerTimeDiffByPlayer(string player, uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008296 token=0x6008296 RVA=0x2352090");
    }

    [Token(Token = "0x6008297")]
    [Address(RVA = "0x23521E0", Offset = "0x2350BE0", VA = "0x1823521E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008297 token=0x6008297 RVA=0x23521E0");
    }

    [Token(Token = "0x6008298")]
    [Address(RVA = "0x23527C0", Offset = "0x23511C0", VA = "0x1823527C0")]
    public NetworkQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008298 token=0x6008298 RVA=0x23527C0");
    }
}
