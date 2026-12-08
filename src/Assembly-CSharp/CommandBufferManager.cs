// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000F07")]
public sealed class CommandBufferManager
{
    [Token(Token = "0x4005DAC")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Camera, int> _versions;

    [Token(Token = "0x4005DAD")]
    [FieldOffset(Offset = "0x18")]
    public readonly Dictionary<Camera, CommandBuffer> Cameras;

    [Token(Token = "0x4005DAE")]
    [FieldOffset(Offset = "0x20")]
    public readonly string BufferName;

    [Token(Token = "0x4005DAF")]
    [FieldOffset(Offset = "0x28")]
    public readonly CameraEvent CameraEvent;

    [Token(Token = "0x600662E")]
    [Address(RVA = "0x20BB250", Offset = "0x20B9C50", VA = "0x1820BB250")]
    public CommandBufferManager(string bufferName, CameraEvent cameraEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600662E token=0x600662E RVA=0x20BB250");
    }

    [Token(Token = "0x600662F")]
    [Address(RVA = "0x20BB420", Offset = "0x20B9E20", VA = "0x1820BB420")]
    public CommandBuffer TryGetOrCreate(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600662F token=0x600662F RVA=0x20BB420");
    }

    [Token(Token = "0x6006630")]
    [Address(RVA = "0x20BB5B0", Offset = "0x20B9FB0", VA = "0x1820BB5B0")]
    public bool UpdateVersion(Camera camera, int version, out CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006630 token=0x6006630 RVA=0x20BB5B0");
    }

    [Token(Token = "0x6006631")]
    [Address(RVA = "0x20BB720", Offset = "0x20BA120", VA = "0x1820BB720")]
    public bool TryGetOrCreate(out CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006631 token=0x6006631 RVA=0x20BB720");
    }

    [Token(Token = "0x6006632")]
    [Address(RVA = "0x20BB7B0", Offset = "0x20BA1B0", VA = "0x1820BB7B0")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006632 token=0x6006632 RVA=0x20BB7B0");
    }

    [Token(Token = "0x6006633")]
    [Address(RVA = "0x20BBBF0", Offset = "0x20BA5F0", VA = "0x1820BBBF0")]
    public static CommandBuffer FindOrCreate(Camera camera, CameraEvent cameraEvent, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006633 token=0x6006633 RVA=0x20BBBF0");
    }

    [Token(Token = "0x6006634")]
    [Address(RVA = "0x20BBD70", Offset = "0x20BA770", VA = "0x1820BBD70")]
    private static CommandBuffer Find(Camera camera, CameraEvent cameraEvent, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006634 token=0x6006634 RVA=0x20BBD70");
    }
}
