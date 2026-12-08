// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000480")]
public class ZryachiyPatrolLayer : ZryachiyAbstractLayer
{
    [Serializable]
    [Token(Token = "0x2000481")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40017D0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40017D1")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__6_1;

        [Token(Token = "0x60021F7")]
        [Address(RVA = "0x1A66F00", Offset = "0x1A65900", VA = "0x181A66F00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F7 token=0x60021F7 RVA=0x1A66F00");
        }

        [Token(Token = "0x60021F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F8 token=0x60021F8 RVA=0x6C2000");
        }

        [Token(Token = "0x60021F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetDecision_003Eb__6_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F9 token=0x60021F9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40017CB")]
    private const int RUN_END_DIST = 6;

    [Token(Token = "0x40017CC")]
    private const int DELAY_AFTER_SHOOT = 8;

    [Token(Token = "0x40017CD")]
    [FieldOffset(Offset = "0xB0")]
    private readonly float _startTime;

    [Token(Token = "0x40017CE")]
    [FieldOffset(Offset = "0xB8")]
    private AIPlaceInfo _lookTo;

    [Token(Token = "0x40017CF")]
    [FieldOffset(Offset = "0xC0")]
    private readonly List<CustomNavigationPoint> _myPlaces;

    [Token(Token = "0x60021E8")]
    [Address(RVA = "0x1A3C740", Offset = "0x1A3B140", VA = "0x181A3C740")]
    public ZryachiyPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E8 token=0x60021E8 RVA=0x1A3C740");
    }

    [Token(Token = "0x60021E9")]
    [Address(RVA = "0x1A3CB30", Offset = "0x1A3B530", VA = "0x181A3CB30", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021E9 token=0x60021E9 RVA=0x1A3CB30");
    }

    [Token(Token = "0x60021EA")]
    [Address(RVA = "0x1A3D500", Offset = "0x1A3BF00", VA = "0x181A3D500")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> SetPointAndLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021EA token=0x60021EA RVA=0x1A3D500");
    }

    [Token(Token = "0x60021EB")]
    [Address(RVA = "0x1A3D770", Offset = "0x1A3C170", VA = "0x181A3D770", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021EB token=0x60021EB RVA=0x1A3D770");
    }

    [Token(Token = "0x60021EC")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x060021EC nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x60021ED")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021ED token=0x60021ED RVA=0xF21D40");
    }

    [Token(Token = "0x60021EE")]
    [Address(RVA = "0x1A3DA20", Offset = "0x1A3C420", VA = "0x181A3DA20", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021EE token=0x60021EE RVA=0x1A3DA20");
    }

    [Token(Token = "0x60021EF")]
    [Address(RVA = "0x1A3DA60", Offset = "0x1A3C460", VA = "0x181A3DA60", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021EF token=0x60021EF RVA=0x1A3DA60");
    }

    [Token(Token = "0x60021F0")]
    [Address(RVA = "0x1A3DCA0", Offset = "0x1A3C6A0", VA = "0x181A3DCA0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F0 token=0x60021F0 RVA=0x1A3DCA0");
    }

    [Token(Token = "0x60021F1")]
    [Address(RVA = "0x1A3DFE0", Offset = "0x1A3C9E0", VA = "0x181A3DFE0", Slot = "39")]
    protected override AICoreActionEnd EndCrawlNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F1 token=0x60021F1 RVA=0x1A3DFE0");
    }

    [Token(Token = "0x60021F2")]
    [Address(RVA = "0x1A3E0D0", Offset = "0x1A3CAD0", VA = "0x181A3E0D0", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F2 token=0x60021F2 RVA=0x1A3E0D0");
    }

    [Token(Token = "0x60021F3")]
    [Address(RVA = "0x1A3E340", Offset = "0x1A3CD40", VA = "0x181A3E340", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F3 token=0x60021F3 RVA=0x1A3E340");
    }

    [Token(Token = "0x60021F4")]
    [Address(RVA = "0x1A3E450", Offset = "0x1A3CE50", VA = "0x181A3E450")]
    private CoverSearchData GetCoverSearchData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F4 token=0x60021F4 RVA=0x1A3E450");
    }

    [Token(Token = "0x60021F5")]
    [Address(RVA = "0x1A3E670", Offset = "0x1A3D070", VA = "0x181A3E670")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__5_0(CustomNavigationPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F5 token=0x60021F5 RVA=0x1A3E670");
    }

    [Token(Token = "0x60021F6")]
    [Address(RVA = "0xF30690", Offset = "0xF2F090", VA = "0x180F30690")]
    [CompilerGenerated]
    private void _003CGetDecision_003Eb__6_0(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021F6 token=0x60021F6 RVA=0xF30690");
    }
}
