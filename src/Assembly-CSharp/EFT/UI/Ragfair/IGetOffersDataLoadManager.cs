// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2003FF5")]
public interface IGetOffersDataLoadManager
{
    [Token(Token = "0x17003CE5")]
    string HandbookId
    {
        [Token(Token = "0x60185F2")]
        get;
    }

    [Token(Token = "0x60185F3")]
    Task<Result<OffersData>> GetOffers(RagFair ragfair, bool updateCategories);
}
