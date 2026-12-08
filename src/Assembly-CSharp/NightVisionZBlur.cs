// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000DE0")]
public class NightVisionZBlur : MonoBehaviour
{
    [Token(Token = "0x400549A")]
    [FieldOffset(Offset = "0x20")]
    private DepthOfField _depthOfField;

    [Token(Token = "0x400549B")]
    [FieldOffset(Offset = "0x28")]
    private NightVisionBlurProperties _cachedProperties;

    [Token(Token = "0x400549C")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private bool IsApplied__BackingField;

    [Token(Token = "0x400549D")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private NightVisionBlurProperties _targetProperties;

    [Token(Token = "0x17000E26")]
    public bool IsApplied
    {
        [Token(Token = "0x6005E77")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005E77 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsApplied__BackingField;
        }
        [Token(Token = "0x6005E78")]
        [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06005E78 nativeRVA=0xCA9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsApplied__BackingField = value;
        }
    }

    [Token(Token = "0x6005E79")]
    [Address(RVA = "0x1FDB930", Offset = "0x1FDA330", VA = "0x181FDB930")]
    public void Construct(DepthOfField feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E79 token=0x6005E79 RVA=0x1FDB930");
    }

    [Token(Token = "0x6005E7A")]
    [Address(RVA = "0x1FDBAC0", Offset = "0x1FDA4C0", VA = "0x181FDBAC0")]
    public void Apply(bool isEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E7A token=0x6005E7A RVA=0x1FDBAC0");
    }

    [Token(Token = "0x6005E7B")]
    [Address(RVA = "0x1FDBB10", Offset = "0x1FDA510", VA = "0x181FDBB10")]
    private void PasteFrom(NightVisionBlurProperties nightVisionBlurProperties)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E7B token=0x6005E7B RVA=0x1FDBB10");
    }

    [Token(Token = "0x6005E7C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NightVisionZBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E7C token=0x6005E7C RVA=0x6C3700");
    }
}
