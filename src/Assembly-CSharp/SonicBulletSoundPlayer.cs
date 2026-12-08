// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AFA")]
public class SonicBulletSoundPlayer : BulletSoundPlayer
{
    [Token(Token = "0x2000AFB")]
    private class SonicTimeQueueItem : TimeQueue.ITimeQueueItem
    {
        [Token(Token = "0x400424C")]
        private const string LIMITER_KEY = "SonicCracle";

        [Token(Token = "0x400424D")]
        private const float LIMIT_TIME = 0.3f;

        [Token(Token = "0x400424E")]
        [FieldOffset(Offset = "0x10")]
        private readonly Vector2 _limitRadius;

        [Token(Token = "0x400424F")]
        [FieldOffset(Offset = "0x18")]
        private PoolWithoutAlloc<SonicTimeQueueItem> _pool;

        [Token(Token = "0x4004250")]
        [FieldOffset(Offset = "0x20")]
        private Vector3 _start;

        [Token(Token = "0x4004251")]
        [FieldOffset(Offset = "0x30")]
        private AudioClip _clip;

        [Token(Token = "0x4004252")]
        [FieldOffset(Offset = "0x38")]
        private float _distance;

        [Token(Token = "0x4004253")]
        [FieldOffset(Offset = "0x3C")]
        private int _rollOff;

        [Token(Token = "0x4004254")]
        [FieldOffset(Offset = "0x40")]
        private float _volume;

        [Token(Token = "0x6004DDA")]
        [Address(RVA = "0x1E402D0", Offset = "0x1E3ECD0", VA = "0x181E402D0")]
        public void Initialize(
            PoolWithoutAlloc<SonicTimeQueueItem> pool,
            Vector3 start,
            AudioClip clip,
            float distance,
            int rollOff,
            float volume
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DDA token=0x6004DDA RVA=0x1E402D0");
        }

        [Token(Token = "0x6004DDB")]
        [Address(RVA = "0x1E403C0", Offset = "0x1E3EDC0", VA = "0x181E403C0", Slot = "4")]
        public void Release()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DDB token=0x6004DDB RVA=0x1E403C0");
        }

        [Token(Token = "0x6004DDC")]
        [Address(RVA = "0x1E40730", Offset = "0x1E3F130", VA = "0x181E40730")]
        public SonicTimeQueueItem()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DDC token=0x6004DDC RVA=0x1E40730");
        }
    }

    [Token(Token = "0x2000AFC")]
    public enum SonicType
    {
        [Token(Token = "0x4004256")]
        Sonic9,

        [Token(Token = "0x4004257")]
        Sonic545,

        [Token(Token = "0x4004258")]
        Sonic762,

        [Token(Token = "0x4004259")]
        SonicShotgun,
    }

    [Token(Token = "0x2000AFD")]
    public class SonicInfo
    {
        [Token(Token = "0x400425A")]
        [FieldOffset(Offset = "0x10")]
        public Ammo Ammo;

        [Token(Token = "0x400425B")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 ShotPosition;

        [Token(Token = "0x400425C")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 ShotDirection;

        [Token(Token = "0x400425D")]
        [FieldOffset(Offset = "0x30")]
        public Camera Camera;

        [Token(Token = "0x400425E")]
        [FieldOffset(Offset = "0x38")]
        public float Rolloff;

        [Token(Token = "0x400425F")]
        [FieldOffset(Offset = "0x3C")]
        public bool IsOccluded;

        [Token(Token = "0x6004DDD")]
        [Address(RVA = "0x1E40740", Offset = "0x1E3F140", VA = "0x181E40740")]
        public SonicInfo(Ammo ammo, Vector3 shotPosition, Vector3 shotDirection, Camera camera, float rolloff, bool isOccluded)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DDD token=0x6004DDD RVA=0x1E40740");
        }
    }

    [Serializable]
    [Token(Token = "0x2000AFE")]
    public class SonicAudio
    {
        [Token(Token = "0x4004260")]
        [FieldOffset(Offset = "0x10")]
        public SonicType Type;

        [Token(Token = "0x4004261")]
        [FieldOffset(Offset = "0x18")]
        public AudioClip Clip;

        [Token(Token = "0x6004DDE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SonicAudio()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DDE token=0x6004DDE RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4004247")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<SonicAudio> _sources;

    [Token(Token = "0x4004248")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AnimationCurve _soundCurve;

    [Token(Token = "0x4004249")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _minDistance;

    [Token(Token = "0x400424A")]
    [FieldOffset(Offset = "0x38")]
    private readonly PoolWithoutAlloc<SonicTimeQueueItem> _sonicQueueItemsPool;

    [Token(Token = "0x400424B")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<SonicType, AudioClip> _sonicAudioClipMap;

    [Token(Token = "0x6004DD4")]
    [Address(RVA = "0x1E3F4D0", Offset = "0x1E3DED0", VA = "0x181E3F4D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD4 token=0x6004DD4 RVA=0x1E3F4D0");
    }

    [Token(Token = "0x6004DD5")]
    [Address(RVA = "0x1E3F660", Offset = "0x1E3E060", VA = "0x181E3F660")]
    private void FillSonicAudioMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD5 token=0x6004DD5 RVA=0x1E3F660");
    }

    [Token(Token = "0x6004DD6")]
    [Address(RVA = "0x1E3F950", Offset = "0x1E3E350", VA = "0x181E3F950")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD6 token=0x6004DD6 RVA=0x1E3F950");
    }

    [Token(Token = "0x6004DD7")]
    [Address(RVA = "0x1E3FAD0", Offset = "0x1E3E4D0", VA = "0x181E3FAD0")]
    public void FireBullet(SonicInfo sonicInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD7 token=0x6004DD7 RVA=0x1E3FAD0");
    }

    [Token(Token = "0x6004DD8")]
    [Address(RVA = "0x1E400D0", Offset = "0x1E3EAD0", VA = "0x181E400D0")]
    private int CalculateRollOff(SonicInfo sonicInfo, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD8 token=0x6004DD8 RVA=0x1E400D0");
    }

    [Token(Token = "0x6004DD9")]
    [Address(RVA = "0x1E40120", Offset = "0x1E3EB20", VA = "0x181E40120")]
    public SonicBulletSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD9 token=0x6004DD9 RVA=0x1E40120");
    }
}
