// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003159")]
public sealed class FaceshieldMarkOperation : AbstractOperation, IObservedOperation, IOperationInfo
{
    [Token(Token = "0x40100AA")]
    [FieldOffset(Offset = "0x40")]
    private readonly FaceShieldComponent _faceShield;

    [Token(Token = "0x40100AB")]
    [FieldOffset(Offset = "0x48")]
    private readonly ItemAddress _from;

    [Token(Token = "0x6012C5E")]
    [Address(RVA = "0x11943C0", Offset = "0x1192DC0", VA = "0x1811943C0")]
    internal FaceshieldMarkOperation(ushort id, ItemController controller, FaceShieldComponent faceShield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C5E token=0x6012C5E RVA=0x11943C0");
    }

    [Token(Token = "0x6012C5F")]
    [Address(RVA = "0x11944B0", Offset = "0x1192EB0", VA = "0x1811944B0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C5F token=0x6012C5F RVA=0x11944B0");
    }

    [Token(Token = "0x6012C60")]
    [Address(RVA = "0x11945F0", Offset = "0x1192FF0", VA = "0x1811945F0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C60 token=0x6012C60 RVA=0x11945F0");
    }

    [Token(Token = "0x6012C61")]
    [Address(RVA = "0x1194720", Offset = "0x1193120", VA = "0x181194720", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C61 token=0x6012C61 RVA=0x1194720");
    }

    [Token(Token = "0x6012C62")]
    [Address(RVA = "0x1194760", Offset = "0x1193160", VA = "0x181194760", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C62 token=0x6012C62 RVA=0x1194760");
    }

    [Token(Token = "0x6012C63")]
    [Address(RVA = "0x1194820", Offset = "0x1193220", VA = "0x181194820", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C63 token=0x6012C63 RVA=0x1194820");
    }
}
