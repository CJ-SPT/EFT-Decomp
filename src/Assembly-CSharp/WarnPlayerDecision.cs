// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001D5")]
public class WarnPlayerDecision : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x400091E")]
    [FieldOffset(Offset = "0x18")]
    private readonly WarnPlayerRequestGoNode _go;

    [Token(Token = "0x400091F")]
    [FieldOffset(Offset = "0x20")]
    private readonly AimingNearPlayer _shoot;

    [Token(Token = "0x4000920")]
    [FieldOffset(Offset = "0x28")]
    private readonly WarnPlayerAttentionNode _say;

    [Token(Token = "0x170002A2")]
    private WarnPlayerRequest Request
    {
        [Token(Token = "0x6000AA6")]
        [Address(RVA = "0x1E67870", Offset = "0x1E66270", VA = "0x181E67870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA6 token=0x6000AA6 RVA=0x1E67870"); }
    }

    [Token(Token = "0x6000AA7")]
    [Address(RVA = "0x1E678A0", Offset = "0x1E662A0", VA = "0x181E678A0")]
    public WarnPlayerDecision(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA7 token=0x6000AA7 RVA=0x1E678A0");
    }

    [Token(Token = "0x6000AA8")]
    [Address(RVA = "0x1E67B80", Offset = "0x1E66580", VA = "0x181E67B80", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA8 token=0x6000AA8 RVA=0x1E67B80");
    }
}
