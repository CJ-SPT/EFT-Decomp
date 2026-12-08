// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200043C")]
public class PartisanStalkeringManyLayer : BaseLogicLayer
{
    [Token(Token = "0x40015CC")]
    [FieldOffset(Offset = "0x90")]
    private BossFinder<BossPartisan> _boss;

    [Token(Token = "0x40015CD")]
    [FieldOffset(Offset = "0x98")]
    private float _smoothTime;

    [Token(Token = "0x40015CE")]
    [FieldOffset(Offset = "0xA0")]
    private CustomNavigationPoint _lastChoose;

    [Token(Token = "0x40015CF")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastTimeChoose;

    [Token(Token = "0x40015D0")]
    [FieldOffset(Offset = "0xAC")]
    private bool _isMinesPlanted;

    [Token(Token = "0x40015D1")]
    [FieldOffset(Offset = "0xAD")]
    private bool _changeGoANdMoveStealth;

    [Token(Token = "0x40015D2")]
    public const int MORE_ENEMIES_THAN = 1;

    [Token(Token = "0x40015D3")]
    private const int HOLD_PERIOD = 61;

    [Token(Token = "0x6001E89")]
    [Address(RVA = "0x1585C00", Offset = "0x1584600", VA = "0x181585C00")]
    public PartisanStalkeringManyLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E89 token=0x6001E89 RVA=0x1585C00");
    }

    [Token(Token = "0x6001E8A")]
    [Address(RVA = "0x1585E00", Offset = "0x1584800", VA = "0x181585E00", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E8A token=0x6001E8A RVA=0x1585E00");
    }

    [Token(Token = "0x6001E8B")]
    [Address(RVA = "0x1585F10", Offset = "0x1584910", VA = "0x181585F10", Slot = "36")]
    protected override AICoreActionEnd EndMoveStealthy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E8B token=0x6001E8B RVA=0x1585F10");
    }

    [Token(Token = "0x6001E8C")]
    [Address(RVA = "0x15860A0", Offset = "0x1584AA0", VA = "0x1815860A0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E8C token=0x6001E8C RVA=0x15860A0");
    }

    [Token(Token = "0x6001E8D")]
    [Address(RVA = "0x1586240", Offset = "0x1584C40", VA = "0x181586240", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E8D token=0x6001E8D RVA=0x1586240");
    }

    [Token(Token = "0x6001E8E")]
    [Address(RVA = "0x1586710", Offset = "0x1585110", VA = "0x181586710", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E8E token=0x6001E8E RVA=0x1586710");
    }

    [Token(Token = "0x6001E8F")]
    [Address(RVA = "0x15869F0", Offset = "0x15853F0", VA = "0x1815869F0")]
    private void RefreshNewPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E8F token=0x6001E8F RVA=0x15869F0");
    }

    [Token(Token = "0x6001E90")]
    [Address(RVA = "0x15871B0", Offset = "0x1585BB0", VA = "0x1815871B0")]
    private void OnMinesCacheCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E90 token=0x6001E90 RVA=0x15871B0");
    }

    [Token(Token = "0x6001E91")]
    [Address(RVA = "0x15871C0", Offset = "0x1585BC0", VA = "0x1815871C0")]
    private void OnMinesStartCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E91 token=0x6001E91 RVA=0x15871C0");
    }

    [Token(Token = "0x6001E92")]
    [Address(RVA = "0x15871D0", Offset = "0x1585BD0", VA = "0x1815871D0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E92 token=0x6001E92 RVA=0x15871D0");
    }

    [Token(Token = "0x6001E93")]
    [Address(RVA = "0x1587410", Offset = "0x1585E10", VA = "0x181587410", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E93 token=0x6001E93 RVA=0x1587410");
    }

    [Token(Token = "0x6001E94")]
    [Address(RVA = "0x12485A0", Offset = "0x1246FA0", VA = "0x1812485A0")]
    [CompilerGenerated]
    private bool _003CRefreshNewPoint_003Eb__14_0(GroupPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E94 token=0x6001E94 RVA=0x12485A0");
    }
}
