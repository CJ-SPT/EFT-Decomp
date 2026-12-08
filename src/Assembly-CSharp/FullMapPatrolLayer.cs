// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003F9")]
public class FullMapPatrolLayer : PatrolAssaultLayer
{
    [Serializable]
    [Token(Token = "0x20003FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40014D0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40014D1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GroupPoint, bool> _003C_003E9__8_0;

        [Token(Token = "0x40014D2")]
        [FieldOffset(Offset = "0x10")]
        public static Func<GroupPoint, bool> _003C_003E9__8_1;

        [Token(Token = "0x6001C2A")]
        [Address(RVA = "0x13E0BC0", Offset = "0x13DF5C0", VA = "0x1813E0BC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C2A token=0x6001C2A RVA=0x13E0BC0");
        }

        [Token(Token = "0x6001C2B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C2B token=0x6001C2B RVA=0x6C2000");
        }

        [Token(Token = "0x6001C2C")]
        [Address(RVA = "0x13E0C60", Offset = "0x13DF660", VA = "0x1813E0C60")]
        internal bool _003CFindPoint_003Eb__8_0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C2C token=0x6001C2C RVA=0x13E0C60");
        }

        [Token(Token = "0x6001C2D")]
        [Address(RVA = "0x13E0C60", Offset = "0x13DF660", VA = "0x1813E0C60")]
        internal bool _003CFindPoint_003Eb__8_1(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C2D token=0x6001C2D RVA=0x13E0C60");
        }
    }

    [Token(Token = "0x40014CA")]
    [FieldOffset(Offset = "0x98")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x40014CB")]
    [FieldOffset(Offset = "0xA0")]
    private AICorePoint _lastCore;

    [Token(Token = "0x40014CC")]
    [FieldOffset(Offset = "0xA8")]
    private float MAX_STAY_AT_COVER;

    [Token(Token = "0x40014CD")]
    [FieldOffset(Offset = "0xAC")]
    private float MIN_STAY_AT_COVER;

    [Token(Token = "0x40014CE")]
    [FieldOffset(Offset = "0xB0")]
    private float _stayAtCover;

    [Token(Token = "0x40014CF")]
    [FieldOffset(Offset = "0xB4")]
    private float _lastTimeSetPoint;

    [Token(Token = "0x6001C1F")]
    [Address(RVA = "0x13DF7C0", Offset = "0x13DE1C0", VA = "0x1813DF7C0")]
    public FullMapPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C1F token=0x6001C1F RVA=0x13DF7C0");
    }

    [Token(Token = "0x6001C20")]
    [Address(RVA = "0x13DF850", Offset = "0x13DE250", VA = "0x1813DF850", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C20 token=0x6001C20 RVA=0x13DF850");
    }

    [Token(Token = "0x6001C21")]
    [Address(RVA = "0x13DFBB0", Offset = "0x13DE5B0", VA = "0x1813DFBB0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C21 token=0x6001C21 RVA=0x13DFBB0");
    }

    [Token(Token = "0x6001C22")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "44")]
    protected override AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C22 token=0x6001C22 RVA=0xF21D40");
    }

    [Token(Token = "0x6001C23")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "71")]
    protected override AICoreActionEnd EndAlternativePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C23 token=0x6001C23 RVA=0xF21D40");
    }

    [Token(Token = "0x6001C24")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001C24 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001C25")]
    [Address(RVA = "0x13E0580", Offset = "0x13DEF80", VA = "0x1813E0580", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C25 token=0x6001C25 RVA=0x13E0580");
    }

    [Token(Token = "0x6001C26")]
    [Address(RVA = "0x13E05C0", Offset = "0x13DEFC0", VA = "0x1813E05C0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C26 token=0x6001C26 RVA=0x13E05C0");
    }

    [Token(Token = "0x6001C27")]
    [Address(RVA = "0x13E05F0", Offset = "0x13DEFF0", VA = "0x1813E05F0", Slot = "59")]
    protected override AICoreActionEnd EndGoToCoverPointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C27 token=0x6001C27 RVA=0x13E05F0");
    }

    [Token(Token = "0x6001C28")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C28 token=0x6001C28 RVA=0x10B7E40");
    }

    [Token(Token = "0x6001C29")]
    [Address(RVA = "0x13E0840", Offset = "0x13DF240", VA = "0x1813E0840", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C29 token=0x6001C29 RVA=0x13E0840");
    }
}
