// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers;

[Token(Token = "0x2001592")]
public abstract class HandlerStateBase : MonoBehaviour
{
    [Token(Token = "0x14000164")]
    public abstract event Action<bool> StateChanged;

    [Token(Token = "0x6008B99")]
    public abstract void ApplyState(bool state);

    [Token(Token = "0x6008B9A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected HandlerStateBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B9A token=0x6008B9A RVA=0x6C3700");
    }
}
