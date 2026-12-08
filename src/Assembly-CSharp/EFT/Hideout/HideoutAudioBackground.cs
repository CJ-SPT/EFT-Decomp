// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024EB")]
public sealed class HideoutAudioBackground : MonoBehaviour
{
    [Token(Token = "0x20024EC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x400D06A")]
        [FieldOffset(Offset = "0x10")]
        public HideoutAudioBackground _003C_003E4__this;

        [Token(Token = "0x400D06B")]
        [FieldOffset(Offset = "0x18")]
        public AreaData areaData;

        [Token(Token = "0x600E84C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E84C token=0x600E84C RVA=0x6C2000");
        }

        [Token(Token = "0x600E84D")]
        [Address(RVA = "0xCF3F00", Offset = "0xCF2900", VA = "0x180CF3F00")]
        internal void _003CInitArea_003Eb__0(bool silent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E84D token=0x600E84D RVA=0xCF3F00");
        }
    }

    [Token(Token = "0x400D05F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource _hollowAudioSource;

    [Token(Token = "0x400D060")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<AudioSource> _inhabitedAudioSources;

    [Token(Token = "0x400D061")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioClip _hollowAmbiance;

    [Token(Token = "0x400D062")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _masterVolume;

    [Token(Token = "0x400D063")]
    [FieldOffset(Offset = "0x3C")]
    private float _currentTotalValue;

    [Token(Token = "0x400D064")]
    [FieldOffset(Offset = "0x40")]
    private float _maxTotalValue;

    [Token(Token = "0x400D065")]
    [FieldOffset(Offset = "0x44")]
    private float _minTotalValue;

    [Token(Token = "0x400D066")]
    [FieldOffset(Offset = "0x48")]
    private float _previousMasterVolume;

    [Token(Token = "0x400D067")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<EAreaType, float> _currentValuesIndex;

    [Token(Token = "0x400D068")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<Action> _unsubscribersCache;

    [Token(Token = "0x400D069")]
    [FieldOffset(Offset = "0x60")]
    private bool _started;

    [Token(Token = "0x600E844")]
    [Address(RVA = "0xCF2F60", Offset = "0xCF1960", VA = "0x180CF2F60")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E844 token=0x600E844 RVA=0xCF2F60");
    }

    [Token(Token = "0x600E845")]
    [Address(RVA = "0xCF30A0", Offset = "0xCF1AA0", VA = "0x180CF30A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E845 token=0x600E845 RVA=0xCF30A0");
    }

    [Token(Token = "0x600E846")]
    [Address(RVA = "0xCF30B0", Offset = "0xCF1AB0", VA = "0x180CF30B0")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E846 token=0x600E846 RVA=0xCF30B0");
    }

    [Token(Token = "0x600E847")]
    [Address(RVA = "0xCF30C0", Offset = "0xCF1AC0", VA = "0x180CF30C0")]
    public void InitArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E847 token=0x600E847 RVA=0xCF30C0");
    }

    [Token(Token = "0x600E848")]
    [Address(RVA = "0xCF3630", Offset = "0xCF2030", VA = "0x180CF3630")]
    private void UpdateAreaLevel(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E848 token=0x600E848 RVA=0xCF3630");
    }

    [Token(Token = "0x600E849")]
    [Address(RVA = "0xCF37A0", Offset = "0xCF21A0", VA = "0x180CF37A0")]
    private void UpdateSounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E849 token=0x600E849 RVA=0xCF37A0");
    }

    [Token(Token = "0x600E84A")]
    [Address(RVA = "0xCF3BF0", Offset = "0xCF25F0", VA = "0x180CF3BF0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E84A token=0x600E84A RVA=0xCF3BF0");
    }

    [Token(Token = "0x600E84B")]
    [Address(RVA = "0xCF3D50", Offset = "0xCF2750", VA = "0x180CF3D50")]
    public HideoutAudioBackground()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E84B token=0x600E84B RVA=0xCF3D50");
    }
}
