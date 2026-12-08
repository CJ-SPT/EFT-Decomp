// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HbaoStructure;

[Serializable]
[Token(Token = "0x2000270")]
public class Settings
{
    [Token(Token = "0x400108D")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private Quality _quality;

    [Token(Token = "0x400108E")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _radius;

    [Token(Token = "0x400108F")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _maxRadiusPixels;

    [Token(Token = "0x4001090")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private Blur _blurAmount;

    [Token(Token = "0x4001091")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _downsample;

    [Token(Token = "0x4001092")]
    [FieldOffset(Offset = "0x21")]
    [SerializeField]
    private bool _colorBleedingEnabled;

    [Token(Token = "0x1700068A")]
    public Quality Quality
    {
        [Token(Token = "0x600107B")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600107B nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._quality;
        }
    }

    [Token(Token = "0x1700068B")]
    public float Radius
    {
        [Token(Token = "0x600107C")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600107C nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x1700068C")]
    public float MaxRadiusPixels
    {
        [Token(Token = "0x600107D")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600107D nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxRadiusPixels;
        }
    }

    [Token(Token = "0x1700068D")]
    public Blur BlurAmount
    {
        [Token(Token = "0x600107E")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x0600107E nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurAmount;
        }
    }

    [Token(Token = "0x1700068E")]
    public bool Downsample
    {
        [Token(Token = "0x600107F")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600107F nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsample;
        }
    }

    [Token(Token = "0x1700068F")]
    public bool ColorBleedingEnabled
    {
        [Token(Token = "0x6001080")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        get
        {
            // Reimplemented token=0x06001080 nativeRVA=0x6C3770.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorBleedingEnabled;
        }
    }

    [Token(Token = "0x6001081")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Settings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001081 token=0x6001081 RVA=0x6C2000");
    }
}
