// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000345")]
public class BotStroboscopeLight : BotData
{
    [Token(Token = "0x4001110")]
    [FieldOffset(Offset = "0x18")]
    private bool _canUse;

    [Token(Token = "0x4001111")]
    [FieldOffset(Offset = "0x19")]
    private bool _switcher;

    [Token(Token = "0x4001112")]
    [FieldOffset(Offset = "0x1A")]
    private bool _enabled;

    [Token(Token = "0x4001113")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextSwitch;

    [Token(Token = "0x4001114")]
    [FieldOffset(Offset = "0x20")]
    private float _endTotal;

    [Token(Token = "0x4001115")]
    [FieldOffset(Offset = "0x28")]
    private BotLight _light;

    [Token(Token = "0x4001116")]
    private const float SWITCH_PERIOD = 0.1f;

    [Token(Token = "0x6001560")]
    [Address(RVA = "0xA63DE0", Offset = "0xA627E0", VA = "0x180A63DE0")]
    public BotStroboscopeLight(BotOwner owner, BotLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001560 token=0x6001560 RVA=0xA63DE0");
    }

    [Token(Token = "0x6001561")]
    [Address(RVA = "0xA63F60", Offset = "0xA62960", VA = "0x180A63F60")]
    public void EnableFor(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001561 token=0x6001561 RVA=0xA63F60");
    }

    [Token(Token = "0x6001562")]
    [Address(RVA = "0xA63FD0", Offset = "0xA629D0", VA = "0x180A63FD0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001562 token=0x6001562 RVA=0xA63FD0");
    }
}
