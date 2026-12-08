// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CommonAssets.Scripts.ArtilleryShelling.Client.Audio;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.LowLevel;

namespace CommonAssets.Scripts.ArtilleryShelling.Client;

[Token(Token = "0x200162E")]
public class ArtilleryShellingControllerClient : IDisposable
{
    [Token(Token = "0x400852B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private ArtilleryAlarmLogic _artilleryAlarmLogic;

    [Token(Token = "0x400852C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private ArtilleryShellingGlobalSettings _artilleryShellingGlobalsSettings;

    [Token(Token = "0x400852D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ArtilleryShellingMapConfiguration _currentMapConfiguration;

    [Token(Token = "0x400852E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private ArtilleryClientProjectilesPool _clientProjectilesPool;

    [Token(Token = "0x400852F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Dictionary<int, ArtilleryProjectileClient> ActiveClientProjectiles;

    [Token(Token = "0x4008530")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private GameWorld _gameWorld;

    [Token(Token = "0x4008531")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private PlayerLoopSystem _playerLoopSystem;

    [Token(Token = "0x4008532")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private bool _hasAuthority;

    [Token(Token = "0x4008533")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private ArtilleryShellingSoundControllerClient _soundController;

    [Token(Token = "0x170014C9")]
    public ArtilleryShellingMapConfiguration CurrentMapConfiguration
    {
        [Token(Token = "0x6008E84")]
        [Address(RVA = "0x2482D70", Offset = "0x2481770", VA = "0x182482D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E84 token=0x6008E84 RVA=0x2482D70"); }
    }

    [Token(Token = "0x6008E85")]
    [Address(RVA = "0x2482DA0", Offset = "0x24817A0", VA = "0x182482DA0")]
    public ArtilleryShellingControllerClient(bool hasAuthority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E85 token=0x6008E85 RVA=0x2482DA0");
    }

    [Token(Token = "0x6008E86")]
    [Address(RVA = "0x2483040", Offset = "0x2481A40", VA = "0x182483040")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E86 token=0x6008E86 RVA=0x2483040");
    }

    [Token(Token = "0x6008E87")]
    [Address(RVA = "0x2483820", Offset = "0x2482220", VA = "0x182483820")]
    private void OnLateUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E87 token=0x6008E87 RVA=0x2483820");
    }

    [Token(Token = "0x6008E88")]
    [Address(RVA = "0x2483850", Offset = "0x2482250", VA = "0x182483850")]
    public void SyncProjectilesStates(ref List<ArtilleryProjectileSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E88 token=0x6008E88 RVA=0x2483850");
    }

    [Token(Token = "0x6008E89")]
    [Address(RVA = "0x2483A30", Offset = "0x2482430", VA = "0x182483A30")]
    public ArtilleryProjectileClient CreateActiveProjectile(int id, [Optional] Vector3 startPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E89 token=0x6008E89 RVA=0x2483A30");
    }

    [Token(Token = "0x6008E8A")]
    [Address(RVA = "0x2483D70", Offset = "0x2482770", VA = "0x182483D70")]
    private void OnExplosionEvent(ArtilleryProjectileClient projectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E8A token=0x6008E8A RVA=0x2483D70");
    }

    [Token(Token = "0x6008E8B")]
    [Address(RVA = "0x2484040", Offset = "0x2482A40", VA = "0x182484040", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E8B token=0x6008E8B RVA=0x2484040");
    }
}
