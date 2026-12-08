// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.RainfallDropsStructure;

[Token(Token = "0x200017B")]
public class RainfallDrops : IRainfallDrops, IFeature
{
    [Token(Token = "0x200017C")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000BA7")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<RainfallSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000B90")]
    private const int IntensityDirty = 1;

    [Token(Token = "0x4000B91")]
    private const int DirectionDirty = 2;

    [Token(Token = "0x4000B92")]
    private const int AmbientDirty = 4;

    [Token(Token = "0x4000B93")]
    private const int AllDirty = 7;

    [Token(Token = "0x4000B94")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _alphaMultId;

    [Token(Token = "0x4000B95")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _fallingVectorId;

    [Token(Token = "0x4000B96")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _sideSpeedId;

    [Token(Token = "0x4000B97")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _rainDensityId;

    [Token(Token = "0x4000B98")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _sizeId;

    [Token(Token = "0x4000B99")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _sizeAdjustmentId;

    [Token(Token = "0x4000B9A")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _minAmbientId;

    [Token(Token = "0x4000B9B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<int, Mesh> _meshes;

    [Token(Token = "0x4000B9C")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<RainfallSettings> _value;

    [Token(Token = "0x4000B9D")]
    [FieldOffset(Offset = "0x20")]
    private Material _material;

    [Token(Token = "0x4000B9E")]
    [FieldOffset(Offset = "0x28")]
    private Material _materialSource;

    [Token(Token = "0x4000B9F")]
    [FieldOffset(Offset = "0x30")]
    private Mesh _mesh;

    [Token(Token = "0x4000BA0")]
    [FieldOffset(Offset = "0x38")]
    private float _minAmbientAdditionCoef;

    [Token(Token = "0x4000BA1")]
    [FieldOffset(Offset = "0x3C")]
    private Vector3 _direction;

    [Token(Token = "0x4000BA2")]
    [FieldOffset(Offset = "0x48")]
    private int _dirty;

    [Token(Token = "0x4000BA3")]
    [FieldOffset(Offset = "0x4C")]
    private int _particlesCount;

    [Token(Token = "0x4000BA4")]
    [FieldOffset(Offset = "0x50")]
    private int _renderers;

    [Token(Token = "0x4000BA5")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly RainfallDropsProfile Profile__BackingField;

    [Token(Token = "0x4000BA6")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x17000444")]
    public RainfallDropsProfile Profile
    {
        [Token(Token = "0x6000A49")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A49 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000445")]
    public bool Enabled
    {
        [Token(Token = "0x6000A4A")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A4A nativeRVA=0x8C8230.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6000A4B")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000A4B nativeRVA=0x7A4C60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000446")]
    public VolumeValue<RainfallSettings> VolumeValue
    {
        [Token(Token = "0x6000A4C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000A4C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000447")]
    public float MinAmbientAdditionCoef
    {
        [Token(Token = "0x6000A4D")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "5")]
        get
        {
            // Reimplemented token=0x06000A4D nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minAmbientAdditionCoef;
        }
        [Token(Token = "0x6000A4E")]
        [Address(RVA = "0x4AFEC80", Offset = "0x4AFD680", VA = "0x184AFEC80", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A4E token=0x6000A4E RVA=0x4AFEC80"); }
    }

    [Token(Token = "0x17000448")]
    public Vector3 Direction
    {
        [Token(Token = "0x6000A4F")]
        [Address(RVA = "0x22BCD20", Offset = "0x22BB720", VA = "0x1822BCD20", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A4F token=0x6000A4F RVA=0x22BCD20"); }
        [Token(Token = "0x6000A50")]
        [Address(RVA = "0x4AFECB0", Offset = "0x4AFD6B0", VA = "0x184AFECB0", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A50 token=0x6000A50 RVA=0x4AFECB0"); }
    }

    [Token(Token = "0x17000449")]
    private bool CanDraw
    {
        [Token(Token = "0x6000A51")]
        [Address(RVA = "0x4AFED00", Offset = "0x4AFD700", VA = "0x184AFED00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A51 token=0x6000A51 RVA=0x4AFED00"); }
    }

    [Token(Token = "0x6000A52")]
    [Address(RVA = "0x4AFEE10", Offset = "0x4AFD810", VA = "0x184AFEE10")]
    public RainfallDrops(RainfallDropsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A52 token=0x6000A52 RVA=0x4AFEE10");
    }

    [Token(Token = "0x6000A53")]
    [Address(RVA = "0x4AFECB0", Offset = "0x4AFD6B0", VA = "0x184AFECB0", Slot = "9")]
    public void SetRainfallDirection(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A53 token=0x6000A53 RVA=0x4AFECB0");
    }

    [Token(Token = "0x6000A54")]
    [Address(RVA = "0x4AFF300", Offset = "0x4AFDD00", VA = "0x184AFF300", Slot = "10")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A54 token=0x6000A54 RVA=0x4AFF300");
    }

    [Token(Token = "0x6000A55")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A55 token=0x6000A55 RVA=0x6C2000");
    }

    [Token(Token = "0x6000A56")]
    [Address(RVA = "0x4AFF370", Offset = "0x4AFDD70", VA = "0x184AFF370", Slot = "13")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A56 token=0x6000A56 RVA=0x4AFF370");
    }

    [Token(Token = "0x6000A57")]
    [Address(RVA = "0x4AFF750", Offset = "0x4AFE150", VA = "0x184AFF750", Slot = "14")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A57 token=0x6000A57 RVA=0x4AFF750");
    }

    [Token(Token = "0x6000A58")]
    [Address(RVA = "0x4AFFBE0", Offset = "0x4AFE5E0", VA = "0x184AFFBE0")]
    public int GetLodParticlesCount(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A58 token=0x6000A58 RVA=0x4AFFBE0");
    }

    [Token(Token = "0x6000A59")]
    [Address(RVA = "0x4AFFC60", Offset = "0x4AFE660", VA = "0x184AFFC60")]
    public void SetParticlesCount(int particlesCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A59 token=0x6000A59 RVA=0x4AFFC60");
    }

    [Token(Token = "0x6000A5A")]
    [Address(RVA = "0x4AFFD40", Offset = "0x4AFE740", VA = "0x184AFFD40")]
    internal void RegisterRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5A token=0x6000A5A RVA=0x4AFFD40");
    }

    [Token(Token = "0x6000A5B")]
    [Address(RVA = "0x4AFFE50", Offset = "0x4AFE850", VA = "0x184AFFE50")]
    internal void UnregisterRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5B token=0x6000A5B RVA=0x4AFFE50");
    }

    [Token(Token = "0x6000A5C")]
    [Address(RVA = "0x4AFFE60", Offset = "0x4AFE860", VA = "0x184AFFE60")]
    internal void Draw(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5C token=0x6000A5C RVA=0x4AFFE60");
    }

    [Token(Token = "0x6000A5D")]
    [Address(RVA = "0x4B000D0", Offset = "0x4AFEAD0", VA = "0x184B000D0")]
    private void CreateResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5D token=0x6000A5D RVA=0x4B000D0");
    }

    [Token(Token = "0x6000A5E")]
    [Address(RVA = "0x4B001D0", Offset = "0x4AFEBD0", VA = "0x184B001D0")]
    private Mesh GetOrCreateMesh(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5E token=0x6000A5E RVA=0x4B001D0");
    }

    [Token(Token = "0x6000A5F")]
    [Address(RVA = "0x4B00310", Offset = "0x4AFED10", VA = "0x184B00310")]
    private void CreateLodMeshes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5F token=0x6000A5F RVA=0x4B00310");
    }

    [Token(Token = "0x6000A60")]
    [Address(RVA = "0x4B003A0", Offset = "0x4AFEDA0", VA = "0x184B003A0")]
    private void SetMaterial(Material source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A60 token=0x6000A60 RVA=0x4B003A0");
    }

    [Token(Token = "0x6000A61")]
    [Address(RVA = "0x4B00670", Offset = "0x4AFF070", VA = "0x184B00670")]
    private void ApplyCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A61 token=0x6000A61 RVA=0x4B00670");
    }

    [Token(Token = "0x6000A62")]
    [Address(RVA = "0x4B00680", Offset = "0x4AFF080", VA = "0x184B00680")]
    private static int NormalizeParticlesCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A62 token=0x6000A62 RVA=0x4B00680");
    }

    [Token(Token = "0x6000A63")]
    [Address(RVA = "0x4B006A0", Offset = "0x4AFF0A0", VA = "0x184B006A0")]
    private static Mesh GetMesh(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A63 token=0x6000A63 RVA=0x4B006A0");
    }

    [Token(Token = "0x6000A64")]
    [Address(RVA = "0x4B00B80", Offset = "0x4AFF580", VA = "0x184B00B80")]
    static RainfallDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A64 token=0x6000A64 RVA=0x4B00B80");
    }
}
