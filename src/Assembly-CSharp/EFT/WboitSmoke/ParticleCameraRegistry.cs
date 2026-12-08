// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002211")]
internal sealed class ParticleCameraRegistry : IDisposable
{
    [Token(Token = "0x400C3CD")]
    [MetadataOffset(Offset = "0x10D8E0")]
    private const CameraEvent INJECTION_EVENT = default(CameraEvent);

    [Token(Token = "0x400C3CE")]
    [FieldOffset(Offset = "0x10")]
    private readonly ParticleCameraContext _fpsContext;

    [Token(Token = "0x400C3CF")]
    [FieldOffset(Offset = "0x18")]
    private readonly ParticleCameraContext _opticContext;

    [Token(Token = "0x400C3D0")]
    [FieldOffset(Offset = "0x20")]
    private bool _opticEventsSubscribed;

    [Token(Token = "0x400C3D1")]
    [FieldOffset(Offset = "0x21")]
    private bool _isDisposed;

    [Token(Token = "0x17001F3E")]
    public ParticleCameraContext FpsContext
    {
        [Token(Token = "0x600DB46")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600DB46 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fpsContext;
        }
    }

    [Token(Token = "0x17001F3F")]
    public ParticleCameraContext OpticContext
    {
        [Token(Token = "0x600DB47")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DB47 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticContext;
        }
    }

    [Token(Token = "0x17001F40")]
    public bool HasAnyCamera
    {
        [Token(Token = "0x600DB48")]
        [Address(RVA = "0xBE5CC0", Offset = "0xBE46C0", VA = "0x180BE5CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB48 token=0x600DB48 RVA=0xBE5CC0"); }
    }

    [Token(Token = "0x600DB49")]
    [Address(RVA = "0xBE5E60", Offset = "0xBE4860", VA = "0x180BE5E60")]
    public ParticleCameraRegistry(IndirectParticlesProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB49 token=0x600DB49 RVA=0xBE5E60");
    }

    [Token(Token = "0x600DB4A")]
    [Address(RVA = "0xBE5FF0", Offset = "0xBE49F0", VA = "0x180BE5FF0")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB4A token=0x600DB4A RVA=0xBE5FF0");
    }

    [Token(Token = "0x600DB4B")]
    [Address(RVA = "0xBE60B0", Offset = "0xBE4AB0", VA = "0x180BE60B0")]
    public ParticleCameraContext Resolve(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB4B token=0x600DB4B RVA=0xBE60B0");
    }

    [Token(Token = "0x600DB4C")]
    [Address(RVA = "0xBE6310", Offset = "0xBE4D10", VA = "0x180BE6310")]
    public Camera GetReferenceCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB4C token=0x600DB4C RVA=0xBE6310");
    }

    [Token(Token = "0x600DB4D")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    public SSAA GetSsaa(ParticleCameraContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB4D token=0x600DB4D RVA=0x6C36F0");
    }

    [Token(Token = "0x600DB4E")]
    [Address(RVA = "0xBE6410", Offset = "0xBE4E10", VA = "0x180BE6410")]
    public void UploadParticleRange(List<GpuParticle> particles, int startIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB4E token=0x600DB4E RVA=0xBE6410");
    }

    [Token(Token = "0x600DB4F")]
    [Address(RVA = "0xBE6490", Offset = "0xBE4E90", VA = "0x180BE6490")]
    public void SetParticleCount(int particleCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB4F token=0x600DB4F RVA=0xBE6490");
    }

    [Token(Token = "0x600DB50")]
    [Address(RVA = "0xBE64F0", Offset = "0xBE4EF0", VA = "0x180BE64F0")]
    public void ClearCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB50 token=0x600DB50 RVA=0xBE64F0");
    }

    [Token(Token = "0x600DB51")]
    [Address(RVA = "0xBE6530", Offset = "0xBE4F30", VA = "0x180BE6530", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB51 token=0x600DB51 RVA=0xBE6530");
    }

    [Token(Token = "0x600DB52")]
    [Address(RVA = "0xBE6580", Offset = "0xBE4F80", VA = "0x180BE6580")]
    private static Camera GetFpsCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB52 token=0x600DB52 RVA=0xBE6580");
    }

    [Token(Token = "0x600DB53")]
    [Address(RVA = "0xBE65E0", Offset = "0xBE4FE0", VA = "0x180BE65E0")]
    private static Camera GetOpticCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB53 token=0x600DB53 RVA=0xBE65E0");
    }

    [Token(Token = "0x600DB54")]
    [Address(RVA = "0xBE6680", Offset = "0xBE5080", VA = "0x180BE6680")]
    private void SubscribeOpticEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB54 token=0x600DB54 RVA=0xBE6680");
    }

    [Token(Token = "0x600DB55")]
    [Address(RVA = "0xBE6830", Offset = "0xBE5230", VA = "0x180BE6830")]
    private void UnsubscribeOpticEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB55 token=0x600DB55 RVA=0xBE6830");
    }

    [Token(Token = "0x600DB56")]
    [Address(RVA = "0xBE69E0", Offset = "0xBE53E0", VA = "0x180BE69E0")]
    private void OnOpticEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB56 token=0x600DB56 RVA=0xBE69E0");
    }

    [Token(Token = "0x600DB57")]
    [Address(RVA = "0xBE6A10", Offset = "0xBE5410", VA = "0x180BE6A10")]
    private void OnOpticDisabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB57 token=0x600DB57 RVA=0xBE6A10");
    }
}
