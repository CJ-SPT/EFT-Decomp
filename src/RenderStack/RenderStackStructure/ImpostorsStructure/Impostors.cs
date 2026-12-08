// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.DistantShadowsStructure;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001D2")]
public sealed class Impostors : IImpostors, IRenderStackObjectHost<Impostor>, IRenderStackObjectHost, IFeature, IDistantShadowCasters
{
    [Token(Token = "0x4000DE4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Bounds ShadowBounds;

    [Token(Token = "0x4000DE5")]
    [FieldOffset(Offset = "0x10")]
    private readonly Storage<Impostor> _storage;

    [Token(Token = "0x4000DE6")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<ImpostorInstanceData> _instances;

    [Token(Token = "0x4000DE7")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<ImpostorTransformData> _transforms;

    [Token(Token = "0x4000DE8")]
    [FieldOffset(Offset = "0x28")]
    private readonly MaterialPropertyBlock _shadowProperties;

    [Token(Token = "0x4000DE9")]
    [FieldOffset(Offset = "0x30")]
    private readonly MaterialPropertyBlock _cascadeProperties;

    [Token(Token = "0x4000DEA")]
    [FieldOffset(Offset = "0x38")]
    private readonly ConstantBuffer<ImpostorSettingsCB> _settings;

    [Token(Token = "0x4000DEB")]
    [FieldOffset(Offset = "0x40")]
    private readonly ImpostorTypes _types;

    [Token(Token = "0x4000DEC")]
    [FieldOffset(Offset = "0x48")]
    private readonly LoadedSceneObjects<Impostor> _loaded;

    [Token(Token = "0x4000DED")]
    [FieldOffset(Offset = "0x50")]
    private IDistantShadows _distantShadows;

    [Token(Token = "0x4000DEE")]
    [FieldOffset(Offset = "0x58")]
    private int _shadowPass;

    [Token(Token = "0x4000DEF")]
    [FieldOffset(Offset = "0x5C")]
    private float _nearestStart;

    [Token(Token = "0x4000DF0")]
    [FieldOffset(Offset = "0x60")]
    private bool _startDirty;

    [Token(Token = "0x4000DF1")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly ImpostorsProfile Profile__BackingField;

    [Token(Token = "0x4000DF2")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private int Version__BackingField;

    [Token(Token = "0x4000DF3")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000DF4")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly Material Material__BackingField;

    [Token(Token = "0x4000DF5")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly Mesh Mesh__BackingField;

    [Token(Token = "0x17000570")]
    public ImpostorsProfile Profile
    {
        [Token(Token = "0x6000CE0")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000CE0 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000571")]
    public int Count
    {
        [Token(Token = "0x6000CE1")]
        [Address(RVA = "0x4B25460", Offset = "0x4B23E60", VA = "0x184B25460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CE1 token=0x6000CE1 RVA=0x4B25460"); }
    }

    [Token(Token = "0x17000572")]
    public int Version
    {
        [Token(Token = "0x6000CE2")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000CE2 nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Version__BackingField;
        }
        [Token(Token = "0x6000CE3")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000CE3 nativeRVA=0xFCDD50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Version__BackingField = value;
        }
    }

    [Token(Token = "0x17000573")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000CE4")]
        [Address(RVA = "0x1271520", Offset = "0x126FF20", VA = "0x181271520", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000CE4 nativeRVA=0x1271520.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000CE5")]
        [Address(RVA = "0x1271530", Offset = "0x126FF30", VA = "0x181271530", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000CE5 nativeRVA=0x1271530.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000574")]
    public ImpostorsStatus Status
    {
        [Token(Token = "0x6000CE6")]
        [Address(RVA = "0x4B254B0", Offset = "0x4B23EB0", VA = "0x184B254B0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CE6 token=0x6000CE6 RVA=0x4B254B0"); }
    }

    [Token(Token = "0x17000575")]
    private int RenderStackStructure_002EDistantShadowsStructure_002EIDistantShadowCasters_002ECount
    {
        [Token(Token = "0x6000CE7")]
        [Address(RVA = "0x4B255F0", Offset = "0x4B23FF0", VA = "0x184B255F0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CE7 token=0x6000CE7 RVA=0x4B255F0"); }
    }

    [Token(Token = "0x17000576")]
    internal Material Material
    {
        [Token(Token = "0x6000CE8")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000CE8 nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
    }

    [Token(Token = "0x17000577")]
    internal Mesh Mesh
    {
        [Token(Token = "0x6000CE9")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000CE9 nativeRVA=0x702D60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Mesh__BackingField;
        }
    }

    [Token(Token = "0x17000578")]
    internal static float ShadowDistance
    {
        [Token(Token = "0x6000CEA")]
        [Address(RVA = "0x4B25640", Offset = "0x4B24040", VA = "0x184B25640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CEA token=0x6000CEA RVA=0x4B25640"); }
    }

    [Token(Token = "0x17000579")]
    public int MipLimit
    {
        [Token(Token = "0x6000CEB")]
        [Address(RVA = "0x4B256D0", Offset = "0x4B240D0", VA = "0x184B256D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CEB token=0x6000CEB RVA=0x4B256D0"); }
        [Token(Token = "0x6000CEC")]
        [Address(RVA = "0x4B25700", Offset = "0x4B24100", VA = "0x184B25700", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CEC token=0x6000CEC RVA=0x4B25700"); }
    }

    [Token(Token = "0x6000CED")]
    [Address(RVA = "0x4B25740", Offset = "0x4B24140", VA = "0x184B25740")]
    public Impostors(ImpostorsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CED token=0x6000CED RVA=0x4B25740");
    }

    [Token(Token = "0x6000CEE")]
    [Address(RVA = "0x4B26360", Offset = "0x4B24D60", VA = "0x184B26360", Slot = "16")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CEE token=0x6000CEE RVA=0x4B26360");
    }

    [Token(Token = "0x6000CEF")]
    [Address(RVA = "0x4B264B0", Offset = "0x4B24EB0", VA = "0x184B264B0", Slot = "15")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CEF token=0x6000CEF RVA=0x4B264B0");
    }

    [Token(Token = "0x6000CF0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF0 token=0x6000CF0 RVA=0x6C2000");
    }

    [Token(Token = "0x6000CF1")]
    [Address(RVA = "0x4B26520", Offset = "0x4B24F20", VA = "0x184B26520", Slot = "18")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF1 token=0x6000CF1 RVA=0x4B26520");
    }

    [Token(Token = "0x6000CF2")]
    [Address(RVA = "0x4B26900", Offset = "0x4B25300", VA = "0x184B26900", Slot = "19")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF2 token=0x6000CF2 RVA=0x4B26900");
    }

    [Token(Token = "0x6000CF3")]
    [Address(RVA = "0x4B26F10", Offset = "0x4B25910", VA = "0x184B26F10", Slot = "9")]
    public void Register(Impostor impostor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF3 token=0x6000CF3 RVA=0x4B26F10");
    }

    [Token(Token = "0x6000CF4")]
    [Address(RVA = "0x4B27210", Offset = "0x4B25C10", VA = "0x184B27210", Slot = "10")]
    public void Unregister(Impostor impostor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF4 token=0x6000CF4 RVA=0x4B27210");
    }

    [Token(Token = "0x6000CF5")]
    [Address(RVA = "0x4B27450", Offset = "0x4B25E50", VA = "0x184B27450", Slot = "11")]
    public void Changed(Impostor impostor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF5 token=0x6000CF5 RVA=0x4B27450");
    }

    [Token(Token = "0x6000CF6")]
    [Address(RVA = "0x4B276C0", Offset = "0x4B260C0", VA = "0x184B276C0", Slot = "13")]
    public void Collect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF6 token=0x6000CF6 RVA=0x4B276C0");
    }

    [Token(Token = "0x6000CF7")]
    [Address(RVA = "0x4B27790", Offset = "0x4B26190", VA = "0x184B27790", Slot = "14")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF7 token=0x6000CF7 RVA=0x4B27790");
    }

    [Token(Token = "0x6000CF8")]
    [Address(RVA = "0x4B279C0", Offset = "0x4B263C0", VA = "0x184B279C0", Slot = "22")]
    private void RenderStackStructure_002EDistantShadowsStructure_002EIDistantShadowCasters_002ERecord(
        CommandBuffer commands,
        int start,
        int count
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF8 token=0x6000CF8 RVA=0x4B279C0");
    }

    [Token(Token = "0x6000CF9")]
    [Address(RVA = "0x4B27B10", Offset = "0x4B26510", VA = "0x184B27B10")]
    internal void DrawShadows(Camera camera, IBindGraphicsBuffer cameraData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CF9 token=0x6000CF9 RVA=0x4B27B10");
    }

    [Token(Token = "0x6000CFA")]
    [Address(RVA = "0x4B28160", Offset = "0x4B26B60", VA = "0x184B28160")]
    internal void Bind(CommandBuffer commands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CFA token=0x6000CFA RVA=0x4B28160");
    }

    [Token(Token = "0x6000CFB")]
    [Address(RVA = "0x4B285B0", Offset = "0x4B26FB0", VA = "0x184B285B0")]
    private static ImpostorSettingsCB CreateSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CFB token=0x6000CFB RVA=0x4B285B0");
    }

    [Token(Token = "0x6000CFC")]
    [Address(RVA = "0x4B28650", Offset = "0x4B27050", VA = "0x184B28650")]
    private void UpdateSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CFC token=0x6000CFC RVA=0x4B28650");
    }

    [Token(Token = "0x6000CFD")]
    [Address(RVA = "0x4B287D0", Offset = "0x4B271D0", VA = "0x184B287D0")]
    private bool TryBuild(Impostor impostor, out ImpostorInstanceData instance, out ImpostorTransformData transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CFD token=0x6000CFD RVA=0x4B287D0");
    }

    [Token(Token = "0x6000CFE")]
    [Address(RVA = "0x4B28FA0", Offset = "0x4B279A0", VA = "0x184B28FA0")]
    private bool TryAdd(ImpostorType type, UnityEngine.Object context, out uint index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CFE token=0x6000CFE RVA=0x4B28FA0");
    }

    [Token(Token = "0x6000CFF")]
    [Address(RVA = "0x4B29040", Offset = "0x4B27A40", VA = "0x184B29040")]
    private void Replace(int index, in ImpostorInstanceData instance, in ImpostorTransformData transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CFF token=0x6000CFF RVA=0x4B29040");
    }

    [Token(Token = "0x6000D00")]
    [Address(RVA = "0x4B29180", Offset = "0x4B27B80", VA = "0x184B29180")]
    private void OnTypeChanged(ImpostorType type, ImpostorTypeChange change)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D00 token=0x6000D00 RVA=0x4B29180");
    }

    [Token(Token = "0x6000D01")]
    [Address(RVA = "0x4B29290", Offset = "0x4B27C90", VA = "0x184B29290")]
    private void RebuildInstances(ImpostorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D01 token=0x6000D01 RVA=0x4B29290");
    }

    [Token(Token = "0x6000D02")]
    [Address(RVA = "0x4B29500", Offset = "0x4B27F00", VA = "0x184B29500")]
    private void Collect(Impostor impostor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D02 token=0x6000D02 RVA=0x4B29500");
    }

    [Token(Token = "0x6000D03")]
    [Address(RVA = "0x4B29600", Offset = "0x4B28000", VA = "0x184B29600")]
    private static bool HasBakedType(Impostor impostor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D03 token=0x6000D03 RVA=0x4B29600");
    }

    [Token(Token = "0x6000D04")]
    [Address(RVA = "0x4B29700", Offset = "0x4B28100", VA = "0x184B29700")]
    private static bool HasCascadeBand(Vector2 band)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D04 token=0x6000D04 RVA=0x4B29700");
    }

    [Token(Token = "0x6000D05")]
    [Address(RVA = "0x4B29720", Offset = "0x4B28120", VA = "0x184B29720")]
    private Vector2 CascadeBand(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D05 token=0x6000D05 RVA=0x4B29720");
    }

    [Token(Token = "0x6000D06")]
    [Address(RVA = "0x4B299D0", Offset = "0x4B283D0", VA = "0x184B299D0")]
    private float NearestStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D06 token=0x6000D06 RVA=0x4B299D0");
    }

    [Token(Token = "0x6000D07")]
    [Address(RVA = "0x4B29AB0", Offset = "0x4B284B0", VA = "0x184B29AB0")]
    private static bool Reject(Impostor impostor, string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D07 token=0x6000D07 RVA=0x4B29AB0");
    }

    [Token(Token = "0x6000D08")]
    [Address(RVA = "0x4B29C00", Offset = "0x4B28600", VA = "0x184B29C00")]
    private static bool IsInLoadedScene(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D08 token=0x6000D08 RVA=0x4B29C00");
    }

    [Token(Token = "0x6000D09")]
    [Address(RVA = "0x4B29CF0", Offset = "0x4B286F0", VA = "0x184B29CF0")]
    private float FadeBand(LODGroup group, LOD[] lods)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D09 token=0x6000D09 RVA=0x4B29CF0");
    }

    [Token(Token = "0x6000D0A")]
    [Address(RVA = "0x4B29F30", Offset = "0x4B28930", VA = "0x184B29F30")]
    private static bool IsValidHeight(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D0A token=0x6000D0A RVA=0x4B29F30");
    }

    [Token(Token = "0x6000D0B")]
    [Address(RVA = "0x4B29F50", Offset = "0x4B28950", VA = "0x184B29F50")]
    private static bool HasDistanceFade(LODGroup group, LOD cull)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D0B token=0x6000D0B RVA=0x4B29F50");
    }

    [Token(Token = "0x6000D0C")]
    [Address(RVA = "0x4B2A0A0", Offset = "0x4B28AA0", VA = "0x184B2A0A0")]
    private static float MaxScale(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D0C token=0x6000D0C RVA=0x4B2A0A0");
    }

    [Token(Token = "0x6000D0D")]
    [Address(RVA = "0x4B2A180", Offset = "0x4B28B80", VA = "0x184B2A180")]
    private static bool IsFinite(Matrix4x4 matrix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D0D token=0x6000D0D RVA=0x4B2A180");
    }

    [Token(Token = "0x6000D0E")]
    [Address(RVA = "0x4B2A1F0", Offset = "0x4B28BF0", VA = "0x184B2A1F0")]
    static Impostors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D0E token=0x6000D0E RVA=0x4B2A1F0");
    }
}
