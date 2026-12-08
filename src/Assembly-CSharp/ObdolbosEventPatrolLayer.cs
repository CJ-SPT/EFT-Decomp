// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003E6")]
public class ObdolbosEventPatrolLayer : BaseLogicLayer
{
    [Serializable]
    [Token(Token = "0x20003E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001423")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001424")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GroupPoint, bool> _003C_003E9__8_0;

        [Token(Token = "0x6001B0E")]
        [Address(RVA = "0x10B9250", Offset = "0x10B7C50", VA = "0x1810B9250")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B0E token=0x6001B0E RVA=0x10B9250");
        }

        [Token(Token = "0x6001B0F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B0F token=0x6001B0F RVA=0x6C2000");
        }

        [Token(Token = "0x6001B10")]
        [Address(RVA = "0x10B92F0", Offset = "0x10B7CF0", VA = "0x1810B92F0")]
        internal bool _003CFindPoint_003Eb__8_0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B10 token=0x6001B10 RVA=0x10B92F0");
        }
    }

    [Token(Token = "0x400141F")]
    [FieldOffset(Offset = "0x90")]
    private bool _canChange;

    [Token(Token = "0x4001420")]
    [FieldOffset(Offset = "0x98")]
    private CustomNavigationPoint _cachePoint;

    [Token(Token = "0x4001421")]
    [FieldOffset(Offset = "0xA0")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x4001422")]
    [FieldOffset(Offset = "0xA8")]
    private AICorePoint _lastCore;

    [Token(Token = "0x6001B07")]
    [Address(RVA = "0x10B83D0", Offset = "0x10B6DD0", VA = "0x1810B83D0")]
    public ObdolbosEventPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B07 token=0x6001B07 RVA=0x10B83D0");
    }

    [Token(Token = "0x6001B08")]
    [Address(RVA = "0x10B8490", Offset = "0x10B6E90", VA = "0x1810B8490")]
    private void OnInCoverChange(bool obj, CustomNavigationPoint arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B08 token=0x6001B08 RVA=0x10B8490");
    }

    [Token(Token = "0x6001B09")]
    [Address(RVA = "0x10B84A0", Offset = "0x10B6EA0", VA = "0x1810B84A0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B09 token=0x6001B09 RVA=0x10B84A0");
    }

    [Token(Token = "0x6001B0A")]
    [Address(RVA = "0x10B8730", Offset = "0x10B7130", VA = "0x1810B8730", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B0A token=0x6001B0A RVA=0x10B8730");
    }

    [Token(Token = "0x6001B0B")]
    [Address(RVA = "0x10B89B0", Offset = "0x10B73B0", VA = "0x1810B89B0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B0B token=0x6001B0B RVA=0x10B89B0");
    }

    [Token(Token = "0x6001B0C")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001B0C nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001B0D")]
    [Address(RVA = "0x10B9210", Offset = "0x10B7C10", VA = "0x1810B9210", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B0D token=0x6001B0D RVA=0x10B9210");
    }
}
