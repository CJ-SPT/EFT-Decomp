// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000331")]
public class BotPlayerFollowData : BotData
{
    [Token(Token = "0x4001093")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _offset;

    [Token(Token = "0x4001094")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _lastPlayerConnectionPlace;

    [Token(Token = "0x4001095")]
    [FieldOffset(Offset = "0x30")]
    private float _lastPlayerConnectionTime;

    [Token(Token = "0x4001096")]
    [FieldOffset(Offset = "0x34")]
    private float _setSprintTime;

    [Token(Token = "0x4001097")]
    [FieldOffset(Offset = "0x38")]
    private float _nextRefreshGoTo;

    [Token(Token = "0x4001098")]
    [FieldOffset(Offset = "0x40")]
    private IPlayer _toFollow;

    [Token(Token = "0x4001099")]
    [FieldOffset(Offset = "0x48")]
    private bool _sprintNow;

    [Token(Token = "0x400109A")]
    [FieldOffset(Offset = "0x4C")]
    private readonly float SDIST_NOT_TO_FOLLOW;

    [Token(Token = "0x400109B")]
    [FieldOffset(Offset = "0x50")]
    private readonly float SDIST_CHECK;

    [Token(Token = "0x400109C")]
    [FieldOffset(Offset = "0x54")]
    private readonly float SDIST_SPRINT;

    [Token(Token = "0x400109D")]
    [FieldOffset(Offset = "0x58")]
    private readonly float PERIOD_CHECK;

    [Token(Token = "0x400109E")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private bool HaveFound__BackingField;

    [Token(Token = "0x170004B9")]
    public bool HaveFound
    {
        [Token(Token = "0x6001482")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001482 nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveFound__BackingField;
        }
        [Token(Token = "0x6001483")]
        [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001483 nativeRVA=0x8CF080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveFound__BackingField = value;
        }
    }

    [Token(Token = "0x170004BA")]
    public bool HaveToFollow
    {
        [Token(Token = "0x6001484")]
        [Address(RVA = "0x7A1160", Offset = "0x79FB60", VA = "0x1807A1160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001484 token=0x6001484 RVA=0x7A1160"); }
    }

    [Token(Token = "0x170004BB")]
    public string FollowGroupId
    {
        [Token(Token = "0x6001485")]
        [Address(RVA = "0x8CF090", Offset = "0x8CDA90", VA = "0x1808CF090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001485 token=0x6001485 RVA=0x8CF090"); }
    }

    [Token(Token = "0x6001486")]
    [Address(RVA = "0x8CF0E0", Offset = "0x8CDAE0", VA = "0x1808CF0E0")]
    public BotPlayerFollowData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001486 token=0x6001486 RVA=0x8CF0E0");
    }

    [Token(Token = "0x6001487")]
    [Address(RVA = "0x8CF150", Offset = "0x8CDB50", VA = "0x1808CF150")]
    public void UpdateFromNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001487 token=0x6001487 RVA=0x8CF150");
    }

    [Token(Token = "0x6001488")]
    [Address(RVA = "0x8CF960", Offset = "0x8CE360", VA = "0x1808CF960")]
    public void SetToFollow(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001488 token=0x6001488 RVA=0x8CF960");
    }

    [Token(Token = "0x6001489")]
    [Address(RVA = "0x8D05C0", Offset = "0x8CEFC0", VA = "0x1808D05C0")]
    public bool IsEnoughtDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001489 token=0x6001489 RVA=0x8D05C0");
    }

    [Token(Token = "0x600148A")]
    [Address(RVA = "0x8D06C0", Offset = "0x8CF0C0", VA = "0x1808D06C0")]
    public bool IsFollower(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148A token=0x600148A RVA=0x8D06C0");
    }

    [Token(Token = "0x600148B")]
    [Address(RVA = "0x8D0750", Offset = "0x8CF150", VA = "0x1808D0750")]
    private void OnPlayerRemove(Player person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148B token=0x600148B RVA=0x8D0750");
    }

    [Token(Token = "0x600148C")]
    [Address(RVA = "0x8D0760", Offset = "0x8CF160", VA = "0x1808D0760")]
    private void UnFollowPlayer(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148C token=0x600148C RVA=0x8D0760");
    }

    [Token(Token = "0x600148D")]
    [Address(RVA = "0x8D09D0", Offset = "0x8CF3D0", VA = "0x1808D09D0")]
    private void OnAddEnemyInfo(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148D token=0x600148D RVA=0x8D09D0");
    }

    [Token(Token = "0x600148E")]
    [Address(RVA = "0x8D0C40", Offset = "0x8CF640", VA = "0x1808D0C40")]
    private void OnGetHit(DamageInfo damageInfo, EBodyPart eBodyPart, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148E token=0x600148E RVA=0x8D0C40");
    }

    [Token(Token = "0x600148F")]
    [Address(RVA = "0x8D0F60", Offset = "0x8CF960", VA = "0x1808D0F60")]
    private void SprintControl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600148F token=0x600148F RVA=0x8D0F60");
    }

    [Token(Token = "0x6001490")]
    [Address(RVA = "0x8D1190", Offset = "0x8CFB90", VA = "0x1808D1190")]
    private void OnMasterDie(EDamageType obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001490 token=0x6001490 RVA=0x8D1190");
    }

    [Token(Token = "0x6001491")]
    [Address(RVA = "0x8D11A0", Offset = "0x8CFBA0", VA = "0x1808D11A0")]
    private void UnSubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001491 token=0x6001491 RVA=0x8D11A0");
    }

    [Token(Token = "0x6001492")]
    [Address(RVA = "0x8D1190", Offset = "0x8CFB90", VA = "0x1808D1190")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001492 token=0x6001492 RVA=0x8D1190");
    }
}
