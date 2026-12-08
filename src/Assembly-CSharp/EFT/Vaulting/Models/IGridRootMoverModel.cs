// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A5")]
public interface IGridRootMoverModel
{
    [Token(Token = "0x1700264F")]
    float AbsoluteForwardVelocity
    {
        [Token(Token = "0x600FF67")]
        get;
    }

    [Token(Token = "0x600FF68")]
    void RecalculateGridOffset(GridRootMoverTransferModel data);
}
