// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI.Map;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B18")]
public sealed class PocketMapTile : MonoBehaviour
{
    [Token(Token = "0x4013116")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RawImage _image;

    [Token(Token = "0x4013117")]
    [FieldOffset(Offset = "0x28")]
    private List<int> _tileScaleVariants;

    [Token(Token = "0x4013118")]
    [FieldOffset(Offset = "0x30")]
    private List<float> _scales;

    [Token(Token = "0x4013119")]
    [FieldOffset(Offset = "0x38")]
    private int _currentTileScaleVariant;

    [Token(Token = "0x401311A")]
    [FieldOffset(Offset = "0x3C")]
    private int _tileX;

    [Token(Token = "0x401311B")]
    [FieldOffset(Offset = "0x40")]
    private int _tileY;

    [Token(Token = "0x401311C")]
    [FieldOffset(Offset = "0x44")]
    private Rect _screenRect;

    [Token(Token = "0x401311D")]
    [FieldOffset(Offset = "0x58")]
    private IPocketMapBundleLoader _bundleLoader;

    [Token(Token = "0x601681C")]
    [Address(RVA = "0x1672350", Offset = "0x1670D50", VA = "0x181672350")]
    public void Init(List<int> tileScaleVariants, Vector2 size, string objName, int x, int y, IPocketMapBundleLoader bundleLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601681C token=0x601681C RVA=0x1672350");
    }

    [Token(Token = "0x601681D")]
    [Address(RVA = "0x1672A50", Offset = "0x1671450", VA = "0x181672A50")]
    private void LoadImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601681D token=0x601681D RVA=0x1672A50");
    }

    [Token(Token = "0x601681E")]
    [Address(RVA = "0x1672B90", Offset = "0x1671590", VA = "0x181672B90")]
    public void UnloadImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601681E token=0x601681E RVA=0x1672B90");
    }

    [Token(Token = "0x601681F")]
    [Address(RVA = "0x1672BF0", Offset = "0x16715F0", VA = "0x181672BF0")]
    private void BundleLoaded(PocketMapConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601681F token=0x601681F RVA=0x1672BF0");
    }

    [Token(Token = "0x6016820")]
    [Address(RVA = "0x1672F30", Offset = "0x1671930", VA = "0x181672F30")]
    private int GetCurrentVariant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016820 token=0x6016820 RVA=0x1672F30");
    }

    [Token(Token = "0x6016821")]
    [Address(RVA = "0x1673170", Offset = "0x1671B70", VA = "0x181673170")]
    public void CheckForUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016821 token=0x6016821 RVA=0x1673170");
    }

    [Token(Token = "0x6016822")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
    public RawImage GetImage()
    {
        // Reimplemented token=0x06016822 nativeRVA=0x710A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._image;
    }

    [Token(Token = "0x6016823")]
    [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
    public int GetCurrentTileScaleVariant()
    {
        // Reimplemented token=0x06016823 nativeRVA=0x871A70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentTileScaleVariant;
    }

    [Token(Token = "0x6016824")]
    [Address(RVA = "0x16735F0", Offset = "0x1671FF0", VA = "0x1816735F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016824 token=0x6016824 RVA=0x16735F0");
    }

    [Token(Token = "0x6016825")]
    [Address(RVA = "0x16736A0", Offset = "0x16720A0", VA = "0x1816736A0")]
    public PocketMapTile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016825 token=0x6016825 RVA=0x16736A0");
    }
}
