// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Interactive.Sound;

[Token(Token = "0x2001559")]
public class LoopLampSoundController : BaseLampSoundController
{
    [Token(Token = "0x40081D7")]
    [FieldOffset(Offset = "0x28")]
    private readonly AudioSource _source;

    [Token(Token = "0x40081D8")]
    [FieldOffset(Offset = "0x30")]
    private BetterSource _sourceWrapper;

    [Token(Token = "0x40081D9")]
    [FieldOffset(Offset = "0x38")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x17001431")]
    public override bool Enabled
    {
        [Token(Token = "0x6008A4C")]
        [Address(RVA = "0x24170B0", Offset = "0x2415AB0", VA = "0x1824170B0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A4C token=0x6008A4C RVA=0x24170B0"); }
    }

    [Token(Token = "0x17001432")]
    public override bool IsLoop
    {
        [Token(Token = "0x6008A4D")]
        [Address(RVA = "0x2417190", Offset = "0x2415B90", VA = "0x182417190", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A4D token=0x6008A4D RVA=0x2417190"); }
    }

    [Token(Token = "0x17001433")]
    public override bool IsPlaying
    {
        [Token(Token = "0x6008A4E")]
        [Address(RVA = "0x2417230", Offset = "0x2415C30", VA = "0x182417230", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A4E token=0x6008A4E RVA=0x2417230"); }
    }

    [Token(Token = "0x6008A4B")]
    [Address(RVA = "0x2416D70", Offset = "0x2415770", VA = "0x182416D70")]
    public LoopLampSoundController(AudioSource source, GameObject lampGo, int rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A4B token=0x6008A4B RVA=0x2416D70");
    }

    [Token(Token = "0x6008A4F")]
    [Address(RVA = "0x2417340", Offset = "0x2415D40", VA = "0x182417340", Slot = "16")]
    public override void SetPitch(int seed, float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A4F token=0x6008A4F RVA=0x2417340");
    }

    [Token(Token = "0x6008A50")]
    [Address(RVA = "0x2417390", Offset = "0x2415D90", VA = "0x182417390", Slot = "17")]
    public override void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A50 token=0x6008A50 RVA=0x2417390");
    }

    [Token(Token = "0x6008A51")]
    [Address(RVA = "0x2417530", Offset = "0x2415F30", VA = "0x182417530", Slot = "18")]
    public override void ContinuePlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A51 token=0x6008A51 RVA=0x2417530");
    }

    [Token(Token = "0x6008A52")]
    [Address(RVA = "0x2417690", Offset = "0x2416090", VA = "0x182417690", Slot = "19")]
    public override void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A52 token=0x6008A52 RVA=0x2417690");
    }

    [Token(Token = "0x6008A53")]
    [Address(RVA = "0x2417800", Offset = "0x2416200", VA = "0x182417800", Slot = "20")]
    protected override void OnLoopPlay(AudioClip clip, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A53 token=0x6008A53 RVA=0x2417800");
    }

    [Token(Token = "0x6008A54")]
    [Address(RVA = "0x2417A80", Offset = "0x2416480", VA = "0x182417A80")]
    private void OnSpatialSystemInit(SpatialAudioSystemInitializedEvent initializedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A54 token=0x6008A54 RVA=0x2417A80");
    }

    [Token(Token = "0x6008A55")]
    [Address(RVA = "0x2417AA0", Offset = "0x24164A0", VA = "0x182417AA0")]
    private void RegisterInOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A55 token=0x6008A55 RVA=0x2417AA0");
    }

    [Token(Token = "0x6008A56")]
    [Address(RVA = "0x14884B0", Offset = "0x1486EB0", VA = "0x1814884B0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A56 token=0x6008A56 RVA=0x14884B0");
    }

    [Token(Token = "0x6008A57")]
    [Address(RVA = "0x2417B50", Offset = "0x2416550", VA = "0x182417B50", Slot = "21")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A57 token=0x6008A57 RVA=0x2417B50");
    }

    [Token(Token = "0x6008A58")]
    [Address(RVA = "0x2417BA0", Offset = "0x24165A0", VA = "0x182417BA0", Slot = "1")]
    ~LoopLampSoundController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A58 token=0x6008A58 RVA=0x2417BA0");
    }
}
