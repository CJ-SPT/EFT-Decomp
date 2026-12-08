// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.CameraControl;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AF2")]
public class ArmorHitSoundPlayer : BulletSoundPlayer
{
    [Token(Token = "0x400421B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioClip[] _fpSounds;

    [Token(Token = "0x400421C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SoundBank _closeDistandeSound;

    [Token(Token = "0x400421D")]
    [FieldOffset(Offset = "0x30")]
    private PlayerCameraController _playerCameraController;

    [Token(Token = "0x6004D91")]
    [Address(RVA = "0x1E3AF40", Offset = "0x1E39940", VA = "0x181E3AF40", Slot = "4")]
    public override void Init(Camera camera, PlayerCameraController playerCameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D91 token=0x6004D91 RVA=0x1E3AF40");
    }

    [Token(Token = "0x6004D92")]
    [Address(RVA = "0x1E3AFA0", Offset = "0x1E399A0", VA = "0x181E3AFA0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D92 token=0x6004D92 RVA=0x1E3AFA0");
    }

    [Token(Token = "0x6004D93")]
    [Address(RVA = "0x1E3B120", Offset = "0x1E39B20", VA = "0x181E3B120")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D93 token=0x6004D93 RVA=0x1E3B120");
    }

    [Token(Token = "0x6004D94")]
    [Address(RVA = "0x1E3B190", Offset = "0x1E39B90", VA = "0x181E3B190")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D94 token=0x6004D94 RVA=0x1E3B190");
    }

    [Token(Token = "0x6004D95")]
    [Address(RVA = "0x1E3B200", Offset = "0x1E39C00", VA = "0x181E3B200")]
    private void ArmorHit(IPlayer player, IPlayer enemy, Vector3 directionFromPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D95 token=0x6004D95 RVA=0x1E3B200");
    }

    [Token(Token = "0x6004D96")]
    [Address(RVA = "0x1E3B540", Offset = "0x1E39F40", VA = "0x181E3B540")]
    private void PlayFPSound(Vector3 forward, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D96 token=0x6004D96 RVA=0x1E3B540");
    }

    [Token(Token = "0x6004D97")]
    [Address(RVA = "0x1E3B790", Offset = "0x1E3A190", VA = "0x181E3B790")]
    private void PlayCloseDistandSound(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D97 token=0x6004D97 RVA=0x1E3B790");
    }

    [Token(Token = "0x6004D98")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ArmorHitSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004D98 token=0x6004D98 RVA=0x6C3700");
    }
}
