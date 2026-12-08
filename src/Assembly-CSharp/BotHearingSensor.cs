// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000616")]
public class BotHearingSensor
{
    [Token(Token = "0x2000617")]
    private sealed class DelayedHearRequest
    {
        [Token(Token = "0x400218C")]
        [FieldOffset(Offset = "0x10")]
        public BotHearingSensor Sensor;

        [Token(Token = "0x400218D")]
        [FieldOffset(Offset = "0x18")]
        public IPlayer Player;

        [Token(Token = "0x400218E")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 Position;

        [Token(Token = "0x400218F")]
        [FieldOffset(Offset = "0x2C")]
        public float Power;

        [Token(Token = "0x4002190")]
        [FieldOffset(Offset = "0x30")]
        public AISoundType Type;

        [Token(Token = "0x4002191")]
        [FieldOffset(Offset = "0x38")]
        public readonly Action Invoke;

        [Token(Token = "0x6002EE6")]
        [Address(RVA = "0x1B9A170", Offset = "0x1B98B70", VA = "0x181B9A170")]
        public DelayedHearRequest()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE6 token=0x6002EE6 RVA=0x1B9A170");
        }

        [Token(Token = "0x6002EE7")]
        [Address(RVA = "0x1B9A230", Offset = "0x1B98C30", VA = "0x181B9A230")]
        private void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE7 token=0x6002EE7 RVA=0x1B9A230");
        }
    }

    [Token(Token = "0x4002188")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stack<DelayedHearRequest> _delayedHearPool;

    [Token(Token = "0x4002189")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotOwner _botOwner;

    [Token(Token = "0x400218A")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotSettings _botSettings;

    [Token(Token = "0x400218B")]
    [FieldOffset(Offset = "0x20")]
    public OnEnemySounHeardedDelegate OnEnemySounHearded;

    [Token(Token = "0x6002ED8")]
    [Address(RVA = "0x1B97CF0", Offset = "0x1B966F0", VA = "0x181B97CF0")]
    public BotHearingSensor(BotOwner onwer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ED8 token=0x6002ED8 RVA=0x1B97CF0");
    }

    [Token(Token = "0x6002ED9")]
    [Address(RVA = "0x1B97DC0", Offset = "0x1B967C0", VA = "0x181B97DC0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ED9 token=0x6002ED9 RVA=0x1B97DC0");
    }

    [Token(Token = "0x6002EDA")]
    [Address(RVA = "0x1B97EA0", Offset = "0x1B968A0", VA = "0x181B97EA0")]
    private void OnSoundPlayed(IPlayer player, Vector3 position, float power, AISoundType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EDA token=0x6002EDA RVA=0x1B97EA0");
    }

    [Token(Token = "0x6002EDB")]
    [Address(RVA = "0x1B980B0", Offset = "0x1B96AB0", VA = "0x181B980B0")]
    private DelayedHearRequest RentDelayedHear(IPlayer player, Vector3 position, float power, AISoundType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EDB token=0x6002EDB RVA=0x1B980B0");
    }

    [Token(Token = "0x6002EDC")]
    [Address(RVA = "0x1B98350", Offset = "0x1B96D50", VA = "0x181B98350")]
    private static void Release(DelayedHearRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EDC token=0x6002EDC RVA=0x1B98350");
    }

    [Token(Token = "0x6002EDD")]
    [Address(RVA = "0x1B983E0", Offset = "0x1B96DE0", VA = "0x181B983E0")]
    private void OnSoundPlayedInner(IPlayer player, Vector3 position, float power, AISoundType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EDD token=0x6002EDD RVA=0x1B983E0");
    }

    [Token(Token = "0x6002EDE")]
    [Address(RVA = "0x1B989A0", Offset = "0x1B973A0", VA = "0x181B989A0")]
    private void SoundHeared(IPlayer enemy, Vector3 pos, float power, bool wasHeard, AISoundType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EDE token=0x6002EDE RVA=0x1B989A0");
    }

    [Token(Token = "0x6002EDF")]
    [Address(RVA = "0x1B995E0", Offset = "0x1B97FE0", VA = "0x181B995E0")]
    private bool CheckSoundDirectionProjection(Vector3 from, Vector3 to, float maxSDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EDF token=0x6002EDF RVA=0x1B995E0");
    }

    [Token(Token = "0x6002EE0")]
    [Address(RVA = "0x1B99880", Offset = "0x1B98280", VA = "0x181B99880")]
    private bool CheckSoundDirection(Vector3 from, Vector3 to, Vector3 dir, float dist, float maxSDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE0 token=0x6002EE0 RVA=0x1B99880");
    }

    [Token(Token = "0x6002EE1")]
    [Address(RVA = "0x1B99AE0", Offset = "0x1B984E0", VA = "0x181B99AE0")]
    private bool IsSoundDiretedToMe(BotOwner bot, float bDist, Vector3 dir, Vector3 bDir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE1 token=0x6002EE1 RVA=0x1B99AE0");
    }

    [Token(Token = "0x6002EE2")]
    [Address(RVA = "0x1B99BF0", Offset = "0x1B985F0", VA = "0x181B99BF0")]
    private bool IsSoundHeard(Vector3 position, float power, AISoundType type, out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE2 token=0x6002EE2 RVA=0x1B99BF0");
    }

    [Token(Token = "0x6002EE3")]
    [Address(RVA = "0x1B99DE0", Offset = "0x1B987E0", VA = "0x181B99DE0")]
    private bool IsSImpleSoundHeard(float d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE3 token=0x6002EE3 RVA=0x1B99DE0");
    }

    [Token(Token = "0x6002EE4")]
    [Address(RVA = "0x1B99F50", Offset = "0x1B98950", VA = "0x181B99F50")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE4 token=0x6002EE4 RVA=0x1B99F50");
    }

    [Token(Token = "0x6002EE5")]
    [Address(RVA = "0x1B9A030", Offset = "0x1B98A30", VA = "0x181B9A030")]
    static BotHearingSensor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE5 token=0x6002EE5 RVA=0x1B9A030");
    }
}
