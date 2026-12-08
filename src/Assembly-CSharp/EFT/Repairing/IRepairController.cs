// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.Repairing;

[Token(Token = "0x200244D")]
public interface IRepairController
{
    [Token(Token = "0x17002118")]
    RepairController RepairController
    {
        [Token(Token = "0x600E52E")]
        get;
    }

    [Token(Token = "0x600E52F")]
    Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItemId);
}
