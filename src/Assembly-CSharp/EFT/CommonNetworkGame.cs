// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Insurance;
using EFT.Utilities;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200208F")]
internal abstract class CommonNetworkGame<TSession, TPlayerOwner, TRaidSettings> : NetworkGame<TPlayerOwner>
    where TSession : IClientSession
    where TPlayerOwner : GamePlayerOwner
    where TRaidSettings : IRaidSettings<TRaidSettings>
{
    [Token(Token = "0x400BCB3")]
    [FieldOffset(Offset = "0x0")]
    protected TSession Session;

    [Token(Token = "0x600D227")]
    protected static TNetworkGame Create<TNetworkGame>(
        TSession session,
        ClientGameWorld gameWorld,
        ProfileStatus profileStatus,
        TRaidSettings raidSettings,
        Profile savageProfile,
        InsuranceCompany insurance,
        IInputTree inputTree,
        GameUI gameUI,
        ClientMetricsEvents metricsEvents,
        ClientMetricsCollector metricsCollector,
        EUpdateQueue updateQueue,
        TimeSpan sessionTime,
        Action runCallback,
        Callback<ExitStatus, TimeSpan, ClientMetrics> callback
    )
        where TNetworkGame : CommonNetworkGame<TSession, TPlayerOwner, TRaidSettings>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D227 token=0x600D227 RVA=unavailable");
    }

    [Token(Token = "0x600D228")]
    protected CommonNetworkGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D228 token=0x600D228 RVA=unavailable");
    }
}
