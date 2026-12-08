// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Interactive.Commands;

[Token(Token = "0x2003619")]
public sealed class DestroyCommand : Command<EmptyData>
{
    [Token(Token = "0x401152C")]
    [FieldOffset(Offset = "0x18")]
    private readonly LampLights _lampLights;

    [Token(Token = "0x401152D")]
    [FieldOffset(Offset = "0x20")]
    private readonly LampSound _lampSound;

    [Token(Token = "0x401152E")]
    [FieldOffset(Offset = "0x28")]
    private readonly LampController _controller;

    [Token(Token = "0x6014C07")]
    [Address(RVA = "0x13FF910", Offset = "0x13FE310", VA = "0x1813FF910")]
    public DestroyCommand(LampLights lampLights, LampSound lampSound, LampController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C07 token=0x6014C07 RVA=0x13FF910");
    }

    [Token(Token = "0x6014C08")]
    [Address(RVA = "0x13FFA60", Offset = "0x13FE460", VA = "0x1813FFA60")]
    public void Execute(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C08 token=0x6014C08 RVA=0x13FFA60");
    }

    [Token(Token = "0x6014C09")]
    [Address(RVA = "0x13FFC10", Offset = "0x13FE610", VA = "0x1813FFC10")]
    private void PlayDestroyEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C09 token=0x6014C09 RVA=0x13FFC10");
    }
}
