// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000F0F")]
public class PhotoManager
{
    [Token(Token = "0x2000F10")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4005DCB")]
        [FieldOffset(Offset = "0x0")]
        public static PhotoCamera.TextureRenderFinishedHandler _003C0_003E__OnFinished;
    }

    [Token(Token = "0x4005DC7")]
    [FieldOffset(Offset = "0x0")]
    public static int MaxPoolSize;

    [Token(Token = "0x4005DC8")]
    [FieldOffset(Offset = "0x4")]
    public static Vector3 CameraPosition;

    [Token(Token = "0x4005DC9")]
    [FieldOffset(Offset = "0x10")]
    private static Queue<PhotoCamera> _photoCameraPool;

    [Token(Token = "0x4005DCA")]
    [FieldOffset(Offset = "0x18")]
    private static int _callerId;

    [Token(Token = "0x6006650")]
    [Address(RVA = "0x20BF8F0", Offset = "0x20BE2F0", VA = "0x1820BF8F0")]
    public static void MakeTexture(GameObject gObject, Action<Texture> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006650 token=0x6006650 RVA=0x20BF8F0");
    }

    [Token(Token = "0x6006651")]
    [Address(RVA = "0x20BFEC0", Offset = "0x20BE8C0", VA = "0x1820BFEC0")]
    private static void OnFinished(PhotoCamera sender)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006651 token=0x6006651 RVA=0x20BFEC0");
    }

    [Token(Token = "0x6006652")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PhotoManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006652 token=0x6006652 RVA=0x6C2000");
    }

    [Token(Token = "0x6006653")]
    [Address(RVA = "0x20BFF50", Offset = "0x20BE950", VA = "0x1820BFF50")]
    static PhotoManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006653 token=0x6006653 RVA=0x20BFF50");
    }
}
