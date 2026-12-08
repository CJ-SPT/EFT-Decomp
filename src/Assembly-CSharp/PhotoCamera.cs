// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000F0D")]
public class PhotoCamera : MonoBehaviour
{
    [Token(Token = "0x2000F0E")]
    public delegate void TextureRenderFinishedHandler(PhotoCamera sender);

    [Token(Token = "0x4005DBC")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x4005DBD")]
    [FieldOffset(Offset = "0x28")]
    private Camera _photoCamera;

    [Token(Token = "0x4005DBE")]
    [FieldOffset(Offset = "0x30")]
    private bool _shouldDrawMesh;

    [Token(Token = "0x4005DBF")]
    [FieldOffset(Offset = "0x31")]
    private bool _shouldReturnTexture;

    [Token(Token = "0x4005DC0")]
    [FieldOffset(Offset = "0x34")]
    private int _layer;

    [Token(Token = "0x4005DC1")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _offsetFromCamera;

    [Token(Token = "0x4005DC2")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private TextureRenderFinishedHandler m_OnTextureRenderFinished;

    [Token(Token = "0x4005DC3")]
    [FieldOffset(Offset = "0x50")]
    private Action<Texture> _callback;

    [Token(Token = "0x4005DC4")]
    [FieldOffset(Offset = "0x58")]
    private GameObject _objectToDraw;

    [Token(Token = "0x4005DC5")]
    [FieldOffset(Offset = "0x60")]
    private Matrix4x4 _matrix;

    [Token(Token = "0x4005DC6")]
    [FieldOffset(Offset = "0xA0")]
    private Light _light;

    [Token(Token = "0x1400011E")]
    public event TextureRenderFinishedHandler OnTextureRenderFinished
    {
        [Token(Token = "0x6006643")]
        [Address(RVA = "0x20BDD10", Offset = "0x20BC710", VA = "0x1820BDD10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006643 token=0x6006643 RVA=0x20BDD10"); }
        [Token(Token = "0x6006644")]
        [Address(RVA = "0x20BDE00", Offset = "0x20BC800", VA = "0x1820BDE00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006644 token=0x6006644 RVA=0x20BDE00"); }
    }

    [Token(Token = "0x6006645")]
    [Address(RVA = "0x20BDEF0", Offset = "0x20BC8F0", VA = "0x1820BDEF0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006645 token=0x6006645 RVA=0x20BDEF0");
    }

    [Token(Token = "0x6006646")]
    [Address(RVA = "0x20BE550", Offset = "0x20BCF50", VA = "0x1820BE550")]
    public void MakeTexture(GameObject gObject, Action<Texture> callback, int cameraOrthoSize, Vector2 renderTextureSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006646 token=0x6006646 RVA=0x20BE550");
    }

    [Token(Token = "0x6006647")]
    [Address(RVA = "0x20BE8C0", Offset = "0x20BD2C0", VA = "0x1820BE8C0")]
    private void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006647 token=0x6006647 RVA=0x20BE8C0");
    }

    [Token(Token = "0x6006648")]
    [Address(RVA = "0x20BE920", Offset = "0x20BD320", VA = "0x1820BE920")]
    private void DrawObjectRecursively(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006648 token=0x6006648 RVA=0x20BE920");
    }

    [Token(Token = "0x6006649")]
    [Address(RVA = "0x20BF580", Offset = "0x20BDF80", VA = "0x1820BF580")]
    private Mesh GetMeshFromSubmesh(int[] triangles, Mesh originalMesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006649 token=0x6006649 RVA=0x20BF580");
    }

    [Token(Token = "0x600664A")]
    [Address(RVA = "0x20BF7B0", Offset = "0x20BE1B0", VA = "0x1820BF7B0")]
    private void OnPostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600664A token=0x600664A RVA=0x20BF7B0");
    }

    [Token(Token = "0x600664B")]
    [Address(RVA = "0x20BF890", Offset = "0x20BE290", VA = "0x1820BF890")]
    public PhotoCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600664B token=0x600664B RVA=0x20BF890");
    }
}
