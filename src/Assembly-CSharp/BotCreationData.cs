// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000805")]
public class BotCreationData
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000806")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x4002EF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002EF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<BotCreationData> _003C_003Et__builder;

        [Token(Token = "0x4002EF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IGetProfileData profileData;

        [Token(Token = "0x4002EF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ITokenGetter token;

        [Token(Token = "0x4002EF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IBotCreator botCreator;

        [Token(Token = "0x4002EFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int count;

        [Token(Token = "0x4002EFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private BotCreationData _003Cdata_003E5__2;

        [Token(Token = "0x4002EFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<Profile> _003Cprofiles_003E5__3;

        [Token(Token = "0x4002EFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4002EFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private int _003CcountToSpawn_003E5__4;

        [Token(Token = "0x4002EFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        private int _003Ci_003E5__5;

        [Token(Token = "0x4002F00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<Profile> _003C_003Eu__2;

        [Token(Token = "0x60038F3")]
        [Address(RVA = "0x1C8C980", Offset = "0x1C8B380", VA = "0x181C8C980", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F3 token=0x60038F3 RVA=0x1C8C980");
        }

        [Token(Token = "0x60038F4")]
        [Address(RVA = "0x1C8D650", Offset = "0x1C8C050", VA = "0x181C8D650", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F4 token=0x60038F4 RVA=0x1C8D650");
        }
    }

    [Token(Token = "0x4002EE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private List<PositionNote> _positions;

    [Token(Token = "0x4002EEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public IGetProfileData _profileData;

    [Token(Token = "0x4002EEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private List<Profile> _profiles;

    [Token(Token = "0x4002EEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public int Id;

    [Token(Token = "0x4002EED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int _countClasses;

    [Token(Token = "0x4002EEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public static int ProfilesLoadingProcess;

    [Token(Token = "0x4002EEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private IBotCreator _botCreator;

    [Token(Token = "0x4002EF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private ITokenGetter _tokenGetter;

    [Token(Token = "0x4002EF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private HashSet<string> _profilesIdsHash;

    [Token(Token = "0x4002EF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static HashSet<string> _generatedHash;

    [Token(Token = "0x4002EF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static List<string> _idsAtProcess;

    [Token(Token = "0x4002EF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x17000958")]
    public bool SpawnStopped
    {
        [Token(Token = "0x60038D7")]
        [Address(RVA = "0x1C8A670", Offset = "0x1C89070", VA = "0x181C8A670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D7 token=0x60038D7 RVA=0x1C8A670"); }
    }

    [Token(Token = "0x17000959")]
    public bool KeepZoneOnSpawn
    {
        [Token(Token = "0x60038D8")]
        [Address(RVA = "0x1C8A6F0", Offset = "0x1C890F0", VA = "0x181C8A6F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D8 token=0x60038D8 RVA=0x1C8A6F0"); }
    }

    [Token(Token = "0x1700095A")]
    public EPlayerSide? Side
    {
        [Token(Token = "0x60038DC")]
        [Address(RVA = "0x1C8AED0", Offset = "0x1C898D0", VA = "0x181C8AED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038DC token=0x60038DC RVA=0x1C8AED0"); }
    }

    [Token(Token = "0x1700095B")]
    public BotSpawnParams SpawnParams
    {
        [Token(Token = "0x60038DD")]
        [Address(RVA = "0x1C8AF20", Offset = "0x1C89920", VA = "0x181C8AF20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038DD token=0x60038DD RVA=0x1C8AF20"); }
    }

    [Token(Token = "0x1700095C")]
    public int Count
    {
        [Token(Token = "0x60038DE")]
        [Address(RVA = "0x1C8AF70", Offset = "0x1C89970", VA = "0x181C8AF70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038DE token=0x60038DE RVA=0x1C8AF70"); }
    }

    [Token(Token = "0x1700095D")]
    public int CountPositions
    {
        [Token(Token = "0x60038DF")]
        [Address(RVA = "0x1C8AFC0", Offset = "0x1C899C0", VA = "0x181C8AFC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038DF token=0x60038DF RVA=0x1C8AFC0"); }
    }

    [Token(Token = "0x1700095E")]
    public List<Profile> Profiles
    {
        [Token(Token = "0x60038E0")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060038E0 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profiles;
        }
    }

    [Token(Token = "0x60038D9")]
    [Address(RVA = "0x1C8A740", Offset = "0x1C89140", VA = "0x181C8A740")]
    public static BotCreationData CreateWithoutProfile(IGetProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D9 token=0x60038D9 RVA=0x1C8A740");
    }

    [Token(Token = "0x60038DA")]
    [Address(RVA = "0x1C8A880", Offset = "0x1C89280", VA = "0x181C8A880")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__17))]
    public static Task<BotCreationData> Create(IGetProfileData profileData, IBotCreator botCreator, int count, ITokenGetter token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038DA token=0x60038DA RVA=0x1C8A880");
    }

    [Token(Token = "0x60038DB")]
    [Address(RVA = "0x1C8AAF0", Offset = "0x1C894F0", VA = "0x181C8AAF0")]
    protected BotCreationData(IGetProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038DB token=0x60038DB RVA=0x1C8AAF0");
    }

    [Token(Token = "0x60038E1")]
    [Address(RVA = "0x1C8B010", Offset = "0x1C89A10", VA = "0x181C8B010")]
    public bool IsValidSpawnType(WildSpawnType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E1 token=0x60038E1 RVA=0x1C8B010");
    }

    [Token(Token = "0x60038E2")]
    [Address(RVA = "0x1C8B070", Offset = "0x1C89A70", VA = "0x181C8B070")]
    public Profile ChooseProfile(List<Profile> simpleProfiles, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E2 token=0x60038E2 RVA=0x1C8B070");
    }

    [Token(Token = "0x60038E3")]
    [Address(RVA = "0x1C8B150", Offset = "0x1C89B50", VA = "0x181C8B150")]
    public bool IsBossOrFollowerByTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E3 token=0x60038E3 RVA=0x1C8B150");
    }

    [Token(Token = "0x60038E4")]
    [Address(RVA = "0x1C8B1A0", Offset = "0x1C89BA0", VA = "0x181C8B1A0")]
    public void AddProfiles(List<Profile> profiles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E4 token=0x60038E4 RVA=0x1C8B1A0");
    }

    [Token(Token = "0x60038E5")]
    [Address(RVA = "0x1C8B430", Offset = "0x1C89E30", VA = "0x181C8B430")]
    public void StopSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E5 token=0x60038E5 RVA=0x1C8B430");
    }

    [Token(Token = "0x60038E6")]
    [Address(RVA = "0x1C8B630", Offset = "0x1C8A030", VA = "0x181C8B630")]
    public void SpawnProfiles(List<Profile> profiles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E6 token=0x60038E6 RVA=0x1C8B630");
    }

    [Token(Token = "0x60038E7")]
    [Address(RVA = "0x1C8B8E0", Offset = "0x1C8A2E0", VA = "0x181C8B8E0")]
    public void RemoveProfile(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E7 token=0x60038E7 RVA=0x1C8B8E0");
    }

    [Token(Token = "0x60038E8")]
    [Address(RVA = "0x1C8B9A0", Offset = "0x1C8A3A0", VA = "0x181C8B9A0")]
    public void AddProfile(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E8 token=0x60038E8 RVA=0x1C8B9A0");
    }

    [Token(Token = "0x60038E9")]
    [Address(RVA = "0x1C8BAE0", Offset = "0x1C8A4E0", VA = "0x181C8BAE0")]
    public void SpawnProfile(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038E9 token=0x60038E9 RVA=0x1C8BAE0");
    }

    [Token(Token = "0x60038EA")]
    [Address(RVA = "0x1C8BC40", Offset = "0x1C8A640", VA = "0x181C8BC40")]
    public CountTypeBotWave[] PrepareToLoadBackend(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038EA token=0x60038EA RVA=0x1C8BC40");
    }

    [Token(Token = "0x60038EB")]
    [Address(RVA = "0x1C8BD10", Offset = "0x1C8A710", VA = "0x181C8BD10")]
    public string GetDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038EB token=0x60038EB RVA=0x1C8BD10");
    }

    [Token(Token = "0x60038EC")]
    [Address(RVA = "0x1C8BD60", Offset = "0x1C8A760", VA = "0x181C8BD60")]
    public bool IsSpawnOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038EC token=0x60038EC RVA=0x1C8BD60");
    }

    [Token(Token = "0x60038ED")]
    [Address(RVA = "0x1C8BDB0", Offset = "0x1C8A7B0", VA = "0x181C8BDB0")]
    public bool CanAtZoneByType(BotZone botZone, BotZonesLeaveController botsControllerZonesLeaveController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038ED token=0x60038ED RVA=0x1C8BDB0");
    }

    [Token(Token = "0x60038EE")]
    [Address(RVA = "0x1C8BE90", Offset = "0x1C8A890", VA = "0x181C8BE90")]
    public string GetDebugLocalName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038EE token=0x60038EE RVA=0x1C8BE90");
    }

    [Token(Token = "0x60038EF")]
    [Address(RVA = "0x1C8BEE0", Offset = "0x1C8A8E0", VA = "0x181C8BEE0")]
    public BotCreationData Separate(int spawnCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038EF token=0x60038EF RVA=0x1C8BEE0");
    }

    [Token(Token = "0x60038F0")]
    [Address(RVA = "0x1C8C3F0", Offset = "0x1C8ADF0", VA = "0x181C8C3F0")]
    public void AddPosition(Vector3 spawnPointPosition, int corePointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F0 token=0x60038F0 RVA=0x1C8C3F0");
    }

    [Token(Token = "0x60038F1")]
    [Address(RVA = "0x1C8C4D0", Offset = "0x1C8AED0", VA = "0x181C8C4D0")]
    public PositionNote GetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F1 token=0x60038F1 RVA=0x1C8C4D0");
    }

    [Token(Token = "0x60038F2")]
    [Address(RVA = "0x1C8C7B0", Offset = "0x1C8B1B0", VA = "0x181C8C7B0")]
    static BotCreationData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F2 token=0x60038F2 RVA=0x1C8C7B0");
    }
}
