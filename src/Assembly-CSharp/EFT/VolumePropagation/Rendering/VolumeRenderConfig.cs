// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.WboitSmoke;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.VolumePropagation.Rendering;

[Token(Token = "0x2002787")]
[CreateAssetMenu(fileName = "VolumeRenderConfig", menuName = "EFT/VolumePropagation/VolumeRenderConfig")]
public class VolumeRenderConfig : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2002788")]
    public class Preset : IVolumeRenderSettings
    {
        [Token(Token = "0x400DDBC")]
        [FieldOffset(Offset = "0x10")]
        public byte PresetId;

        [Token(Token = "0x400DDBD")]
        [FieldOffset(Offset = "0x18")]
        public IndirectParticlesProfile Profile;

        [Token(Token = "0x1700240F")]
        private IndirectParticlesProfile EFT_002EVolumePropagation_002EIVolumeRenderSettings_002EProfile
        {
            [Token(Token = "0x600F773")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            get
            {
                // Reimplemented token=0x0600F773 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Profile;
            }
        }

        [Token(Token = "0x600F774")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Preset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F774 token=0x600F774 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400DDBB")]
    [FieldOffset(Offset = "0x18")]
    [FormerlySerializedAs("Presets")]
    [SerializeField]
    private List<Preset> _presets;

    [Token(Token = "0x600F770")]
    [Address(RVA = "0xE3EBF0", Offset = "0xE3D5F0", VA = "0x180E3EBF0")]
    public static VolumeRenderConfig Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F770 token=0x600F770 RVA=0xE3EBF0");
    }

    [Token(Token = "0x600F771")]
    [Address(RVA = "0xE3EC60", Offset = "0xE3D660", VA = "0x180E3EC60")]
    public Preset FindPreset(byte presetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F771 token=0x600F771 RVA=0xE3EC60");
    }

    [Token(Token = "0x600F772")]
    [Address(RVA = "0xE3ED50", Offset = "0xE3D750", VA = "0x180E3ED50")]
    public VolumeRenderConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F772 token=0x600F772 RVA=0xE3ED50");
    }
}
