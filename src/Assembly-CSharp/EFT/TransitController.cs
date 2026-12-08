// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Game.Spawning;
using EFT.Interactive;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x20018E3")]
public abstract class TransitController : IDisposable
{
    [Token(Token = "0x20018E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40093A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TransitController _003C_003E4__this;

        [Token(Token = "0x40093A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Player player;

        [Token(Token = "0x40093A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action _003C_003E9__0;

        [Token(Token = "0x6009E73")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E73 token=0x6009E73 RVA=0x6C2000");
        }

        [Token(Token = "0x6009E74")]
        [Address(RVA = "0x2591BB0", Offset = "0x25905B0", VA = "0x182591BB0")]
        internal void _003CHandleExits_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E74 token=0x6009E74 RVA=0x2591BB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018E5")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x40093A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TransitController controller;

        [Token(Token = "0x40093A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public List<ISpawnPoint> spawnPoints;
    }

    [Token(Token = "0x4009396")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected readonly TransitGlobalSettings settings;

    [Token(Token = "0x4009397")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected int _currentTransitPointId;

    [Token(Token = "0x4009398")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected Dictionary<int, TransitPoint> pointsById;

    [Token(Token = "0x4009399")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly Dictionary<string, int> transitPlayers;

    [Token(Token = "0x400939A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public readonly Dictionary<string, Transit> summonedTransits;

    [Token(Token = "0x400939B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public readonly Dictionary<string, LocationTransit> alreadyTransits;

    [Token(Token = "0x400939C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public readonly Dictionary<string, string> profileKeys;

    [Token(Token = "0x400939D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly Dictionary<string, EDateTime> profileTime;

    [Token(Token = "0x400939E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly List<LocationOrigin> locationOrigins;

    [Token(Token = "0x400939F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly HashSet<ISpawnPoint> usedSpawnPoints;

    [Token(Token = "0x40093A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public Action<TransitPoint, Player> OnPlayerEnter;

    [Token(Token = "0x40093A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Action<TransitPoint, Player> OnPlayerExit;

    [Token(Token = "0x40093A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public Action<ICollection<TransitPoint>> OnSetTimers;

    [Token(Token = "0x40093A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private TransferItemsController TransferItemsController__BackingField;

    [Token(Token = "0x17001836")]
    public TransferItemsController TransferItemsController
    {
        [Token(Token = "0x6009E4F")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009E4F nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransferItemsController__BackingField;
        }
        [Token(Token = "0x6009E50")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E50 token=0x6009E50 RVA=0x722910"); }
    }

    [Token(Token = "0x6009E51")]
    [Address(RVA = "0x258DDC0", Offset = "0x258C7C0", VA = "0x18258DDC0")]
    protected TransitController(TransitGlobalSettings settings, LocationSettings.Location.TransitParameters[] parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E51 token=0x6009E51 RVA=0x258DDC0");
    }

    [Token(Token = "0x6009E52")]
    [Address(RVA = "0x258E490", Offset = "0x258CE90", VA = "0x18258E490")]
    private void InitTransitPoints(LocationSettings.Location.TransitParameters[] parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E52 token=0x6009E52 RVA=0x258E490");
    }

    [Token(Token = "0x6009E53")]
    [Address(RVA = "0x258E8A0", Offset = "0x258D2A0", VA = "0x18258E8A0")]
    private void InitLocationOrigins()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E53 token=0x6009E53 RVA=0x258E8A0");
    }

    [Token(Token = "0x6009E54")]
    [Address(RVA = "0x258EAD0", Offset = "0x258D4D0", VA = "0x18258EAD0")]
    protected void HandleExits(ICollection<TransitPoint> activePoints, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E54 token=0x6009E54 RVA=0x258EAD0");
    }

    [Token(Token = "0x6009E55")]
    [Address(RVA = "0x258F0C0", Offset = "0x258DAC0", VA = "0x18258F0C0")]
    public void EnablePoints(bool exceptEvents = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E55 token=0x6009E55 RVA=0x258F0C0");
    }

    [Token(Token = "0x6009E56")]
    [Address(RVA = "0x258F350", Offset = "0x258DD50", VA = "0x18258F350")]
    public void PauseEventPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E56 token=0x6009E56 RVA=0x258F350");
    }

    [Token(Token = "0x6009E57")]
    [Address(RVA = "0x258F5A0", Offset = "0x258DFA0", VA = "0x18258F5A0")]
    public static void DisableTransitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E57 token=0x6009E57 RVA=0x258F5A0");
    }

    [Token(Token = "0x6009E58")]
    public static bool Exist<T>(out T transitController)
        where T : TransitController
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E58 token=0x6009E58 RVA=unavailable");
    }

    [Token(Token = "0x6009E59")]
    [Address(RVA = "0x258F7B0", Offset = "0x258E1B0", VA = "0x18258F7B0")]
    public static bool IsTransit(string profileId, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E59 token=0x6009E59 RVA=0x258F7B0");
    }

    [Token(Token = "0x6009E5A")]
    [Address(RVA = "0x258F840", Offset = "0x258E240", VA = "0x18258F840")]
    public bool IsTransitPlayer(string profileId, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E5A token=0x6009E5A RVA=0x258F840");
    }

    [Token(Token = "0x6009E5B")]
    [Address(RVA = "0x258F8F0", Offset = "0x258E2F0", VA = "0x18258F8F0")]
    public static bool IsTransit(string profileId, out string location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E5B token=0x6009E5B RVA=0x258F8F0");
    }

    [Token(Token = "0x6009E5C")]
    [Address(RVA = "0x258F9C0", Offset = "0x258E3C0", VA = "0x18258F9C0")]
    public bool IsTransitPlayer(string profileId, out string location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E5C token=0x6009E5C RVA=0x258F9C0");
    }

    [Token(Token = "0x6009E5D")]
    [Address(RVA = "0x258FB40", Offset = "0x258E540", VA = "0x18258FB40")]
    public static bool TryGetTransitSpawnPoint(
        string profileId,
        List<ISpawnPoint> spawnPoints,
        IReadOnlyCollection<IPlayer> avoidPlayers,
        out ISpawnPoint spawnPoint,
        out string log
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E5D token=0x6009E5D RVA=0x258FB40");
    }

    [Token(Token = "0x6009E5E")]
    [Address(RVA = "0x2590380", Offset = "0x258ED80", VA = "0x182590380")]
    private ISpawnPoint GetClosestSpawn(
        IEnumerable<ISpawnPoint> spawnPoints,
        LocationOrigin origin,
        IReadOnlyCollection<IPlayer> avoidPlayers
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E5E token=0x6009E5E RVA=0x2590380");
    }

    [Token(Token = "0x6009E5F")]
    [Address(RVA = "0x2590680", Offset = "0x258F080", VA = "0x182590680")]
    private bool IsInUsedSpawnPointsDistance(ISpawnPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E5F token=0x6009E5F RVA=0x2590680");
    }

    [Token(Token = "0x6009E60")]
    [Address(RVA = "0x2590910", Offset = "0x258F310", VA = "0x182590910")]
    private static bool IsInAvoidPlayersDistance(IEnumerable<IPlayer> avoidPlayers, ISpawnPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E60 token=0x6009E60 RVA=0x2590910");
    }

    [Token(Token = "0x6009E61")]
    [Address(RVA = "0x2590BD0", Offset = "0x258F5D0", VA = "0x182590BD0")]
    private bool TryGetLocationOrigin(string location, out LocationOrigin origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E61 token=0x6009E61 RVA=0x2590BD0");
    }

    [Token(Token = "0x6009E62")]
    [Address(RVA = "0x2590E20", Offset = "0x258F820", VA = "0x182590E20")]
    public bool TryGetMarathon(MongoID profileId, out Transit transit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E62 token=0x6009E62 RVA=0x2590E20");
    }

    [Token(Token = "0x6009E63")]
    [Address(RVA = "0x2590F10", Offset = "0x258F910", VA = "0x182590F10", Slot = "5")]
    protected virtual bool DisableExits(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E63 token=0x6009E63 RVA=0x2590F10");
    }

    [Token(Token = "0x6009E64")]
    [Address(RVA = "0x2590F90", Offset = "0x258F990", VA = "0x182590F90", Slot = "6")]
    protected virtual bool EnableExits(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E64 token=0x6009E64 RVA=0x2590F90");
    }

    [Token(Token = "0x6009E65")]
    [Address(RVA = "0x2591000", Offset = "0x258FA00", VA = "0x182591000")]
    public InteractWithTransitPacket GetInteractPacket(int transitPointId, string keyId, EDateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E65 token=0x6009E65 RVA=0x2591000");
    }

    [Token(Token = "0x6009E66")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void InteractWithTransit(Player player, InteractWithTransitPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E66 token=0x6009E66 RVA=0x6C2000");
    }

    [Token(Token = "0x6009E67")]
    public abstract void InactivePointNotification(int playerId, int pointId);

    [Token(Token = "0x6009E68")]
    public abstract void Sizes(int pointId, Dictionary<int, byte> sizes);

    [Token(Token = "0x6009E69")]
    public abstract void Timers(int pointId, Dictionary<int, ushort> timers);

    [Token(Token = "0x6009E6A")]
    [Address(RVA = "0x2591080", Offset = "0x258FA80", VA = "0x182591080", Slot = "11")]
    public virtual Task Transit(TransitPoint point, int playersCount, string hash, Dictionary<string, ProfileKey> keys, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E6A token=0x6009E6A RVA=0x2591080");
    }

    [Token(Token = "0x6009E6B")]
    [Address(RVA = "0x2591120", Offset = "0x258FB20", VA = "0x182591120", Slot = "12")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E6B token=0x6009E6B RVA=0x2591120");
    }

    [Token(Token = "0x6009E6C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public virtual void AccessNotGranted(Player player, IEnumerable<string> reasons)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E6C token=0x6009E6C RVA=0x6C2000");
    }

    [Token(Token = "0x6009E6D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public virtual void OverGroupSize(Player player, TransitPoint transitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E6D token=0x6009E6D RVA=0x6C2000");
    }

    [Token(Token = "0x6009E6E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public virtual void TransitRequirementFailed(Player player, TransitPoint transitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E6E token=0x6009E6E RVA=0x6C2000");
    }

    [Token(Token = "0x6009E6F")]
    [Address(RVA = "0x25912E0", Offset = "0x258FCE0", VA = "0x1825912E0")]
    private void TryInitRequirementReferences(TransitPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E6F token=0x6009E6F RVA=0x25912E0");
    }

    [Token(Token = "0x6009E70")]
    [Address(RVA = "0x2591890", Offset = "0x2590290", VA = "0x182591890")]
    private static void TryInitCompletedQuestRequirement(TransitPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E70 token=0x6009E70 RVA=0x2591890");
    }

    [Token(Token = "0x6009E71")]
    [Address(RVA = "0x2591980", Offset = "0x2590380", VA = "0x182591980")]
    protected int GetCurrentPointMaxGroupSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E71 token=0x6009E71 RVA=0x2591980");
    }

    [Token(Token = "0x6009E72")]
    [Address(RVA = "0x2591A20", Offset = "0x2590420", VA = "0x182591A20")]
    [CompilerGenerated]
    private static bool _003CTryGetTransitSpawnPoint_003Eg__SpawnPointsWithoutUsed_007C29_0(ref _003C_003Ec__DisplayClass29_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E72 token=0x6009E72 RVA=0x2591A20");
    }
}
