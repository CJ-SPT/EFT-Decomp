// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FE2")]
public class ItemEventArgs : EventArgs
{
    [Token(Token = "0x400FB85")]
    private const double DEFAULT_TIMEOUT = 25.0;

    [Token(Token = "0x400FB86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int _staticEventsIdCounter;

    [Token(Token = "0x400FB87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FB88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CanBeNull]
    public readonly ItemAddress Location;

    [Token(Token = "0x400FB89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly CommandStatus Status;

    [Token(Token = "0x400FB8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public readonly int EventId;

    [Token(Token = "0x400FB8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly string OwnerId;

    [Token(Token = "0x400FB8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private double _creationTimes;

    [Token(Token = "0x400FB8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected double _timeoutForOutdate;

    [Token(Token = "0x60124C8")]
    [Address(RVA = "0x1114C40", Offset = "0x1113640", VA = "0x181114C40")]
    protected ItemEventArgs(Item item, CommandStatus status, IItemOwner itemOwner, [Optional] ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C8 token=0x60124C8 RVA=0x1114C40");
    }

    [Token(Token = "0x60124C9")]
    [Address(RVA = "0x1114E10", Offset = "0x1113810", VA = "0x181114E10")]
    public bool IsOutdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C9 token=0x60124C9 RVA=0x1114E10");
    }

    [Token(Token = "0x60124CA")]
    [Address(RVA = "0x1114EB0", Offset = "0x11138B0", VA = "0x181114EB0")]
    public void SetCreationTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124CA token=0x60124CA RVA=0x1114EB0");
    }

    [Token(Token = "0x60124CB")]
    [Address(RVA = "0x1114F60", Offset = "0x1113960", VA = "0x181114F60", Slot = "4")]
    protected virtual void SetTimeoutForOutdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124CB token=0x60124CB RVA=0x1114F60");
    }
}
