// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20006AF")]
public class AIPlaceTerminalWavesController : AIPlaceInfo
{
    [Token(Token = "0x20006B0")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400287C")]
        [FieldOffset(Offset = "0x0")]
        public static Action<BotOwner> _003C0_003E__OnBotActivated;
    }

    [Serializable]
    [Token(Token = "0x20006B1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400287D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400287E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BotZone, bool> _003C_003E9__12_0;

        [Token(Token = "0x400287F")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BotZone, bool> _003C_003E9__13_0;

        [Token(Token = "0x4002880")]
        [FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<int, List<BotZone>>, int> _003C_003E9__13_1;

        [Token(Token = "0x600320B")]
        [Address(RVA = "0x1BE20B0", Offset = "0x1BE0AB0", VA = "0x181BE20B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600320B token=0x600320B RVA=0x1BE20B0");
        }

        [Token(Token = "0x600320C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600320C token=0x600320C RVA=0x6C2000");
        }

        [Token(Token = "0x600320D")]
        [Address(RVA = "0x1BE2150", Offset = "0x1BE0B50", VA = "0x181BE2150")]
        internal bool _003CAutoFillMigrateData_003Eb__12_0(BotZone z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600320D token=0x600320D RVA=0x1BE2150");
        }

        [Token(Token = "0x600320E")]
        [Address(RVA = "0x1BE2220", Offset = "0x1BE0C20", VA = "0x181BE2220")]
        internal bool _003CAutoFillBlockOnFirstStage_003Eb__13_0(BotZone z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600320E token=0x600320E RVA=0x1BE2220");
        }

        [Token(Token = "0x600320F")]
        [Address(RVA = "0x1BE22F0", Offset = "0x1BE0CF0", VA = "0x181BE22F0")]
        internal int _003CAutoFillBlockOnFirstStage_003Eb__13_1(KeyValuePair<int, List<BotZone>> k)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600320F token=0x600320F RVA=0x1BE22F0");
        }
    }

    [Token(Token = "0x4002876")]
    [FieldOffset(Offset = "0x88")]
    public List<BlockStageZones> BlockOnFirstStage;

    [Token(Token = "0x4002877")]
    [FieldOffset(Offset = "0x90")]
    public List<BotMigrateStruct> MigrateData;

    [Token(Token = "0x4002878")]
    [FieldOffset(Offset = "0x98")]
    public List<BotsStagesData> StagesData;

    [Token(Token = "0x4002879")]
    [FieldOffset(Offset = "0xA0")]
    public bool DoAssaultForceAttack;

    [Token(Token = "0x400287A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Regex ZoneIndexRegex;

    [Token(Token = "0x400287B")]
    [FieldOffset(Offset = "0xA8")]
    public List<UnblockBotZone> UnblocksKeys;

    [Token(Token = "0x6003200")]
    [Address(RVA = "0x1BDF170", Offset = "0x1BDDB70", VA = "0x181BDF170", Slot = "9")]
    protected override void InnerInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003200 token=0x6003200 RVA=0x1BDF170");
    }

    [Token(Token = "0x6003201")]
    [Address(RVA = "0x1BDF3D0", Offset = "0x1BDDDD0", VA = "0x181BDF3D0", Slot = "13")]
    protected override void OnDestroyInner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003201 token=0x6003201 RVA=0x1BDF3D0");
    }

    [Token(Token = "0x6003202")]
    [Address(RVA = "0x1BDF630", Offset = "0x1BDE030", VA = "0x181BDF630")]
    private static void OnBotActivated(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003202 token=0x6003202 RVA=0x1BDF630");
    }

    [Token(Token = "0x6003203")]
    [Address(RVA = "0x1BDF6F0", Offset = "0x1BDE0F0", VA = "0x181BDF6F0")]
    private static bool TryGetZoneIndex(string zoneName, out int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003203 token=0x6003203 RVA=0x1BDF6F0");
    }

    [Token(Token = "0x6003204")]
    [Address(RVA = "0x1BDF830", Offset = "0x1BDE230", VA = "0x181BDF830")]
    private static string DetectFaction(string zoneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003204 token=0x6003204 RVA=0x1BDF830");
    }

    [Token(Token = "0x6003205")]
    [Address(RVA = "0x1BDF960", Offset = "0x1BDE360", VA = "0x181BDF960")]
    private static string GetTargetFactionForMigration(string sourceFaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003205 token=0x6003205 RVA=0x1BDF960");
    }

    [Token(Token = "0x6003206")]
    [Address(RVA = "0x1BDFB00", Offset = "0x1BDE500", VA = "0x181BDFB00")]
    public int AutoFillMigrateData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003206 token=0x6003206 RVA=0x1BDFB00");
    }

    [Token(Token = "0x6003207")]
    [Address(RVA = "0x1BE0B00", Offset = "0x1BDF500", VA = "0x181BE0B00")]
    public int AutoFillBlockOnFirstStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003207 token=0x6003207 RVA=0x1BE0B00");
    }

    [Token(Token = "0x6003208")]
    [Address(RVA = "0x1BE17A0", Offset = "0x1BE01A0", VA = "0x181BE17A0", Slot = "12")]
    public override void EditorCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003208 token=0x6003208 RVA=0x1BE17A0");
    }

    [Token(Token = "0x6003209")]
    [Address(RVA = "0x1BE1FC0", Offset = "0x1BE09C0", VA = "0x181BE1FC0")]
    public AIPlaceTerminalWavesController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003209 token=0x6003209 RVA=0x1BE1FC0");
    }

    [Token(Token = "0x600320A")]
    [Address(RVA = "0x1BE1FD0", Offset = "0x1BE09D0", VA = "0x181BE1FD0")]
    static AIPlaceTerminalWavesController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600320A token=0x600320A RVA=0x1BE1FD0");
    }
}
