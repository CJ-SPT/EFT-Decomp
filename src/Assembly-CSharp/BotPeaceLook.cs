// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200058B")]
public class BotPeaceLook : BotData
{
    [Token(Token = "0x4001E77")]
    private const float AIM_SDIST_REPLY = 400f;

    [Token(Token = "0x4001E78")]
    private const float STANDARD_LOOK_PERIOD = 3f;

    [Token(Token = "0x4001E79")]
    private const float STANDARD_AIM_REQUEST_CHANCE_100 = 50f;

    [Token(Token = "0x4001E7A")]
    [FieldOffset(Offset = "0x18")]
    private bool _doing;

    [Token(Token = "0x4001E7B")]
    [FieldOffset(Offset = "0x20")]
    private IPlayer _lookTo;

    [Token(Token = "0x4001E7C")]
    [FieldOffset(Offset = "0x28")]
    private float _aimEndTime;

    [Token(Token = "0x600293E")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotPeaceLook(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600293E token=0x600293E RVA=0x700780");
    }

    [Token(Token = "0x600293F")]
    [Address(RVA = "0x1B1D3C0", Offset = "0x1B1BDC0", VA = "0x181B1D3C0")]
    public void StartLook(BotsPairData closest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600293F token=0x600293F RVA=0x1B1D3C0");
    }

    [Token(Token = "0x6002940")]
    [Address(RVA = "0x1B1D400", Offset = "0x1B1BE00", VA = "0x181B1D400")]
    public void StartLook(IPlayer lookTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002940 token=0x6002940 RVA=0x1B1D400");
    }

    [Token(Token = "0x6002941")]
    [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
    public bool HaveActions()
    {
        // Reimplemented token=0x06002941 nativeRVA=0x8BBC40.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._doing;
    }

    [Token(Token = "0x6002942")]
    [Address(RVA = "0x1B1D570", Offset = "0x1B1BF70", VA = "0x181B1D570")]
    public void EndAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002942 token=0x6002942 RVA=0x1B1D570");
    }

    [Token(Token = "0x6002943")]
    [Address(RVA = "0x1B1D5D0", Offset = "0x1B1BFD0", VA = "0x181B1D5D0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002943 token=0x6002943 RVA=0x1B1D5D0");
    }

    [Token(Token = "0x6002944")]
    [Address(RVA = "0x1B1D670", Offset = "0x1B1C070", VA = "0x181B1D670")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002944 token=0x6002944 RVA=0x1B1D670");
    }

    [Token(Token = "0x6002945")]
    [Address(RVA = "0x1B1DA10", Offset = "0x1B1C410", VA = "0x181B1DA10")]
    public void TryAddRequest(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002945 token=0x6002945 RVA=0x1B1DA10");
    }

    [Token(Token = "0x6002946")]
    [Address(RVA = "0x1B1DCF0", Offset = "0x1B1C6F0", VA = "0x181B1DCF0")]
    private void OnPeaceChange(bool isPeace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002946 token=0x6002946 RVA=0x1B1DCF0");
    }

    [Token(Token = "0x6002947")]
    [Address(RVA = "0x1B1DD50", Offset = "0x1B1C750", VA = "0x181B1DD50")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002947 token=0x6002947 RVA=0x1B1DD50");
    }
}
