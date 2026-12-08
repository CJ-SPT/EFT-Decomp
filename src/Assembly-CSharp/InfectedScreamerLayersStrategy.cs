// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200049F")]
public class InfectedScreamerLayersStrategy : BaseBrain
{
    [Token(Token = "0x40018C0")]
    [FieldOffset(Offset = "0x58")]
    private int _prevLayerPriority;

    [Token(Token = "0x40018C1")]
    [FieldOffset(Offset = "0x60")]
    private string _prevLayerName;

    [Token(Token = "0x40018C2")]
    private const int ATTACK_LOGIC = 1;

    [Token(Token = "0x40018C3")]
    private const int TARGET_LOGIC = 2;

    [Token(Token = "0x40018C4")]
    private const int PATROL_LOGIC = 3;

    [Token(Token = "0x40018C5")]
    private const int WAIT_LOGIC = 5;

    [Token(Token = "0x40018C6")]
    private const int FIGHT_REQUEST = 6;

    [Token(Token = "0x40018C7")]
    private const int PATROL_REQUEST = 7;

    [Token(Token = "0x40018C8")]
    [FieldOffset(Offset = "0x68")]
    private BotHalloweenEventPursuit _activePursuit;

    [Token(Token = "0x40018C9")]
    [FieldOffset(Offset = "0x70")]
    private InfectedAttackLayer _attackLayer;

    [Token(Token = "0x40018CA")]
    [FieldOffset(Offset = "0x78")]
    private InfectedAttackLayer.EZombieMode zombieModeByDifficulty;

    [Token(Token = "0x40018CB")]
    [FieldOffset(Offset = "0x80")]
    private InfectedTargetLayer _infectedTargetLayer;

    [Token(Token = "0x40018CC")]
    [FieldOffset(Offset = "0x88")]
    private bool _placed;

    [Token(Token = "0x1700058C")]
    public InfectedAttackLayer.EZombieMode CurrentZombieMode
    {
        [Token(Token = "0x6002276")]
        [Address(RVA = "0x1A72BD0", Offset = "0x1A715D0", VA = "0x181A72BD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002276 token=0x6002276 RVA=0x1A72BD0"); }
    }

    [Token(Token = "0x6002275")]
    [Address(RVA = "0x1A728A0", Offset = "0x1A712A0", VA = "0x181A728A0")]
    public InfectedScreamerLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002275 token=0x6002275 RVA=0x1A728A0");
    }

    [Token(Token = "0x6002277")]
    [Address(RVA = "0x1A72BF0", Offset = "0x1A715F0", VA = "0x181A72BF0", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002277 token=0x6002277 RVA=0x1A72BF0");
    }

    [Token(Token = "0x6002278")]
    [Address(RVA = "0x1A73000", Offset = "0x1A71A00", VA = "0x181A73000")]
    private void TeleportBotToRandomPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002278 token=0x6002278 RVA=0x1A73000");
    }

    [Token(Token = "0x6002279")]
    [Address(RVA = "0x1A73240", Offset = "0x1A71C40", VA = "0x181A73240")]
    private void TeleportBotNearToTarget(Transform point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002279 token=0x6002279 RVA=0x1A73240");
    }

    [Token(Token = "0x600227A")]
    [Address(RVA = "0x1A73980", Offset = "0x1A72380", VA = "0x181A73980")]
    private void Call(Vector3 positionToCheck, float callRadiusSqr, BotHalloweenEventPursuit activePursuit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600227A token=0x600227A RVA=0x1A73980");
    }

    [Token(Token = "0x600227B")]
    [Address(RVA = "0x1A73B60", Offset = "0x1A72560", VA = "0x181A73B60", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600227B token=0x600227B RVA=0x1A73B60");
    }

    [Token(Token = "0x600227C")]
    [Address(RVA = "0x1A73BA0", Offset = "0x1A725A0", VA = "0x181A73BA0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600227C token=0x600227C RVA=0x1A73BA0");
    }

    [Token(Token = "0x600227D")]
    [Address(RVA = "0x1A73C00", Offset = "0x1A72600", VA = "0x181A73C00")]
    public void SetCanAttack(bool canAttack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600227D token=0x600227D RVA=0x1A73C00");
    }

    [Token(Token = "0x600227E")]
    [Address(RVA = "0x1A73C80", Offset = "0x1A72680", VA = "0x181A73C80", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600227E token=0x600227E RVA=0x1A73C80");
    }
}
