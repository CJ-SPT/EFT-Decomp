// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x2001324")]
public class GPUInstancerCameraData
{
    [Token(Token = "0x40074CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Camera mainCamera;

    [Token(Token = "0x40074CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public SSAA mainCameraSSAA;

    [Token(Token = "0x40074D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public GPUInstancerHiZOcclusionGenerator hiZOcclusionGenerator;

    [Token(Token = "0x40074D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public float[] mvpMatrixFloats;

    [Token(Token = "0x40074D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public float[] mvpMatrix2Floats;

    [Token(Token = "0x40074D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Vector3 cameraPosition;

    [Token(Token = "0x40074D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public bool hasOcclusionGenerator;

    [Token(Token = "0x40074D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public float halfAngle;

    [Token(Token = "0x40074D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private readonly bool IsOptic__BackingField;

    [Token(Token = "0x40074D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Quaternion previousRotation;

    [Token(Token = "0x40074D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private float LastAngularFrustumOffset__BackingField;

    [Token(Token = "0x170012A8")]
    public bool IsOptic
    {
        [Token(Token = "0x6007C63")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007C63 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOptic__BackingField;
        }
    }

    [Token(Token = "0x170012A9")]
    public float LastAngularFrustumOffset
    {
        [Token(Token = "0x6007C64")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007C64 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastAngularFrustumOffset__BackingField;
        }
        [Token(Token = "0x6007C65")]
        [Address(RVA = "0xE7E6F0", Offset = "0xE7D0F0", VA = "0x180E7E6F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007C65 nativeRVA=0xE7E6F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastAngularFrustumOffset__BackingField = value;
        }
    }

    [Token(Token = "0x6007C66")]
    [Address(RVA = "0x2298740", Offset = "0x2297140", VA = "0x182298740")]
    public GPUInstancerCameraData([Optional] Camera mainCamera, bool _isOptic = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C66 token=0x6007C66 RVA=0x2298740");
    }

    [Token(Token = "0x6007C67")]
    [Address(RVA = "0x2298970", Offset = "0x2297370", VA = "0x182298970")]
    public void SetCamera(Camera mainCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C67 token=0x6007C67 RVA=0x2298970");
    }

    [Token(Token = "0x6007C68")]
    [Address(RVA = "0x2298B70", Offset = "0x2297570", VA = "0x182298B70")]
    public void CalculateCameraData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C68 token=0x6007C68 RVA=0x2298B70");
    }

    [Token(Token = "0x6007C69")]
    [Address(RVA = "0x2299430", Offset = "0x2297E30", VA = "0x182299430")]
    public void CalculateHalfAngle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C69 token=0x6007C69 RVA=0x2299430");
    }

    [Token(Token = "0x6007C6A")]
    [Address(RVA = "0x2299530", Offset = "0x2297F30", VA = "0x182299530")]
    public void CalculateAngularFrustumOffset(float frustumOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C6A token=0x6007C6A RVA=0x2299530");
    }
}
