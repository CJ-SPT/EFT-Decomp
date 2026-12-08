// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001879")]
public sealed class NonWavesSpawnScenario : MonoBehaviour
{
    [Token(Token = "0x40091C7")]
    [FieldOffset(Offset = "0x20")]
    private AbstractGame _game;

    [Token(Token = "0x40091C8")]
    [FieldOffset(Offset = "0x28")]
    private LocationSettings.Location _location;

    [Token(Token = "0x40091C9")]
    [FieldOffset(Offset = "0x30")]
    private BotsController _botsController;

    [Token(Token = "0x40091CA")]
    [FieldOffset(Offset = "0x38")]
    private WDictionary<BotDifficulty> _botDifficultiesWights;

    [Token(Token = "0x40091CB")]
    [FieldOffset(Offset = "0x40")]
    private WDictionary<WildSpawnType> _wildTypesWeights;

    [Token(Token = "0x40091CC")]
    [FieldOffset(Offset = "0x48")]
    private NonWaveGroupScenario _groupScenario;

    [Token(Token = "0x40091CD")]
    [FieldOffset(Offset = "0x50")]
    private bool _maxWasReached;

    [Token(Token = "0x40091CE")]
    [FieldOffset(Offset = "0x51")]
    private bool _started;

    [Token(Token = "0x40091CF")]
    [FieldOffset(Offset = "0x52")]
    private bool _isSpawnTime;

    [Token(Token = "0x40091D0")]
    [FieldOffset(Offset = "0x54")]
    private float? _botSpawnTime;

    [Token(Token = "0x40091D1")]
    [FieldOffset(Offset = "0x5C")]
    private float _lastCheckTime;

    [Token(Token = "0x40091D2")]
    private const float MIN_PERIOD_CHECK = 10f;

    [Token(Token = "0x40091D3")]
    [FieldOffset(Offset = "0x60")]
    private float _botSpawnPeriodCheck;

    [Token(Token = "0x40091D4")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private CountTypeBotWave[] NonWaves__BackingField;

    [Token(Token = "0x40091D5")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x170017F3")]
    internal CountTypeBotWave[] NonWaves
    {
        [Token(Token = "0x6009C3D")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009C3D nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NonWaves__BackingField;
        }
        [Token(Token = "0x6009C3E")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C3E token=0x6009C3E RVA=0x722840"); }
    }

    [Token(Token = "0x170017F4")]
    public bool Enabled
    {
        [Token(Token = "0x6009C3F")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009C3F nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6009C40")]
        [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009C40 nativeRVA=0xE26990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x170017F5")]
    public int BotMax
    {
        [Token(Token = "0x6009C42")]
        [Address(RVA = "0x255BBB0", Offset = "0x255A5B0", VA = "0x18255BBB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C42 token=0x6009C42 RVA=0x255BBB0"); }
    }

    [Token(Token = "0x6009C3C")]
    [Address(RVA = "0x255B910", Offset = "0x255A310", VA = "0x18255B910")]
    internal static NonWavesSpawnScenario Create(AbstractGame game, LocationSettings.Location location, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C3C token=0x6009C3C RVA=0x255B910");
    }

    [Token(Token = "0x6009C41")]
    [Address(RVA = "0x255BB60", Offset = "0x255A560", VA = "0x18255BB60")]
    public void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C41 token=0x6009C41 RVA=0x255BB60");
    }

    [Token(Token = "0x6009C43")]
    [Address(RVA = "0x255BD00", Offset = "0x255A700", VA = "0x18255BD00")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C43 token=0x6009C43 RVA=0x255BD00");
    }

    [Token(Token = "0x6009C44")]
    [Address(RVA = "0x255BD10", Offset = "0x255A710", VA = "0x18255BD10")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C44 token=0x6009C44 RVA=0x255BD10");
    }

    [Token(Token = "0x6009C45")]
    [Address(RVA = "0x255C750", Offset = "0x255B150", VA = "0x18255C750")]
    private void InitBaseWight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C45 token=0x6009C45 RVA=0x255C750");
    }

    [Token(Token = "0x6009C46")]
    [Address(RVA = "0x255CAA0", Offset = "0x255B4A0", VA = "0x18255CAA0")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C46 token=0x6009C46 RVA=0x255CAA0");
    }

    [Token(Token = "0x6009C47")]
    [Address(RVA = "0x255D060", Offset = "0x255BA60", VA = "0x18255D060")]
    private void RefreshPreStartProfiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C47 token=0x6009C47 RVA=0x255D060");
    }

    [Token(Token = "0x6009C48")]
    [Address(RVA = "0x255D720", Offset = "0x255C120", VA = "0x18255D720")]
    public void ImplementWaveSettings(WavesSettings wavesSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C48 token=0x6009C48 RVA=0x255D720");
    }

    [Token(Token = "0x6009C49")]
    [Address(RVA = "0x255DCC0", Offset = "0x255C6C0", VA = "0x18255DCC0")]
    public NonWavesSpawnScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C49 token=0x6009C49 RVA=0x255DCC0");
    }
}
