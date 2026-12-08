// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BD1")]
public class PreviewMaterialSetter : MonoBehaviour
{
    [Token(Token = "0x40046E1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Color _availableColor;

    [Token(Token = "0x40046E2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _availableReflectionColor;

    [Token(Token = "0x40046E3")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Color _unvailableColor;

    [Token(Token = "0x40046E4")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Color _unvailableReflectionColor;

    [Token(Token = "0x40046E5")]
    [FieldOffset(Offset = "0x60")]
    private Dictionary<MeshRenderer, Material[]> _renderers;

    [Token(Token = "0x40046E6")]
    [FieldOffset(Offset = "0x68")]
    private Material _previewMaterial;

    [Token(Token = "0x40046E7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _color;

    [Token(Token = "0x40046E8")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _reflectColor;

    [Token(Token = "0x60053E6")]
    [Address(RVA = "0x1EC1440", Offset = "0x1EBFE40", VA = "0x181EC1440")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053E6 token=0x60053E6 RVA=0x1EC1440");
    }

    [Token(Token = "0x60053E7")]
    [Address(RVA = "0x1EC1790", Offset = "0x1EC0190", VA = "0x181EC1790")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053E7 token=0x60053E7 RVA=0x1EC1790");
    }

    [Token(Token = "0x60053E8")]
    [Address(RVA = "0x1EC1960", Offset = "0x1EC0360", VA = "0x181EC1960")]
    public void SetAvailable(bool isAvailable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053E8 token=0x60053E8 RVA=0x1EC1960");
    }

    [Token(Token = "0x60053E9")]
    [Address(RVA = "0x1EC1BA0", Offset = "0x1EC05A0", VA = "0x181EC1BA0")]
    private void InitRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053E9 token=0x60053E9 RVA=0x1EC1BA0");
    }

    [Token(Token = "0x60053EA")]
    [Address(RVA = "0x1EC1D20", Offset = "0x1EC0720", VA = "0x181EC1D20")]
    private Material[] GetSavedMaterials(MeshRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053EA token=0x60053EA RVA=0x1EC1D20");
    }

    [Token(Token = "0x60053EB")]
    [Address(RVA = "0x1EC1F80", Offset = "0x1EC0980", VA = "0x181EC1F80")]
    private void CreatePreviewMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053EB token=0x60053EB RVA=0x1EC1F80");
    }

    [Token(Token = "0x60053EC")]
    [Address(RVA = "0x1EC2180", Offset = "0x1EC0B80", VA = "0x181EC2180")]
    private void SetPreviewMaterials(MeshRenderer renderer, Material[] savedMaterials)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053EC token=0x60053EC RVA=0x1EC2180");
    }

    [Token(Token = "0x60053ED")]
    [Address(RVA = "0x1EC2370", Offset = "0x1EC0D70", VA = "0x181EC2370")]
    public PreviewMaterialSetter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053ED token=0x60053ED RVA=0x1EC2370");
    }

    [Token(Token = "0x60053EE")]
    [Address(RVA = "0x1EC23F0", Offset = "0x1EC0DF0", VA = "0x181EC23F0")]
    static PreviewMaterialSetter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053EE token=0x60053EE RVA=0x1EC23F0");
    }
}
