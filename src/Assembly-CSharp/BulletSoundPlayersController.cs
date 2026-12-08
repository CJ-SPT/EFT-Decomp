// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AF4")]
public class BulletSoundPlayersController : MonoBehaviour
{
    [Token(Token = "0x400421E")]
    private const int INVALID_PLAYER_ID = -1;

    [Token(Token = "0x400421F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<BulletSoundPlayer> _bulletSoundPlayers;

    [Token(Token = "0x4004220")]
    [FieldOffset(Offset = "0x28")]
    private Camera _currentCamera;

    [Token(Token = "0x4004221")]
    [FieldOffset(Offset = "0x30")]
    private PlayerCameraController _playerCameraController;

    [Token(Token = "0x4004222")]
    [FieldOffset(Offset = "0x38")]
    private int _spectateTargetPlayerId;

    [Token(Token = "0x4004223")]
    [FieldOffset(Offset = "0x40")]
    private Action _unsubscribe;

    [Token(Token = "0x6004D9C")]
    [Address(RVA = "0x1E3B930", Offset = "0x1E3A330", VA = "0x181E3B930")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D9C token=0x6004D9C RVA=0x1E3B930");
    }

    [Token(Token = "0x6004D9D")]
    [Address(RVA = "0x1E3BB00", Offset = "0x1E3A500", VA = "0x181E3BB00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D9D token=0x6004D9D RVA=0x1E3BB00");
    }

    [Token(Token = "0x6004D9E")]
    [Address(RVA = "0x1E3BB10", Offset = "0x1E3A510", VA = "0x181E3BB10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D9E token=0x6004D9E RVA=0x1E3BB10");
    }

    [Token(Token = "0x6004D9F")]
    [Address(RVA = "0x1E3BBF0", Offset = "0x1E3A5F0", VA = "0x181E3BBF0")]
    private void OnSpectateTargetChanged(LocalSpectatorTargetChangedEvent targetEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D9F token=0x6004D9F RVA=0x1E3BBF0");
    }

    [Token(Token = "0x6004DA0")]
    [Address(RVA = "0x1E3BC20", Offset = "0x1E3A620", VA = "0x181E3BC20")]
    private void OnPlayerCameraControllerCreated(PlayerCameraController playerCameraController, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA0 token=0x6004DA0 RVA=0x1E3BC20");
    }

    [Token(Token = "0x6004DA1")]
    [Address(RVA = "0x1E3BC30", Offset = "0x1E3A630", VA = "0x181E3BC30")]
    public void InitCamera(PlayerCameraController playerCameraController, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA1 token=0x6004DA1 RVA=0x1E3BC30");
    }

    [Token(Token = "0x6004DA2")]
    [Address(RVA = "0x1E3BE80", Offset = "0x1E3A880", VA = "0x181E3BE80")]
    private void CheckBallisticCalculators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA2 token=0x6004DA2 RVA=0x1E3BE80");
    }

    [Token(Token = "0x6004DA3")]
    [Address(RVA = "0x1E3C170", Offset = "0x1E3AB70", VA = "0x181E3C170")]
    private void TryShot(Shot shot, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA3 token=0x6004DA3 RVA=0x1E3C170");
    }

    [Token(Token = "0x6004DA4")]
    [Address(RVA = "0x148EEB0", Offset = "0x148D8B0", VA = "0x18148EEB0")]
    public BulletSoundPlayersController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA4 token=0x6004DA4 RVA=0x148EEB0");
    }
}
