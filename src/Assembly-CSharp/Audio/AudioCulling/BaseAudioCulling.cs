// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x2001228")]
public abstract class BaseAudioCulling : MonoBehaviour
{
    [Token(Token = "0x4006F1F")]
    protected const int MAX_UPDATES_PER_FRAME = 10;

    [Token(Token = "0x4006F20")]
    [FieldOffset(Offset = "0x20")]
    protected Transform _listenerTransform;

    [Token(Token = "0x4006F21")]
    [FieldOffset(Offset = "0x28")]
    protected bool _isWorking;

    [Token(Token = "0x4006F22")]
    [FieldOffset(Offset = "0x2C")]
    protected int _nextIndex;

    [Token(Token = "0x4006F23")]
    [FieldOffset(Offset = "0x30")]
    private Coroutine _workCoroutine;

    [Token(Token = "0x60076E0")]
    [Address(RVA = "0x2233360", Offset = "0x2231D60", VA = "0x182233360", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E0 token=0x60076E0 RVA=0x2233360");
    }

    [Token(Token = "0x60076E1")]
    [Address(RVA = "0x22333D0", Offset = "0x2231DD0", VA = "0x1822333D0", Slot = "5")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E1 token=0x60076E1 RVA=0x22333D0");
    }

    [Token(Token = "0x60076E2")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "6")]
    public virtual void SetListenerTransform(Transform listenerTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E2 token=0x60076E2 RVA=0x710A20");
    }

    [Token(Token = "0x60076E3")]
    [Address(RVA = "0x8F3160", Offset = "0x8F1B60", VA = "0x1808F3160", Slot = "7")]
    public virtual void StopWork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E3 token=0x60076E3 RVA=0x8F3160");
    }

    [Token(Token = "0x60076E4")]
    [Address(RVA = "0x2233410", Offset = "0x2231E10", VA = "0x182233410", Slot = "8")]
    protected virtual void StartWorkCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E4 token=0x60076E4 RVA=0x2233410");
    }

    [Token(Token = "0x60076E5")]
    [Address(RVA = "0x2233490", Offset = "0x2231E90", VA = "0x182233490", Slot = "9")]
    protected virtual void StopWorkCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E5 token=0x60076E5 RVA=0x2233490");
    }

    [Token(Token = "0x60076E6")]
    [Address(RVA = "0x8F3160", Offset = "0x8F1B60", VA = "0x1808F3160", Slot = "10")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E6 token=0x60076E6 RVA=0x8F3160");
    }

    [Token(Token = "0x60076E7")]
    protected abstract IEnumerator Work();

    [Token(Token = "0x60076E8")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected BaseAudioCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076E8 token=0x60076E8 RVA=0x6C3700");
    }
}
