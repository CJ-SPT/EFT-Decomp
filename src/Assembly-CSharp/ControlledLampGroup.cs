// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using EFT.Interactive;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.Features.CustomLights;
using RenderStackStructure.FlaresStructure;
using RenderStackStructure.VolumetricsStructure;
using UnityEngine;

[Token(Token = "0x2000822")]
public class ControlledLampGroup : ISyncAble
{
    [Token(Token = "0x2000823")]
    private enum EMaterialEmissionType
    {
        [Token(Token = "0x4002F95")]
        EmissionVisibility,

        [Token(Token = "0x4002F96")]
        EmissionColor,
    }

    [Token(Token = "0x2000824")]
    private struct MaterialEmissionInfo
    {
        [Token(Token = "0x4002F97")]
        [FieldOffset(Offset = "0x0")]
        public EMaterialEmissionType EmissionType;

        [Token(Token = "0x4002F98")]
        [FieldOffset(Offset = "0x4")]
        public Color InitialEmissionColor;

        [Token(Token = "0x4002F99")]
        [FieldOffset(Offset = "0x14")]
        public float InitialEmission;

        [Token(Token = "0x4002F9A")]
        [FieldOffset(Offset = "0x18")]
        public MaterialPropertyBlock MaterialPropertyBlock;

        [Token(Token = "0x4002F9B")]
        [FieldOffset(Offset = "0x20")]
        [CanBeNull]
        public LampController ParentLampController;
    }

