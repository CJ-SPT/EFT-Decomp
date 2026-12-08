// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000656")]
public static class BotInternalSettingsController
{
    [Token(Token = "0x4002360")]
    private const string corePath = "Settings/{0}_{1}_BotGlobalSettings";

    [Token(Token = "0x4002361")]
    private const string corePathPve = "Settings/PvE/{0}_{1}_PvE_BotGlobalSettings";

    [Token(Token = "0x4002362")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly string PATH_TO_SAVE;

    [Token(Token = "0x4002363")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly string EXTERNAL_PATH;

    [Token(Token = "0x4002364")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly string EXTERNAL_PATH_PVE;

    [Token(Token = "0x4002365")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly string PATH_INTERNAL;

    [Token(Token = "0x4002366")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static readonly string PATH_INTERNAL_PVE;

    [Token(Token = "0x4002367")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static TwoDimensionalDictionary<BotDifficulty, WildSpawnType, BotSettingsComponents> AllSettingsPvp;

    [Token(Token = "0x4002368")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static TwoDimensionalDictionary<BotDifficulty, WildSpawnType, BotSettingsComponents> AllSettingsPve;

    [Token(Token = "0x4002369")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public static BotGlobalsCoreSettings Core;

    [Token(Token = "0x400236A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private static Dictionary<WildSpawnType, WildSpawnType> MappingSettings;

    [Token(Token = "0x400236B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private static Dictionary<WildSpawnType, List<BotDifficulty>> ExcludedDifficulties;

    [Token(Token = "0x400236C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private static bool _isLoaded;

    [Token(Token = "0x400236D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private static readonly HashSet<(WildSpawnType role, BotDifficulty difficulty)> _loggedExcludedWaveDifficulties;

    [Token(Token = "0x1700082D")]
    private static WildSpawnType[] UsableSettings
    {
        [Token(Token = "0x6003067")]
        [Address(RVA = "0x1BB2480", Offset = "0x1BB0E80", VA = "0x181BB2480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003067 token=0x6003067 RVA=0x1BB2480"); }
    }

    [Token(Token = "0x6003050")]
    [Address(RVA = "0x1BADFE0", Offset = "0x1BAC9E0", VA = "0x181BADFE0")]
    private static string GetExternalPath(bool isPve, [Optional] string baseDirectory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003050 token=0x6003050 RVA=0x1BADFE0");
    }

    [Token(Token = "0x6003051")]
    [Address(RVA = "0x1BAE0C0", Offset = "0x1BACAC0", VA = "0x181BAE0C0")]
    private static string GetInternalPath(bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003051 token=0x6003051 RVA=0x1BAE0C0");
    }

    [Token(Token = "0x6003052")]
    [Address(RVA = "0x1BAE150", Offset = "0x1BACB50", VA = "0x181BAE150")]
    private static TwoDimensionalDictionary<BotDifficulty, WildSpawnType, BotSettingsComponents> AllSettings(bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003052 token=0x6003052 RVA=0x1BAE150");
    }

    [Token(Token = "0x6003053")]
    [Address(RVA = "0x1BAE1E0", Offset = "0x1BACBE0", VA = "0x181BAE1E0")]
    public static void LogExcludedWaveDifficulty(WildSpawnType role, BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003053 token=0x6003053 RVA=0x1BAE1E0");
    }

    [Token(Token = "0x6003054")]
    [Address(RVA = "0x1BAE490", Offset = "0x1BACE90", VA = "0x181BAE490")]
    public static BotDifficulty CheckOnExclude(BotDifficulty d, WildSpawnType wst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003054 token=0x6003054 RVA=0x1BAE490");
    }

    [Token(Token = "0x6003055")]
    [Address(RVA = "0x1BAE570", Offset = "0x1BACF70", VA = "0x181BAE570")]
    public static BotSettingsComponents GetSettings(BotDifficulty difficulty, WildSpawnType role, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003055 token=0x6003055 RVA=0x1BAE570");
    }

    [Token(Token = "0x6003056")]
    [Address(RVA = "0x1BAEA30", Offset = "0x1BAD430", VA = "0x181BAEA30")]
    public static void Save(TwoDimensionalDictionary<BotDifficulty, WildSpawnType, BotSettingsComponents> internalSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003056 token=0x6003056 RVA=0x1BAEA30");
    }

    [Token(Token = "0x6003057")]
    [Address(RVA = "0x1BAEC80", Offset = "0x1BAD680", VA = "0x181BAEC80")]
    public static void Save(
        BotDifficulty difficulty,
        WildSpawnType botRole,
        BotSettingsComponents internalSettings,
        [Optional] Func<string, BotDifficulty, string> jsonPostprocessor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003057 token=0x6003057 RVA=0x1BAEC80");
    }

    [Token(Token = "0x6003058")]
    [Address(RVA = "0x1BAED00", Offset = "0x1BAD700", VA = "0x181BAED00")]
    public static string LoadCoreByString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003058 token=0x6003058 RVA=0x1BAED00");
    }

    [Token(Token = "0x6003059")]
    [Address(RVA = "0x1BAEE90", Offset = "0x1BAD890", VA = "0x181BAEE90")]
    [CanBeNull]
    public static string LoadDifficultyStringInternal(BotDifficulty botDifficulty, WildSpawnType role, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003059 token=0x6003059 RVA=0x1BAEE90");
    }

    [Token(Token = "0x600305A")]
    [Address(RVA = "0x1BAF090", Offset = "0x1BADA90", VA = "0x181BAF090")]
    public static void SaveDifficultyStringInternal(BotDifficulty botDifficulty, WildSpawnType role, bool isPve, string data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600305A token=0x600305A RVA=0x1BAF090");
    }

    [Token(Token = "0x600305B")]
    [Address(RVA = "0x1BAF2C0", Offset = "0x1BADCC0", VA = "0x181BAF2C0")]
    public static string LoadInternalCoreByString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600305B token=0x600305B RVA=0x1BAF2C0");
    }

    [Token(Token = "0x600305C")]
    [Address(RVA = "0x1BAF350", Offset = "0x1BADD50", VA = "0x181BAF350")]
    public static bool LoadInternal(out BotGlobalsCoreSettings core)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600305C token=0x600305C RVA=0x1BAF350");
    }

    [Token(Token = "0x600305D")]
    [Address(RVA = "0x1BAFEA0", Offset = "0x1BAE8A0", VA = "0x181BAFEA0")]
    public static bool LoadExternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600305D token=0x600305D RVA=0x1BAFEA0");
    }

    [Token(Token = "0x600305E")]
    [Address(RVA = "0x1BAFEF0", Offset = "0x1BAE8F0", VA = "0x181BAFEF0")]
    private static bool LoadExternal(string baseDirectory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600305E token=0x600305E RVA=0x1BAFEF0");
    }

    [Token(Token = "0x600305F")]
    [Address(RVA = "0x1BB0880", Offset = "0x1BAF280", VA = "0x181BB0880")]
    public static void Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600305F token=0x600305F RVA=0x1BB0880");
    }

    [Token(Token = "0x6003060")]
    [Address(RVA = "0x1BB0970", Offset = "0x1BAF370", VA = "0x181BB0970")]
    public static void Save(bool codeSettings, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003060 token=0x6003060 RVA=0x1BB0970");
    }

    [Token(Token = "0x6003061")]
    [Address(RVA = "0x1BB0E60", Offset = "0x1BAF860", VA = "0x181BB0E60")]
    private static WildSpawnType Remap(WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003061 token=0x6003061 RVA=0x1BB0E60");
    }

    [Token(Token = "0x6003062")]
    [Address(RVA = "0x1BB0F30", Offset = "0x1BAF930", VA = "0x181BB0F30")]
    public static BotSettingsComponents LoadByDifficulty(BotDifficulty d, WildSpawnType role, bool external, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003062 token=0x6003062 RVA=0x1BB0F30");
    }

    [Token(Token = "0x6003063")]
    [Address(RVA = "0x1BB0FC0", Offset = "0x1BAF9C0", VA = "0x181BB0FC0")]
    private static BotSettingsComponents LoadByDifficulty(
        BotDifficulty d,
        WildSpawnType role,
        bool external,
        bool isPve,
        string baseDirectory
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003063 token=0x6003063 RVA=0x1BB0FC0");
    }

    [Token(Token = "0x6003064")]
    [Address(RVA = "0x1BB17F0", Offset = "0x1BB01F0", VA = "0x181BB17F0")]
    private static void SaveByDifficulty(
        BotDifficulty botDifficulty,
        WildSpawnType role,
        BotSettingsComponents settings,
        [Optional] Func<string, BotDifficulty, string> jsonPostprocessor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003064 token=0x6003064 RVA=0x1BB17F0");
    }

    [Token(Token = "0x6003065")]
    [Address(RVA = "0x1BB1A20", Offset = "0x1BB0420", VA = "0x181BB1A20")]
    private static void SaveByDifficulty(BotDifficulty botDifficulty, WildSpawnType role, bool dropSettings, bool isPve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003065 token=0x6003065 RVA=0x1BB1A20");
    }

    [Token(Token = "0x6003066")]
    [Address(RVA = "0x1BB2380", Offset = "0x1BB0D80", VA = "0x181BB2380")]
    private static void Save2File(string path, string data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003066 token=0x6003066 RVA=0x1BB2380");
    }

    [Token(Token = "0x6003068")]
    [Address(RVA = "0x1BB25E0", Offset = "0x1BB0FE0", VA = "0x181BB25E0")]
    static BotInternalSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003068 token=0x6003068 RVA=0x1BB25E0");
    }
}
