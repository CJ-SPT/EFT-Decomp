// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000441")]
public class PatrolStayAtPositionLayerWithIndoor : PatrolStayAtPositionLayer
{
    [Token(Token = "0x2000442")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40015F4")]
        [FieldOffset(Offset = "0x10")]
        public PatrolStayAtPositionLayerWithIndoor _003C_003E4__this;

        [Token(Token = "0x40015F5")]
        [FieldOffset(Offset = "0x18")]
        public int? placeId;

        [Token(Token = "0x6001EE2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE2 token=0x6001EE2 RVA=0x6C2000");
        }

        [Token(Token = "0x6001EE3")]
        [Address(RVA = "0x1719A20", Offset = "0x1718420", VA = "0x181719A20")]
        internal bool _003CFindIndoorPointNearCore_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE3 token=0x6001EE3 RVA=0x1719A20");
        }
    }

    [Token(Token = "0x40015EB")]
    private const float INDOOR_HOLD_RECHECK_FAIL_PERIOD = 5f;

    [Token(Token = "0x40015EC")]
    private const float INDOOR_HOLD_RECHECK_SUCCESS_PERIOD = 50f;

    [Token(Token = "0x40015ED")]
    [FieldOffset(Offset = "0xD0")]
    private readonly string _name;

    [Token(Token = "0x40015EE")]
    [FieldOffset(Offset = "0xD8")]
    private bool _isIndoor;

    [Token(Token = "0x40015EF")]
    [FieldOffset(Offset = "0xD9")]
    private bool _useGroupPlacement;

    [Token(Token = "0x40015F0")]
    [FieldOffset(Offset = "0xDC")]
    private float _groupPlacementMinSDist;

    [Token(Token = "0x40015F1")]
    [FieldOffset(Offset = "0xE0")]
    private float _groupPlacementMaxSDist;

    [Token(Token = "0x40015F2")]
    [FieldOffset(Offset = "0xE4")]
    private int _groupPlacementPlaceId;

    [Token(Token = "0x40015F3")]
    [FieldOffset(Offset = "0xE8")]
    private float _nextIndoorHoldCheck;

    [Token(Token = "0x6001ED4")]
    [Address(RVA = "0x1718140", Offset = "0x1716B40", VA = "0x181718140")]
    public PatrolStayAtPositionLayerWithIndoor(BotOwner bot, int priority, bool canUseGreenPoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED4 token=0x6001ED4 RVA=0x1718140");
    }

    [Token(Token = "0x6001ED5")]
    [Address(RVA = "0x1718230", Offset = "0x1716C30", VA = "0x181718230", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED5 token=0x6001ED5 RVA=0x1718230");
    }

    [Token(Token = "0x6001ED6")]
    [Address(RVA = "0x1718310", Offset = "0x1716D10", VA = "0x181718310", Slot = "11")]
    public override void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED6 token=0x6001ED6 RVA=0x1718310");
    }

    [Token(Token = "0x6001ED7")]
    [Address(RVA = "0x1718330", Offset = "0x1716D30", VA = "0x181718330")]
    private void DrawCorePointGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED7 token=0x6001ED7 RVA=0x1718330");
    }

    [Token(Token = "0x6001ED8")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001ED8 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001ED9")]
    [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "12")]
    public override string Name()
    {
        // Reimplemented token=0x06001ED9 nativeRVA=0x702D70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._name;
    }

    [Token(Token = "0x6001EDA")]
    [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
    public void SetInside(bool isIndoorZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EDA token=0x6001EDA RVA=0xAF52B0");
    }

    [Token(Token = "0x6001EDB")]
    [Address(RVA = "0x17187B0", Offset = "0x17171B0", VA = "0x1817187B0")]
    public void SetGroupPlacement(float minDistFromCore, float maxDistFromCore, int placeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EDB token=0x6001EDB RVA=0x17187B0");
    }

    [Token(Token = "0x6001EDC")]
    [Address(RVA = "0x1718850", Offset = "0x1717250", VA = "0x181718850", Slot = "117")]
    protected override bool IsPointGood(CustomNavigationPoint cachedPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EDC token=0x6001EDC RVA=0x1718850");
    }

    [Token(Token = "0x6001EDD")]
    [Address(RVA = "0x1718940", Offset = "0x1717340", VA = "0x181718940")]
    private CustomNavigationPoint GetPoint2(CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EDD token=0x6001EDD RVA=0x1718940");
    }

    [Token(Token = "0x6001EDE")]
    [Address(RVA = "0x17191C0", Offset = "0x1717BC0", VA = "0x1817191C0")]
    private CustomNavigationPoint FindGroupPlacementPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EDE token=0x6001EDE RVA=0x17191C0");
    }

    [Token(Token = "0x6001EDF")]
    [Address(RVA = "0x17193D0", Offset = "0x1717DD0", VA = "0x1817193D0")]
    private CustomNavigationPoint FindIndoorPointNearCore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EDF token=0x6001EDF RVA=0x17193D0");
    }

    [Token(Token = "0x6001EE0")]
    [Address(RVA = "0x17195A0", Offset = "0x1717FA0", VA = "0x1817195A0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE0 token=0x6001EE0 RVA=0x17195A0");
    }

    [Token(Token = "0x6001EE1")]
    [Address(RVA = "0x1719920", Offset = "0x1718320", VA = "0x181719920")]
    [CompilerGenerated]
    private bool _003CFindGroupPlacementPoint_003Eb__19_0(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE1 token=0x6001EE1 RVA=0x1719920");
    }
}
