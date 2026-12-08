// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Utilities;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Serializable]
[Token(Token = "0x2000F3F")]
public class FlareSettings
{
    [Token(Token = "0x4005F17")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    [HideInInspectorButNotInDebug]
    private ProFlareAtlas _atlas;

    [Token(Token = "0x4005F18")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private BatchSettings _normalBatch;

    [Token(Token = "0x4005F19")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BatchSettings _shitBatch;

    [Token(Token = "0x4005F1A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private FlareOverlapSettings _flareOverlapSettings;

    [Token(Token = "0x17000FEA")]
    public BatchSettings NormalBatch
    {
        [Token(Token = "0x6006727")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06006727 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normalBatch;
        }
    }

    [Token(Token = "0x17000FEB")]
    public BatchSettings ShitBatch
    {
        [Token(Token = "0x6006728")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06006728 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shitBatch;
        }
    }

    [Token(Token = "0x17000FEC")]
    public FlareOverlapSettings FlareOverlapSettings
    {
        [Token(Token = "0x6006729")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06006729 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareOverlapSettings;
        }
    }

    [Token(Token = "0x17000FED")]
    public ProFlareAtlas Atlas
    {
        [Token(Token = "0x600672A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600672A nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._atlas;
        }
    }

    [Token(Token = "0x17000FEE")]
    public bool IsPopulated
    {
        [Token(Token = "0x600672B")]
        [Address(RVA = "0x20D4B10", Offset = "0x20D3510", VA = "0x1820D4B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600672B token=0x600672B RVA=0x20D4B10"); }
    }

    [Token(Token = "0x17000FEF")]
    public bool IsNvEnabled
    {
        [Token(Token = "0x600672C")]
        [Address(RVA = "0x20D4D00", Offset = "0x20D3700", VA = "0x1820D4D00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600672C token=0x600672C RVA=0x20D4D00"); }
    }

    [Token(Token = "0x600672D")]
    [Address(RVA = "0x20D4D40", Offset = "0x20D3740", VA = "0x1820D4D40")]
    public void SetBlindnessProtectionFactor(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600672D token=0x600672D RVA=0x20D4D40");
    }

    [Token(Token = "0x600672E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FlareSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600672E token=0x600672E RVA=0x6C2000");
    }
}
