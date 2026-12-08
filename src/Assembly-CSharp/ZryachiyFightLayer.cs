// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x200047D")]
public class ZryachiyFightLayer : ZryachiyAbstractLayer
{
    [Token(Token = "0x200047E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40017C6")]
        [FieldOffset(Offset = "0x10")]
        public ZryachiyFightLayer _003C_003E4__this;

        [Token(Token = "0x40017C7")]
        [FieldOffset(Offset = "0x18")]
        public float sD;

        [Token(Token = "0x60021DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021DA token=0x60021DA RVA=0x6C2000");
        }

        [Token(Token = "0x60021DB")]
        [Address(RVA = "0x1A3BE70", Offset = "0x1A3A870", VA = "0x181A3BE70")]
        internal bool _003CFindPoint_003Eb__0(GroupPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021DB token=0x60021DB RVA=0x1A3BE70");
        }
    }

    [Token(Token = "0x40017BC")]
    [FieldOffset(Offset = "0xB0")]
    private bool _doNoHitTransition;

    [Token(Token = "0x40017BD")]
    [FieldOffset(Offset = "0xB1")]
    private bool _doTeleport;

    [Token(Token = "0x40017BE")]
    [FieldOffset(Offset = "0xB4")]
    private float _lastTimeHitTarget;

    [Token(Token = "0x40017BF")]
    [FieldOffset(Offset = "0xB8")]
    private float _lastKill;

    [Token(Token = "0x40017C0")]
    [FieldOffset(Offset = "0xBC")]
    private float _lastPeriodFail;

    [Token(Token = "0x40017C1")]
    [FieldOffset(Offset = "0xC0")]
    private readonly float _checkPeriodFail;

    [Token(Token = "0x40017C2")]
    [FieldOffset(Offset = "0xC4")]
    private int _checksCount;

    [Token(Token = "0x40017C3")]
    [FieldOffset(Offset = "0xC8")]
    private readonly int _maxChecksCount;

    [Token(Token = "0x40017C4")]
    [FieldOffset(Offset = "0xCC")]
    private bool _doChangePlace;

    [Token(Token = "0x40017C5")]
    [FieldOffset(Offset = "0xD0")]
    private List<CustomNavigationPoint> closePossible;

    [Token(Token = "0x17000584")]
    public float MIN_DIST_TO_TELEPORT
    {
        [Token(Token = "0x60021C7")]
        [Address(RVA = "0x1A39B40", Offset = "0x1A38540", VA = "0x181A39B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021C7 token=0x60021C7 RVA=0x1A39B40"); }
    }

    [Token(Token = "0x17000585")]
    public float CHANCE_TELEPORT
    {
        [Token(Token = "0x60021C8")]
        [Address(RVA = "0x1A39B80", Offset = "0x1A38580", VA = "0x181A39B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021C8 token=0x60021C8 RVA=0x1A39B80"); }
    }

    [Token(Token = "0x17000586")]
    public float MIN_DIST_TO_NEXT_COVER
    {
        [Token(Token = "0x60021C9")]
        [Address(RVA = "0x1A39BC0", Offset = "0x1A385C0", VA = "0x181A39BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021C9 token=0x60021C9 RVA=0x1A39BC0"); }
    }

    [Token(Token = "0x17000587")]
    private float _lastTimeShootTarget
    {
        [Token(Token = "0x60021CA")]
        [Address(RVA = "0x1A39C00", Offset = "0x1A38600", VA = "0x181A39C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021CA token=0x60021CA RVA=0x1A39C00"); }
    }

    [Token(Token = "0x60021CB")]
    [Address(RVA = "0x1A39C30", Offset = "0x1A38630", VA = "0x181A39C30")]
    public ZryachiyFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021CB token=0x60021CB RVA=0x1A39C30");
    }

    [Token(Token = "0x60021CC")]
    [Address(RVA = "0x1A3A270", Offset = "0x1A38C70", VA = "0x181A3A270", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021CC token=0x60021CC RVA=0x1A3A270");
    }

    [Token(Token = "0x60021CD")]
    [Address(RVA = "0x1A3A570", Offset = "0x1A38F70", VA = "0x181A3A570", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021CD token=0x60021CD RVA=0x1A3A570");
    }

    [Token(Token = "0x60021CE")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021CE token=0x60021CE RVA=0xF29F60");
    }

    [Token(Token = "0x60021CF")]
    [Address(RVA = "0x1A3AAA0", Offset = "0x1A394A0", VA = "0x181A3AAA0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021CF token=0x60021CF RVA=0x1A3AAA0");
    }

    [Token(Token = "0x60021D0")]
    [Address(RVA = "0x1A3AAE0", Offset = "0x1A394E0", VA = "0x181A3AAE0", Slot = "39")]
    protected override AICoreActionEnd EndCrawlNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D0 token=0x60021D0 RVA=0x1A3AAE0");
    }

    [Token(Token = "0x60021D1")]
    [Address(RVA = "0x1A3ABE0", Offset = "0x1A395E0", VA = "0x181A3ABE0", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D1 token=0x60021D1 RVA=0x1A3ABE0");
    }

    [Token(Token = "0x60021D2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnPlayerEnter(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D2 token=0x60021D2 RVA=0x6C2000");
    }

    [Token(Token = "0x60021D3")]
    [Address(RVA = "0x1A3B190", Offset = "0x1A39B90", VA = "0x181A3B190")]
    private void OnPlayerExit(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D3 token=0x60021D3 RVA=0x1A3B190");
    }

    [Token(Token = "0x60021D4")]
    [Address(RVA = "0x1A3B360", Offset = "0x1A39D60", VA = "0x181A3B360")]
    private void DoTransition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D4 token=0x60021D4 RVA=0x1A3B360");
    }

    [Token(Token = "0x60021D5")]
    [Address(RVA = "0x1A3BA60", Offset = "0x1A3A460", VA = "0x181A3BA60")]
    private void OnHitTarget(IPlayer arg1, DamageInfo arg2, EBodyPart arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D5 token=0x60021D5 RVA=0x1A3BA60");
    }

    [Token(Token = "0x60021D6")]
    [Address(RVA = "0x1A3BAC0", Offset = "0x1A3A4C0", VA = "0x181A3BAC0")]
    private void OnKillTarget(string arg1, DamageInfo arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D6 token=0x60021D6 RVA=0x1A3BAC0");
    }

    [Token(Token = "0x60021D7")]
    [Address(RVA = "0x1A3BC20", Offset = "0x1A3A620", VA = "0x181A3BC20")]
    private bool KillSoon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D7 token=0x60021D7 RVA=0x1A3BC20");
    }

    [Token(Token = "0x60021D8")]
    [Address(RVA = "0x1A3BC90", Offset = "0x1A3A690", VA = "0x181A3BC90", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D8 token=0x60021D8 RVA=0x1A3BC90");
    }

    [Token(Token = "0x60021D9")]
    [Address(RVA = "0x1A3BDB0", Offset = "0x1A3A7B0", VA = "0x181A3BDB0")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__18_0(CustomNavigationPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021D9 token=0x60021D9 RVA=0x1A3BDB0");
    }
}
