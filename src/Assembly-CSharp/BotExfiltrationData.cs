// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200032D")]
public class BotExfiltrationData : BotData
{
    [Token(Token = "0x400107F")]
    [FieldOffset(Offset = "0x18")]
    private float MIN_SEC_TO_EXFILTRATION;

    [Token(Token = "0x4001080")]
    [FieldOffset(Offset = "0x1C")]
    private float MAX_SEC_TO_EXFILTRATION;

    [Token(Token = "0x4001081")]
    [FieldOffset(Offset = "0x20")]
    private float _timeToExfiltration;

    [Token(Token = "0x4001082")]
    [FieldOffset(Offset = "0x24")]
    private float _leaveTime;

    [Token(Token = "0x170004B2")]
    public float LeaveTime
    {
        [Token(Token = "0x6001462")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06001462 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leaveTime;
        }
    }

    [Token(Token = "0x6001463")]
    [Address(RVA = "0x8CD1F0", Offset = "0x8CBBF0", VA = "0x1808CD1F0")]
    public BotExfiltrationData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001463 token=0x6001463 RVA=0x8CD1F0");
    }

    [Token(Token = "0x6001464")]
    [Address(RVA = "0x8CD360", Offset = "0x8CBD60", VA = "0x1808CD360")]
    public bool BotInExfiltrationArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001464 token=0x6001464 RVA=0x8CD360");
    }

    [Token(Token = "0x6001465")]
    [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
    public void SetLeaveTime(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001465 token=0x6001465 RVA=0x8CD380");
    }

    [Token(Token = "0x6001466")]
    [Address(RVA = "0x8CD390", Offset = "0x8CBD90", VA = "0x1808CD390")]
    public void ResetLeaveTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001466 token=0x6001466 RVA=0x8CD390");
    }

    [Token(Token = "0x6001467")]
    [Address(RVA = "0x8CD3A0", Offset = "0x8CBDA0", VA = "0x1808CD3A0")]
    public bool WannaLeave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001467 token=0x6001467 RVA=0x8CD3A0");
    }
}
