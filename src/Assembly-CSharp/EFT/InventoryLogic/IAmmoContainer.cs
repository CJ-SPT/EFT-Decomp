// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003014")]
public interface IAmmoContainer
{
    [Token(Token = "0x17002F28")]
    StackSlot Cartridges
    {
        [Token(Token = "0x6012592")]
        get;
    }

    [Token(Token = "0x17002F29")]
    int Count
    {
        [Token(Token = "0x6012593")]
        get;
    }

    [Token(Token = "0x17002F2A")]
    IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x6012594")]
        get;
    }

    [Token(Token = "0x6012595")]
    [CanBeNull]
    IContainer GetContainer(string containerId);

    [Token(Token = "0x6012596")]
    Ammo GetBulletAtPosition(int index);
}
