// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005A1")]
public class BotTalkBlackDivision : BotTalk
{
    [Token(Token = "0x4001EBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Dictionary<EPhraseTrigger, FloatContainer> _blocksUntil;

    [Token(Token = "0x4001EC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float MIN_DELAY;

    [Token(Token = "0x4001EC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private float MAX_DELAY;

    [Token(Token = "0x60029E5")]
    [Address(RVA = "0x1B25DB0", Offset = "0x1B247B0", VA = "0x181B25DB0")]
    protected internal BotTalkBlackDivision(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E5 token=0x60029E5 RVA=0x1B25DB0");
    }

    [Token(Token = "0x60029E6")]
    [Address(RVA = "0x1B26070", Offset = "0x1B24A70", VA = "0x181B26070", Slot = "4")]
    public override void Say(
        EPhraseTrigger type,
        [Optional] [DefaultParameterValue(false)] bool sayImmediately,
        [Optional] ETagStatus? additionalMask,
        [Optional] [MetadataOffset(Offset = "0x104A65")] ETagFilter tagFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E6 token=0x60029E6 RVA=0x1B26070");
    }

    [Token(Token = "0x60029E7")]
    [Address(RVA = "0x1B26120", Offset = "0x1B24B20", VA = "0x181B26120", Slot = "5")]
    public override bool CanSayByGroup(EPhraseTrigger type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E7 token=0x60029E7 RVA=0x1B26120");
    }

    [Token(Token = "0x60029E8")]
    [Address(RVA = "0x1B262C0", Offset = "0x1B24CC0", VA = "0x181B262C0")]
    public void SomeBodySay(EPhraseTrigger trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E8 token=0x60029E8 RVA=0x1B262C0");
    }

    [Token(Token = "0x60029E9")]
    [Address(RVA = "0x1B263F0", Offset = "0x1B24DF0", VA = "0x181B263F0")]
    private float GetDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029E9 token=0x60029E9 RVA=0x1B263F0");
    }

    [Token(Token = "0x60029EA")]
    [Address(RVA = "0x1B26460", Offset = "0x1B24E60", VA = "0x181B26460")]
    private bool CanSay(EPhraseTrigger type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029EA token=0x60029EA RVA=0x1B26460");
    }

    [Token(Token = "0x60029EB")]
    [Address(RVA = "0x1B26510", Offset = "0x1B24F10", VA = "0x181B26510", Slot = "6")]
    public override void TrySay(EPhraseTrigger type, ETagStatus? additionaMask, bool withGroupDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029EB token=0x60029EB RVA=0x1B26510");
    }
}
