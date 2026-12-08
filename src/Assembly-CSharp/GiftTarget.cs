// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000333")]
public class GiftTarget
{
    [Token(Token = "0x40010A2")]
    private const float REPEAT_TRY_GIFT_PLAYER_TIME = 60f;

    [Token(Token = "0x40010A3")]
    private const float TIME_TO_LOSE_GIFT_TARGET = 20f;

    [Token(Token = "0x40010A4")]
    [FieldOffset(Offset = "0x10")]
    public IPlayer player;

    [Token(Token = "0x40010A5")]
    [FieldOffset(Offset = "0x18")]
    public float prevBeginGiftNodeTime;

    [Token(Token = "0x40010A6")]
    [FieldOffset(Offset = "0x1C")]
    private bool _alreadyGifted;

    [Token(Token = "0x40010A7")]
    [FieldOffset(Offset = "0x20")]
    private int _additionalGiftsGifted;

    [Token(Token = "0x40010A8")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _additionalGiftsLimit;

    [Token(Token = "0x40010A9")]
    [FieldOffset(Offset = "0x28")]
    private bool _canDoAdditionalGift;

    [Token(Token = "0x600149A")]
    [Address(RVA = "0x8D1A10", Offset = "0x8D0410", VA = "0x1808D1A10")]
    public GiftTarget(int additionalGiftsLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149A token=0x600149A RVA=0x8D1A10");
    }

    [Token(Token = "0x600149B")]
    [Address(RVA = "0x8D1A20", Offset = "0x8D0420", VA = "0x1808D1A20")]
    public bool CanDoGift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149B token=0x600149B RVA=0x8D1A20");
    }

    [Token(Token = "0x600149C")]
    [Address(RVA = "0x8D1A40", Offset = "0x8D0440", VA = "0x1808D1A40")]
    private bool CanDropAdditionalGift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149C token=0x600149C RVA=0x8D1A40");
    }

    [Token(Token = "0x600149D")]
    [Address(RVA = "0x8D1A60", Offset = "0x8D0460", VA = "0x1808D1A60")]
    public bool ReadyToNextGift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149D token=0x600149D RVA=0x8D1A60");
    }

    [Token(Token = "0x600149E")]
    [Address(RVA = "0x8D1AE0", Offset = "0x8D04E0", VA = "0x1808D1AE0")]
    public bool TargetLost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149E token=0x600149E RVA=0x8D1AE0");
    }

    [Token(Token = "0x600149F")]
    [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40")]
    public void AllowToDropAdditionalGift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149F token=0x600149F RVA=0x8D1B40");
    }

    [Token(Token = "0x60014A0")]
    [Address(RVA = "0x8D1B50", Offset = "0x8D0550", VA = "0x1808D1B50")]
    public void MarkGifted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A0 token=0x60014A0 RVA=0x8D1B50");
    }
}
