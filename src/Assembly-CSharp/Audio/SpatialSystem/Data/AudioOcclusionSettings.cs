// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.BackendSettings;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Data;

[Token(Token = "0x20011DB")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/OcclusionSettings/AudioOcclusionSettings", fileName = "AudioOcclusionSettings")]
public sealed class AudioOcclusionSettings : ScriptableObject
{
    [Token(Token = "0x4006DC2")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Settings for all system components")]
    public CommonOcclusionSettings commonSettings;

    [Token(Token = "0x4006DC3")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Settings for propagation-based occlusion calculation")]
    public PropagationSettings propagationSettings;

    [Token(Token = "0x4006DC4")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Settings for reflection-based occlusion sampling")]
    public ReflectionSettings reflectionSettings;

    [Token(Token = "0x4006DC5")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Settings for diffraction-based occlusion sampling")]
    public DiffractionSettings diffractionSettings;

    [Token(Token = "0x4006DC6")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Settings for transmission-based occlusion sampling")]
    public TransmissionSettings transmissionSettings;

    [Token(Token = "0x60075C3")]
    [Address(RVA = "0x2222E40", Offset = "0x2221840", VA = "0x182222E40")]
    public void Apply(LocationOcclusionBackendSettings backendSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C3 token=0x60075C3 RVA=0x2222E40");
    }

    [Token(Token = "0x60075C4")]
    [Address(RVA = "0x22231A0", Offset = "0x2221BA0", VA = "0x1822231A0")]
    public AudioOcclusionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C4 token=0x60075C4 RVA=0x22231A0");
    }
}
