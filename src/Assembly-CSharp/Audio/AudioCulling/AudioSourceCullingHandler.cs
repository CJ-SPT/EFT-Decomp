// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x2001226")]
public class AudioSourceCullingHandler : ICullingHandler<AudioSource>
{
    [Token(Token = "0x2001227")]
    private struct AudioSourceData
    {
        [Token(Token = "0x4006F1C")]
        [FieldOffset(Offset = "0x0")]
        public float sqrCullDistance;

        [Token(Token = "0x4006F1D")]
        [FieldOffset(Offset = "0x4")]
        public float cachedMaxDistance;

        [Token(Token = "0x4006F1E")]
        [FieldOffset(Offset = "0x8")]
        public bool needRestart;
    }

    [Token(Token = "0x4006F1A")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006F1B")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<EntityId, AudioSourceData> _sourceDataCache;

    [Token(Token = "0x60076D1")]
    [Address(RVA = "0x2232740", Offset = "0x2231140", VA = "0x182232740")]
    public AudioSourceCullingHandler(AudioSourcePriorityCalculator priorityCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D1 token=0x60076D1 RVA=0x2232740");
    }

    [Token(Token = "0x60076D2")]
    [Address(RVA = "0x22328D0", Offset = "0x22312D0", VA = "0x1822328D0", Slot = "4")]
    public Vector3 GetPosition(AudioSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D2 token=0x60076D2 RVA=0x22328D0");
    }

    [Token(Token = "0x60076D3")]
    [Address(RVA = "0x22329B0", Offset = "0x22313B0", VA = "0x1822329B0", Slot = "5")]
    public float GetSqrMaxDistance(AudioSource obj, bool wasInRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D3 token=0x60076D3 RVA=0x22329B0");
    }

    [Token(Token = "0x60076D4")]
    [Address(RVA = "0x2232C50", Offset = "0x2231650", VA = "0x182232C50")]
    private void UpdateSourceData(AudioSource source, ref AudioSourceData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D4 token=0x60076D4 RVA=0x2232C50");
    }

    [Token(Token = "0x60076D5")]
    [Address(RVA = "0x2232D20", Offset = "0x2231720", VA = "0x182232D20", Slot = "6")]
    public void OnEnterRange(AudioSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D5 token=0x60076D5 RVA=0x2232D20");
    }

    [Token(Token = "0x60076D6")]
    [Address(RVA = "0x2232E40", Offset = "0x2231840", VA = "0x182232E40", Slot = "7")]
    public void OnExitRange(AudioSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D6 token=0x60076D6 RVA=0x2232E40");
    }

    [Token(Token = "0x60076D7")]
    [Address(RVA = "0x2232F00", Offset = "0x2231900", VA = "0x182232F00", Slot = "8")]
    public void UpdatePriority(AudioSource obj, float sqrDistance, float sqrMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D7 token=0x60076D7 RVA=0x2232F00");
    }

    [Token(Token = "0x60076D8")]
    [Address(RVA = "0x2232FD0", Offset = "0x22319D0", VA = "0x182232FD0", Slot = "9")]
    public bool IsValid(AudioSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D8 token=0x60076D8 RVA=0x2232FD0");
    }

    [Token(Token = "0x60076D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void OnAfterRegister(AudioSource obj, Transform listenerTransform, bool wasAlreadyRegistered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D9 token=0x60076D9 RVA=0x6C2000");
    }

    [Token(Token = "0x60076DA")]
    [Address(RVA = "0x22330A0", Offset = "0x2231AA0", VA = "0x1822330A0", Slot = "10")]
    public void RegisterInHandler(AudioSource obj, bool restartSource = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076DA token=0x60076DA RVA=0x22330A0");
    }

    [Token(Token = "0x60076DB")]
    [Address(RVA = "0x22330B0", Offset = "0x2231AB0", VA = "0x1822330B0", Slot = "11")]
    public void RemoveFromHandler(AudioSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076DB token=0x60076DB RVA=0x22330B0");
    }

    [Token(Token = "0x60076DC")]
    [Address(RVA = "0x2233120", Offset = "0x2231B20", VA = "0x182233120")]
    public void RegisterSource(AudioSource source, bool restartSource = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076DC token=0x60076DC RVA=0x2233120");
    }

    [Token(Token = "0x60076DD")]
    [Address(RVA = "0x22330B0", Offset = "0x2231AB0", VA = "0x1822330B0")]
    public void RemoveSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076DD token=0x60076DD RVA=0x22330B0");
    }

    [Token(Token = "0x60076DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public void TickCulled(AudioSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076DE token=0x60076DE RVA=0x6C2000");
    }

    [Token(Token = "0x60076DF")]
    [Address(RVA = "0x22332D0", Offset = "0x2231CD0", VA = "0x1822332D0", Slot = "12")]
    public void ClearCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076DF token=0x60076DF RVA=0x22332D0");
    }
}
