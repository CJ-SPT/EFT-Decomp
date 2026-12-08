// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x2000658")]
public class BotSettings
{
    [Token(Token = "0x4002387")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotDifficulty _difficulty;

    [Token(Token = "0x4002388")]
    [FieldOffset(Offset = "0x14")]
    private readonly WildSpawnType _role;

    [Token(Token = "0x4002389")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<WildSpawnType> _alwaysFriendlyBotTypes;

    [Token(Token = "0x400238A")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<WildSpawnType> _friendlyNoWarnBotTypes;

    [Token(Token = "0x400238B")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<WildSpawnType> _friendlyBotTypes;

    [Token(Token = "0x400238C")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<WildSpawnType> _warnBotTypes;

    [Token(Token = "0x400238D")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<WildSpawnType> _enemyBotTypes;

    [Token(Token = "0x400238E")]
    [FieldOffset(Offset = "0x40")]
    private readonly HashSet<WildSpawnType> _potentialEnemiesByChance;

    [Token(Token = "0x400238F")]
    [FieldOffset(Offset = "0x48")]
    private List<BotsGroup> _rolledEnemyChanceGroupsEnemy;

    [Token(Token = "0x4002390")]
    [FieldOffset(Offset = "0x50")]
    private List<BotsGroup> _rolledEnemyChanceGroupsNotEnemy;

    [Token(Token = "0x4002391")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly BotCurvSettings Curv__BackingField;

    [Token(Token = "0x4002392")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private BotCurrentSettings Current__BackingField;

    [Token(Token = "0x4002393")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private BotSettingsComponents FileSettings__BackingField;

    [Token(Token = "0x4002394")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private BotCurrentScatteringSetting CurrentScatteringSetting__BackingField;

    [Token(Token = "0x4002395")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private bool HaveDamaged__BackingField;

    [Token(Token = "0x4002396")]
    [FieldOffset(Offset = "0x79")]
    private bool _isLogged;

    [Token(Token = "0x1700082E")]
    public BotCurvSettings Curv
    {
        [Token(Token = "0x600306C")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600306C nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Curv__BackingField;
        }
    }

    [Token(Token = "0x1700082F")]
    public BotCurrentSettings Current
    {
        [Token(Token = "0x600306D")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600306D nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Current__BackingField;
        }
        [Token(Token = "0x600306E")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600306E token=0x600306E RVA=0x7227D0"); }
    }

    [Token(Token = "0x17000830")]
    public BotSettingsComponents FileSettings
    {
        [Token(Token = "0x600306F")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600306F nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FileSettings__BackingField;
        }
        [Token(Token = "0x6003070")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003070 token=0x6003070 RVA=0x722840"); }
    }

    [Token(Token = "0x17000831")]
    public BotCurrentScatteringSetting CurrentScatteringSetting
    {
        [Token(Token = "0x6003071")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003071 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentScatteringSetting__BackingField;
        }
        [Token(Token = "0x6003072")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003072 token=0x6003072 RVA=0x7228A0"); }
    }

    [Token(Token = "0x17000832")]
    public bool HaveDamaged
    {
        [Token(Token = "0x6003073")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003073 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveDamaged__BackingField;
        }
        [Token(Token = "0x6003074")]
        [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003074 nativeRVA=0xA8CCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveDamaged__BackingField = value;
        }
    }

    [Token(Token = "0x6003075")]
    [Address(RVA = "0x1BB5590", Offset = "0x1BB3F90", VA = "0x181BB5590")]
    public BotSettings(BotDifficulty difficulty, WildSpawnType role, BotCurvSettings curv, BotWeaponScattering[] scatterings, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003075 token=0x6003075 RVA=0x1BB5590");
    }

    [Token(Token = "0x6003076")]
    [Address(RVA = "0x1BB5B20", Offset = "0x1BB4520", VA = "0x181BB5B20")]
    public BotSettings Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003076 token=0x6003076 RVA=0x1BB5B20");
    }

    [Token(Token = "0x6003077")]
    [Address(RVA = "0x1BB5C20", Offset = "0x1BB4620", VA = "0x181BB5C20")]
    public void ApplyPresetLocation(BotLocationModifier modifier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003077 token=0x6003077 RVA=0x1BB5C20");
    }

    [Token(Token = "0x6003078")]
    [Address(RVA = "0x1BB5E50", Offset = "0x1BB4850", VA = "0x181BB5E50")]
    public void ApplyPreset(BotPreset settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003078 token=0x6003078 RVA=0x1BB5E50");
    }

    [Token(Token = "0x6003079")]
    [Address(RVA = "0x1BB6910", Offset = "0x1BB5310", VA = "0x181BB6910")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003079 token=0x6003079 RVA=0x1BB6910");
    }

    [Token(Token = "0x600307A")]
    [Address(RVA = "0x1BB6A30", Offset = "0x1BB5430", VA = "0x181BB6A30")]
    public void DebugUpdateSettingsExternal(bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600307A token=0x600307A RVA=0x1BB6A30");
    }

    [Token(Token = "0x600307B")]
    [Address(RVA = "0x1BB6B10", Offset = "0x1BB5510", VA = "0x181BB6B10")]
    public bool SetAttribute(object obj, string fieldName, object val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600307B token=0x600307B RVA=0x1BB6B10");
    }

    [Token(Token = "0x600307C")]
    public T GetAttribute<T>(object obj, string _name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600307C token=0x600307C RVA=unavailable");
    }

    [Token(Token = "0x600307D")]
    [Address(RVA = "0x1BB6E10", Offset = "0x1BB5810", VA = "0x181BB6E10")]
    public bool DebugChangeParameter(string cls, string prm, object val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600307D token=0x600307D RVA=0x1BB6E10");
    }

    [Token(Token = "0x600307E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UpdateManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600307E token=0x600307E RVA=0x6C2000");
    }

    [Token(Token = "0x600307F")]
    [Address(RVA = "0x1BB6F60", Offset = "0x1BB5960", VA = "0x181BB6F60")]
    private void GetCurrentSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600307F token=0x600307F RVA=0x1BB6F60");
    }

    [Token(Token = "0x6003080")]
    [Address(RVA = "0x1BB7100", Offset = "0x1BB5B00", VA = "0x181BB7100")]
    public static AdditionalHostilitySettings[] GetHostilitySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003080 token=0x6003080 RVA=0x1BB7100");
    }

    [Token(Token = "0x6003081")]
    [Address(RVA = "0x1BB71A0", Offset = "0x1BB5BA0", VA = "0x181BB71A0")]
    public HashSet<WildSpawnType> GetAlwaysFriendlyBotTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003081 token=0x6003081 RVA=0x1BB71A0");
    }

    [Token(Token = "0x6003082")]
    [Address(RVA = "0x1BB7360", Offset = "0x1BB5D60", VA = "0x181BB7360")]
    public HashSet<WildSpawnType> GetFriendlyBotTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003082 token=0x6003082 RVA=0x1BB7360");
    }

    [Token(Token = "0x6003083")]
    [Address(RVA = "0x1BB7540", Offset = "0x1BB5F40", VA = "0x181BB7540")]
    public HashSet<WildSpawnType> GetFriendNoWarnBotTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003083 token=0x6003083 RVA=0x1BB7540");
    }

    [Token(Token = "0x6003084")]
    [Address(RVA = "0x1BB76C0", Offset = "0x1BB60C0", VA = "0x181BB76C0")]
    public HashSet<WildSpawnType> GetWarnBotTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003084 token=0x6003084 RVA=0x1BB76C0");
    }

    [Token(Token = "0x6003085")]
    [Address(RVA = "0x1BB7920", Offset = "0x1BB6320", VA = "0x181BB7920")]
    public HashSet<WildSpawnType> GetEnemyBotTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003085 token=0x6003085 RVA=0x1BB7920");
    }

    [Token(Token = "0x6003086")]
    [Address(RVA = "0x1BB7C60", Offset = "0x1BB6660", VA = "0x181BB7C60")]
    public HashSet<WildSpawnType> GetPotentialByChanceEnemyBotTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003086 token=0x6003086 RVA=0x1BB7C60");
    }

    [Token(Token = "0x6003087")]
    [Address(RVA = "0x1BB7DB0", Offset = "0x1BB67B0", VA = "0x181BB7DB0")]
    public bool IsEnemyByChance(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003087 token=0x6003087 RVA=0x1BB7DB0");
    }

    [Token(Token = "0x6003088")]
    [Address(RVA = "0x1BB7FE0", Offset = "0x1BB69E0", VA = "0x181BB7FE0")]
    public bool IsPlayerWarn(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003088 token=0x6003088 RVA=0x1BB7FE0");
    }

    [Token(Token = "0x6003089")]
    [Address(RVA = "0x1BB81B0", Offset = "0x1BB6BB0", VA = "0x181BB81B0")]
    public bool IsPlayerAlwaysFriends(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003089 token=0x6003089 RVA=0x1BB81B0");
    }
}
