// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Development;

[Token(Token = "0x2003264")]
public static class ProfileStorage
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003265")]
    [CompilerGenerated]
    private struct _003CLoadProfile_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4010513")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010514")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile> _003C_003Et__builder;

        [Token(Token = "0x4010515")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string fileName;

        [Token(Token = "0x4010516")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private string _003CresourcePath_003E5__2;

        [Token(Token = "0x4010517")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ResourceRequest _003CloadingFile_003E5__3;

        [Token(Token = "0x4010518")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013200")]
        [Address(RVA = "0x1212A00", Offset = "0x1211400", VA = "0x181212A00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013200 token=0x6013200 RVA=0x1212A00");
        }

        [Token(Token = "0x6013201")]
        [Address(RVA = "0x1213A00", Offset = "0x1212400", VA = "0x181213A00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013201 token=0x6013201 RVA=0x1213A00");
        }
    }

    [Token(Token = "0x401050E")]
    public const string MAIN_PROFILE = "MainProfile";

    [Token(Token = "0x401050F")]
    public const string MAIN_PROFILE_IN_FOLDER = "LocalProfiles/MainProfile";

    [Token(Token = "0x4010510")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly List<DebugBotProfileChooser> PossibleTypes;

    [Token(Token = "0x4010511")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static int _j;

    [Token(Token = "0x4010512")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static int _profilesLoaded;

    [Token(Token = "0x60131FA")]
    [Address(RVA = "0x1211F00", Offset = "0x1210900", VA = "0x181211F00")]
    public static DebugBotProfileChooser GetRnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131FA token=0x60131FA RVA=0x1211F00");
    }

    [Token(Token = "0x60131FB")]
    [Address(RVA = "0x1211FA0", Offset = "0x12109A0", VA = "0x181211FA0")]
    static ProfileStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131FB token=0x60131FB RVA=0x1211FA0");
    }

    [Token(Token = "0x60131FC")]
    [Address(RVA = "0x12123D0", Offset = "0x1210DD0", VA = "0x1812123D0")]
    [AsyncStateMachine(typeof(_003CLoadProfile_003Ed__7))]
    internal static Task<Profile> LoadProfile(string fileName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131FC token=0x60131FC RVA=0x12123D0");
    }

    [Token(Token = "0x60131FD")]
    [Address(RVA = "0x1212560", Offset = "0x1210F60", VA = "0x181212560")]
    public static Task<Profile> GenerateProfile(BotCreationData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131FD token=0x60131FD RVA=0x1212560");
    }

    [Token(Token = "0x60131FE")]
    [Address(RVA = "0x1212600", Offset = "0x1211000", VA = "0x181212600")]
    public static Task<Profile> GenerateProfile(EPlayerSide side, DebugBotProfileChooser type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131FE token=0x60131FE RVA=0x1212600");
    }

    [Token(Token = "0x60131FF")]
    [Address(RVA = "0x1212790", Offset = "0x1211190", VA = "0x181212790")]
    internal static Task<Profile> GenerateProfile(EPlayerSide side, WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131FF token=0x60131FF RVA=0x1212790");
    }
}
