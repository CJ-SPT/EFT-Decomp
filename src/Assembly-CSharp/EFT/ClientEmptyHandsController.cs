// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020F7")]
internal sealed class ClientEmptyHandsController : Player.EmptyHandsController
{
    [Token(Token = "0x400BF12")]
    [FieldOffset(Offset = "0xC0")]
    public EmptyHandPacket EmptyHandPacket;

    [Token(Token = "0x600D509")]
    [Address(RVA = "0xB645E0", Offset = "0xB62FE0", VA = "0x180B645E0")]
    internal static ClientEmptyHandsController Create(ClientPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D509 token=0x600D509 RVA=0xB645E0");
    }

    [Token(Token = "0x600D50A")]
    [Address(RVA = "0xB64620", Offset = "0xB63020", VA = "0x180B64620")]
    internal static Task<ClientEmptyHandsController> CreateAsync(ClientPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D50A token=0x600D50A RVA=0xB64620");
    }

    [Token(Token = "0x600D50B")]
    [Address(RVA = "0xB64790", Offset = "0xB63190", VA = "0x180B64790", Slot = "175")]
    protected override void CompassStateHandler(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D50B token=0x600D50B RVA=0xB64790");
    }

    [Token(Token = "0x600D50C")]
    [Address(RVA = "0xB647B0", Offset = "0xB631B0", VA = "0x180B647B0", Slot = "99")]
    public override void ShowGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D50C token=0x600D50C RVA=0xB647B0");
    }

    [Token(Token = "0x600D50D")]
    [Address(RVA = "0xB647F0", Offset = "0xB631F0", VA = "0x180B647F0", Slot = "111")]
    public override void SetInventoryOpened(bool opened)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D50D token=0x600D50D RVA=0xB647F0");
    }

    [Token(Token = "0x600D50E")]
    [Address(RVA = "0x7718C0", Offset = "0x7702C0", VA = "0x1807718C0")]
    public ClientEmptyHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D50E token=0x600D50E RVA=0x7718C0");
    }
}
