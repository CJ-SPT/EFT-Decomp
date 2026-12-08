// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Visual;
using Il2CppDummyDll;
using RenderStackStructure.Features.CustomLights;
using RenderStackStructure.FlaresStructure;
using RenderStackStructure.VolumetricsStructure;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200355A")]
public class LampLights
{
    [Serializable]
    [Token(Token = "0x200355B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011158")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011159")]
        [FieldOffset(Offset = "0x8")]
        public static Func<MaterialEmission, bool> _003C_003E9__25_0;

        [Token(Token = "0x401115A")]
        [FieldOffset(Offset = "0x10")]
        public static Action<MaterialEmission> _003C_003E9__25_1;

        [Token(Token = "0x401115B")]
        [FieldOffset(Offset = "0x18")]
        public static Action<MaterialColor> _003C_003E9__25_2;

        [Token(Token = "0x601476A")]
        [Address(RVA = "0x1387C80", Offset = "0x1386680", VA = "0x181387C80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601476A token=0x601476A RVA=0x1387C80");
        }

        [Token(Token = "0x601476B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601476B token=0x601476B RVA=0x6C2000");
        }

        [Token(Token = "0x601476C")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CInitialize_003Eb__25_0(MaterialEmission mat)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601476C token=0x601476C RVA=0x76A2A0");
        }

        [Token(Token = "0x601476D")]
        [Address(RVA = "0xDBC2B0", Offset = "0xDBACB0", VA = "0x180DBC2B0")]
        internal void _003CInitialize_003Eb__25_1(MaterialEmission property)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601476D token=0x601476D RVA=0xDBC2B0");
        }

        [Token(Token = "0x601476E")]
        [Address(RVA = "0xDBC2B0", Offset = "0xDBACB0", VA = "0x180DBC2B0")]
        internal void _003CInitialize_003Eb__25_2(MaterialColor property)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601476E token=0x601476E RVA=0xDBC2B0");
        }
    }

    [Token(Token = "0x4011146")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampController _lampController;

    [Token(Token = "0x4011147")]
    [FieldOffset(Offset = "0x18")]
    private readonly Light[] _lights;

    [Token(Token = "0x4011148")]
    [FieldOffset(Offset = "0x20")]
    private readonly RenderStackStructure.Features.CustomLights.BaseLight[] _areaAndTubeLights;

    [Token(Token = "0x4011149")]
    [FieldOffset(Offset = "0x28")]
    private readonly AdvancedLight[] _customLights;

    [Token(Token = "0x401114A")]
    [FieldOffset(Offset = "0x30")]
    private readonly Flicker[] _flickers;

    [Token(Token = "0x401114B")]
    [FieldOffset(Offset = "0x38")]
    private readonly GameObject[] _onObjects;

    [Token(Token = "0x401114C")]
    [FieldOffset(Offset = "0x40")]
    private readonly GameObject[] _offObjects;

    [Token(Token = "0x401114D")]
    [FieldOffset(Offset = "0x48")]
    private readonly GameObject[] _destroyedObjects;

    [Token(Token = "0x401114E")]
    [FieldOffset(Offset = "0x50")]
    private readonly FlareLight[] _multiFlareLights;

    [Token(Token = "0x401114F")]
    [FieldOffset(Offset = "0x58")]
    private MaterialEmission[] _materialsWithEmission;

    [Token(Token = "0x4011150")]
    [FieldOffset(Offset = "0x60")]
    private readonly MaterialColor[] _legacyMaterialsWithEmission;

    [Token(Token = "0x4011151")]
    [FieldOffset(Offset = "0x68")]
    private float[] _lightsIntensities;

    [Token(Token = "0x4011152")]
    [FieldOffset(Offset = "0x70")]
    private float[] _baseLightsIntensities;

    [Token(Token = "0x4011153")]
    [FieldOffset(Offset = "0x78")]
    private Color[] _customLightsColors;

    [Token(Token = "0x4011154")]
    [FieldOffset(Offset = "0x80")]
    private List<RenderStackStructure.VolumetricsStructure.VolumetricLight> _volumetricLights;

    [Token(Token = "0x4011155")]
    [FieldOffset(Offset = "0x88")]
    private List<CullingLightObject> _cullingLightObjects;

    [Token(Token = "0x4011156")]
    [FieldOffset(Offset = "0x90")]
    private List<CullingAdvancedLightObject> _cullingAdvancedLightObjects;

    [Token(Token = "0x4011157")]
    [FieldOffset(Offset = "0x98")]
    private float _lastIntensity;

    [Token(Token = "0x601475E")]
    [Address(RVA = "0x1385390", Offset = "0x1383D90", VA = "0x181385390")]
    public LampLights(LampController lampController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601475E token=0x601475E RVA=0x1385390");
    }

    [Token(Token = "0x601475F")]
    [Address(RVA = "0x1385960", Offset = "0x1384360", VA = "0x181385960")]
    public bool IntensityChanged(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601475F token=0x601475F RVA=0x1385960");
    }

    [Token(Token = "0x6014760")]
    [Address(RVA = "0x13859F0", Offset = "0x13843F0", VA = "0x1813859F0")]
    public void GrabCullingIntensities()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014760 token=0x6014760 RVA=0x13859F0");
    }

    [Token(Token = "0x6014761")]
    [Address(RVA = "0x1385BC0", Offset = "0x13845C0", VA = "0x181385BC0")]
    public void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014761 token=0x6014761 RVA=0x1385BC0");
    }

    [Token(Token = "0x6014762")]
    [Address(RVA = "0x1386240", Offset = "0x1384C40", VA = "0x181386240")]
    public void TurnLights(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014762 token=0x6014762 RVA=0x1386240");
    }

    [Token(Token = "0x6014763")]
    [Address(RVA = "0x13865F0", Offset = "0x1384FF0", VA = "0x1813865F0")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014763 token=0x6014763 RVA=0x13865F0");
    }

    [Token(Token = "0x6014764")]
    [Address(RVA = "0x1386660", Offset = "0x1385060", VA = "0x181386660")]
    public void ToggleFlareLights(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014764 token=0x6014764 RVA=0x1386660");
    }

    [Token(Token = "0x6014765")]
    [Address(RVA = "0x13867A0", Offset = "0x13851A0", VA = "0x1813867A0")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014765 token=0x6014765 RVA=0x13867A0");
    }

    [Token(Token = "0x6014766")]
    [Address(RVA = "0x1387590", Offset = "0x1385F90", VA = "0x181387590")]
    private static void ActivateComponents(IReadOnlyList<Behaviour> components, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014766 token=0x6014766 RVA=0x1387590");
    }

    [Token(Token = "0x6014767")]
    [Address(RVA = "0x13877B0", Offset = "0x13861B0", VA = "0x1813877B0")]
    private static void ActivateGameObjects(IReadOnlyList<GameObject> gameObjects, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014767 token=0x6014767 RVA=0x13877B0");
    }

    [Token(Token = "0x6014768")]
    [Address(RVA = "0x13879D0", Offset = "0x13863D0", VA = "0x1813879D0")]
    private static void DestroyObjects(IReadOnlyList<UnityEngine.Object> objects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014768 token=0x6014768 RVA=0x13879D0");
    }

    [Token(Token = "0x6014769")]
    [Address(RVA = "0x1387BC0", Offset = "0x13865C0", VA = "0x181387BC0")]
    private static bool IsVolumetricEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014769 token=0x6014769 RVA=0x1387BC0");
    }
}
