// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x2001C2A")]
public sealed class PlayerVisualRepresentation
{
    [Token(Token = "0x400A464")]
    [FieldOffset(Offset = "0x10")]
    public readonly PlayerInfo Info;

    [Token(Token = "0x400A465")]
    [FieldOffset(Offset = "0x18")]
    [CanBeNull]
    public readonly BodyCustomization Customization;

    [Token(Token = "0x400A466")]
    [FieldOffset(Offset = "0x20")]
    [CanBeNull]
    public readonly InventoryEquipment Equipment;

    [Token(Token = "0x600BB1B")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public PlayerVisualRepresentation(PlayerInfo info, BodyCustomization customization, InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB1B token=0x600BB1B RVA=0x8E6B80");
    }

    [Token(Token = "0x600BB1C")]
    [Address(RVA = "0x8E6C80", Offset = "0x8E5680", VA = "0x1808E6C80")]
    public PlayerVisualRepresentation(PlayerVisualRepresentationDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB1C token=0x600BB1C RVA=0x8E6C80");
    }

    [Token(Token = "0x600BB1D")]
    [Address(RVA = "0x8E6E70", Offset = "0x8E5870", VA = "0x1808E6E70")]
    public bool IsEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB1D token=0x600BB1D RVA=0x8E6E70");
    }
}
