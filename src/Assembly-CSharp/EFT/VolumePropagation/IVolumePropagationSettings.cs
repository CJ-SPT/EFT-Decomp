// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002773")]
public interface IVolumePropagationSettings
{
    [Token(Token = "0x170023D7")]
    float MaxRadius
    {
        [Token(Token = "0x600F6B3")]
        get;
    }

    [Token(Token = "0x170023D8")]
    float UnitSize
    {
        [Token(Token = "0x600F6B4")]
        get;
    }

    [Token(Token = "0x170023D9")]
    float Lifetime
    {
        [Token(Token = "0x600F6B5")]
        get;
    }

    [Token(Token = "0x170023DA")]
    float GrowTime
    {
        [Token(Token = "0x600F6B6")]
        get;
    }

    [Token(Token = "0x170023DB")]
    float CollisionEventInterval
    {
        [Token(Token = "0x600F6B7")]
        get;
    }

    [Token(Token = "0x170023DC")]
    bool HorizontalSpreadEnabled
    {
        [Token(Token = "0x600F6B8")]
        get;
    }

    [Token(Token = "0x170023DD")]
    float HorizontalSpreadWeightThreshold
    {
        [Token(Token = "0x600F6B9")]
        get;
    }

    [Token(Token = "0x170023DE")]
    bool DownPriority
    {
        [Token(Token = "0x600F6BA")]
        get;
    }

    [Token(Token = "0x170023DF")]
    int VoxelRenderPercentage
    {
        [Token(Token = "0x600F6BB")]
        get;
    }
}
