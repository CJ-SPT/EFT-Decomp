// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D25")]
public abstract class EventObjectController
{
    [Token(Token = "0x600C00C")]
    public abstract InteractWithEventObjectPacket GetInteractPacket(int objectId, EventObject.EInteraction interaction);

    [Token(Token = "0x600C00D")]
    public abstract void InteractWithEventObject(Player player, InteractWithEventObjectPacket packet);

    [Token(Token = "0x600C00E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected EventObjectController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C00E token=0x600C00E RVA=0x6C2000");
    }
}
