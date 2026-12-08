// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x200046E")]
public class BossWedgeAmbush : BaseWedgeLayer
{
    [Token(Token = "0x200046F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400178B")]
        [FieldOffset(Offset = "0x0")]
        public static Func<GroupPoint, bool> _003C0_003E__IsShootCoverPoint;
    }

    [Token(Token = "0x2000470")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x400178C")]
        [FieldOffset(Offset = "0x10")]
        public BossWedgeAmbush _003C_003E4__this;

        [Token(Token = "0x400178D")]
        [FieldOffset(Offset = "0x18")]
        public Func<CoverSearchData, CustomNavigationPoint> standardFind;

        [Token(Token = "0x600215B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600215B token=0x600215B RVA=0x6C2000");
        }

        [Token(Token = "0x600215C")]
        [Address(RVA = "0x1A2F640", Offset = "0x1A2E040", VA = "0x181A2F640")]
        internal CustomNavigationPoint _003CFindPoint_003Eb__0(CoverSearchData d)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600215C token=0x600215C RVA=0x1A2F640");
        }
    }

    [Token(Token = "0x400178A")]
    [FieldOffset(Offset = "0xB0")]
    private bool _isGetHitted;

    [Token(Token = "0x600214F")]
    [Address(RVA = "0x1A2E8C0", Offset = "0x1A2D2C0", VA = "0x181A2E8C0")]
    public BossWedgeAmbush(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600214F token=0x600214F RVA=0x1A2E8C0");
    }

    [Token(Token = "0x6002150")]
    [Address(RVA = "0x164EA70", Offset = "0x164D470", VA = "0x18164EA70")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002150 token=0x6002150 RVA=0x164EA70");
    }

    [Token(Token = "0x6002151")]
    [Address(RVA = "0x1A2E980", Offset = "0x1A2D380", VA = "0x181A2E980", Slot = "114")]
    public override CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> standardFind,
        bool checkCurrent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002151 token=0x6002151 RVA=0x1A2E980");
    }

    [Token(Token = "0x6002152")]
    [Address(RVA = "0x1A2EB60", Offset = "0x1A2D560", VA = "0x181A2EB60")]
    private static bool IsShootCoverPoint(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002152 token=0x6002152 RVA=0x1A2EB60");
    }

    [Token(Token = "0x6002153")]
    [Address(RVA = "0x1A2EBA0", Offset = "0x1A2D5A0", VA = "0x181A2EBA0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002153 token=0x6002153 RVA=0x1A2EBA0");
    }

    [Token(Token = "0x6002154")]
    [Address(RVA = "0x1A2EE40", Offset = "0x1A2D840", VA = "0x181A2EE40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002154 token=0x6002154 RVA=0x1A2EE40");
    }

    [Token(Token = "0x6002155")]
    [Address(RVA = "0x1A2EED0", Offset = "0x1A2D8D0", VA = "0x181A2EED0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002155 token=0x6002155 RVA=0x1A2EED0");
    }

    [Token(Token = "0x6002156")]
    [Address(RVA = "0x1A2F080", Offset = "0x1A2DA80", VA = "0x181A2F080", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002156 token=0x6002156 RVA=0x1A2F080");
    }

    [Token(Token = "0x6002157")]
    [Address(RVA = "0x1A2F320", Offset = "0x1A2DD20", VA = "0x181A2F320", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002157 token=0x6002157 RVA=0x1A2F320");
    }

    [Token(Token = "0x6002158")]
    [Address(RVA = "0x1A2F4C0", Offset = "0x1A2DEC0", VA = "0x181A2F4C0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002158 token=0x6002158 RVA=0x1A2F4C0");
    }

    [Token(Token = "0x6002159")]
    [Address(RVA = "0x1A2F550", Offset = "0x1A2DF50", VA = "0x181A2F550", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002159 token=0x6002159 RVA=0x1A2F550");
    }

    [Token(Token = "0x600215A")]
    [Address(RVA = "0x1A2F600", Offset = "0x1A2E000", VA = "0x181A2F600", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600215A token=0x600215A RVA=0x1A2F600");
    }
}
