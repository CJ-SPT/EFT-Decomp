// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200040B")]
public class SummoningPriestPatrol : SectantSummoningBase
{
    [Serializable]
    [Token(Token = "0x200040C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40014F6")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40014F7")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GroupPoint, bool> _003C_003E9__4_0;

        [Token(Token = "0x6001CAF")]
        [Address(RVA = "0x13E9770", Offset = "0x13E8170", VA = "0x1813E9770")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CAF token=0x6001CAF RVA=0x13E9770");
        }

        [Token(Token = "0x6001CB0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CB0 token=0x6001CB0 RVA=0x6C2000");
        }

        [Token(Token = "0x6001CB1")]
        [Address(RVA = "0x10B92F0", Offset = "0x10B7CF0", VA = "0x1810B92F0")]
        internal bool _003CFindPoint_003Eb__4_0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CB1 token=0x6001CB1 RVA=0x10B92F0");
        }
    }

    [Token(Token = "0x40014F4")]
    [FieldOffset(Offset = "0x90")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x40014F5")]
    [FieldOffset(Offset = "0x98")]
    private Vector3? _CenterFound;

    [Token(Token = "0x6001CA8")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public SummoningPriestPatrol(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CA8 token=0x6001CA8 RVA=0xF206C0");
    }

    [Token(Token = "0x6001CA9")]
    [Address(RVA = "0x13E8E80", Offset = "0x13E7880", VA = "0x1813E8E80", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CA9 token=0x6001CA9 RVA=0x13E8E80");
    }

    [Token(Token = "0x6001CAA")]
    [Address(RVA = "0x13E90F0", Offset = "0x13E7AF0", VA = "0x1813E90F0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CAA token=0x6001CAA RVA=0x13E90F0");
    }

    [Token(Token = "0x6001CAB")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001CAB nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001CAC")]
    [Address(RVA = "0x13E9570", Offset = "0x13E7F70", VA = "0x1813E9570", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CAC token=0x6001CAC RVA=0x13E9570");
    }

    [Token(Token = "0x6001CAD")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CAD token=0x6001CAD RVA=0x10B7E40");
    }

    [Token(Token = "0x6001CAE")]
    [Address(RVA = "0x13E95B0", Offset = "0x13E7FB0", VA = "0x1813E95B0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CAE token=0x6001CAE RVA=0x13E95B0");
    }
}
