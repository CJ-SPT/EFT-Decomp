// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Vaulting.Controllers;
using EFT.Vaulting.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002856")]
public interface IVaultingComponentDebug
{
    [Token(Token = "0x17002567")]
    IVaultingModelDebug VaultingModelDebug
    {
        [Token(Token = "0x600FC5E")]
        get;
    }

    [Token(Token = "0x17002568")]
    VaultingController VaultingController
    {
        [Token(Token = "0x600FC5F")]
        get;
    }

    [Token(Token = "0x600FC60")]
    void SetCurrentMove(Vector3? move);
}
