// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B43")]
public struct HandsChangePacket
{
    [Token(Token = "0x2001B44")]
    public enum EOperationType
    {
        [Token(Token = "0x4009ED3")]
        None,

        [Token(Token = "0x4009ED4")]
        Drop,

        [Token(Token = "0x4009ED5")]
        FastDrop,

        [Token(Token = "0x4009ED6")]
        CreateEmptyHands,

        [Token(Token = "0x4009ED7")]
        CreateFirearm,

        [Token(Token = "0x4009ED8")]
        CreateGrenade,

        [Token(Token = "0x4009ED9")]
        CreateMeds,

        [Token(Token = "0x4009EDA")]
        CreateKnife,

        [Token(Token = "0x4009EDB")]
        CreateQuickGrenadeThrow,

        [Token(Token = "0x4009EDC")]
        CreateQuickKnifeKick,

        [Token(Token = "0x4009EDD")]
        CreateQuickUseItem,

        [Token(Token = "0x4009EDE")]
        CreateUsableItem,

        [Token(Token = "0x4009EDF")]
        CreateRecorderItem,

        [Token(Token = "0x4009EE0")]
        DropAndCreateEmptyHands,

        [Token(Token = "0x4009EE1")]
        DropAndCreateFirearm,

        [Token(Token = "0x4009EE2")]
        DropAndCreateGrenade,

        [Token(Token = "0x4009EE3")]
        DropAndCreateMeds,

        [Token(Token = "0x4009EE4")]
        DropAndCreateKnife,

        [Token(Token = "0x4009EE5")]
        DropAndCreateQuickGrenadeThrow,

        [Token(Token = "0x4009EE6")]
        DropAndCreateQuickKnifeKick,

        [Token(Token = "0x4009EE7")]
        DropAndCreateQuickUseItem,

        [Token(Token = "0x4009EE8")]
        DropAndCreateUsableItem,
    }

    [Token(Token = "0x4009ECB")]
    private const int MAX_CALLBACK_ID = 2047;

    [Token(Token = "0x4009ECC")]
    [FieldOffset(Offset = "0x0")]
    public EOperationType OperationType;

    [Token(Token = "0x4009ECD")]
    [FieldOffset(Offset = "0x4")]
    public uint CallbackId;

    [Token(Token = "0x4009ECE")]
    [FieldOffset(Offset = "0x8")]
    public string ItemId;

    [Token(Token = "0x4009ECF")]
    [FieldOffset(Offset = "0x10")]
    public OneAndList<EBodyPart> MedsBodyParts;

    [Token(Token = "0x4009ED0")]
    [FieldOffset(Offset = "0x20")]
    public float MedsAmount;

    [Token(Token = "0x4009ED1")]
    [FieldOffset(Offset = "0x24")]
    public int AnimationVariant;

    [Token(Token = "0x600B278")]
    [Address(RVA = "0x8300F0", Offset = "0x82EAF0", VA = "0x1808300F0")]
    public static void Serialize(IBitStream stream, ref HandsChangePacket handsChangePacket, HandsChangePacket prevFrame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B278 token=0x600B278 RVA=0x8300F0");
    }

    [Token(Token = "0x600B279")]
    [Address(RVA = "0x830530", Offset = "0x82EF30", VA = "0x180830530")]
    public bool Equals(HandsChangePacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B279 token=0x600B279 RVA=0x830530");
    }

    [Token(Token = "0x600B27A")]
    [Address(RVA = "0x830660", Offset = "0x82F060", VA = "0x180830660", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B27A token=0x600B27A RVA=0x830660");
    }

    [Token(Token = "0x600B27B")]
    [Address(RVA = "0x830710", Offset = "0x82F110", VA = "0x180830710", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B27B token=0x600B27B RVA=0x830710");
    }
}
