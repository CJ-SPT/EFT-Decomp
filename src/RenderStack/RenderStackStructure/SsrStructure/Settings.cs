// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.SsrStructure;

[Serializable]
[Token(Token = "0x2000161")]
public class Settings
{
    [Token(Token = "0x4000AE0")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private int _maximumIterationCount;

    [Token(Token = "0x4000AE1")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _thickness;

    [Token(Token = "0x4000AE2")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private ScreenSpaceReflectionResolution _downsampling;

    [Token(Token = "0x170003FF")]
    public int MaximumIterationCount
    {
        [Token(Token = "0x6000995")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06000995 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maximumIterationCount;
        }
    }

    [Token(Token = "0x17000400")]
    public float Thickness
    {
        [Token(Token = "0x6000996")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x06000996 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._thickness;
        }
    }

    [Token(Token = "0x17000401")]
    public ScreenSpaceReflectionResolution Downsampling
    {
        [Token(Token = "0x6000997")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06000997 nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsampling;
        }
    }

    [Token(Token = "0x6000998")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Settings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000998 token=0x6000998 RVA=0x6C2000");
    }
}