    [Token(Token = "0x4002F7E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private LampController[] _lampControllers;

    [Token(Token = "0x4002F7F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private CullingAdvancedLightObject[] _cullingAdvancedLightObjects;

    [Token(Token = "0x4002F80")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private CullingLightObject[] _cullingLightObjects;

    [Token(Token = "0x4002F81")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Light[] _lights;

    [Token(Token = "0x4002F82")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private MeshRenderer[] _meshRenderers;

    [Token(Token = "0x4002F83")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private RenderStackStructure.VolumetricsStructure.VolumetricLight[] _volumetricLights;

    [Token(Token = "0x4002F84")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private RenderStackStructure.Features.CustomLights.BaseLight[] _baseLights;

    [Token(Token = "0x4002F85")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Drag root light object here")]
    [SerializeField]
    private GameObject _fillLightFrom;

    [Token(Token = "0x4002F86")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private AudioClip _turnOnSFX;

    [Token(Token = "0x4002F87")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AudioClip _turnOffSFX;

    [Token(Token = "0x4002F88")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _sfxRootPosition;

    [Token(Token = "0x4002F89")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private int _soundRolloff;

    [Token(Token = "0x4002F8A")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private EOcclusionTest _occlusionTest;

    [Token(Token = "0x4002F8B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private FlareLight[] _multiFlareLights;

    [Token(Token = "0x4002F8C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private bool _initialLightState;

    [Token(Token = "0x4002F8D")]
    [FieldOffset(Offset = "0x91")]
    private bool _currentLightState;

    [Token(Token = "0x4002F8E")]
    [FieldOffset(Offset = "0x92")]
    private bool _stateExternalApplied;

    [Token(Token = "0x4002F8F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _emissionVisibility;

    [Token(Token = "0x4002F90")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _emissionColor;

    [Token(Token = "0x4002F91")]
    [FieldOffset(Offset = "0x98")]
    private readonly Dictionary<EntityId, List<MaterialEmissionInfo>> _materialInitialEmissionMap;

    [Token(Token = "0x4002F92")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<EntityId, float> _lightInitialValues;

    [Token(Token = "0x4002F93")]
    [FieldOffset(Offset = "0xA8")]
    private Color _emptyColor;

    [Token(Token = "0x17000977")]
    public ulong ID
    {
        [Token(Token = "0x60039B4")]
        [Address(RVA = "0x1C9BE70", Offset = "0x1C9A870", VA = "0x181C9BE70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B4 token=0x60039B4 RVA=0x1C9BE70"); }
    }

    [Token(Token = "0x60039B5")]
    [Address(RVA = "0x1C9BE80", Offset = "0x1C9A880", VA = "0x181C9BE80")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B5 token=0x60039B5 RVA=0x1C9BE80");
    }

    [Token(Token = "0x60039B6")]
    [Address(RVA = "0x1C9C140", Offset = "0x1C9AB40", VA = "0x181C9C140")]
    private void OnLampDestroyed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B6 token=0x60039B6 RVA=0x1C9C140");
    }

    [Token(Token = "0x60039B7")]
    [Address(RVA = "0x1C9C150", Offset = "0x1C9AB50", VA = "0x181C9C150")]
    private void RecordInitial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B7 token=0x60039B7 RVA=0x1C9C150");
    }

    [Token(Token = "0x60039B8")]
    [Address(RVA = "0x1C9CB90", Offset = "0x1C9B590", VA = "0x181C9CB90")]
    private void Record(List<MaterialEmissionInfo> materialEmissionInfos, Material sharedMaterial, LampController lampController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B8 token=0x60039B8 RVA=0x1C9CB90");
    }

    [Token(Token = "0x60039B9")]
    [Address(RVA = "0x1C9CCA0", Offset = "0x1C9B6A0", VA = "0x181C9CCA0")]
    private void RecordVisibility(List<MaterialEmissionInfo> materialEmissionInfos, Material sharedMaterial, LampController lampController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B9 token=0x60039B9 RVA=0x1C9CCA0");
    }

    [Token(Token = "0x60039BA")]
    [Address(RVA = "0x1C9CEC0", Offset = "0x1C9B8C0", VA = "0x181C9CEC0")]
    private void RecordColor(List<MaterialEmissionInfo> materialEmissionInfos, Material sharedMaterial, LampController lampController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039BA token=0x60039BA RVA=0x1C9CEC0");
    }

    [Token(Token = "0x60039BB")]
    [Address(RVA = "0x1C9D0E0", Offset = "0x1C9BAE0", VA = "0x181C9D0E0")]
    public void ToggleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039BB token=0x60039BB RVA=0x1C9D0E0");
    }

    [Token(Token = "0x60039BC")]
    [Address(RVA = "0x1C9D100", Offset = "0x1C9BB00", VA = "0x181C9D100")]
    public void SetLightStateExternal(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039BC token=0x60039BC RVA=0x1C9D100");
    }

    [Token(Token = "0x60039BD")]
    [Address(RVA = "0x1C9D110", Offset = "0x1C9BB10", VA = "0x181C9D110")]
    private void OnLightStateChanged(bool nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039BD token=0x60039BD RVA=0x1C9D110");
    }

    [Token(Token = "0x60039BE")]
    [Address(RVA = "0x1C9D140", Offset = "0x1C9BB40", VA = "0x181C9D140")]
    private void PlaySfx(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039BE token=0x60039BE RVA=0x1C9D140");
    }

    [Token(Token = "0x60039BF")]
    [Address(RVA = "0x1C9D550", Offset = "0x1C9BF50", VA = "0x181C9D550")]
    private void SetLightState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039BF token=0x60039BF RVA=0x1C9D550");
    }

    [Token(Token = "0x60039C0")]
    [Address(RVA = "0x1C9DF90", Offset = "0x1C9C990", VA = "0x181C9DF90")]
    private void ApplyMaterialInfoVisibility(
        MeshRenderer meshRenderer,
        Material sharedMaterial,
        int index,
        MaterialEmissionInfo materialInfo,
        bool state,
        ref int infoIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039C0 token=0x60039C0 RVA=0x1C9DF90");
    }

    [Token(Token = "0x60039C1")]
    [Address(RVA = "0x1C9E1B0", Offset = "0x1C9CBB0", VA = "0x181C9E1B0")]
    private void ApplyMaterialInfoColor(
        MeshRenderer meshRenderer,
        Material sharedMaterial,
        int index,
        MaterialEmissionInfo materialInfo,
        bool state,
        ref int infoIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039C1 token=0x60039C1 RVA=0x1C9E1B0");
    }

    [Token(Token = "0x60039C2")]
    [Address(RVA = "0x1C9E3F0", Offset = "0x1C9CDF0", VA = "0x181C9E3F0", Slot = "4")]
    public override void Serialize(IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039C2 token=0x60039C2 RVA=0x1C9E3F0");
    }

    [Token(Token = "0x60039C3")]
    [Address(RVA = "0x1C9E460", Offset = "0x1C9CE60", VA = "0x181C9E460", Slot = "5")]
    public override void Deserialize(IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039C3 token=0x60039C3 RVA=0x1C9E460");
    }

    [Token(Token = "0x60039C4")]
    [Address(RVA = "0x1C9E4E0", Offset = "0x1C9CEE0", VA = "0x181C9E4E0")]
    public ControlledLampGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039C4 token=0x60039C4 RVA=0x1C9E4E0");
    }

    [Token(Token = "0x60039C5")]
    [Address(RVA = "0x1C9E700", Offset = "0x1C9D100", VA = "0x181C9E700")]
    static ControlledLampGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039C5 token=0x60039C5 RVA=0x1C9E700");
    }
}
