// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x2002102")]
public abstract class CommonPlayerOwner<TSession> : GamePlayerOwner
    where TSession : IClientSession
{
    [Token(Token = "0x400BF1C")]
    [FieldOffset(Offset = "0x0")]
    protected new TSession Session;

    [Token(Token = "0x600D556")]
    internal static new TPlayerOwner Create<TPlayerOwner>(
        Player player,
        IInputTree inputTree,
        InsuranceCompany insurance,
        IEftSession session,
        GameUI gameUI,
        GameDateTime gameDateTime,
        [CanBeNull] LocationSettings.Location location
    )
        where TPlayerOwner : CommonPlayerOwner<TSession>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D556 token=0x600D556 RVA=unavailable");
    }

    [Token(Token = "0x600D557")]
    protected CommonPlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D557 token=0x600D557 RVA=unavailable");
    }
}
