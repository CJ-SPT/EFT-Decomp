// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BloodOnScreenStructure;

[Token(Token = "0x20000CA")]
public class BloodDropsController
{
    [Token(Token = "0x4000623")]
    [FieldOffset(Offset = "0x10")]
    private int _initialBloodDrops;

    [Token(Token = "0x4000624")]
    [FieldOffset(Offset = "0x14")]
    private int _renderTextureDimension;

    [Token(Token = "0x4000625")]
    private const int MaxDrops = 64;

    [Token(Token = "0x4000626")]
    [FieldOffset(Offset = "0x18")]
    private Vector2 _dropLifetimeDistribution;

    [Token(Token = "0x4000627")]
    [FieldOffset(Offset = "0x20")]
    private Queue<BloodDrop> _dropsToRender;

    [Token(Token = "0x4000628")]
    [FieldOffset(Offset = "0x28")]
    private Queue<BloodDrop> _freeDrops;

    [Token(Token = "0x4000629")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _dropsTex;

    [Token(Token = "0x400062A")]
    [FieldOffset(Offset = "0x38")]
    public BloodDropPlacer DropPlacer;

    [Token(Token = "0x400062B")]
    [FieldOffset(Offset = "0x40")]
    public Action<RenderTexture> OnImageRendered;

    [Token(Token = "0x400062C")]
    [FieldOffset(Offset = "0x48")]
    private float _offGlassLifetimeMultiplier;

    [Token(Token = "0x400062D")]
    [FieldOffset(Offset = "0x4C")]
    private float _currentLifetimeMultiplier;

    [Token(Token = "0x17000253")]
    public int InitialBloodDrops
    {
        [Token(Token = "0x6000563")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        private get
        {
            // Reimplemented token=0x06000563 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._initialBloodDrops;
        }
        [Token(Token = "0x6000564")]
        [Address(RVA = "0x1F52770", Offset = "0x1F51170", VA = "0x181F52770")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000564 token=0x6000564 RVA=0x1F52770"); }
    }

    [Token(Token = "0x6000565")]
    [Address(RVA = "0x4AAAC80", Offset = "0x4AA9680", VA = "0x184AAAC80")]
    public BloodDropsController(
        float aspect,
        int renderTextureDimension,
        Material dropMaterial,
        Vector2 dropLifetimeDistribution,
        float offGlassLifetimeMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000565 token=0x6000565 RVA=0x4AAAC80");
    }

    [Token(Token = "0x6000566")]
    [Address(RVA = "0x4AAB160", Offset = "0x4AA9B60", VA = "0x184AAB160")]
    public void CaptureBloodShot(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000566 token=0x6000566 RVA=0x4AAB160");
    }

    [Token(Token = "0x6000567")]
    [Address(RVA = "0x4AAB360", Offset = "0x4AA9D60", VA = "0x184AAB360")]
    public void CaptureBloodShotBleeding(Vector3 direction, bool isArterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000567 token=0x6000567 RVA=0x4AAB360");
    }

    [Token(Token = "0x6000568")]
    [Address(RVA = "0x4AAB590", Offset = "0x4AA9F90", VA = "0x184AAB590")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000568 token=0x6000568 RVA=0x4AAB590");
    }

    [Token(Token = "0x6000569")]
    [Address(RVA = "0x1F533F0", Offset = "0x1F51DF0", VA = "0x181F533F0")]
    public void ChangeGlassState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000569 token=0x6000569 RVA=0x1F533F0");
    }

    [Token(Token = "0x600056A")]
    [Address(RVA = "0x4AAB8F0", Offset = "0x4AAA2F0", VA = "0x184AAB8F0")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056A token=0x600056A RVA=0x4AAB8F0");
    }
}
