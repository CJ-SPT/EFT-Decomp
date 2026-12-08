// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Token(Token = "0x2000F43")]
public class FlareManager
{
    [Token(Token = "0x4005F23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static FlareManager _instance;

    [Token(Token = "0x4005F24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private LightStorage _lightStorage;

    [Token(Token = "0x4005F25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private FlareRenderer _flareRenderer;

    [Token(Token = "0x4005F26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private FlareSettings _lastSettings;

    [Token(Token = "0x4005F27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x4005F28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private bool IsRenderingEnabled__BackingField;

    [Token(Token = "0x17000FF3")]
    public static FlareManager Instance
    {
        [Token(Token = "0x6006734")]
        [Address(RVA = "0x20D4E70", Offset = "0x20D3870", VA = "0x1820D4E70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006734 token=0x6006734 RVA=0x20D4E70"); }
    }

    [Token(Token = "0x17000FF4")]
    public bool IsInitialized
    {
        [Token(Token = "0x6006735")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006735 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x6006736")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006736 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x17000FF5")]
    public bool IsRenderingEnabled
    {
        [Token(Token = "0x6006737")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006737 nativeRVA=0xD45950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRenderingEnabled__BackingField;
        }
        [Token(Token = "0x6006738")]
        [Address(RVA = "0xD45960", Offset = "0xD44360", VA = "0x180D45960")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006738 nativeRVA=0xD45960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsRenderingEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000FF6")]
    public IFlareRenderer FlareRenderer
    {
        [Token(Token = "0x6006739")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006739 token=0x6006739 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000FF7")]
    public ILightStorage LightStorage
    {
        [Token(Token = "0x600673A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600673A token=0x600673A RVA=0x747140"); }
    }

    [Token(Token = "0x600673B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private FlareManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600673B token=0x600673B RVA=0x6C2000");
    }

    [Token(Token = "0x600673C")]
    [Address(RVA = "0x20D4F20", Offset = "0x20D3920", VA = "0x1820D4F20")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600673C token=0x600673C RVA=0x20D4F20");
    }

    [Token(Token = "0x600673D")]
    [Address(RVA = "0x20D4FD0", Offset = "0x20D39D0", VA = "0x1820D4FD0")]
    public void SetupRenderer(FlareSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600673D token=0x600673D RVA=0x20D4FD0");
    }

    [Token(Token = "0x600673E")]
    [Address(RVA = "0x20D5660", Offset = "0x20D4060", VA = "0x1820D5660")]
    public void ReregisterRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600673E token=0x600673E RVA=0x20D5660");
    }

    [Token(Token = "0x600673F")]
    [Address(RVA = "0x20D56D0", Offset = "0x20D40D0", VA = "0x1820D56D0")]
    public void ReregisterCameras(Camera mainCamera, [Optional] Camera opticCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600673F token=0x600673F RVA=0x20D56D0");
    }

    [Token(Token = "0x6006740")]
    [Address(RVA = "0x20D58F0", Offset = "0x20D42F0", VA = "0x1820D58F0")]
    public void Reregister(FlareSettings settings, Camera mainCamera, [Optional] Camera opticCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006740 token=0x6006740 RVA=0x20D58F0");
    }

    [Token(Token = "0x6006741")]
    [Address(RVA = "0x20D5A50", Offset = "0x20D4450", VA = "0x1820D5A50")]
    public void SyncLightsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006741 token=0x6006741 RVA=0x20D5A50");
    }

    [Token(Token = "0x6006742")]
    [Address(RVA = "0x20D5D80", Offset = "0x20D4780", VA = "0x1820D5D80")]
    private void CompleteRenderingIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006742 token=0x6006742 RVA=0x20D5D80");
    }

    [Token(Token = "0x6006743")]
    [Address(RVA = "0x20D5DA0", Offset = "0x20D47A0", VA = "0x1820D5DA0")]
    public void DisposeRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006743 token=0x6006743 RVA=0x20D5DA0");
    }

    [Token(Token = "0x6006744")]
    [Address(RVA = "0x20D5E20", Offset = "0x20D4820", VA = "0x1820D5E20")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006744 token=0x6006744 RVA=0x20D5E20");
    }

    [Token(Token = "0x6006745")]
    [Address(RVA = "0x20D5FD0", Offset = "0x20D49D0", VA = "0x1820D5FD0")]
    public void AddLight(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006745 token=0x6006745 RVA=0x20D5FD0");
    }

    [Token(Token = "0x6006746")]
    [Address(RVA = "0x20D62B0", Offset = "0x20D4CB0", VA = "0x1820D62B0")]
    public void RemoveLight(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006746 token=0x6006746 RVA=0x20D62B0");
    }

    [Token(Token = "0x6006747")]
    [Address(RVA = "0x20D6440", Offset = "0x20D4E40", VA = "0x1820D6440")]
    public ref FlareLightData AccessLightData(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006747 token=0x6006747 RVA=0x20D6440");
    }

    [Token(Token = "0x6006748")]
    [Address(RVA = "0x20D6460", Offset = "0x20D4E60", VA = "0x1820D6460")]
    public void AddCamera(CameraRenderer camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006748 token=0x6006748 RVA=0x20D6460");
    }

    [Token(Token = "0x6006749")]
    [Address(RVA = "0x20D64E0", Offset = "0x20D4EE0", VA = "0x1820D64E0")]
    public void RemoveCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006749 token=0x6006749 RVA=0x20D64E0");
    }

    [Token(Token = "0x600674A")]
    [Address(RVA = "0x20D6650", Offset = "0x20D5050", VA = "0x1820D6650")]
    public void StartRendering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600674A token=0x600674A RVA=0x20D6650");
    }

    [Token(Token = "0x600674B")]
    [Address(RVA = "0x20D6670", Offset = "0x20D5070", VA = "0x1820D6670")]
    public void CompleteRendering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600674B token=0x600674B RVA=0x20D6670");
    }

    [Token(Token = "0x600674C")]
    [Address(RVA = "0x20D6690", Offset = "0x20D5090", VA = "0x1820D6690")]
    public void RenderInstantBatches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600674C token=0x600674C RVA=0x20D6690");
    }

    [Token(Token = "0x600674D")]
    [Address(RVA = "0x20D66B0", Offset = "0x20D50B0", VA = "0x1820D66B0")]
    [Conditional("DEBUG")]
    public void RenderNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600674D token=0x600674D RVA=0x20D66B0");
    }
}
