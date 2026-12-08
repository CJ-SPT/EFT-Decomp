// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000019")]
public struct KnifePacket
{
    [Token(Token = "0x400008C")]
    [FieldOffset(Offset = "0x0")]
    public bool ExamineWeapon;

    [Token(Token = "0x400008D")]
    [FieldOffset(Offset = "0x1")]
    public bool BrakeCombo;

    [Token(Token = "0x400008E")]
    [FieldOffset(Offset = "0x2")]
    public bool MakeKnifeKick;

    [Token(Token = "0x400008F")]
    [FieldOffset(Offset = "0x3")]
    public bool AlternativeKick;

    [Token(Token = "0x4000090")]
    [FieldOffset(Offset = "0x4")]
    public EInteraction Gesture;

    [Token(Token = "0x4000091")]
    [FieldOffset(Offset = "0x5")]
    public EnableInventoryPacket EnableInventoryPacket;

    [Token(Token = "0x4000092")]
    [FieldOffset(Offset = "0x8")]
    public OneAndList<KnifeHitInfo> HitsForApproval;

    [Token(Token = "0x4000093")]
    [FieldOffset(Offset = "0x48")]
    public CompassPacket CompassPacket;

    [Token(Token = "0x17000005")]
    public bool HasCommandsForHands
    {
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x486FE30", Offset = "0x486E830", VA = "0x18486FE30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x486FE30"); }
    }
}
