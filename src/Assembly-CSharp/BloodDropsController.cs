// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D35")]
public class BloodDropsController
{
    [Token(Token = "0x4004E00")]
    [FieldOffset(Offset = "0x10")]
    private int _initialBloodDrops;

    [Token(Token = "0x4004E01")]
    [FieldOffset(Offset = "0x14")]
    private int _renderTextureDimension;

    [Token(Token = "0x4004E02")]
    private const int MaxDrops = 64;

    [Token(Token = "0x4004E03")]
    [FieldOffset(Offset = "0x18")]
    private Vector2 _dropLifetimeDistribution;

    [Token(Token = "0x4004E04")]
    [FieldOffset(Offset = "0x20")]
    private Queue<BloodDrop> _dropsToRender;

    [Token(Token = "0x4004E05")]
    [FieldOffset(Offset = "0x28")]
    private Queue<BloodDrop> _freeDrops;

    [Token(Token = "0x4004E06")]
    [FieldOffset(Offset = "0x30")]
    private readonly RenderTexture _dropsTex;

    [Token(Token = "0x4004E07")]
    [FieldOffset(Offset = "0x38")]
    public BloodDropPlacer DropPlacer;

    [Token(Token = "0x4004E08")]
    [FieldOffset(Offset = "0x40")]
    public Action<RenderTexture> OnImageRendered;

    [Token(Token = "0x4004E09")]
    [FieldOffset(Offset = "0x48")]
    private float _offGlassLifetimeMultiplier;

    [Token(Token = "0x4004E0A")]
    [FieldOffset(Offset = "0x4C")]
    private float _currentLifetimeMultiplier;

    [Token(Token = "0x17000D97")]
    public int InitialBloodDrops
    {
        [Token(Token = "0x6005A39")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        private get
        {
            // Reimplemented token=0x06005A39 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._initialBloodDrops;
        }
        [Token(Token = "0x6005A3A")]
        [Address(RVA = "0x1F52770", Offset = "0x1F51170", VA = "0x181F52770")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A3A token=0x6005A3A RVA=0x1F52770"); }
    }

    [Token(Token = "0x6005A3B")]
    [Address(RVA = "0x1F52780", Offset = "0x1F51180", VA = "0x181F52780")]
    public BloodDropsController(
        float aspect,
        int renderTextureDimension,
        Material dropMaterial,
        Vector2 dropLifetimeDistribution,
        float offGlassLifetimeMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A3B token=0x6005A3B RVA=0x1F52780");
    }

    [Token(Token = "0x6005A3C")]
    [Address(RVA = "0x1F52C60", Offset = "0x1F51660", VA = "0x181F52C60")]
    public void CaptureBloodShot(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A3C token=0x6005A3C RVA=0x1F52C60");
    }

    [Token(Token = "0x6005A3D")]
    [Address(RVA = "0x1F52E60", Offset = "0x1F51860", VA = "0x181F52E60")]
    public void CaptureBloodShotBleeding(Vector3 direction, bool isArterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A3D token=0x6005A3D RVA=0x1F52E60");
    }

    [Token(Token = "0x6005A3E")]
    [Address(RVA = "0x1F53090", Offset = "0x1F51A90", VA = "0x181F53090")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A3E token=0x6005A3E RVA=0x1F53090");
    }

    [Token(Token = "0x6005A3F")]
    [Address(RVA = "0x1F533F0", Offset = "0x1F51DF0", VA = "0x181F533F0")]
    public void ChangeGlassState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A3F token=0x6005A3F RVA=0x1F533F0");
    }

    [Token(Token = "0x6005A40")]
    [Address(RVA = "0x1F53420", Offset = "0x1F51E20", VA = "0x181F53420")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A40 token=0x6005A40 RVA=0x1F53420");
    }
}
