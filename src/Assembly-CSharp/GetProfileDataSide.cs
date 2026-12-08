// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000812")]
public sealed class GetProfileDataSide : IGetProfileData
{
    [Serializable]
    [Token(Token = "0x2000813")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002F59")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002F5A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DebugBotProfileChooser, bool> _003C_003E9__17_0;

        [Token(Token = "0x6003949")]
        [Address(RVA = "0x1C96D10", Offset = "0x1C95710", VA = "0x181C96D10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003949 token=0x6003949 RVA=0x1C96D10");
        }

        [Token(Token = "0x600394A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600394A token=0x600394A RVA=0x6C2000");
        }

        [Token(Token = "0x600394B")]
        [Address(RVA = "0xE41B50", Offset = "0xE40550", VA = "0x180E41B50")]
        internal bool _003CGetDebugLocalName_003Eb__17_0(DebugBotProfileChooser item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600394B token=0x600394B RVA=0xE41B50");
        }
    }

    [Token(Token = "0x4002F56")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly EPlayerSide? Side__BackingField;

    [Token(Token = "0x4002F57")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly bool KeepZoneOnSpawn__BackingField;

    [Token(Token = "0x4002F58")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private BotSpawnParams SpawnParams__BackingField;

    [Token(Token = "0x17000966")]
    public EPlayerSide? Side
    {
        [Token(Token = "0x6003937")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003937 token=0x6003937 RVA=0x747140"); }
    }

    [Token(Token = "0x17000967")]
    public bool KeepZoneOnSpawn
    {
        [Token(Token = "0x600393E")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600393E nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KeepZoneOnSpawn__BackingField;
        }
    }

    [Token(Token = "0x17000968")]
    public BotSpawnParams SpawnParams
    {
        [Token(Token = "0x6003944")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003944 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnParams__BackingField;
        }
        [Token(Token = "0x6003945")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "11")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003945 token=0x6003945 RVA=0x710A20"); }
    }

    [Token(Token = "0x6003936")]
    [Address(RVA = "0x1C96390", Offset = "0x1C94D90", VA = "0x181C96390")]
    public GetProfileDataSide(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003936 token=0x6003936 RVA=0x1C96390");
    }

    [Token(Token = "0x6003938")]
    [Address(RVA = "0x1C963F0", Offset = "0x1C94DF0", VA = "0x181C963F0", Slot = "4")]
    public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003938 token=0x6003938 RVA=0x1C963F0");
    }

    [Token(Token = "0x6003939")]
    [Address(RVA = "0x1C96400", Offset = "0x1C94E00", VA = "0x181C96400", Slot = "5")]
    public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003939 token=0x6003939 RVA=0x1C96400");
    }

    [Token(Token = "0x600393A")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
    public bool IsZeroWave()
    {
        // Reimplemented token=0x0600393A nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600393B")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "16")]
    public bool IsBossOrFollower()
    {
        // Reimplemented token=0x0600393B nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600393C")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
    public bool IsSpawnOnStart()
    {
        // Reimplemented token=0x0600393C nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600393D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "18")]
    public bool CanAtZoneByType(BotZone botZone, BotZonesLeaveController botsControllerZonesLeaveController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600393D token=0x600393D RVA=0x746A10");
    }

    [Token(Token = "0x600393F")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
    public bool IsBossOrFollowerByTime()
    {
        // Reimplemented token=0x0600393F nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003940")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool CanSpawnByHour(int timeHour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003940 token=0x6003940 RVA=0x746A10");
    }

    [Token(Token = "0x6003941")]
    [Address(RVA = "0x1C965E0", Offset = "0x1C94FE0", VA = "0x181C965E0", Slot = "6")]
    public CountTypeBotWave[] PrepareToLoadBackend(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003941 token=0x6003941 RVA=0x1C965E0");
    }

    [Token(Token = "0x6003942")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool IsValidSpawnType(WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003942 token=0x6003942 RVA=0x746A10");
    }

    [Token(Token = "0x6003943")]
    [Address(RVA = "0x1C966F0", Offset = "0x1C950F0", VA = "0x181C966F0", Slot = "9")]
    public string GetDebugLocalName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003943 token=0x6003943 RVA=0x1C966F0");
    }

    [Token(Token = "0x6003946")]
    [Address(RVA = "0x1C96BB0", Offset = "0x1C955B0", VA = "0x181C96BB0", Slot = "12")]
    public string GetDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003946 token=0x6003946 RVA=0x1C96BB0");
    }

    [Token(Token = "0x6003947")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
    public bool ShallChooseByData()
    {
        // Reimplemented token=0x06003947 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003948")]
    [Address(RVA = "0x1C96C90", Offset = "0x1C95690", VA = "0x181C96C90")]
    [CompilerGenerated]
    private bool _003CChooseProfile_003Eb__5_0(Profile x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003948 token=0x6003948 RVA=0x1C96C90");
    }
}
