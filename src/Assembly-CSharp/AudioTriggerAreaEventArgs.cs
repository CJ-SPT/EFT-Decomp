// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20006BA")]
public sealed class AudioTriggerAreaEventArgs : EventArgs
{
    [Token(Token = "0x20006BB")]
    public enum ETriggerEventType
    {
        [Token(Token = "0x400289B")]
        TriggerEnter,

        [Token(Token = "0x400289C")]
        TriggerExit,
    }

    [Token(Token = "0x4002898")]
    [FieldOffset(Offset = "0x10")]
    public ETriggerEventType TriggerEventType;

    [Token(Token = "0x4002899")]
    [FieldOffset(Offset = "0x18")]
    public IPlayer Player;

    [Token(Token = "0x6003227")]
    [Address(RVA = "0x1BE5E40", Offset = "0x1BE4840", VA = "0x181BE5E40")]
    public AudioTriggerAreaEventArgs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003227 token=0x6003227 RVA=0x1BE5E40");
    }
}
