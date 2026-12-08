// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000553")]
public class FollowerCloseCoverBossWithStop : FollowerCloseCoverBoss
{
    [Token(Token = "0x4001D3B")]
    private const float CHANCE_TO_STAY_100 = 50f;

    [Token(Token = "0x4001D3C")]
    private const float DIST_CLOSE_TO_TAGET = 5f;

    [Token(Token = "0x4001D3D")]
    private const float PERIOD_CHECK_STOP_SEC = 33f;

    [Token(Token = "0x4001D3E")]
    private const float PERIOD_STAY = 3f;

    [Token(Token = "0x4001D3F")]
    [FieldOffset(Offset = "0x90")]
    private float deltaDistDestBoss;

    [Token(Token = "0x4001D40")]
    [FieldOffset(Offset = "0x94")]
    private float sdistToStartEndend;

    [Token(Token = "0x4001D41")]
    [FieldOffset(Offset = "0x98")]
    private float sdistToStartRun;

    [Token(Token = "0x4001D42")]
    [FieldOffset(Offset = "0x9C")]
    private float _nextChecWannaStop;

    [Token(Token = "0x4001D43")]
    [FieldOffset(Offset = "0xA0")]
    private float _nextChecWannaRun;

    [Token(Token = "0x4001D44")]
    [FieldOffset(Offset = "0xA4")]
    private bool _isStay;

    [Token(Token = "0x4001D45")]
    [FieldOffset(Offset = "0xA5")]
    private bool _shallRun;

    [Token(Token = "0x60027BB")]
    [Address(RVA = "0x1AF9060", Offset = "0x1AF7A60", VA = "0x181AF9060")]
    public FollowerCloseCoverBossWithStop(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027BB token=0x60027BB RVA=0x1AF9060");
    }

    [Token(Token = "0x60027BC")]
    [Address(RVA = "0x1AF7AC0", Offset = "0x1AF64C0", VA = "0x181AF7AC0", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027BC token=0x60027BC RVA=0x1AF7AC0");
    }

    [Token(Token = "0x60027BD")]
    [Address(RVA = "0x1AF9090", Offset = "0x1AF7A90", VA = "0x181AF9090", Slot = "6")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027BD token=0x60027BD RVA=0x1AF9090");
    }

    [Token(Token = "0x60027BE")]
    [Address(RVA = "0x1AF9430", Offset = "0x1AF7E30", VA = "0x181AF9430")]
    private void RefreshLookDir()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027BE token=0x60027BE RVA=0x1AF9430");
    }

    [Token(Token = "0x60027BF")]
    [Address(RVA = "0x1AF8CE0", Offset = "0x1AF76E0", VA = "0x181AF8CE0")]
    private void LookWhileStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027BF token=0x60027BF RVA=0x1AF8CE0");
    }

    [Token(Token = "0x60027C0")]
    [Address(RVA = "0x1AF95D0", Offset = "0x1AF7FD0", VA = "0x181AF95D0")]
    private void CheckWannaRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C0 token=0x60027C0 RVA=0x1AF95D0");
    }
}
