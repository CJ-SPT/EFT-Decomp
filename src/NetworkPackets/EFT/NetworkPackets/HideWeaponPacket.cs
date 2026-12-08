// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000015")]
public struct HideWeaponPacket
{
    [Token(Token = "0x4000074")]
    [FieldOffset(Offset = "0x0")]
    public bool HideWeapon;

    [Token(Token = "0x4000075")]
    [FieldOffset(Offset = "0x1")]
    public bool FastDrop;

    [Token(Token = "0x4000076")]
    [FieldOffset(Offset = "0x8")]
    public string ItemId;

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x486F580", Offset = "0x486DF80", VA = "0x18486F580")]
    public HideWeaponPacket(bool hideWeapon, bool fastDrop, string nextControllerItemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x486F580");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x486F5E0", Offset = "0x486DFE0", VA = "0x18486F5E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x486F5E0");
    }
}
