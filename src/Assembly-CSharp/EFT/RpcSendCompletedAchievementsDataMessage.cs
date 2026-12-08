// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016FF")]
public sealed class RpcSendCompletedAchievementsDataMessage : ISerializableMessage
{
    [Token(Token = "0x4008928")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private CompletedAchievementConditionsData Data__BackingField;

    [Token(Token = "0x17001662")]
    public CompletedAchievementConditionsData Data
    {
        [Token(Token = "0x60095E7")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E7 token=0x60095E7 RVA=0x747140"); }
        [Token(Token = "0x60095E8")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E8 token=0x60095E8 RVA=0x700780"); }
    }

    [Token(Token = "0x60095E9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSendCompletedAchievementsDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E9 token=0x60095E9 RVA=0x6C2000");
    }

    [Token(Token = "0x60095EA")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public RpcSendCompletedAchievementsDataMessage(CompletedAchievementConditionsData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095EA token=0x60095EA RVA=0x700780");
    }

    [Token(Token = "0x60095EB")]
    [Address(RVA = "0x24F7F90", Offset = "0x24F6990", VA = "0x1824F7F90", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095EB token=0x60095EB RVA=0x24F7F90");
    }

    [Token(Token = "0x60095EC")]
    [Address(RVA = "0x24F8330", Offset = "0x24F6D30", VA = "0x1824F8330", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095EC token=0x60095EC RVA=0x24F8330");
    }
}
