// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game;

[Token(Token = "0x2001561")]
public sealed class EndByExitTrigerScenario : MonoBehaviour
{
    [Token(Token = "0x2001562")]
    private sealed class LocationEscape
    {
        [Token(Token = "0x40081EB")]
        [FieldOffset(Offset = "0x10")]
        public readonly Player Player;

        [Token(Token = "0x40081EC")]
        [FieldOffset(Offset = "0x18")]
        public readonly ExfiltrationPoint Trigger;

        [Token(Token = "0x40081ED")]
        [FieldOffset(Offset = "0x20")]
        public readonly float StartTime;

        [Token(Token = "0x6008A80")]
        [Address(RVA = "0x10350F0", Offset = "0x1033AF0", VA = "0x1810350F0")]
        public LocationEscape(Player player, ExfiltrationPoint trigger, float startTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A80 token=0x6008A80 RVA=0x10350F0");
        }
    }

    [Token(Token = "0x2001563")]
    public interface IGame : EFT.IGame
    {
        [Token(Token = "0x6008A81")]
        Task StopSession(string profileId, ExitStatus exitStatus, string exitName);

        [Token(Token = "0x6008A82")]
        Task StopSession(int playerRaidId, ExitStatus exitStatus, string exitName);
    }

    [Token(Token = "0x2001564")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40081EE")]
        [FieldOffset(Offset = "0x10")]
        public Player player;

        [Token(Token = "0x6008A83")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A83 token=0x6008A83 RVA=0x6C2000");
        }

        [Token(Token = "0x6008A84")]
        [Address(RVA = "0x241A190", Offset = "0x2418B90", VA = "0x18241A190")]
        internal bool _003CStartExtraction_003Eb__0(LocationEscape x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A84 token=0x6008A84 RVA=0x241A190");
        }
    }

    [Token(Token = "0x2001565")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x40081EF")]
        [FieldOffset(Offset = "0x10")]
        public Player player;

        [Token(Token = "0x6008A85")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A85 token=0x6008A85 RVA=0x6C2000");
        }

        [Token(Token = "0x6008A86")]
        [Address(RVA = "0x241A2E0", Offset = "0x2418CE0", VA = "0x18241A2E0")]
        internal bool _003CCancelExtraction_003Eb__0(LocationEscape x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A86 token=0x6008A86 RVA=0x241A2E0");
        }
    }

    [Token(Token = "0x40081E6")]
    [FieldOffset(Offset = "0x20")]
    private IGame _game;

    [Token(Token = "0x40081E7")]
    [FieldOffset(Offset = "0x28")]
    private ExfiltrationPoint[] _exitTriggers;

    [Token(Token = "0x40081E8")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<LocationEscape> _escapes;

    [Token(Token = "0x40081E9")]
    [FieldOffset(Offset = "0x38")]
    private readonly Queue<(Player, string, IEnumerable<IExfiltrationRequirement>)> _confirmed;

    [Token(Token = "0x40081EA")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<ExfiltrationPoint> _monitoredEP;

    [Token(Token = "0x6008A78")]
    [Address(RVA = "0x2417E70", Offset = "0x2416870", VA = "0x182417E70")]
    public static EndByExitTrigerScenario Create(IGame game)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A78 token=0x6008A78 RVA=0x2417E70");
    }

    [Token(Token = "0x6008A79")]
    [Address(RVA = "0x2417F40", Offset = "0x2416940", VA = "0x182417F40")]
    public void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A79 token=0x6008A79 RVA=0x2417F40");
    }

    [Token(Token = "0x6008A7A")]
    [Address(RVA = "0x2418550", Offset = "0x2416F50", VA = "0x182418550")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A7A token=0x6008A7A RVA=0x2418550");
    }

    [Token(Token = "0x6008A7B")]
    [Address(RVA = "0x2418A70", Offset = "0x2417470", VA = "0x182418A70")]
    private void StartExtraction(ExfiltrationPoint trigger, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A7B token=0x6008A7B RVA=0x2418A70");
    }

    [Token(Token = "0x6008A7C")]
    [Address(RVA = "0x2419030", Offset = "0x2417A30", VA = "0x182419030")]
    private void CancelExtraction(ExfiltrationPoint trigger, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A7C token=0x6008A7C RVA=0x2419030");
    }

    [Token(Token = "0x6008A7D")]
    [Address(RVA = "0x24191E0", Offset = "0x2417BE0", VA = "0x1824191E0")]
    private void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A7D token=0x6008A7D RVA=0x24191E0");
    }

    [Token(Token = "0x6008A7E")]
    [Address(RVA = "0x2419360", Offset = "0x2417D60", VA = "0x182419360")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A7E token=0x6008A7E RVA=0x2419360");
    }

    [Token(Token = "0x6008A7F")]
    [Address(RVA = "0x2419EB0", Offset = "0x24188B0", VA = "0x182419EB0")]
    public EndByExitTrigerScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A7F token=0x6008A7F RVA=0x2419EB0");
    }
}
