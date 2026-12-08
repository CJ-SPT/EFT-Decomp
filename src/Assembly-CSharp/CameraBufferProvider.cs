// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D6A")]
public class CameraBufferProvider
{
    [Token(Token = "0x4005044")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _cameraCopyColorBufferId;

    [Token(Token = "0x4005045")]
    [FieldOffset(Offset = "0x8")]
    private static CameraBufferProvider _instance;

    [Token(Token = "0x4005046")]
    private const string BUFFER_NAME = "CameraBufferProvider";

    [Token(Token = "0x4005047")]
    [FieldOffset(Offset = "0x10")]
    private readonly CommandBufferManager _commandBufferManager;

    [Token(Token = "0x17000DE5")]
    public static CameraBufferProvider Instance
    {
        [Token(Token = "0x6005C0E")]
        [Address(RVA = "0x1F86F60", Offset = "0x1F85960", VA = "0x181F86F60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C0E token=0x6005C0E RVA=0x1F86F60"); }
    }

    [Token(Token = "0x6005C0F")]
    [Address(RVA = "0x1F871E0", Offset = "0x1F85BE0", VA = "0x181F871E0")]
    public CameraBufferProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C0F token=0x6005C0F RVA=0x1F871E0");
    }

    [Token(Token = "0x6005C10")]
    [Address(RVA = "0x1F87340", Offset = "0x1F85D40", VA = "0x181F87340")]
    public bool TryGetBuffer(Camera targetCamera, Camera currentCamera, out CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C10 token=0x6005C10 RVA=0x1F87340");
    }

    [Token(Token = "0x6005C11")]
    [Address(RVA = "0x1F87400", Offset = "0x1F85E00", VA = "0x181F87400")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C11 token=0x6005C11 RVA=0x1F87400");
    }

    [Token(Token = "0x6005C12")]
    [Address(RVA = "0x1F87420", Offset = "0x1F85E20", VA = "0x181F87420")]
    private bool CanBeRendered(Camera targetCamera, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C12 token=0x6005C12 RVA=0x1F87420");
    }

    [Token(Token = "0x6005C13")]
    [Address(RVA = "0x1F876E0", Offset = "0x1F860E0", VA = "0x181F876E0")]
    private bool Render(Camera camera, out CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C13 token=0x6005C13 RVA=0x1F876E0");
    }

    [Token(Token = "0x6005C14")]
    [Address(RVA = "0x1F87AD0", Offset = "0x1F864D0", VA = "0x181F87AD0")]
    static CameraBufferProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C14 token=0x6005C14 RVA=0x1F87AD0");
    }
}
