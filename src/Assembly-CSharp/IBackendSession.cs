// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT;
using EFT.Customization;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x200072F")]
public interface IBackendSession
{
    [Token(Token = "0x170008CC")]
    bool Destroyed
    {
        [Token(Token = "0x60034BE")]
        get;
    }

    [Token(Token = "0x60034BF")]
    Task<ItemTemplates> GetTemplates(ItemTemplates returnInCaseOfCache);

    [Token(Token = "0x60034C0")]
    void AddNotificationToHandle(string notificationType, Action<string> action);

    [Token(Token = "0x60034C1")]
    Task<Dictionary<MongoID, BaseCustomizationItem>> GetAllCustomizations(
        [Optional] Dictionary<MongoID, BaseCustomizationItem> returnInCaseOfCache
    );
}
