// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AudioCulling;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.RadioSystem;

[Token(Token = "0x200110B")]
public class ClientSpatialBroadcastPlayer : ClientBroadcastPlayer
{
    [Token(Token = "0x40068B4")]
    [FieldOffset(Offset = "0x88")]
    [Header("Spatial Settings")]
    [Space]
    [SerializeField]
    private bool _spatialize;

    [Token(Token = "0x40068B5")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private float _volumetricRadius;

    [Token(Token = "0x40068B6")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private MetaXRAudioSourceExperimentalFeatures.DirectivityPatternType _directivityPatternType;

    [Token(Token = "0x40068B7")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _hrtfIntensity;

    [Token(Token = "0x40068B8")]
    [FieldOffset(Offset = "0x98")]
    private MetaXRAudioSource[] _metaXRAudioSource;

    [Token(Token = "0x40068B9")]
    [FieldOffset(Offset = "0xA0")]
    private MetaXRAudioSourceExperimentalFeatures[] _features;

    [Token(Token = "0x600706C")]
    [Address(RVA = "0x21C57B0", Offset = "0x21C41B0", VA = "0x1821C57B0", Slot = "16")]
    public override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600706C token=0x600706C RVA=0x21C57B0");
    }

    [Token(Token = "0x600706D")]
    [Address(RVA = "0x21C5940", Offset = "0x21C4340", VA = "0x1821C5940", Slot = "17")]
    public override void ChangeAudibleState(EAudibleState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600706D token=0x600706D RVA=0x21C5940");
    }

    [Token(Token = "0x600706E")]
    [Address(RVA = "0x21C5BC0", Offset = "0x21C45C0", VA = "0x1821C5BC0", Slot = "18")]
    protected override void SetupSource(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600706E token=0x600706E RVA=0x21C5BC0");
    }

    [Token(Token = "0x600706F")]
    [Address(RVA = "0x21C5C10", Offset = "0x21C4610", VA = "0x1821C5C10")]
    private void SetupSpatialComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600706F token=0x600706F RVA=0x21C5C10");
    }

    [Token(Token = "0x6007070")]
    [Address(RVA = "0x21C5E80", Offset = "0x21C4880", VA = "0x1821C5E80")]
    public ClientSpatialBroadcastPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007070 token=0x6007070 RVA=0x21C5E80");
    }
}
