// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20018AA")]
public sealed class GameDateTime
{
    [Token(Token = "0x40092B8")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool Debug__BackingField;

    [Token(Token = "0x40092B9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private DateTime StatedRealDateTime__BackingField;

    [Token(Token = "0x40092BA")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private DateTime StatedGameDateTime__BackingField;

    [Token(Token = "0x40092BB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float TimeFactor__BackingField;

    [Token(Token = "0x40092BC")]
    [FieldOffset(Offset = "0x2C")]
    public float TimeFactorMod;

    [Token(Token = "0x40092BD")]
    [FieldOffset(Offset = "0x30")]
    private float _realtimeSinceStartup;

    [Token(Token = "0x40092BE")]
    private const string DateFormat = "d";

    [Token(Token = "0x40092BF")]
    private const string TimeFormat = "HH:mm:ss";

    [Token(Token = "0x40092C0")]
    [FieldOffset(Offset = "0x34")]
    private bool _locked;

    [Token(Token = "0x17001810")]
    internal bool Debug
    {
        [Token(Token = "0x6009D26")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D26 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Debug__BackingField;
        }
        [Token(Token = "0x6009D27")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009D27 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Debug__BackingField = value;
        }
    }

    [Token(Token = "0x17001811")]
    internal DateTime StatedRealDateTime
    {
        [Token(Token = "0x6009D28")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D28 token=0x6009D28 RVA=0x765DD0"); }
        [Token(Token = "0x6009D29")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D29 token=0x6009D29 RVA=0xE105A0"); }
    }

    [Token(Token = "0x17001812")]
    internal DateTime StatedGameDateTime
    {
        [Token(Token = "0x6009D2A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D2A token=0x6009D2A RVA=0x710A10"); }
        [Token(Token = "0x6009D2B")]
        [Address(RVA = "0xE4E350", Offset = "0xE4CD50", VA = "0x180E4E350")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D2B token=0x6009D2B RVA=0xE4E350"); }
    }

    [Token(Token = "0x17001813")]
    public float TimeFactor
    {
        [Token(Token = "0x6009D2C")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D2C nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimeFactor__BackingField;
        }
        [Token(Token = "0x6009D2D")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009D2D nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimeFactor__BackingField = value;
        }
    }

    [Token(Token = "0x17001814")]
    public bool Locked
    {
        [Token(Token = "0x6009D3D")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        get
        {
            // Reimplemented token=0x06009D3D nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._locked;
        }
    }

    [Token(Token = "0x6009D2E")]
    [Address(RVA = "0x25754A0", Offset = "0x2573EA0", VA = "0x1825754A0")]
    internal static GameDateTime Create(
        DateTime realDateTime,
        ref string gameDate,
        ref string gameTime,
        ref float timeFactor,
        bool debug = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D2E token=0x6009D2E RVA=0x25754A0");
    }

    [Token(Token = "0x6009D2F")]
    [Address(RVA = "0x2575570", Offset = "0x2573F70", VA = "0x182575570")]
    internal static DateTime GetDateTime(string date, string time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D2F token=0x6009D2F RVA=0x2575570");
    }

    [Token(Token = "0x6009D30")]
    [Address(RVA = "0x2575740", Offset = "0x2574140", VA = "0x182575740")]
    internal GameDateTime(DateTime realDateTime, DateTime gameDateTime, float timeFactor, bool debug = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D30 token=0x6009D30 RVA=0x2575740");
    }

    [Token(Token = "0x6009D31")]
    [Address(RVA = "0x2575AA0", Offset = "0x25744A0", VA = "0x182575AA0")]
    private DateTime RealDateTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D31 token=0x6009D31 RVA=0x2575AA0");
    }

    [Token(Token = "0x6009D32")]
    [Address(RVA = "0x2575BD0", Offset = "0x25745D0", VA = "0x182575BD0")]
    public static GameDateTime CreateDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D32 token=0x6009D32 RVA=0x2575BD0");
    }

    [Token(Token = "0x6009D33")]
    [Address(RVA = "0x2575CE0", Offset = "0x25746E0", VA = "0x182575CE0")]
    public DateTime Calculate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D33 token=0x6009D33 RVA=0x2575CE0");
    }

    [Token(Token = "0x6009D34")]
    [Address(RVA = "0x2575EB0", Offset = "0x25748B0", VA = "0x182575EB0")]
    public DateTime CalculateTaxonomyDate(DateTime todSkyDateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D34 token=0x6009D34 RVA=0x2575EB0");
    }

    [Token(Token = "0x6009D35")]
    [Address(RVA = "0x25761B0", Offset = "0x2574BB0", VA = "0x1825761B0")]
    public void Reset(DateTime gameDateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D35 token=0x6009D35 RVA=0x25761B0");
    }

    [Token(Token = "0x6009D36")]
    [Address(RVA = "0x2576230", Offset = "0x2574C30", VA = "0x182576230")]
    public void Reset(DateTime realDateTime, string gameDate, string gameTime, float timeFactor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D36 token=0x6009D36 RVA=0x2576230");
    }

    [Token(Token = "0x6009D37")]
    [Address(RVA = "0x25762D0", Offset = "0x2574CD0", VA = "0x1825762D0")]
    public void ResetForce(DateTime gameDateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D37 token=0x6009D37 RVA=0x25762D0");
    }

    [Token(Token = "0x6009D38")]
    [Address(RVA = "0x25763A0", Offset = "0x2574DA0", VA = "0x1825763A0")]
    public void Reset(DateTime realDateTime, DateTime gameDateTime, float timeFactor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D38 token=0x6009D38 RVA=0x25763A0");
    }

    [Token(Token = "0x6009D39")]
    [Address(RVA = "0x2576430", Offset = "0x2574E30", VA = "0x182576430")]
    public void Reset(DateTime realDateTime, DateTime gameDateTime, float timeFactor, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D39 token=0x6009D39 RVA=0x2576430");
    }

    [Token(Token = "0x6009D3A")]
    [Address(RVA = "0x25764D0", Offset = "0x2574ED0", VA = "0x1825764D0")]
    public static GameDateTime Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D3A token=0x6009D3A RVA=0x25764D0");
    }

    [Token(Token = "0x6009D3B")]
    [Address(RVA = "0x25766B0", Offset = "0x25750B0", VA = "0x1825766B0")]
    public void Serialize(NetworkWriter writer, bool gameOnly)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D3B token=0x6009D3B RVA=0x25766B0");
    }

    [Token(Token = "0x6009D3C")]
    [Address(RVA = "0x25768D0", Offset = "0x25752D0", VA = "0x1825768D0")]
    public static void Validate(ref string date, ref string time, ref float timeFactor, bool init)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D3C token=0x6009D3C RVA=0x25768D0");
    }

    [Token(Token = "0x6009D3E")]
    [Address(RVA = "0x255DFC0", Offset = "0x255C9C0", VA = "0x18255DFC0")]
    public void Lock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D3E token=0x6009D3E RVA=0x255DFC0");
    }

    [Token(Token = "0x6009D3F")]
    [Address(RVA = "0x2576D30", Offset = "0x2575730", VA = "0x182576D30")]
    public void Unlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D3F token=0x6009D3F RVA=0x2576D30");
    }
}
