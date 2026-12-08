// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem;
using Il2CppDummyDll;
using Meta.XR.Acoustics;
using UnityEngine;

namespace NPC;

[Token(Token = "0x2001010")]
public class NPCSceneAudioController : MonoBehaviourSingleton<NPCSceneAudioController>
{
    [Token(Token = "0x400640C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AmbientSoundPlayerGroup _ambientGroup;

    [Token(Token = "0x400640D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _enabledReverb;

    [Token(Token = "0x400640E")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _fadeInTime;

    [Token(Token = "0x400640F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _fadeOutTime;

    [Token(Token = "0x4006410")]
    [FieldOffset(Offset = "0x38")]
    private SimpleAmbientAudioSystem _simpleAmbientSystem;

    [Token(Token = "0x6006BC4")]
    [Address(RVA = "0x21768E0", Offset = "0x21752E0", VA = "0x1821768E0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC4 token=0x6006BC4 RVA=0x21768E0");
    }

    [Token(Token = "0x6006BC5")]
    [Address(RVA = "0x2176B80", Offset = "0x2175580", VA = "0x182176B80")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC5 token=0x6006BC5 RVA=0x2176B80");
    }

    [Token(Token = "0x6006BC6")]
    [Address(RVA = "0x2176E00", Offset = "0x2175800", VA = "0x182176E00")]
    private void SetAcousticModelOverride(AcousticModel? acousticModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC6 token=0x6006BC6 RVA=0x2176E00");
    }

    [Token(Token = "0x6006BC7")]
    [Address(RVA = "0x2176E90", Offset = "0x2175890", VA = "0x182176E90", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC7 token=0x6006BC7 RVA=0x2176E90");
    }

    [Token(Token = "0x6006BC8")]
    [Address(RVA = "0x2176F40", Offset = "0x2175940", VA = "0x182176F40")]
    public NPCSceneAudioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BC8 token=0x6006BC8 RVA=0x2176F40");
    }
}
