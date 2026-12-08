// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AmbientSubsystem;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x200121E")]
public class AmbientSoundPlayerCullingHandler : ICullingHandler<BaseAmbientSoundPlayer>
{
    [Token(Token = "0x200121F")]
    private struct AmbientPlayerData
    {
        [Token(Token = "0x4006EFF")]
        [FieldOffset(Offset = "0x0")]
        public float sqrCullDistance;

        [Token(Token = "0x4006F00")]
        [FieldOffset(Offset = "0x4")]
        public float cachedMaxDistance;
    }

    [Token(Token = "0x4006EFD")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006EFE")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<EntityId, AmbientPlayerData> _playerDataCache;

    [Token(Token = "0x60076A5")]
    [Address(RVA = "0x2231310", Offset = "0x222FD10", VA = "0x182231310")]
    public AmbientSoundPlayerCullingHandler(AudioSourcePriorityCalculator priorityCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076A5 token=0x60076A5 RVA=0x2231310");
    }

    [Token(Token = "0x60076A6")]
    [Address(RVA = "0x22314A0", Offset = "0x222FEA0", VA = "0x1822314A0", Slot = "4")]
    public Vector3 GetPosition(BaseAmbientSoundPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076A6 token=0x60076A6 RVA=0x22314A0");
    }

    [Token(Token = "0x60076A7")]
    [Address(RVA = "0x22314E0", Offset = "0x222FEE0", VA = "0x1822314E0", Slot = "5")]
    public float GetSqrMaxDistance(BaseAmbientSoundPlayer obj, bool wasInRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076A7 token=0x60076A7 RVA=0x22314E0");
    }

    [Token(Token = "0x60076A8")]
    [Address(RVA = "0x2231660", Offset = "0x2230060", VA = "0x182231660")]
    private void UpdatePlayerData(BaseAmbientSoundPlayer player, ref AmbientPlayerData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076A8 token=0x60076A8 RVA=0x2231660");
    }

    [Token(Token = "0x60076A9")]
    [Address(RVA = "0x22316A0", Offset = "0x22300A0", VA = "0x1822316A0", Slot = "6")]
    public void OnEnterRange(BaseAmbientSoundPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076A9 token=0x60076A9 RVA=0x22316A0");
    }

    [Token(Token = "0x60076AA")]
    [Address(RVA = "0x22316D0", Offset = "0x22300D0", VA = "0x1822316D0", Slot = "7")]
    public void OnExitRange(BaseAmbientSoundPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076AA token=0x60076AA RVA=0x22316D0");
    }

    [Token(Token = "0x60076AB")]
    [Address(RVA = "0x2231700", Offset = "0x2230100", VA = "0x182231700", Slot = "8")]
    public void UpdatePriority(BaseAmbientSoundPlayer obj, float sqrDistance, float sqrMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076AB token=0x60076AB RVA=0x2231700");
    }

    [Token(Token = "0x60076AC")]
    [Address(RVA = "0x2231740", Offset = "0x2230140", VA = "0x182231740", Slot = "9")]
    public bool IsValid(BaseAmbientSoundPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076AC token=0x60076AC RVA=0x2231740");
    }

    [Token(Token = "0x60076AD")]
    [Address(RVA = "0x2231810", Offset = "0x2230210", VA = "0x182231810")]
    public void RegisterPlayer(BaseAmbientSoundPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076AD token=0x60076AD RVA=0x2231810");
    }

    [Token(Token = "0x60076AE")]
    [Address(RVA = "0x2231930", Offset = "0x2230330", VA = "0x182231930", Slot = "13")]
    public void OnAfterRegister(BaseAmbientSoundPlayer obj, Transform listenerTransform, bool wasAlreadyRegistered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076AE token=0x60076AE RVA=0x2231930");
    }

    [Token(Token = "0x60076AF")]
    [Address(RVA = "0x2231810", Offset = "0x2230210", VA = "0x182231810", Slot = "10")]
    public void RegisterInHandler(BaseAmbientSoundPlayer obj, bool restartSource = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076AF token=0x60076AF RVA=0x2231810");
    }

    [Token(Token = "0x60076B0")]
    [Address(RVA = "0x2231BA0", Offset = "0x22305A0", VA = "0x182231BA0", Slot = "11")]
    public void RemoveFromHandler(BaseAmbientSoundPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B0 token=0x60076B0 RVA=0x2231BA0");
    }

    [Token(Token = "0x60076B1")]
    [Address(RVA = "0x2231C10", Offset = "0x2230610", VA = "0x182231C10", Slot = "14")]
    public void TickCulled(BaseAmbientSoundPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B1 token=0x60076B1 RVA=0x2231C10");
    }

    [Token(Token = "0x60076B2")]
    [Address(RVA = "0x2231C40", Offset = "0x2230640", VA = "0x182231C40", Slot = "12")]
    public void ClearCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B2 token=0x60076B2 RVA=0x2231C40");
    }
}
