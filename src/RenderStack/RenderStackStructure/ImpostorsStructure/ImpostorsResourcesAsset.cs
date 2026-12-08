// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001D5")]
[CreateAssetMenu(menuName = "RenderStack/Impostors/Resources")]
public sealed class ImpostorsResourcesAsset : ScriptableObject
{
    [Token(Token = "0x4000E08")]
    [FieldOffset(Offset = "0x18")]
    [Header("Atlas")]
    [SerializeField]
    [Range(1f, 100f)]
    [Tooltip("Frame texels per meter of the LOD group size.")]
    private float _texelDensity;

    [Token(Token = "0x4000E09")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    [Range(64f, 512f)]
    private int _minFrameResolution;

    [Token(Token = "0x4000E0A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(64f, 512f)]
    private int _maxFrameResolution;

    [Token(Token = "0x4000E0B")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(4f, 16f)]
    private int _frameCount;

    [Token(Token = "0x4000E0C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 32f)]
    private int _padding;

    [Token(Token = "0x4000E0D")]
    [FieldOffset(Offset = "0x2C")]
    [Header("Capture")]
    [SerializeField]
    [Range(1f, 16f)]
    [Tooltip("Capture samples per atlas texel side. Higher is smoother but needs more GPU memory while baking.")]
    private int _supersample;

    [Token(Token = "0x4000E0E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 3f)]
    [Tooltip("LOD captured into the atlas.")]
    private int _sourceLod;

    [Token(Token = "0x4000E0F")]
    [FieldOffset(Offset = "0x34")]
    [Header("Bark")]
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Occlusion multiplier for bark texels. 1 keeps baked occlusion.")]
    private float _barkOcclusion;

    [Token(Token = "0x4000E10")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Texels with transmission below this share of the average fade to bark. 0 disables.")]
    private float _barkThreshold;

    [Token(Token = "0x4000E11")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Bark masking is skipped when less than this share of covered texels are leaves.")]
    private float _minLeafShare;

    [Token(Token = "0x17000586")]
    public float TexelDensity
    {
        [Token(Token = "0x6000D26")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06000D26 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texelDensity;
        }
    }

    [Token(Token = "0x17000587")]
    public int MinFrameResolution
    {
        [Token(Token = "0x6000D27")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x06000D27 nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minFrameResolution;
        }
    }

    [Token(Token = "0x17000588")]
    public int MaxFrameResolution
    {
        [Token(Token = "0x6000D28")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06000D28 nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxFrameResolution;
        }
    }

    [Token(Token = "0x17000589")]
    public int FrameCount
    {
        [Token(Token = "0x6000D29")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x06000D29 nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._frameCount;
        }
    }

    [Token(Token = "0x1700058A")]
    public int Padding
    {
        [Token(Token = "0x6000D2A")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06000D2A nativeRVA=0x75EB90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._padding;
        }
    }

    [Token(Token = "0x1700058B")]
    public int Supersample
    {
        [Token(Token = "0x6000D2B")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x06000D2B nativeRVA=0x871A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._supersample;
        }
    }

    [Token(Token = "0x1700058C")]
    public int SourceLod
    {
        [Token(Token = "0x6000D2C")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06000D2C nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sourceLod;
        }
    }

    [Token(Token = "0x1700058D")]
    public float BarkOcclusion
    {
        [Token(Token = "0x6000D2D")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000D2D nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._barkOcclusion;
        }
    }

    [Token(Token = "0x1700058E")]
    public float BarkThreshold
    {
        [Token(Token = "0x6000D2E")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000D2E nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._barkThreshold;
        }
    }

    [Token(Token = "0x1700058F")]
    public float MinLeafShare
    {
        [Token(Token = "0x6000D2F")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000D2F nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minLeafShare;
        }
    }

    [Token(Token = "0x6000D30")]
    [Address(RVA = "0x4B2B4C0", Offset = "0x4B29EC0", VA = "0x184B2B4C0")]
    public bool IsAtlasSize(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D30 token=0x6000D30 RVA=0x4B2B4C0");
    }

    [Token(Token = "0x6000D31")]
    [Address(RVA = "0x4B2B510", Offset = "0x4B29F10", VA = "0x184B2B510")]
    public bool IsFrameResolution(int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D31 token=0x6000D31 RVA=0x4B2B510");
    }

    [Token(Token = "0x6000D32")]
    [Address(RVA = "0x4B2B530", Offset = "0x4B29F30", VA = "0x184B2B530")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D32 token=0x6000D32 RVA=0x4B2B530");
    }

    [Token(Token = "0x6000D33")]
    [Address(RVA = "0x4B2B680", Offset = "0x4B2A080", VA = "0x184B2B680")]
    public ImpostorsResourcesAsset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D33 token=0x6000D33 RVA=0x4B2B680");
    }
}
