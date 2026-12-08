// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200035B")]
public class BotReceiver : BotData
{
    [Token(Token = "0x4001194")]
    private const float BIG_SDIST = 10000f;

    [Token(Token = "0x4001195")]
    private const float DELAY_FollowMe = 120f;

    [Token(Token = "0x4001196")]
    private const float DELAY_GetInCover = 120f;

    [Token(Token = "0x4001197")]
    private const float DELAY_NeedHelp = 120f;

    [Token(Token = "0x4001198")]
    private const float DELAY_Silence = 120f;

    [Token(Token = "0x4001199")]
    private const float DELAY_Spreadout = 120f;

    [Token(Token = "0x400119A")]
    private const float DELAY_Stop = 120f;

    [Token(Token = "0x400119B")]
    private const float MED_SDIST = 625f;

    [Token(Token = "0x400119C")]
    private const float SMALL_SDIST = 100f;

    [Token(Token = "0x400119D")]
    private const float STANDART_DELAY = 120f;

    [Token(Token = "0x400119E")]
    private const float TALK_DELAY = 30f;

    [Token(Token = "0x400119F")]
    [FieldOffset(Offset = "0x18")]
    private readonly TwoDimensionalDictionary<int, EPhraseTrigger, float> _nextPossibleUse;

    [Token(Token = "0x40011A0")]
    [FieldOffset(Offset = "0x20")]
    private readonly TwoDimensionalDictionary<int, EPhraseTrigger, bool> _foreverBlock;

    [Token(Token = "0x60015D1")]
    [Address(RVA = "0xC0BDF0", Offset = "0xC0A7F0", VA = "0x180C0BDF0")]
    public static bool CanReceiveFromPoint(Vector3 p, Vector3 from, Vector3 dir, float cos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D1 token=0x60015D1 RVA=0xC0BDF0");
    }

    [Token(Token = "0x60015D2")]
    [Address(RVA = "0xC0C020", Offset = "0xC0AA20", VA = "0x180C0C020")]
    public BotReceiver(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D2 token=0x60015D2 RVA=0xC0C020");
    }

    [Token(Token = "0x60015D3")]
    [Address(RVA = "0xC0C2F0", Offset = "0xC0ACF0", VA = "0x180C0C2F0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D3 token=0x60015D3 RVA=0xC0C2F0");
    }

    [Token(Token = "0x60015D4")]
    [Address(RVA = "0xC0C980", Offset = "0xC0B380", VA = "0x180C0C980")]
    private void OnPhraseSay(GlobalEventDispatcher.PhraseDelegateInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D4 token=0x60015D4 RVA=0xC0C980");
    }

    [Token(Token = "0x60015D5")]
    [Address(RVA = "0xC0D0B0", Offset = "0xC0BAB0", VA = "0x180C0D0B0")]
    private void InCoverWithDist(GlobalEventDispatcher.PhraseDelegateInfo info, float distToCenter, float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D5 token=0x60015D5 RVA=0xC0D0B0");
    }

    [Token(Token = "0x60015D6")]
    [Address(RVA = "0xC0D5B0", Offset = "0xC0BFB0", VA = "0x180C0D5B0")]
    private bool CanUseMassCommand(GlobalEventDispatcher.PhraseDelegateInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D6 token=0x60015D6 RVA=0xC0D5B0");
    }

    [Token(Token = "0x60015D7")]
    [Address(RVA = "0xC0D6B0", Offset = "0xC0C0B0", VA = "0x180C0D6B0")]
    private void OnHardAimDelegate(IPlayer player, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D7 token=0x60015D7 RVA=0xC0D6B0");
    }

    [Token(Token = "0x60015D8")]
    [Address(RVA = "0xC0D710", Offset = "0xC0C110", VA = "0x180C0D710")]
    private void OnQETilt(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D8 token=0x60015D8 RVA=0xC0D710");
    }

    [Token(Token = "0x60015D9")]
    [Address(RVA = "0xC0D760", Offset = "0xC0C160", VA = "0x180C0D760")]
    private bool CanApply(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D9 token=0x60015D9 RVA=0xC0D760");
    }

    [Token(Token = "0x60015DA")]
    [Address(RVA = "0xC0DBE0", Offset = "0xC0C5E0", VA = "0x180C0DBE0")]
    private void OnGestusShow(BotReceiverGestus data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DA token=0x60015DA RVA=0xC0DBE0");
    }

    [Token(Token = "0x60015DB")]
    [Address(RVA = "0xC0E080", Offset = "0xC0CA80", VA = "0x180C0E080")]
    private bool ShallAddOneRequest(bool comandFromMyBoss, bool addVal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DB token=0x60015DB RVA=0xC0E080");
    }

    [Token(Token = "0x60015DC")]
    [Address(RVA = "0xC0E130", Offset = "0xC0CB30", VA = "0x180C0E130")]
    private void TryHoldOrAttack(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DC token=0x60015DC RVA=0xC0E130");
    }

    [Token(Token = "0x60015DD")]
    [Address(RVA = "0xC0E1B0", Offset = "0xC0CBB0", VA = "0x180C0E1B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DD token=0x60015DD RVA=0xC0E1B0");
    }
}
