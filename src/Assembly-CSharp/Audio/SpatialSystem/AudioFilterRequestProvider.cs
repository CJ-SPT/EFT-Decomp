// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x200117F")]
public class AudioFilterRequestProvider : IDisposable, IAudioFilterRequestProvider, IManualUpdated
{
    [Token(Token = "0x4006B5E")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioFilterBlendController _blendController;

    [Token(Token = "0x4006B5F")]
    [FieldOffset(Offset = "0x18")]
    private FilterBandRequest _spatialRequest;

    [Token(Token = "0x4006B60")]
    [FieldOffset(Offset = "0x30")]
    private FilterBandRequest _occlusionRequest;

    [Token(Token = "0x600736C")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public AudioFilterRequestProvider(AudioFilterBlendController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600736C token=0x600736C RVA=0x700780");
    }

    [Token(Token = "0x600736D")]
    [Address(RVA = "0x21FE780", Offset = "0x21FD180", VA = "0x1821FE780", Slot = "10")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600736D token=0x600736D RVA=0x21FE780");
    }

    [Token(Token = "0x600736E")]
    [Address(RVA = "0x21FE7A0", Offset = "0x21FD1A0", VA = "0x1821FE7A0")]
    public void SetSpatialRequest(in FilterBandRequest request, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600736E token=0x600736E RVA=0x21FE7A0");
    }

    [Token(Token = "0x600736F")]
    [Address(RVA = "0x21FE860", Offset = "0x21FD260", VA = "0x1821FE860", Slot = "7")]
    public void ClearSpatialRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600736F token=0x600736F RVA=0x21FE860");
    }

    [Token(Token = "0x6007370")]
    [Address(RVA = "0x21FE8A0", Offset = "0x21FD2A0", VA = "0x1821FE8A0")]
    public void SetOcclusionRequest(in FilterBandRequest request, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007370 token=0x6007370 RVA=0x21FE8A0");
    }

    [Token(Token = "0x6007371")]
    [Address(RVA = "0x21FE960", Offset = "0x21FD360", VA = "0x1821FE960", Slot = "8")]
    public void ClearOcclusionRequest(bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007371 token=0x6007371 RVA=0x21FE960");
    }

    [Token(Token = "0x6007372")]
    [Address(RVA = "0x21FE9A0", Offset = "0x21FD3A0", VA = "0x1821FE9A0", Slot = "11")]
    public void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007372 token=0x6007372 RVA=0x21FE9A0");
    }

    [Token(Token = "0x6007373")]
    [Address(RVA = "0x21FE9C0", Offset = "0x21FD3C0", VA = "0x1821FE9C0", Slot = "9")]
    public void ClearAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007373 token=0x6007373 RVA=0x21FE9C0");
    }

    [Token(Token = "0x6007374")]
    [Address(RVA = "0x21FE9C0", Offset = "0x21FD3C0", VA = "0x1821FE9C0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007374 token=0x6007374 RVA=0x21FE9C0");
    }

    [Token(Token = "0x6007375")]
    [Address(RVA = "0x21FE7A0", Offset = "0x21FD1A0", VA = "0x1821FE7A0", Slot = "5")]
    private void Audio_002ESpatialSystem_002EIAudioFilterRequestProvider_002ESetSpatialRequest(
        in FilterBandRequest request,
        bool applyImmediately = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007375 token=0x6007375 RVA=0x21FE7A0");
    }

    [Token(Token = "0x6007376")]
    [Address(RVA = "0x21FE8A0", Offset = "0x21FD2A0", VA = "0x1821FE8A0", Slot = "6")]
    private void Audio_002ESpatialSystem_002EIAudioFilterRequestProvider_002ESetOcclusionRequest(
        in FilterBandRequest request,
        bool applyImmediately = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007376 token=0x6007376 RVA=0x21FE8A0");
    }
}
