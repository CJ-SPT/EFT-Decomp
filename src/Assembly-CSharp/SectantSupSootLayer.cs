// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000456")]
public class SectantSupSootLayer : AbstractSectantLayerFight
{
    [Token(Token = "0x40016C4")]
    public const float DIST_CHANGE_TO_MEELE_FROM_FIRE = 5f;

    [Token(Token = "0x40016C5")]
    public const float PERIOD_SEEN_TOATTACK = 4f;

    [Token(Token = "0x40016C6")]
    private const string _nameIn = "SupShootSect_IN";

    [Token(Token = "0x40016C7")]
    private const string _nameOut = "SupShootSect_OUT";

    [Token(Token = "0x40016C8")]
    private const float DistToEnemyToCanRun = 30f;

    [Token(Token = "0x40016C9")]
    [FieldOffset(Offset = "0x90")]
    private BossSectantPriest _bossSectant;

    [Token(Token = "0x40016CA")]
    [FieldOffset(Offset = "0x98")]
    private float _nextTimeCheckCover;

    [Token(Token = "0x40016CB")]
    [FieldOffset(Offset = "0x9C")]
    private float _posibleStart;

    [Token(Token = "0x40016CC")]
    [FieldOffset(Offset = "0xA0")]
    private bool _canShoot;

    [Token(Token = "0x40016CD")]
    [FieldOffset(Offset = "0xA1")]
    private bool _isInside;

    [Token(Token = "0x40016CE")]
    [FieldOffset(Offset = "0xA8")]
    private string _name;

    [Token(Token = "0x40016CF")]
    [FieldOffset(Offset = "0xB0")]
    private Vector3 _corePoint;

    [Token(Token = "0x40016D0")]
    [FieldOffset(Offset = "0xC0")]
    private readonly SectantWarriorLayersStrategy _strategy;

    [Token(Token = "0x40016D1")]
    [FieldOffset(Offset = "0xC8")]
    private readonly bool withDistCheckShoot;

    [Token(Token = "0x40016D2")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private CustomNavigationPoint PointToShoot__BackingField;

    [Token(Token = "0x40016D3")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x17000575")]
    public CustomNavigationPoint PointToShoot
    {
        [Token(Token = "0x600201D")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600201D nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointToShoot__BackingField;
        }
        [Token(Token = "0x600201E")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600201E token=0x600201E RVA=0x722D80"); }
    }

    [Token(Token = "0x17000576")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x600201F")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600201F nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6002020")]
        [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002020 nativeRVA=0xAF52B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x6002021")]
    [Address(RVA = "0x1894EE0", Offset = "0x18938E0", VA = "0x181894EE0")]
    public SectantSupSootLayer(BotOwner bot, int priority, SectantWarriorLayersStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002021 token=0x6002021 RVA=0x1894EE0");
    }

    [Token(Token = "0x6002022")]
    [Address(RVA = "0x1895020", Offset = "0x1893A20", VA = "0x181895020", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002022 token=0x6002022 RVA=0x1895020");
    }

    [Token(Token = "0x6002023")]
    [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "12")]
    public override string Name()
    {
        // Reimplemented token=0x06002023 nativeRVA=0x702D20.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._name;
    }

    [Token(Token = "0x6002024")]
    [Address(RVA = "0x1895060", Offset = "0x1893A60", VA = "0x181895060", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002024 token=0x6002024 RVA=0x1895060");
    }

    [Token(Token = "0x6002025")]
    [Address(RVA = "0x1895090", Offset = "0x1893A90", VA = "0x181895090")]
    public void SetInside(bool isInside)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002025 token=0x6002025 RVA=0x1895090");
    }

    [Token(Token = "0x6002026")]
    [Address(RVA = "0x1895150", Offset = "0x1893B50", VA = "0x181895150")]
    public void SetDelay(float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002026 token=0x6002026 RVA=0x1895150");
    }

    [Token(Token = "0x6002027")]
    [Address(RVA = "0x18951C0", Offset = "0x1893BC0", VA = "0x1818951C0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002027 token=0x6002027 RVA=0x18951C0");
    }

    [Token(Token = "0x6002028")]
    [Address(RVA = "0x18956E0", Offset = "0x18940E0", VA = "0x1818956E0")]
    private Vector3 FindPosToStart(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002028 token=0x6002028 RVA=0x18956E0");
    }

    [Token(Token = "0x6002029")]
    [Address(RVA = "0x18959D0", Offset = "0x18943D0", VA = "0x1818959D0")]
    public CustomNavigationPoint FollowerCheckData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002029 token=0x6002029 RVA=0x18959D0");
    }

    [Token(Token = "0x600202A")]
    [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
    public void SetBoss(BossSectantPriest sectantPriest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600202A token=0x600202A RVA=0x722A40");
    }

    [Token(Token = "0x600202B")]
    [Address(RVA = "0x1895C60", Offset = "0x1894660", VA = "0x181895C60")]
    public void SetCorePosition(Vector3 corePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600202B token=0x600202B RVA=0x1895C60");
    }

    [Token(Token = "0x600202C")]
    [Address(RVA = "0x1894A60", Offset = "0x1893460", VA = "0x181894A60", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600202C token=0x600202C RVA=0x1894A60");
    }

    [Token(Token = "0x600202D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600202D token=0x600202D RVA=0xF21D40");
    }

    [Token(Token = "0x600202E")]
    [Address(RVA = "0x1895C80", Offset = "0x1894680", VA = "0x181895C80")]
    protected void CheckEnemyStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600202E token=0x600202E RVA=0x1895C80");
    }

    [Token(Token = "0x600202F")]
    [Address(RVA = "0x1895EE0", Offset = "0x18948E0", VA = "0x181895EE0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600202F token=0x600202F RVA=0x1895EE0");
    }

    [Token(Token = "0x6002030")]
    [Address(RVA = "0x1896030", Offset = "0x1894A30", VA = "0x181896030")]
    private bool ReadyToFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002030 token=0x6002030 RVA=0x1896030");
    }

    [Token(Token = "0x6002031")]
    [Address(RVA = "0x18960A0", Offset = "0x1894AA0", VA = "0x1818960A0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002031 token=0x6002031 RVA=0x18960A0");
    }
}
