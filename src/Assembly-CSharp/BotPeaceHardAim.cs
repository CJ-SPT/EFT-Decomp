// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200058A")]
public class BotPeaceHardAim : BotData
{
    [Token(Token = "0x4001E71")]
    private const float AIM_SDIST_REPLY = 400f;

    [Token(Token = "0x4001E72")]
    private const float STANDARD_AIM_PERIOD = 7f;

    [Token(Token = "0x4001E73")]
    private const float STANDARD_AIM_REQUEST_CHANCE_100 = 50f;

    [Token(Token = "0x4001E74")]
    [FieldOffset(Offset = "0x18")]
    private bool _doing;

    [Token(Token = "0x4001E75")]
    [FieldOffset(Offset = "0x20")]
    private IPlayer _lookTo;

    [Token(Token = "0x4001E76")]
    [FieldOffset(Offset = "0x28")]
    private float _aimEndTime;

    [Token(Token = "0x6002933")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotPeaceHardAim(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002933 token=0x6002933 RVA=0x700780");
    }

    [Token(Token = "0x6002934")]
    [Address(RVA = "0x1B1C710", Offset = "0x1B1B110", VA = "0x181B1C710")]
    public void StartAim(BotsPairData closest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002934 token=0x6002934 RVA=0x1B1C710");
    }

    [Token(Token = "0x6002935")]
    [Address(RVA = "0x1B1C750", Offset = "0x1B1B150", VA = "0x181B1C750")]
    public void StartAim(IPlayer lookTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002935 token=0x6002935 RVA=0x1B1C750");
    }

    [Token(Token = "0x6002936")]
    [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
    public bool HaveActions()
    {
        // Reimplemented token=0x06002936 nativeRVA=0x8BBC40.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._doing;
    }

    [Token(Token = "0x6002937")]
    [Address(RVA = "0x1B1C990", Offset = "0x1B1B390", VA = "0x181B1C990")]
    public void EndAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002937 token=0x6002937 RVA=0x1B1C990");
    }

    [Token(Token = "0x6002938")]
    [Address(RVA = "0x1B1CAF0", Offset = "0x1B1B4F0", VA = "0x181B1CAF0")]
    private void OnIPlayerDeadOrUnspawn(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002938 token=0x6002938 RVA=0x1B1CAF0");
    }

    [Token(Token = "0x6002939")]
    [Address(RVA = "0x1B1CB00", Offset = "0x1B1B500", VA = "0x181B1CB00")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002939 token=0x6002939 RVA=0x1B1CB00");
    }

    [Token(Token = "0x600293A")]
    [Address(RVA = "0x1B1CBA0", Offset = "0x1B1B5A0", VA = "0x181B1CBA0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600293A token=0x600293A RVA=0x1B1CBA0");
    }

    [Token(Token = "0x600293B")]
    [Address(RVA = "0x1B1CFB0", Offset = "0x1B1B9B0", VA = "0x181B1CFB0")]
    public void TryAddRequest(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600293B token=0x600293B RVA=0x1B1CFB0");
    }

    [Token(Token = "0x600293C")]
    [Address(RVA = "0x1B1D290", Offset = "0x1B1BC90", VA = "0x181B1D290")]
    private void OnPeaceChange(bool isPeace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600293C token=0x600293C RVA=0x1B1D290");
    }

    [Token(Token = "0x600293D")]
    [Address(RVA = "0x1B1D2A0", Offset = "0x1B1BCA0", VA = "0x181B1D2A0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600293D token=0x600293D RVA=0x1B1D2A0");
    }
}
