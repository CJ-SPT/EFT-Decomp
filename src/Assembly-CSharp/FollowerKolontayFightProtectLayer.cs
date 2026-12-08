// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000420")]
public class FollowerKolontayFightProtectLayer : KolontayAbstractFightLayer
{
    [Token(Token = "0x4001546")]
    [FieldOffset(Offset = "0xA0")]
    private readonly BossFinder<BossKolontay> _boss;

    [Token(Token = "0x4001547")]
    [FieldOffset(Offset = "0xA8")]
    private float _nextCheckCover;

    [Token(Token = "0x4001548")]
    [FieldOffset(Offset = "0xAC")]
    private float _nextCheckAttack;

    [Token(Token = "0x4001549")]
    [FieldOffset(Offset = "0xB0")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x400154A")]
    [FieldOffset(Offset = "0xB8")]
    private readonly WDictionary<BotLogicDecision> _rndChanceOnlySuppress;

    [Token(Token = "0x400154B")]
    [FieldOffset(Offset = "0xC0")]
    private readonly WDictionary<BotLogicDecision> _rndChanceWithAttackMoving;

    [Token(Token = "0x400154C")]
    [FieldOffset(Offset = "0xC8")]
    private readonly WDictionary<BotLogicDecision> _rndChanceSimple;

    [Token(Token = "0x400154D")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x400154E")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private CustomNavigationPoint _coverInMiddle__BackingField;

    [Token(Token = "0x400154F")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private CustomNavigationPoint _coverForAttack__BackingField;

    [Token(Token = "0x17000564")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x6001D74")]
        [Address(RVA = "0x7D23B0", Offset = "0x7D0DB0", VA = "0x1807D23B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001D74 nativeRVA=0x7D23B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6001D75")]
        [Address(RVA = "0x7D23C0", Offset = "0x7D0DC0", VA = "0x1807D23C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001D75 nativeRVA=0x7D23C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x17000565")]
    public CustomNavigationPoint _coverInMiddle
    {
        [Token(Token = "0x6001D76")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001D76 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverInMiddle__BackingField;
        }
        [Token(Token = "0x6001D77")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D77 token=0x6001D77 RVA=0x722DF0"); }
    }

    [Token(Token = "0x17000566")]
    public CustomNavigationPoint _coverForAttack
    {
        [Token(Token = "0x6001D78")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001D78 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverForAttack__BackingField;
        }
        [Token(Token = "0x6001D79")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D79 token=0x6001D79 RVA=0x722E60"); }
    }

    [Token(Token = "0x6001D7A")]
    [Address(RVA = "0x13FA170", Offset = "0x13F8B70", VA = "0x1813FA170")]
    public FollowerKolontayFightProtectLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D7A token=0x6001D7A RVA=0x13FA170");
    }

    [Token(Token = "0x6001D7B")]
    [Address(RVA = "0x13FA5D0", Offset = "0x13F8FD0", VA = "0x1813FA5D0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D7B token=0x6001D7B RVA=0x13FA5D0");
    }

    [Token(Token = "0x6001D7C")]
    [Address(RVA = "0x13FA610", Offset = "0x13F9010", VA = "0x1813FA610", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D7C token=0x6001D7C RVA=0x13FA610");
    }

    [Token(Token = "0x6001D7D")]
    [Address(RVA = "0x13FAD00", Offset = "0x13F9700", VA = "0x1813FAD00", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D7D token=0x6001D7D RVA=0x13FAD00");
    }

    [Token(Token = "0x6001D7E")]
    [Address(RVA = "0x13FAE20", Offset = "0x13F9820", VA = "0x1813FAE20", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D7E token=0x6001D7E RVA=0x13FAE20");
    }

    [Token(Token = "0x6001D7F")]
    [Address(RVA = "0x13FAFB0", Offset = "0x13F99B0", VA = "0x1813FAFB0")]
    protected void RecheckCoverForAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D7F token=0x6001D7F RVA=0x13FAFB0");
    }

    [Token(Token = "0x6001D80")]
    [Address(RVA = "0x13FB390", Offset = "0x13F9D90", VA = "0x1813FB390")]
    protected CoverSearchData RecheckCoverDataForAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D80 token=0x6001D80 RVA=0x13FB390");
    }

    [Token(Token = "0x6001D81")]
    [Address(RVA = "0x13FB6C0", Offset = "0x13FA0C0", VA = "0x1813FB6C0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D81 token=0x6001D81 RVA=0x13FB6C0");
    }

    [Token(Token = "0x6001D82")]
    [Address(RVA = "0x13FBA30", Offset = "0x13FA430", VA = "0x1813FBA30", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D82 token=0x6001D82 RVA=0x13FBA30");
    }

    [Token(Token = "0x6001D83")]
    [Address(RVA = "0x13FBAD0", Offset = "0x13FA4D0", VA = "0x1813FBAD0")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D83 token=0x6001D83 RVA=0x13FBAD0");
    }

    [Token(Token = "0x6001D84")]
    [Address(RVA = "0x13FC040", Offset = "0x13FAA40", VA = "0x1813FC040", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D84 token=0x6001D84 RVA=0x13FC040");
    }

    [Token(Token = "0x6001D85")]
    [Address(RVA = "0x13FC250", Offset = "0x13FAC50", VA = "0x1813FC250")]
    protected CoverSearchData RecheckCoverData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D85 token=0x6001D85 RVA=0x13FC250");
    }

    [Token(Token = "0x6001D86")]
    [Address(RVA = "0x13FC490", Offset = "0x13FAE90", VA = "0x1813FC490", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D86 token=0x6001D86 RVA=0x13FC490");
    }

    [Token(Token = "0x6001D87")]
    [Address(RVA = "0x13FC6A0", Offset = "0x13FB0A0", VA = "0x1813FC6A0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D87 token=0x6001D87 RVA=0x13FC6A0");
    }

    [Token(Token = "0x6001D88")]
    [Address(RVA = "0x13FC700", Offset = "0x13FB100", VA = "0x1813FC700", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D88 token=0x6001D88 RVA=0x13FC700");
    }

    [Token(Token = "0x6001D89")]
    [Address(RVA = "0x13FC800", Offset = "0x13FB200", VA = "0x1813FC800", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D89 token=0x6001D89 RVA=0x13FC800");
    }

    [Token(Token = "0x6001D8A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D8A token=0x6001D8A RVA=0xF21D40");
    }

    [Token(Token = "0x6001D8B")]
    [Address(RVA = "0x13FCC30", Offset = "0x13FB630", VA = "0x1813FCC30")]
    private Vector3 CenterFindCoverPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D8B token=0x6001D8B RVA=0x13FCC30");
    }

    [Token(Token = "0x6001D8C")]
    [Address(RVA = "0x13FCD70", Offset = "0x13FB770", VA = "0x1813FCD70", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D8C token=0x6001D8C RVA=0x13FCD70");
    }

    [Token(Token = "0x6001D8D")]
    [Address(RVA = "0x13FCDD0", Offset = "0x13FB7D0", VA = "0x1813FCDD0")]
    [CompilerGenerated]
    private bool _003CFindPoint_003Eb__26_0(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D8D token=0x6001D8D RVA=0x13FCDD0");
    }
}
