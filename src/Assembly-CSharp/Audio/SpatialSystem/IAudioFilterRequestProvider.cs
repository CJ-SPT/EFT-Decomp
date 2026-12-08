// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001183")]
public interface IAudioFilterRequestProvider : IManualUpdated
{
    [Token(Token = "0x60073B5")]
    void SetSpatialRequest(in FilterBandRequest request, bool applyImmediately = false);

    [Token(Token = "0x60073B6")]
    void SetOcclusionRequest(in FilterBandRequest request, bool applyImmediately = false);

    [Token(Token = "0x60073B7")]
    void ClearSpatialRequest();

    [Token(Token = "0x60073B8")]
    void ClearOcclusionRequest(bool applyImmediately = false);

    [Token(Token = "0x60073B9")]
    void ClearAll();
}
