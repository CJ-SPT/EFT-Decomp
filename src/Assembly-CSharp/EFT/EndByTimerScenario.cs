// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20018A7")]
internal sealed class EndByTimerScenario : MonoBehaviour
{
    [Token(Token = "0x20018A8")]
    internal interface IGame : EFT.IGame
    {
        [Token(Token = "0x6009D25")]
        void StopGame();
    }

    [Token(Token = "0x40092AE")]
    [FieldOffset(Offset = "0x20")]
    private IGame _game;

    [Token(Token = "0x40092AF")]
    [FieldOffset(Offset = "0x28")]
    private GameTimer _timer;

    [Token(Token = "0x40092B0")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private GameStatus MonitoredGameStatus__BackingField;

    [Token(Token = "0x1700180F")]
    internal GameStatus MonitoredGameStatus
    {
        [Token(Token = "0x6009D21")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D21 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MonitoredGameStatus__BackingField;
        }
        [Token(Token = "0x6009D22")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009D22 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MonitoredGameStatus__BackingField = value;
        }
    }

    [Token(Token = "0x6009D20")]
    [Address(RVA = "0x2575190", Offset = "0x2573B90", VA = "0x182575190")]
    internal static EndByTimerScenario Create(IGame game)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D20 token=0x6009D20 RVA=0x2575190");
    }

    [Token(Token = "0x6009D23")]
    [Address(RVA = "0x2575360", Offset = "0x2573D60", VA = "0x182575360")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D23 token=0x6009D23 RVA=0x2575360");
    }

    [Token(Token = "0x6009D24")]
    [Address(RVA = "0x178A640", Offset = "0x1789040", VA = "0x18178A640")]
    public EndByTimerScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D24 token=0x6009D24 RVA=0x178A640");
    }
}
