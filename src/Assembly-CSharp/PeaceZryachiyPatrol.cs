// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000405")]
public class PeaceZryachiyPatrol : BaseLogicLayer
{
    [Serializable]
    [Token(Token = "0x2000406")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40014E5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40014E6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GroupPoint, bool> _003C_003E9__5_0;

        [Token(Token = "0x6001C87")]
        [Address(RVA = "0x13E7040", Offset = "0x13E5A40", VA = "0x1813E7040")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C87 token=0x6001C87 RVA=0x13E7040");
        }

        [Token(Token = "0x6001C88")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C88 token=0x6001C88 RVA=0x6C2000");
        }

        [Token(Token = "0x6001C89")]
        [Address(RVA = "0x10B92F0", Offset = "0x10B7CF0", VA = "0x1810B92F0")]
        internal bool _003CFindPoint_003Eb__5_0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C89 token=0x6001C89 RVA=0x10B92F0");
        }
    }

    [Token(Token = "0x40014E2")]
    [FieldOffset(Offset = "0x90")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x40014E3")]
    [FieldOffset(Offset = "0x98")]
    private AICorePoint _lastCore;

    [Token(Token = "0x40014E4")]
    [FieldOffset(Offset = "0xA0")]
    private float _nextTryToDrop;

    [Token(Token = "0x6001C7F")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public PeaceZryachiyPatrol(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C7F token=0x6001C7F RVA=0xF206C0");
    }

    [Token(Token = "0x6001C80")]
    [Address(RVA = "0x13E6220", Offset = "0x13E4C20", VA = "0x1813E6220", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C80 token=0x6001C80 RVA=0x13E6220");
    }

    [Token(Token = "0x6001C81")]
    [Address(RVA = "0x13E6490", Offset = "0x13E4E90", VA = "0x1813E6490", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C81 token=0x6001C81 RVA=0x13E6490");
    }

    [Token(Token = "0x6001C82")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001C82 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001C83")]
    [Address(RVA = "0x13E6CF0", Offset = "0x13E56F0", VA = "0x1813E6CF0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C83 token=0x6001C83 RVA=0x13E6CF0");
    }

    [Token(Token = "0x6001C84")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C84 token=0x6001C84 RVA=0x10B7E40");
    }

    [Token(Token = "0x6001C85")]
    [Address(RVA = "0x13E6D30", Offset = "0x13E5730", VA = "0x1813E6D30", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C85 token=0x6001C85 RVA=0x13E6D30");
    }

    [Token(Token = "0x6001C86")]
    [Address(RVA = "0x13E6FB0", Offset = "0x13E59B0", VA = "0x1813E6FB0")]
    protected bool ProcessHoldByTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C86 token=0x6001C86 RVA=0x13E6FB0");
    }
}
