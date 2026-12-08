// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002C5")]
public class BotBewareGrenade : BotData
{
    [Token(Token = "0x20002C6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4000E43")]
        [FieldOffset(Offset = "0x10")]
        public BotBewareGrenade _003C_003E4__this;

        [Token(Token = "0x4000E44")]
        [FieldOffset(Offset = "0x18")]
        public Grenade grenade;

        [Token(Token = "0x4000E45")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 danger;

        [Token(Token = "0x6001086")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001086 token=0x6001086 RVA=0x6C2000");
        }

        [Token(Token = "0x6001087")]
        [Address(RVA = "0x2445490", Offset = "0x2443E90", VA = "0x182445490")]
        internal void _003CSubAddGrenade_003Eg__RefreshDangerPoint_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001087 token=0x6001087 RVA=0x2445490");
        }
    }

    [Token(Token = "0x20002C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4000E46")]
        [FieldOffset(Offset = "0x10")]
        public Grenade grenade;

        [Token(Token = "0x6001088")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001088 token=0x6001088 RVA=0x6C2000");
        }

        [Token(Token = "0x6001089")]
        [Address(RVA = "0x2445760", Offset = "0x2444160", VA = "0x182445760")]
        internal Vector3? _003CTurnAwayFlash_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001089 token=0x6001089 RVA=0x2445760");
        }
    }

    [Token(Token = "0x20002C8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4000E47")]
        [FieldOffset(Offset = "0x10")]
        public Grenade grenade;

        [Token(Token = "0x4000E48")]
        [FieldOffset(Offset = "0x18")]
        public float distToGrenade;

        [Token(Token = "0x4000E49")]
        [FieldOffset(Offset = "0x20")]
        public BotBewareGrenade _003C_003E4__this;

        [Token(Token = "0x4000E4A")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 danger;

        [Token(Token = "0x4000E4B")]
        [FieldOffset(Offset = "0x34")]
        public bool isMyFlash;

        [Token(Token = "0x600108A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108A token=0x600108A RVA=0x6C2000");
        }

        [Token(Token = "0x600108B")]
        [Address(RVA = "0x2445930", Offset = "0x2444330", VA = "0x182445930")]
        internal void _003CAddGrenadeDanger_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600108B token=0x600108B RVA=0x2445930");
        }
    }

    [Token(Token = "0x4000E3C")]
    [FieldOffset(Offset = "0x18")]
    public GrenadeDangerPoint GrenadeDangerPoint;

    [Token(Token = "0x4000E3D")]
    [FieldOffset(Offset = "0x20")]
    public Action<Grenade> OnBewareGrenade;

    [Token(Token = "0x4000E3E")]
    [FieldOffset(Offset = "0x28")]
    private float _endPeriodOfIgnore;

    [Token(Token = "0x4000E3F")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextPosibleRunTime;

    [Token(Token = "0x4000E40")]
    [FieldOffset(Offset = "0x30")]
    private readonly float DELTA_CALC_TIME;

    [Token(Token = "0x4000E41")]
    [FieldOffset(Offset = "0x34")]
    private float deltaGoCheck;

    [Token(Token = "0x4000E42")]
    [FieldOffset(Offset = "0x38")]
    private bool _doExtraSearch;

    [Token(Token = "0x6001076")]
    [Address(RVA = "0x2442680", Offset = "0x2441080", VA = "0x182442680")]
    public BotBewareGrenade(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001076 token=0x6001076 RVA=0x2442680");
    }

    [Token(Token = "0x6001077")]
    [Address(RVA = "0x24426E0", Offset = "0x24410E0", VA = "0x1824426E0")]
    public void TurnAwayFlash(Grenade grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001077 token=0x6001077 RVA=0x24426E0");
    }

    [Token(Token = "0x6001078")]
    [Address(RVA = "0x24428C0", Offset = "0x24412C0", VA = "0x1824428C0")]
    public void AddGrenadeDanger(Vector3 danger, Grenade grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001078 token=0x6001078 RVA=0x24428C0");
    }

    [Token(Token = "0x6001079")]
    [Address(RVA = "0x2443390", Offset = "0x2441D90", VA = "0x182443390")]
    public bool ShallRunAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001079 token=0x6001079 RVA=0x2443390");
    }

    [Token(Token = "0x600107A")]
    [Address(RVA = "0x2443760", Offset = "0x2442160", VA = "0x182443760")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600107A token=0x600107A RVA=0x2443760");
    }

    [Token(Token = "0x600107B")]
    [Address(RVA = "0x24438C0", Offset = "0x24422C0", VA = "0x1824438C0")]
    public void IgnoreGrenadesForSec(float sec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600107B token=0x600107B RVA=0x24438C0");
    }

    [Token(Token = "0x600107C")]
    [Address(RVA = "0x2443930", Offset = "0x2442330", VA = "0x182443930")]
    public void UpdateByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600107C token=0x600107C RVA=0x2443930");
    }

    [Token(Token = "0x600107D")]
    [Address(RVA = "0x2443980", Offset = "0x2442380", VA = "0x182443980")]
    private bool IgnoreGrenade(Grenade grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600107D token=0x600107D RVA=0x2443980");
    }

    [Token(Token = "0x600107E")]
    [Address(RVA = "0x2443A30", Offset = "0x2442430", VA = "0x182443A30")]
    private void SubAddGrenade(Grenade grenade, Vector3 danger, bool isMyFlash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600107E token=0x600107E RVA=0x2443A30");
    }

    [Token(Token = "0x600107F")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    private void SetGrenadeDangerPoint(GrenadeDangerPoint gdp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600107F token=0x600107F RVA=0x759C30");
    }

    [Token(Token = "0x6001080")]
    [Address(RVA = "0x24440A0", Offset = "0x2442AA0", VA = "0x1824440A0")]
    private void SpottedAllPointNearPos(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001080 token=0x6001080 RVA=0x24440A0");
    }

    [Token(Token = "0x6001081")]
    [Address(RVA = "0x24442D0", Offset = "0x2442CD0", VA = "0x1824442D0")]
    private bool IsIgnoreByPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001081 token=0x6001081 RVA=0x24442D0");
    }

    [Token(Token = "0x6001082")]
    [Address(RVA = "0x2444330", Offset = "0x2442D30", VA = "0x182444330")]
    private void CalcToCoverGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001082 token=0x6001082 RVA=0x2444330");
    }

    [Token(Token = "0x6001083")]
    [Address(RVA = "0x24448A0", Offset = "0x24432A0", VA = "0x1824448A0")]
    private Vector3 CalcPossibleSafeCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001083 token=0x6001083 RVA=0x24448A0");
    }

    [Token(Token = "0x6001084")]
    [Address(RVA = "0x24451B0", Offset = "0x2443BB0", VA = "0x1824451B0")]
    private CustomNavigationPoint DoExtraSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001084 token=0x6001084 RVA=0x24451B0");
    }

    [Token(Token = "0x6001085")]
    [Address(RVA = "0x2445400", Offset = "0x2443E00", VA = "0x182445400")]
    public bool SawGrenadeSoFar(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001085 token=0x6001085 RVA=0x2445400");
    }
}
