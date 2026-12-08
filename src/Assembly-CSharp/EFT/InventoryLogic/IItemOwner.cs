// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FBA")]
public interface IItemOwner : IContainer, IItemContainer
{
    [Token(Token = "0x17002EF7")]
    Item RootItem
    {
        [Token(Token = "0x60123D0")]
        get;
    }

    [Token(Token = "0x17002EF8")]
    bool InboundTransfer
    {
        [Token(Token = "0x60123D1")]
        get;
    }

    [Token(Token = "0x17002EF9")]
    bool Locked
    {
        [Token(Token = "0x60123D2")]
        get;
        [Token(Token = "0x60123D3")]
        set;
    }

    [Token(Token = "0x17002EFA")]
    string ContainerName
    {
        [Token(Token = "0x60123D4")]
        get;
    }

    [Token(Token = "0x17002EFB")]
    EOwnerType OwnerType
    {
        [Token(Token = "0x60123D5")]
        get;
    }

    [Token(Token = "0x17002EFC")]
    ISearchController SearchController
    {
        [Token(Token = "0x60123D6")]
        get;
    }

    [Token(Token = "0x140003A4")]
    event Action<AddItemEventArgs> AddItemEvent;

    [Token(Token = "0x140003A5")]
    event Action<RemoveItemEventArgs> RemoveItemEvent;

    [Token(Token = "0x140003A6")]
    event Action<ExamineItemEventArgs> PlayerExamineEvent;

    [Token(Token = "0x140003A7")]
    event Action<CreateMapMarkerEventArgs> CreateMapMarkerEvent;

    [Token(Token = "0x140003A8")]
    event Action<EditMapMarkerEventArgs> EditMapMarkerEvent;

    [Token(Token = "0x140003A9")]
    event Action<DeleteMapMarkerEventArgs> DeleteMapMarkerEvent;

    [Token(Token = "0x140003AA")]
    event Action<RefreshItemEventArgs> RefreshItemEvent;

    [Token(Token = "0x140003AB")]
    event Action<ItemEventArgs> ActiveEventsChanged;

    [Token(Token = "0x60123D7")]
    void InProcess(Item item, ItemAddress to, bool succeed, IInventoryOperation operation, Callback callback);

    [Token(Token = "0x60123D8")]
    void OutProcess(Item item, ItemAddress from, ItemAddress to, IInventoryOperation operation, Callback callback);

    [Token(Token = "0x60123D9")]
    void RaiseAddEvent(AddItemEventArgs args);

    [Token(Token = "0x60123DA")]
    void RaiseRemoveEvent(RemoveItemEventArgs args);

    [Token(Token = "0x60123DB")]
    void RaiseExamineEvent(ExamineItemEventArgs args);

    [Token(Token = "0x60123DC")]
    void RaiseLoadMagazineEvent(LoadMagazineEventArgs args);

    [Token(Token = "0x60123DD")]
    void RaiseUnloadMagazineEvent(UnloadMagazineEventArgs args);

    [Token(Token = "0x60123DE")]
    void RaiseInventoryCheckMagazine(Magazine item, float time, bool status);

    [Token(Token = "0x60123DF")]
    void RaiseEvent(RefreshItemEventArgs args);

    [Token(Token = "0x60123E0")]
    void RaiseEvent(DrainItemEventArgs args);

    [Token(Token = "0x60123E1")]
    void RaiseBindItemEvent(BindItemEventArgs args);

    [Token(Token = "0x60123E2")]
    void RaiseUnbindItemEvent(UnbindItemEventArgs args);

    [Token(Token = "0x60123E3")]
    void RaiseCreateMapMarkerEvent(CreateMapMarkerEventArgs args);

    [Token(Token = "0x60123E4")]
    void RaiseEditMapMarkerEvent(EditMapMarkerEventArgs args);

    [Token(Token = "0x60123E5")]
    void RaiseDeleteMapMarkerEvent(DeleteMapMarkerEventArgs args);

    [Token(Token = "0x60123E6")]
    void RaiseTraderServicePurchaseEvent(ETraderServiceType serviceType, string subServiceId);

    [Token(Token = "0x60123E7")]
    void RegisterView(IItemRelatedView view);

    [Token(Token = "0x60123E8")]
    void UnregisterView(IItemRelatedView view);

    [Token(Token = "0x60123E9")]
    IEnumerable<T> SelectEvents<T>([Optional] Item item)
        where T : ItemEventArgs;

    [Token(Token = "0x60123EA")]
    IEnumerable<ItemEventArgs> SelectEvents(Item item);

    [Token(Token = "0x60123EB")]
    Option CheckItemAction(Item item, [CanBeNull] ItemAddress location);

    [Token(Token = "0x60123EC")]
    bool HasForeignEvents(Item item, ItemController controller);

    [Token(Token = "0x60123ED")]
    [CanBeNull]
    ItemAddress ToItemAddress(ItemAddressDescriptor descriptor);
}
