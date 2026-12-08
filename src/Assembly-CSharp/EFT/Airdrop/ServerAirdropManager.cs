// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT.Airdrop;

[Token(Token = "0x20027EF")]
public sealed class ServerAirdropManager : AirdropManager
{
    [Serializable]
    [Token(Token = "0x20027F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DF76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DF77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, IEnumerable<ResourceKey>> _003C_003E9__33_0;

        [Token(Token = "0x600F96B")]
        [Address(RVA = "0xE641C0", Offset = "0xE62BC0", VA = "0x180E641C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F96B token=0x600F96B RVA=0xE641C0");
        }

        [Token(Token = "0x600F96C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F96C token=0x600F96C RVA=0x6C2000");
        }

        [Token(Token = "0x600F96D")]
        [Address(RVA = "0x97C5A0", Offset = "0x97AFA0", VA = "0x18097C5A0")]
        internal IEnumerable<ResourceKey> _003CInitContainerLoot_003Eb__33_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F96D token=0x600F96D RVA=0x97C5A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20027F1")]
    [CompilerGenerated]
    private struct _003CInitContainerLoot_003Ed__33 : IAsyncStateMachine
    {
        [Token(Token = "0x400DF78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DF79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400DF7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string lootTemplateId;

        [Token(Token = "0x400DF7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AirdropSynchronizableObject container;

        [Token(Token = "0x400DF7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<AirdropContainerData>> _003C_003Eu__1;

        [Token(Token = "0x400DF7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600F96E")]
        [Address(RVA = "0xE64260", Offset = "0xE62C60", VA = "0x180E64260", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F96E token=0x600F96E RVA=0xE64260");
        }

        [Token(Token = "0x600F96F")]
        [Address(RVA = "0xE64D60", Offset = "0xE63760", VA = "0x180E64D60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F96F token=0x600F96F RVA=0xE64D60");
        }
    }

    [Token(Token = "0x400DF6C")]
    private const float AIRDROP_EVENT_THRESHOLD = 120f;

    [Token(Token = "0x400DF6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private long _lastAirdropEventTime;

    [Token(Token = "0x400DF6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _nextSpawnAirdropTime;

    [Token(Token = "0x400DF6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private float _nextAirdropTimeByFlare;

    [Token(Token = "0x400DF70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private float _currentAirdropsCount;

    [Token(Token = "0x400DF71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private List<Vector3> _projectileSuccessPositions;

    [Token(Token = "0x400DF72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CanBeNull]
    private string _overrideLootTemplateId;

    [Token(Token = "0x400DF73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private float _planeAirdropStart;

    [Token(Token = "0x400DF74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private float _planeAirdropMax;

    [Token(Token = "0x400DF75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _airdropsEnabled;

    [Token(Token = "0x17002468")]
    private float PlaneAirdropCooldown
    {
        [Token(Token = "0x600F958")]
        [Address(RVA = "0xE626A0", Offset = "0xE610A0", VA = "0x180E626A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F958 token=0x600F958 RVA=0xE626A0"); }
    }

    [Token(Token = "0x17002469")]
    private float PlaneAirdropEnd
    {
        [Token(Token = "0x600F959")]
        [Address(RVA = "0xE62720", Offset = "0xE61120", VA = "0x180E62720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F959 token=0x600F959 RVA=0xE62720"); }
    }

    [Token(Token = "0x1700246A")]
    private float PlaneAirdropChance
    {
        [Token(Token = "0x600F95A")]
        [Address(RVA = "0xE62740", Offset = "0xE61140", VA = "0x180E62740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F95A token=0x600F95A RVA=0xE62740"); }
    }

    [Token(Token = "0x1700246B")]
    private int MinPlayersCountToSpawnAirdrop
    {
        [Token(Token = "0x600F95B")]
        [Address(RVA = "0xE62760", Offset = "0xE61160", VA = "0x180E62760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F95B token=0x600F95B RVA=0xE62760"); }
    }

    [Token(Token = "0x1700246C")]
    private int UnsuccessfulTryPenalty
    {
        [Token(Token = "0x600F95C")]
        [Address(RVA = "0xE62780", Offset = "0xE61180", VA = "0x180E62780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F95C token=0x600F95C RVA=0xE62780"); }
    }

    [Token(Token = "0x1700246D")]
    private int PlaneAirdropFlareWait
    {
        [Token(Token = "0x600F95D")]
        [Address(RVA = "0xE627A0", Offset = "0xE611A0", VA = "0x180E627A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F95D token=0x600F95D RVA=0xE627A0"); }
    }

    [Token(Token = "0x1700246E")]
    private bool CanSummonAirdrop
    {
        [Token(Token = "0x600F95E")]
        [Address(RVA = "0xE62820", Offset = "0xE61220", VA = "0x180E62820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F95E token=0x600F95E RVA=0xE62820"); }
    }

    [Token(Token = "0x600F95F")]
    [Address(RVA = "0xE62880", Offset = "0xE61280", VA = "0x180E62880", Slot = "5")]
    public override void Init(bool enabledAirdrops)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F95F token=0x600F95F RVA=0xE62880");
    }

    [Token(Token = "0x600F960")]
    [Address(RVA = "0xE62AF0", Offset = "0xE614F0", VA = "0x180E62AF0")]
    private void OnCachedParametersUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F960 token=0x600F960 RVA=0xE62AF0");
    }

    [Token(Token = "0x600F961")]
    [Address(RVA = "0xE62B90", Offset = "0xE61590", VA = "0x180E62B90", Slot = "7")]
    public override void AirdropEvent(long buttonClickLastTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F961 token=0x600F961 RVA=0xE62B90");
    }

    [Token(Token = "0x600F962")]
    [Address(RVA = "0xE62D70", Offset = "0xE61770", VA = "0x180E62D70")]
    private bool HasLeftPlayersCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F962 token=0x600F962 RVA=0xE62D70");
    }

    [Token(Token = "0x600F963")]
    [Address(RVA = "0xE63070", Offset = "0xE61A70", VA = "0x180E63070", Slot = "6")]
    public override void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F963 token=0x600F963 RVA=0xE63070");
    }

    [Token(Token = "0x600F964")]
    [Address(RVA = "0xE63490", Offset = "0xE61E90", VA = "0x180E63490")]
    private void UpdateCachedAirdropParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F964 token=0x600F964 RVA=0xE63490");
    }

    [Token(Token = "0x600F965")]
    [Address(RVA = "0xE63580", Offset = "0xE61F80", VA = "0x180E63580")]
    private void UpdateAirdropTimers(float airdropDeltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F965 token=0x600F965 RVA=0xE63580");
    }

    [Token(Token = "0x600F966")]
    [Address(RVA = "0xE635E0", Offset = "0xE61FE0", VA = "0x180E635E0")]
    private Vector3 GetEquidistantPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F966 token=0x600F966 RVA=0xE635E0");
    }

    [Token(Token = "0x600F967")]
    [Address(RVA = "0xE63A20", Offset = "0xE62420", VA = "0x180E63A20")]
    public void FlareSuccessEventHandler(string profileId, Vector3 position, string lootTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F967 token=0x600F967 RVA=0xE63A20");
    }

    [Token(Token = "0x600F968")]
    [Address(RVA = "0xE63E90", Offset = "0xE62890", VA = "0x180E63E90", Slot = "10")]
    [AsyncStateMachine(typeof(_003CInitContainerLoot_003Ed__33))]
    public override Task<bool> InitContainerLoot(AirdropSynchronizableObject container, string lootTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F968 token=0x600F968 RVA=0xE63E90");
    }

    [Token(Token = "0x600F969")]
    [Address(RVA = "0xE64080", Offset = "0xE62A80", VA = "0x180E64080", Slot = "11")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F969 token=0x600F969 RVA=0xE64080");
    }

    [Token(Token = "0x600F96A")]
    [Address(RVA = "0xE640F0", Offset = "0xE62AF0", VA = "0x180E640F0")]
    public ServerAirdropManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F96A token=0x600F96A RVA=0xE640F0");
    }
}
