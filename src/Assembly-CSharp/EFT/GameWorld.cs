// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.RadioSystem;
using CommonAssets.Scripts.ArtilleryShelling.Client;
using CommonAssets.Scripts.Cutscenes;
using CommonAssets.Scripts.Game;
using Diz.DependencyManager;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.BufferZone;
using EFT.Game.Spawning;
using EFT.GameTriggers;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.NextObservedPlayer;
using EFT.Passcodes;
using EFT.Quests;
using EFT.SynchronizableObjects;
using EFT.Vehicle;
using EFT.VolumePropagation;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Systems.Effects;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001719")]
[ScriptOrder(-2000)]
public abstract class GameWorld
    : MonoBehaviour,
        IGameLevel,
        IPlayersCollection,
        IEnumerable<IPlayer>,
        IEnumerable,
        IDisposable,
        ISyncEnvironment
{
    [Token(Token = "0x200171A")]
    public struct ItemOwnerWorldData
    {
        [Token(Token = "0x4008A7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Transform Transform;

        [Token(Token = "0x4008A7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool DoNotPerformPickUpValidation;

        [Token(Token = "0x4008A7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IItemOwner ItemOwner;
    }

    [Token(Token = "0x200171B")]
    private enum EPlayerTickOperation
    {
        [Token(Token = "0x4008A7E")]
        MainQueue,

        [Token(Token = "0x4008A7F")]
        OppositeQueue,

        [Token(Token = "0x4008A80")]
        AfterMainTick,
    }

    [Token(Token = "0x200171C")]
    public class ItemOwnerNotFoundError : Error
    {
        [Token(Token = "0x4008A81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly string ItemOwnerId;

        [Token(Token = "0x6009747")]
        [Address(RVA = "0x2511F10", Offset = "0x2510910", VA = "0x182511F10")]
        public ItemOwnerNotFoundError(string itemOwnerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009747 token=0x6009747 RVA=0x2511F10");
        }

        [Token(Token = "0x6009748")]
        [Address(RVA = "0x2511FB0", Offset = "0x25109B0", VA = "0x182511FB0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009748 token=0x6009748 RVA=0x2511FB0");
        }
    }

    [Token(Token = "0x200171D")]
    public class ItemAddressNotFoundError : Error
    {
        [Token(Token = "0x4008A82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly string _parentId;

        [Token(Token = "0x4008A83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly string _containerId;

        [Token(Token = "0x6009749")]
        [Address(RVA = "0x2512000", Offset = "0x2510A00", VA = "0x182512000")]
        public ItemAddressNotFoundError(string parentId, string containerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009749 token=0x6009749 RVA=0x2512000");
        }

        [Token(Token = "0x600974A")]
        [Address(RVA = "0x2512110", Offset = "0x2510B10", VA = "0x182512110", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600974A token=0x600974A RVA=0x2512110");
        }
    }

    [Token(Token = "0x200171E")]
    public class ItemNotFoundError : Error
    {
        [Token(Token = "0x4008A84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly string ItemId;

        [Token(Token = "0x600974B")]
        [Address(RVA = "0x2512180", Offset = "0x2510B80", VA = "0x182512180")]
        public ItemNotFoundError(string itemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600974B token=0x600974B RVA=0x2512180");
        }

        [Token(Token = "0x600974C")]
        [Address(RVA = "0x2512220", Offset = "0x2510C20", VA = "0x182512220", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600974C token=0x600974C RVA=0x2512220");
        }
    }

    [Token(Token = "0x200171F")]
    public sealed class ItemTooFarError : Error
    {
        [Token(Token = "0x4008A85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x4008A86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Vector3 PlayerPosition;

        [Token(Token = "0x4008A87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public readonly Vector3 ItemPosition;

        [Token(Token = "0x600974D")]
        [Address(RVA = "0x2512270", Offset = "0x2510C70", VA = "0x182512270")]
        public ItemTooFarError(Item item, Vector3 playerPosition, Vector3 itemPosition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600974D token=0x600974D RVA=0x2512270");
        }

        [Token(Token = "0x600974E")]
        [Address(RVA = "0x2512350", Offset = "0x2510D50", VA = "0x182512350", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600974E token=0x600974E RVA=0x2512350");
        }
    }

    [Token(Token = "0x2001720")]
    public class ItemOwnerCandidateWallHackError : Error
    {
        [Token(Token = "0x4008A88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly IItemOwner ItemOwner;

        [Token(Token = "0x4008A89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Item Item;

        [Token(Token = "0x4008A8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly Vector3 OwnerPosition;

        [Token(Token = "0x4008A8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public readonly Vector3 ItemPosition;

        [Token(Token = "0x4008A8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string ColliderName;

        [Token(Token = "0x600974F")]
        [Address(RVA = "0x2512450", Offset = "0x2510E50", VA = "0x182512450")]
        public ItemOwnerCandidateWallHackError(
            IItemOwner itemOwner,
            Item item,
            Vector3 ownerPosition,
            Vector3 itemPosition,
            string colliderName
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600974F token=0x600974F RVA=0x2512450");
        }

        [Token(Token = "0x6009750")]
        [Address(RVA = "0x25125E0", Offset = "0x2510FE0", VA = "0x1825125E0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009750 token=0x6009750 RVA=0x25125E0");
        }
    }

    [Token(Token = "0x2001721")]
    public sealed class TransferBetweenAlivePlayersError : Error
    {
        [Token(Token = "0x4008A8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x4008A8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Player CurrentPlayer;

        [Token(Token = "0x4008A8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CanBeNull]
        public readonly Player FromPlayer;

        [Token(Token = "0x4008A90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CanBeNull]
        public readonly Player ToPlayer;

        [Token(Token = "0x4008A91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public readonly bool KnownDirection;

        [Token(Token = "0x6009751")]
        [Address(RVA = "0x2512840", Offset = "0x2511240", VA = "0x182512840")]
        public TransferBetweenAlivePlayersError(Player currentPlayer, Item item, [CanBeNull] Player fromPlayer, [CanBeNull] Player toPlayer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009751 token=0x6009751 RVA=0x2512840");
        }

        [Token(Token = "0x6009752")]
        [Address(RVA = "0x2512A00", Offset = "0x2511400", VA = "0x182512A00")]
        public TransferBetweenAlivePlayersError(Player currentPlayer, Player anotherPlayer, Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009752 token=0x6009752 RVA=0x2512A00");
        }

        [Token(Token = "0x6009753")]
        [Address(RVA = "0x2512B70", Offset = "0x2511570", VA = "0x182512B70", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009753 token=0x6009753 RVA=0x2512B70");
        }

        [Token(Token = "0x6009754")]
        [Address(RVA = "0x2512E10", Offset = "0x2511810", VA = "0x182512E10")]
        [CompilerGenerated]
        private string _003CToString_003Eg__PlayerToString_007C7_0(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009754 token=0x6009754 RVA=0x2512E10");
        }
    }

    [Token(Token = "0x2001722")]
    public sealed class InventoryTransferError : Error
    {
        [Token(Token = "0x4008A92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Player Player;

        [Token(Token = "0x6009755")]
        [Address(RVA = "0x2513030", Offset = "0x2511A30", VA = "0x182513030")]
        public InventoryTransferError(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009755 token=0x6009755 RVA=0x2513030");
        }

        [Token(Token = "0x6009756")]
        [Address(RVA = "0x25130D0", Offset = "0x2511AD0", VA = "0x1825130D0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009756 token=0x6009756 RVA=0x25130D0");
        }
    }

    [Token(Token = "0x2001723")]
    public sealed class TryToPickUpOneOffBreakWeaponError : Error
    {
        [Token(Token = "0x4008A93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Player Player;

        [Token(Token = "0x6009757")]
        [Address(RVA = "0x2513140", Offset = "0x2511B40", VA = "0x182513140")]
        public TryToPickUpOneOffBreakWeaponError(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009757 token=0x6009757 RVA=0x2513140");
        }

        [Token(Token = "0x6009758")]
        [Address(RVA = "0x25131E0", Offset = "0x2511BE0", VA = "0x1825131E0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009758 token=0x6009758 RVA=0x25131E0");
        }
    }

    [Token(Token = "0x2001724")]
    public class ItemOwnerNullError : Error
    {
        [Token(Token = "0x4008A94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x6009759")]
        [Address(RVA = "0x2513250", Offset = "0x2511C50", VA = "0x182513250")]
        public ItemOwnerNullError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009759 token=0x6009759 RVA=0x2513250");
        }

        [Token(Token = "0x600975A")]
        [Address(RVA = "0x25132F0", Offset = "0x2511CF0", VA = "0x1825132F0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600975A token=0x600975A RVA=0x25132F0");
        }
    }

    [Token(Token = "0x2001725")]
    public class ItemOwnerCandidateTooFarError : Error
    {
        [Token(Token = "0x4008A95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly IItemOwner ItemOwner;

        [Token(Token = "0x4008A96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Item Item;

        [Token(Token = "0x4008A97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly Vector3 OwnerPosition;

        [Token(Token = "0x4008A98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public readonly Vector3 ItemPosition;

        [Token(Token = "0x600975B")]
        [Address(RVA = "0x2513370", Offset = "0x2511D70", VA = "0x182513370")]
        public ItemOwnerCandidateTooFarError(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600975B token=0x600975B RVA=0x2513370");
        }

        [Token(Token = "0x600975C")]
        [Address(RVA = "0x25134B0", Offset = "0x2511EB0", VA = "0x1825134B0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600975C token=0x600975C RVA=0x25134B0");
        }
    }

    [Token(Token = "0x2001726")]
    public class ItemOwnerCandidateCantFindLootError : Error
    {
        [Token(Token = "0x4008A99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly IItemOwner ItemOwner;

        [Token(Token = "0x4008A9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Item Item;

        [Token(Token = "0x4008A9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly Vector3 OwnerPosition;

        [Token(Token = "0x4008A9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public readonly Vector3 ItemPosition;

        [Token(Token = "0x600975D")]
        [Address(RVA = "0x25136D0", Offset = "0x25120D0", VA = "0x1825136D0")]
        public ItemOwnerCandidateCantFindLootError(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600975D token=0x600975D RVA=0x25136D0");
        }

        [Token(Token = "0x600975E")]
        [Address(RVA = "0x2513810", Offset = "0x2512210", VA = "0x182513810", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600975E token=0x600975E RVA=0x2513810");
        }
    }

    [Serializable]
    [Token(Token = "0x2001727")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4008A9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4008A9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<IPlayer, bool> _003C_003E9__172_0;

        [Token(Token = "0x4008A9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, ResourceKey> _003C_003E9__251_0;

        [Token(Token = "0x4008AA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<IStaticLoot, bool> _003C_003E9__257_0;

        [Token(Token = "0x4008AA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Transform, string> _003C_003E9__263_1;

        [Token(Token = "0x4008AA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Item, MongoID> _003C_003E9__310_2;

        [Token(Token = "0x4008AA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Quest, bool> _003C_003E9__310_3;

        [Token(Token = "0x4008AA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<(Item item, ItemOwnerWorldData data), Item> _003C_003E9__329_0;

        [Token(Token = "0x4008AA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<TrajectoryCalculator> _003C_003E9__352_0;

        [Token(Token = "0x4008AA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Action<TrajectoryCalculator> _003C_003E9__352_1;

        [Token(Token = "0x600975F")]
        [Address(RVA = "0x2513A30", Offset = "0x2512430", VA = "0x182513A30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600975F token=0x600975F RVA=0x2513A30");
        }

        [Token(Token = "0x6009760")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009760 token=0x6009760 RVA=0x6C2000");
        }

        [Token(Token = "0x6009761")]
        [Address(RVA = "0x2513AD0", Offset = "0x25124D0", VA = "0x182513AD0")]
        internal bool _003CGetEnumerator_003Eb__172_0(IPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009761 token=0x6009761 RVA=0x2513AD0");
        }

        [Token(Token = "0x6009762")]
        [Address(RVA = "0x2513B50", Offset = "0x2512550", VA = "0x182513B50")]
        internal ResourceKey _003CInitLevel_003Eb__251_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009762 token=0x6009762 RVA=0x2513B50");
        }

        [Token(Token = "0x6009763")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CDestroyBadLootContainers_003Eb__257_0(IStaticLoot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009763 token=0x6009763 RVA=0x76A2A0");
        }

        [Token(Token = "0x6009764")]
        [Address(RVA = "0x1D7B520", Offset = "0x1D79F20", VA = "0x181D7B520")]
        internal string _003CDestroyContainers_003Eb__263_1(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009764 token=0x6009764 RVA=0x1D7B520");
        }

        [Token(Token = "0x6009765")]
        [Address(RVA = "0x1113480", Offset = "0x1111E80", VA = "0x181113480")]
        internal MongoID _003CManageQuestLoot_003Eb__310_2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009765 token=0x6009765 RVA=0x1113480");
        }

        [Token(Token = "0x6009766")]
        [Address(RVA = "0x2513BF0", Offset = "0x25125F0", VA = "0x182513BF0")]
        internal bool _003CManageQuestLoot_003Eb__310_3(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009766 token=0x6009766 RVA=0x2513BF0");
        }

        [Token(Token = "0x6009767")]
        [Address(RVA = "0x12044A0", Offset = "0x1202EA0", VA = "0x1812044A0")]
        internal Item _003CFindItemById_003Eb__329_0((Item item, ItemOwnerWorldData data) e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009767 token=0x6009767 RVA=0x12044A0");
        }

        [Token(Token = "0x6009768")]
        [Address(RVA = "0x2513C40", Offset = "0x2512640", VA = "0x182513C40")]
        internal TrajectoryCalculator _003C_002Ector_003Eb__352_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009768 token=0x6009768 RVA=0x2513C40");
        }

        [Token(Token = "0x6009769")]
        [Address(RVA = "0x2513C80", Offset = "0x2512680", VA = "0x182513C80")]
        internal void _003C_002Ector_003Eb__352_1(TrajectoryCalculator calculator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009769 token=0x6009769 RVA=0x2513C80");
        }
    }

    [Token(Token = "0x2001728")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass252_0
    {
        [Token(Token = "0x4008AA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x600976A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass252_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600976A token=0x600976A RVA=0x6C2000");
        }

        [Token(Token = "0x600976B")]
        [Address(RVA = "0x101A740", Offset = "0x1019140", VA = "0x18101A740")]
        internal bool _003CDestroyLoot_003Eb__0(LootItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600976B token=0x600976B RVA=0x101A740");
        }
    }

    [Token(Token = "0x2001729")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass260_0
    {
        [Token(Token = "0x4008AA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string lootId;

        [Token(Token = "0x600976C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass260_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600976C token=0x600976C RVA=0x6C2000");
        }

        [Token(Token = "0x600976D")]
        [Address(RVA = "0x2513DB0", Offset = "0x25127B0", VA = "0x182513DB0")]
        internal bool _003CSpawnLoot_003Eb__0(IStaticLoot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600976D token=0x600976D RVA=0x2513DB0");
        }
    }

    [Token(Token = "0x200172A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass262_0
    {
        [Token(Token = "0x4008AA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GameWorld _003C_003E4__this;

        [Token(Token = "0x4008AAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string id;

        [Token(Token = "0x600976E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass262_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600976E token=0x600976E RVA=0x6C2000");
        }

        [Token(Token = "0x600976F")]
        [Address(RVA = "0x2513E60", Offset = "0x2512860", VA = "0x182513E60")]
        internal void _003CDevelopSetContainerVisibility_003Eg__DeleteContainer_007C0(LootableContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600976F token=0x600976F RVA=0x2513E60");
        }

        [Token(Token = "0x6009770")]
        [Address(RVA = "0x25141F0", Offset = "0x2512BF0", VA = "0x1825141F0")]
        internal bool _003CDevelopSetContainerVisibility_003Eb__1(LootableContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009770 token=0x6009770 RVA=0x25141F0");
        }
    }

    [Token(Token = "0x200172B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass263_0
    {
        [Token(Token = "0x4008AAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IStaticLoot staticLootSpawn;

        [Token(Token = "0x6009771")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass263_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009771 token=0x6009771 RVA=0x6C2000");
        }

        [Token(Token = "0x6009772")]
        [Address(RVA = "0x2514250", Offset = "0x2512C50", VA = "0x182514250")]
        internal bool _003CDestroyContainers_003Eb__0(JsonLootItem lootItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009772 token=0x6009772 RVA=0x2514250");
        }
    }

    [Token(Token = "0x200172C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass303_0
    {
        [Token(Token = "0x4008AAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x6009773")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass303_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009773 token=0x6009773 RVA=0x6C2000");
        }

        [Token(Token = "0x6009774")]
        [Address(RVA = "0x2514300", Offset = "0x2512D00", VA = "0x182514300")]
        internal bool _003CFindStationaryWeapon_003Eb__0(StationaryWeapon x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009774 token=0x6009774 RVA=0x2514300");
        }
    }

    [Token(Token = "0x200172D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass305_0
    {
        [Token(Token = "0x4008AAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string itemId;

        [Token(Token = "0x6009775")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass305_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009775 token=0x6009775 RVA=0x6C2000");
        }

        [Token(Token = "0x6009776")]
        [Address(RVA = "0x2514360", Offset = "0x2512D60", VA = "0x182514360")]
        internal bool _003CFindStationaryWeaponByItemId_003Eb__0(StationaryWeapon x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009776 token=0x6009776 RVA=0x2514360");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200172E")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass310_0
    {
        [Token(Token = "0x4008AAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Player player;

        [Token(Token = "0x4008AAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Dictionary<string, QuestStatusData> playerQuestStatusDict;
    }

    [Token(Token = "0x200172F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass328_0
    {
        [Token(Token = "0x4008AB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string ownerId;

        [Token(Token = "0x6009777")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass328_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009777 token=0x6009777 RVA=0x6C2000");
        }

        [Token(Token = "0x6009778")]
        [Address(RVA = "0x25143E0", Offset = "0x2512DE0", VA = "0x1825143E0")]
        internal bool _003CFindOwnerWithWorldData_003Eb__0(KeyValuePair<IItemOwner, ItemOwnerWorldData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009778 token=0x6009778 RVA=0x25143E0");
        }
    }

    [Token(Token = "0x2001730")]
    [CompilerGenerated]
    private sealed class _003CGetParentList_003Ed__264
        : IEnumerable<Transform>,
            IEnumerable,
            IEnumerator<Transform>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4008AB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008AB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Transform _003C_003E2__current;

        [Token(Token = "0x4008AB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4008AB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Transform transform;

        [Token(Token = "0x4008AB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Transform _003C_003E3__transform;

        [Token(Token = "0x170016BA")]
        private Transform System_002ECollections_002EGeneric_002EIEnumerator_003CUnityEngine_002ETransform_003E_002ECurrent
        {
            [Token(Token = "0x600977C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600977C token=0x600977C RVA=0x765DD0"); }
        }

        [Token(Token = "0x170016BB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600977E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600977E token=0x600977E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6009779")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetParentList_003Ed__264(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009779 token=0x6009779 RVA=0x76B320");
        }

        [Token(Token = "0x600977A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600977A token=0x600977A RVA=0x6C2000");
        }

        [Token(Token = "0x600977B")]
        [Address(RVA = "0x25144A0", Offset = "0x2512EA0", VA = "0x1825144A0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600977B token=0x600977B RVA=0x25144A0");
        }

        [Token(Token = "0x600977D")]
        [Address(RVA = "0x2514680", Offset = "0x2513080", VA = "0x182514680", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600977D token=0x600977D RVA=0x2514680");
        }

        [Token(Token = "0x600977F")]
        [Address(RVA = "0x25146C0", Offset = "0x25130C0", VA = "0x1825146C0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Transform> System_002ECollections_002EGeneric_002EIEnumerable_003CUnityEngine_002ETransform_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600977F token=0x600977F RVA=0x25146C0");
        }

        [Token(Token = "0x6009780")]
        [Address(RVA = "0x25146C0", Offset = "0x25130C0", VA = "0x1825146C0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009780 token=0x6009780 RVA=0x25146C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001731")]
    [CompilerGenerated]
    private struct _003CInitLevel_003Ed__251 : IAsyncStateMachine
    {
        [Token(Token = "0x4008AB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4008AB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4008AB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameWorld _003C_003E4__this;

        [Token(Token = "0x4008AB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool loadBundlesAndCreatePools;

        [Token(Token = "0x4008ABA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<ResourceKey> resources;

        [Token(Token = "0x4008ABB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ObjectsFactoryConfig config;

        [Token(Token = "0x4008ABC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public IProgress<InitLevelProgress> progress;

        [Token(Token = "0x4008ABD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public CancellationToken ct;

        [Token(Token = "0x4008ABE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4008ABF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x6009781")]
        [Address(RVA = "0x25147A0", Offset = "0x25131A0", VA = "0x1825147A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009781 token=0x6009781 RVA=0x25147A0");
        }

        [Token(Token = "0x6009782")]
        [Address(RVA = "0x2515B70", Offset = "0x2514570", VA = "0x182515B70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009782 token=0x6009782 RVA=0x2515B70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001732")]
    [CompilerGenerated]
    private struct _003CManageQuestLoot_003Ed__310 : IAsyncStateMachine
    {
        [Token(Token = "0x4008AC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4008AC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4008AC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Player player;

        [Token(Token = "0x4008AC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GameWorld _003C_003E4__this;

        [Token(Token = "0x6009783")]
        [Address(RVA = "0x2515BD0", Offset = "0x25145D0", VA = "0x182515BD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009783 token=0x6009783 RVA=0x2515BD0");
        }

        [Token(Token = "0x6009784")]
        [Address(RVA = "0x2516EB0", Offset = "0x25158B0", VA = "0x182516EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009784 token=0x6009784 RVA=0x2516EB0");
        }
    }

    [Token(Token = "0x2001733")]
    [CompilerGenerated]
    private sealed class _003CSelectRandomBattlePassDocumentLootItems_003Ed__312
        : IEnumerable<JsonLootItem>,
            IEnumerable,
            IEnumerator<JsonLootItem>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4008AC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008AC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private JsonLootItem _003C_003E2__current;

        [Token(Token = "0x4008AC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4008AC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        private int count;

        [Token(Token = "0x4008AC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int _003C_003E3__count;

        [Token(Token = "0x4008AC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public GameWorld _003C_003E4__this;

        [Token(Token = "0x4008ACA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<JsonLootItem> _003CdocumentLootItems_003E5__2;

        [Token(Token = "0x4008ACB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<JsonLootItem>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x4008ACC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private int _003Ci_003E5__4;

        [Token(Token = "0x170016BC")]
        private JsonLootItem System_002ECollections_002EGeneric_002EIEnumerator_003CJsonType_002EJsonLootItem_003E_002ECurrent
        {
            [Token(Token = "0x6009789")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009789 token=0x6009789 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170016BD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600978B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600978B token=0x600978B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6009785")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CSelectRandomBattlePassDocumentLootItems_003Ed__312(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009785 token=0x6009785 RVA=0x76B320");
        }

        [Token(Token = "0x6009786")]
        [Address(RVA = "0x2516F10", Offset = "0x2515910", VA = "0x182516F10", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009786 token=0x6009786 RVA=0x2516F10");
        }

        [Token(Token = "0x6009787")]
        [Address(RVA = "0x2516FE0", Offset = "0x25159E0", VA = "0x182516FE0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009787 token=0x6009787 RVA=0x2516FE0");
        }

        [Token(Token = "0x6009788")]
        [Address(RVA = "0x25174A0", Offset = "0x2515EA0", VA = "0x1825174A0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009788 token=0x6009788 RVA=0x25174A0");
        }

        [Token(Token = "0x600978A")]
        [Address(RVA = "0x25174F0", Offset = "0x2515EF0", VA = "0x1825174F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600978A token=0x600978A RVA=0x25174F0");
        }

        [Token(Token = "0x600978C")]
        [Address(RVA = "0x2517530", Offset = "0x2515F30", VA = "0x182517530", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<JsonLootItem> System_002ECollections_002EGeneric_002EIEnumerable_003CJsonType_002EJsonLootItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600978C token=0x600978C RVA=0x2517530");
        }

        [Token(Token = "0x600978D")]
        [Address(RVA = "0x2517530", Offset = "0x2515F30", VA = "0x182517530", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600978D token=0x600978D RVA=0x2517530");
        }
    }

    [Token(Token = "0x4008A16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Task PrewarmPoolsTask;

    [Token(Token = "0x4008A17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BtrController BtrController__BackingField;

    [Token(Token = "0x4008A18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_OnDispose;

    [Token(Token = "0x4008A19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private SyncModule SyncModule__BackingField;

    [Token(Token = "0x4008A1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private TransitController TransitController__BackingField;

    [Token(Token = "0x4008A1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public readonly Dictionary<int, ObservedCorpse> ObservedPlayersCorpses;

    [Token(Token = "0x4008A1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private PasscodeController PasscodeController__BackingField;

    [Token(Token = "0x4008A1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private IVolumePropagationSystem VolumetricPropagationSystem__BackingField;

    [Token(Token = "0x4008A1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private RunddansController RunddansController__BackingField;

    [Token(Token = "0x4008A1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private KolotunController KolotunController__BackingField;

    [Token(Token = "0x4008A20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private ExfiltrationController ExfiltrationController__BackingField;

    [Token(Token = "0x4008A21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private RaidDialogEntryController RaidDialogEntryController__BackingField;

    [Token(Token = "0x4008A22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private BufferZoneController BufferZoneController__BackingField;

    [Token(Token = "0x4008A23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    protected readonly Dictionary<int, IObserverToPlayerBridge> AllPlayerBridgesEverExisted;

    [Token(Token = "0x4008A24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private HalloweenEventController HalloweenEventController__BackingField;

    [Token(Token = "0x4008A25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ISeasonsController SeasonsController__BackingField;

    [Token(Token = "0x4008A26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private TriggersModule TriggersModule__BackingField;

    [Token(Token = "0x4008A27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private TriggersEmitter TriggersEmitter__BackingField;

    [Token(Token = "0x4008A28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private BotsCulling BotsCulling__BackingField;

    [Token(Token = "0x4008A29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public readonly TraderServicesHandler TraderServicesHandler;

    [Token(Token = "0x4008A2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private ArtilleryShellingControllerServer ServerShellingController__BackingField;

    [Token(Token = "0x4008A2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private ArtilleryShellingControllerClient ClientShellingController__BackingField;

    [Token(Token = "0x4008A2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private CutscenesServerController CutscenesServerController__BackingField;

    [Token(Token = "0x4008A2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private BotsCullingClientController BotsCullingClientController__BackingField;

    [Token(Token = "0x4008A2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private CutscenesClientController CutscenesClientController__BackingField;

    [Token(Token = "0x4008A2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private ClientBroadcastSyncController ClientBroadcastSyncController__BackingField;

    [Token(Token = "0x4008A30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private string LocationId__BackingField;

    [Token(Token = "0x4008A31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public GameDateTime GameDateTime;

    [Token(Token = "0x4008A32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public GameWorldUnityTickListener UnityTickListener;

    [Token(Token = "0x4008A33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public bool SpeedLimitsEnabled;

    [Token(Token = "0x4008A34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public SpeedLimiter.Config SpeedLimits;

    [Token(Token = "0x4008A35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public MongoID? CurrentProfileId;

    [Token(Token = "0x4008A36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Action m_AfterGameStarted;

    [Token(Token = "0x4008A37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnPersonAdd;

    [Token(Token = "0x4008A38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private readonly Dictionary<ulong, ControlledLampGroup> _lampGroups;

    [Token(Token = "0x4008A39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    public bool timerStartByEvent;

    [Token(Token = "0x4008A3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private Action<float> m_OnBeforeWorldTick;

    [Token(Token = "0x4008A3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    protected readonly Dictionary<Collider, IObserverToPlayerBridge> AllAlivePlayerBridgesByCollider;

    [Token(Token = "0x4008A3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private Action<float> m_OnLateUpdate;

    [Token(Token = "0x4008A3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly HardwareTime _hardwareTime;

    [Token(Token = "0x4008A3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    public AudioSourceCulling AudioSourceCulling;

    [Token(Token = "0x4008A3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public ObjectPool<TrajectoryCalculator> TrajectoryCalculatorPool;

    [Token(Token = "0x4008A40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    public readonly List<JsonLootItem> AllLoot;

    [Token(Token = "0x4008A41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private IBallisticsCalculator ClientBallisticCalculator__BackingField;

    [Token(Token = "0x4008A42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private BallisticsCalculator _sharedBallisticsCalculator;

    [Token(Token = "0x4008A43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private int _lastPlayerRaidId;

    [Token(Token = "0x4008A44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private readonly Dictionary<string, LampController> _lampControllers;

    [Token(Token = "0x4008A45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    protected readonly Dictionary<int, IObserverToPlayerBridge> AllAlivePlayerBridges;

    [Token(Token = "0x4008A46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    public readonly List<IKillable> LootList;

    [Token(Token = "0x4008A47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private readonly Dictionary<int, Player> _allPlayersEverExistedByRaidId;

    [Token(Token = "0x4008A48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private readonly Dictionary<string, Player> _allPlayersEverExistedByProfileId;

    [Token(Token = "0x4008A49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    public readonly List<Player> AllAlivePlayersList;

    [Token(Token = "0x4008A4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    public readonly List<IPlayer> RegisteredPlayers;

    [Token(Token = "0x4008A4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    public readonly DictionaryListHydra<int, LootItem> LootItems;

    [Token(Token = "0x4008A4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    public readonly HashSet<LootItem> QuestItemsList;

    [Token(Token = "0x4008A4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private MovingPlatform[] _platforms;

    [Token(Token = "0x4008A4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    public readonly Dictionary<int, Player> allAlivePlayersByRaidID;

    [Token(Token = "0x4008A4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    public readonly Dictionary<string, Player> allAlivePlayersByProfileID;

    [Token(Token = "0x4008A50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    public readonly Dictionary<IItemOwner, ItemOwnerWorldData> ItemOwners;

    [Token(Token = "0x4008A51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    public MovingPlatform.NetworkAdapter[] PlatformAdapters;

    [Token(Token = "0x4008A52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    public BorderZone[] BorderZones;

    [Token(Token = "0x4008A53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    public Dictionary<int, ObservedPlayerView> allObservedPlayersByRaidID;

    [Token(Token = "0x4008A54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    public SpeakerManager SpeakerManager;

    [Token(Token = "0x4008A55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static int _obstaclesCollider;

    [Token(Token = "0x4008A56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly RaycastHit[] InteractionSenseHits;

    [Token(Token = "0x4008A57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private EUpdateQueue _updateQueue;

    [Token(Token = "0x4008A58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    public Player MainPlayer;

    [Token(Token = "0x4008A59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private World _world;

    [Token(Token = "0x4008A5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    protected ObjectsFactory ObjectsFactory;

    [Token(Token = "0x4008A5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x4008A5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    [CompilerGenerated]
    private readonly Dictionary<Collider, IPlayer> PlayersColliders__BackingField;

    [Token(Token = "0x4008A5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    protected Dictionary<Collider, LootItem> LootItemBoundColliderMapping;

    [Token(Token = "0x4008A5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    private readonly List<AmmoPoolObject> _ammoShells;

    [Token(Token = "0x4008A5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    private readonly List<JsonLootItem> _questLootItems;

    [Token(Token = "0x4008A60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private readonly List<JsonLootItem> _battlePassDocumentLootItems;

    [Token(Token = "0x4008A61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected static int _interactiveLootMask;

    [Token(Token = "0x4008A62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private static int _interactiveLootMaskWPlayer;

    [Token(Token = "0x4008A63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static int _playerMask;

    [Token(Token = "0x4008A64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private static int _lootMaskObstruction;

    [Token(Token = "0x4008A65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [CompilerGenerated]
    private SynchronizableObjectLogicProcessor SynchronizableObjectLogicProcessor__BackingField;

    [Token(Token = "0x4008A66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    public MineDirectionalManager MineManager;

    [Token(Token = "0x4008A67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [CompilerGenerated]
    private Action<IKillable> m_OnLootItemDestroyed;

    [Token(Token = "0x4008A68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _effectsResources;

    [Token(Token = "0x4008A69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    public GlobalEventDispatcher.ThrowItemDelegate OnThrowItem;

    [Token(Token = "0x4008A6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    public GlobalEventDispatcher.TakeItemDelegate OnTakeItem;

    [Token(Token = "0x4008A6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    protected readonly Dictionary<int, Turnable> Turnables;

    [Token(Token = "0x4008A6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    public readonly DictionaryListHydra<int, WindowBreaker> Windows;

    [Token(Token = "0x4008A6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    public readonly DictionaryListHydra<int, Throwable> Grenades;

    [Token(Token = "0x4008A6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    public List<GrenadeSyncPacket> GrenadesCriticalStates;

    [Token(Token = "0x4008A6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private readonly List<GameObject> _preAllocatedGameObjectsToDelete;

    [Token(Token = "0x4008A70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    public List<ArtilleryProjectileSyncPacket> ArtilleryProjectilesStates;

    [Token(Token = "0x4008A71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    private GrenadeFactory _grenadeFactory;

    [Token(Token = "0x4008A72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    private bool _controlBundlesAndPools;

    [Token(Token = "0x4008A73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    private BaseRestrictableZone[] _restrictableZones;

    [Token(Token = "0x4008A74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    protected EffectsCommutator _effectsCommutator;

    [Token(Token = "0x4008A75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    private BallisticCollider _defaultBallisticCollider;

    [Token(Token = "0x4008A76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    internal World NetworkWorld;

    [Token(Token = "0x4008A77")]
    private const int RecentItemOwnersCapacity = 8;

    [Token(Token = "0x4008A78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    private readonly List<IItemOwner> _recentItemOwners;

    [Token(Token = "0x4008A79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    private List<WorldInteractiveObject> _openingDoors;

    [Token(Token = "0x17001694")]
    public BtrController BtrController
    {
        [Token(Token = "0x600967B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600967B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrController__BackingField;
        }
        [Token(Token = "0x600967C")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600967C token=0x600967C RVA=0x7246B0"); }
    }

    [Token(Token = "0x17001695")]
    public SyncModule SyncModule
    {
        [Token(Token = "0x600967F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600967F nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SyncModule__BackingField;
        }
        [Token(Token = "0x6009680")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009680 token=0x6009680 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001696")]
    [CanBeNull]
    public TransitController TransitController
    {
        [Token(Token = "0x6009681")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009681 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransitController__BackingField;
        }
        [Token(Token = "0x6009682")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009682 token=0x6009682 RVA=0x72C160"); }
    }

    [Token(Token = "0x17001697")]
    [CanBeNull]
    public PasscodeController PasscodeController
    {
        [Token(Token = "0x6009683")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009683 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PasscodeController__BackingField;
        }
        [Token(Token = "0x6009684")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009684 token=0x6009684 RVA=0x718790"); }
    }

    [Token(Token = "0x17001698")]
    [CanBeNull]
    public IVolumePropagationSystem VolumetricPropagationSystem
    {
        [Token(Token = "0x6009685")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009685 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VolumetricPropagationSystem__BackingField;
        }
        [Token(Token = "0x6009686")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009686 token=0x6009686 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17001699")]
    [CanBeNull]
    public RunddansController RunddansController
    {
        [Token(Token = "0x6009687")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009687 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RunddansController__BackingField;
        }
        [Token(Token = "0x6009688")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009688 token=0x6009688 RVA=0x722760"); }
    }

    [Token(Token = "0x1700169A")]
    [CanBeNull]
    public KolotunController KolotunController
    {
        [Token(Token = "0x6009689")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009689 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KolotunController__BackingField;
        }
        [Token(Token = "0x600968A")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600968A token=0x600968A RVA=0x7227D0"); }
    }

    [Token(Token = "0x1700169B")]
    public ExfiltrationController ExfiltrationController
    {
        [Token(Token = "0x600968B")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600968B nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExfiltrationController__BackingField;
        }
        [Token(Token = "0x600968C")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600968C token=0x600968C RVA=0x722840"); }
    }

    [Token(Token = "0x1700169C")]
    public RaidDialogEntryController RaidDialogEntryController
    {
        [Token(Token = "0x600968D")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600968D nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RaidDialogEntryController__BackingField;
        }
        [Token(Token = "0x600968E")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600968E token=0x600968E RVA=0x7228A0"); }
    }

    [Token(Token = "0x1700169D")]
    public BufferZoneController BufferZoneController
    {
        [Token(Token = "0x600968F")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600968F nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BufferZoneController__BackingField;
        }
        [Token(Token = "0x6009690")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009690 token=0x6009690 RVA=0x722910"); }
    }

    [Token(Token = "0x1700169E")]
    public HalloweenEventController HalloweenEventController
    {
        [Token(Token = "0x6009691")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009691 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HalloweenEventController__BackingField;
        }
        [Token(Token = "0x6009692")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009692 token=0x6009692 RVA=0x7229E0"); }
    }

    [Token(Token = "0x1700169F")]
    internal ISeasonsController SeasonsController
    {
        [Token(Token = "0x6009693")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009693 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonsController__BackingField;
        }
        [Token(Token = "0x6009694")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009694 token=0x6009694 RVA=0x722A40"); }
    }

    [Token(Token = "0x170016A0")]
    public TriggersModule TriggersModule
    {
        [Token(Token = "0x6009695")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009695 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggersModule__BackingField;
        }
        [Token(Token = "0x6009696")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009696 token=0x6009696 RVA=0x722AA0"); }
    }

    [Token(Token = "0x170016A1")]
    public TriggersEmitter TriggersEmitter
    {
        [Token(Token = "0x6009697")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009697 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggersEmitter__BackingField;
        }
        [Token(Token = "0x6009698")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009698 token=0x6009698 RVA=0x722B00"); }
    }

    [Token(Token = "0x170016A2")]
    public BotsCulling BotsCulling
    {
        [Token(Token = "0x6009699")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009699 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotsCulling__BackingField;
        }
        [Token(Token = "0x600969A")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600969A token=0x600969A RVA=0x722B60"); }
    }

    [Token(Token = "0x170016A3")]
    public ArtilleryShellingControllerServer ServerShellingController
    {
        [Token(Token = "0x600969B")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600969B nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServerShellingController__BackingField;
        }
        [Token(Token = "0x600969C")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600969C token=0x600969C RVA=0x722C40"); }
    }

    [Token(Token = "0x170016A4")]
    public ArtilleryShellingControllerClient ClientShellingController
    {
        [Token(Token = "0x600969D")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600969D nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientShellingController__BackingField;
        }
        [Token(Token = "0x600969E")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600969E token=0x600969E RVA=0x722CB0"); }
    }

    [Token(Token = "0x170016A5")]
    public CutscenesServerController CutscenesServerController
    {
        [Token(Token = "0x600969F")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600969F nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CutscenesServerController__BackingField;
        }
        [Token(Token = "0x60096A0")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096A0 token=0x60096A0 RVA=0x722D20"); }
    }

    [Token(Token = "0x170016A6")]
    public BotsCullingClientController BotsCullingClientController
    {
        [Token(Token = "0x60096A1")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096A1 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotsCullingClientController__BackingField;
        }
        [Token(Token = "0x60096A2")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096A2 token=0x60096A2 RVA=0x722D80"); }
    }

    [Token(Token = "0x170016A7")]
    public CutscenesClientController CutscenesClientController
    {
        [Token(Token = "0x60096A3")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096A3 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CutscenesClientController__BackingField;
        }
        [Token(Token = "0x60096A4")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096A4 token=0x60096A4 RVA=0x722DF0"); }
    }

    [Token(Token = "0x170016A8")]
    public ClientBroadcastSyncController ClientBroadcastSyncController
    {
        [Token(Token = "0x60096A5")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096A5 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientBroadcastSyncController__BackingField;
        }
        [Token(Token = "0x60096A6")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096A6 token=0x60096A6 RVA=0x722E60"); }
    }

    [Token(Token = "0x170016A9")]
    public string LocationId
    {
        [Token(Token = "0x60096A7")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096A7 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LocationId__BackingField;
        }
        [Token(Token = "0x60096A8")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096A8 token=0x60096A8 RVA=0x722ED0"); }
    }

    [Token(Token = "0x170016AA")]
    public float DeltaTime
    {
        [Token(Token = "0x60096B1")]
        [Address(RVA = "0x24FD550", Offset = "0x24FBF50", VA = "0x1824FD550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B1 token=0x60096B1 RVA=0x24FD550"); }
    }

    [Token(Token = "0x170016AB")]
    public IBallisticsCalculator ClientBallisticCalculator
    {
        [Token(Token = "0x60096B2")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096B2 nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientBallisticCalculator__BackingField;
        }
        [Token(Token = "0x60096B3")]
        [Address(RVA = "0x809930", Offset = "0x808330", VA = "0x180809930")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B3 token=0x60096B3 RVA=0x809930"); }
    }

    [Token(Token = "0x170016AC")]
    public IBallisticsCalculator SharedBallisticsCalculator
    {
        [Token(Token = "0x60096B4")]
        [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B4 token=0x60096B4 RVA=0x809990"); }
        [Token(Token = "0x60096B5")]
        [Address(RVA = "0x24FD580", Offset = "0x24FBF80", VA = "0x1824FD580")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B5 token=0x60096B5 RVA=0x24FD580"); }
    }

    [Token(Token = "0x170016AD")]
    public MovingPlatform[] Platforms
    {
        [Token(Token = "0x60096B6")]
        [Address(RVA = "0x24FD650", Offset = "0x24FC050", VA = "0x1824FD650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B6 token=0x60096B6 RVA=0x24FD650"); }
        [Token(Token = "0x60096B7")]
        [Address(RVA = "0x809D70", Offset = "0x808770", VA = "0x180809D70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B7 token=0x60096B7 RVA=0x809D70"); }
    }

    [Token(Token = "0x170016AE")]
    public IEnumerable<Player> AllPlayersEverExisted
    {
        [Token(Token = "0x60096B8")]
        [Address(RVA = "0x24FD7C0", Offset = "0x24FC1C0", VA = "0x1824FD7C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B8 token=0x60096B8 RVA=0x24FD7C0"); }
    }

    [Token(Token = "0x170016AF")]
    protected Dictionary<Collider, IPlayer> PlayersColliders
    {
        [Token(Token = "0x60096C9")]
        [Address(RVA = "0x80A310", Offset = "0x808D10", VA = "0x18080A310")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096C9 nativeRVA=0x80A310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersColliders__BackingField;
        }
    }

    [Token(Token = "0x170016B0")]
    public static int InteractiveLootMaskWPlayer
    {
        [Token(Token = "0x60096CA")]
        [Address(RVA = "0x24FED20", Offset = "0x24FD720", VA = "0x1824FED20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096CA token=0x60096CA RVA=0x24FED20"); }
    }

    [Token(Token = "0x170016B1")]
    public static int InteractiveLootMask
    {
        [Token(Token = "0x60096CB")]
        [Address(RVA = "0x24FED80", Offset = "0x24FD780", VA = "0x1824FED80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096CB token=0x60096CB RVA=0x24FED80"); }
    }

    [Token(Token = "0x170016B2")]
    public static int LootMaskObstruction
    {
        [Token(Token = "0x60096CC")]
        [Address(RVA = "0x24FEDE0", Offset = "0x24FD7E0", VA = "0x1824FEDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096CC token=0x60096CC RVA=0x24FEDE0"); }
    }

    [Token(Token = "0x170016B3")]
    public SynchronizableObjectLogicProcessor SynchronizableObjectLogicProcessor
    {
        [Token(Token = "0x60096CD")]
        [Address(RVA = "0x80A540", Offset = "0x808F40", VA = "0x18080A540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060096CD nativeRVA=0x80A540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SynchronizableObjectLogicProcessor__BackingField;
        }
        [Token(Token = "0x60096CE")]
        [Address(RVA = "0x80A550", Offset = "0x808F50", VA = "0x18080A550")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096CE token=0x60096CE RVA=0x80A550"); }
    }

    [Token(Token = "0x170016B4")]
    public EUpdateQueue UpdateQueue
    {
        [Token(Token = "0x60096CF")]
        [Address(RVA = "0x987330", Offset = "0x985D30", VA = "0x180987330")]
        get
        {
            // Reimplemented token=0x060096CF nativeRVA=0x987330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._updateQueue;
        }
    }

    [Token(Token = "0x170016B5")]
    public BaseRestrictableZone[] RestrictableZones
    {
        [Token(Token = "0x60096D2")]
        [Address(RVA = "0x80AB60", Offset = "0x809560", VA = "0x18080AB60")]
        get
        {
            // Reimplemented token=0x060096D2 nativeRVA=0x80AB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._restrictableZones;
        }
    }

    [Token(Token = "0x170016B6")]
    public GrenadeFactory GrenadeFactory
    {
        [Token(Token = "0x60096D3")]
        [Address(RVA = "0x80AA80", Offset = "0x809480", VA = "0x18080AA80", Slot = "8")]
        get
        {
            // Reimplemented token=0x060096D3 nativeRVA=0x80AA80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._grenadeFactory;
        }
    }

    [Token(Token = "0x170016B7")]
    private World World
    {
        [Token(Token = "0x60096D8")]
        [Address(RVA = "0x24FF550", Offset = "0x24FDF50", VA = "0x1824FF550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D8 token=0x60096D8 RVA=0x24FF550"); }
    }

    [Token(Token = "0x170016B8")]
    public virtual ulong TotalOutgoingBytes
    {
        [Token(Token = "0x6009735")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "59")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009735 token=0x6009735 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170016B9")]
    public virtual ulong TotalIngoingBytes
    {
        [Token(Token = "0x6009736")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009736 token=0x6009736 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x14000197")]
    public static event Action OnDispose
    {
        [Token(Token = "0x600967D")]
        [Address(RVA = "0x24FC9F0", Offset = "0x24FB3F0", VA = "0x1824FC9F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600967D token=0x600967D RVA=0x24FC9F0"); }
        [Token(Token = "0x600967E")]
        [Address(RVA = "0x24FCB40", Offset = "0x24FB540", VA = "0x1824FCB40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600967E token=0x600967E RVA=0x24FCB40"); }
    }

    [Token(Token = "0x14000198")]
    public event Action AfterGameStarted
    {
        [Token(Token = "0x60096A9")]
        [Address(RVA = "0x24FCC90", Offset = "0x24FB690", VA = "0x1824FCC90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096A9 token=0x60096A9 RVA=0x24FCC90"); }
        [Token(Token = "0x60096AA")]
        [Address(RVA = "0x24FCD90", Offset = "0x24FB790", VA = "0x1824FCD90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096AA token=0x60096AA RVA=0x24FCD90"); }
    }

    [Token(Token = "0x14000199")]
    public event Action<IPlayer> OnPersonAdd
    {
        [Token(Token = "0x60096AB")]
        [Address(RVA = "0x24FCE90", Offset = "0x24FB890", VA = "0x1824FCE90", Slot = "15")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096AB token=0x60096AB RVA=0x24FCE90"); }
        [Token(Token = "0x60096AC")]
        [Address(RVA = "0x24FCFB0", Offset = "0x24FB9B0", VA = "0x1824FCFB0", Slot = "16")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096AC token=0x60096AC RVA=0x24FCFB0"); }
    }

    [Token(Token = "0x1400019A")]
    public event Action<float> OnBeforeWorldTick
    {
        [Token(Token = "0x60096AD")]
        [Address(RVA = "0x24FD0D0", Offset = "0x24FBAD0", VA = "0x1824FD0D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096AD token=0x60096AD RVA=0x24FD0D0"); }
        [Token(Token = "0x60096AE")]
        [Address(RVA = "0x24FD1F0", Offset = "0x24FBBF0", VA = "0x1824FD1F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096AE token=0x60096AE RVA=0x24FD1F0"); }
    }

    [Token(Token = "0x1400019B")]
    public event Action<float> OnLateUpdate
    {
        [Token(Token = "0x60096AF")]
        [Address(RVA = "0x24FD310", Offset = "0x24FBD10", VA = "0x1824FD310")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096AF token=0x60096AF RVA=0x24FD310"); }
        [Token(Token = "0x60096B0")]
        [Address(RVA = "0x24FD430", Offset = "0x24FBE30", VA = "0x1824FD430")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B0 token=0x60096B0 RVA=0x24FD430"); }
    }

    [Token(Token = "0x1400019C")]
    public event Action<IKillable> OnLootItemDestroyed
    {
        [Token(Token = "0x60096D0")]
        [Address(RVA = "0x24FEE40", Offset = "0x24FD840", VA = "0x1824FEE40", Slot = "13")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D0 token=0x60096D0 RVA=0x24FEE40"); }
        [Token(Token = "0x60096D1")]
        [Address(RVA = "0x24FEF60", Offset = "0x24FD960", VA = "0x1824FEF60", Slot = "14")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D1 token=0x60096D1 RVA=0x24FEF60"); }
    }

    [Token(Token = "0x6009679")]
    public static TGameWorld Create<TGameWorld>(
        GameObject gameObject,
        ObjectsFactory objectsFactory,
        EUpdateQueue updateQueue,
        MongoID? currentProfileId
    )
        where TGameWorld : GameWorld
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009679 token=0x6009679 RVA=unavailable");
    }

    [Token(Token = "0x600967A")]
    protected virtual void GetOrAddAudioSourceCulling<TGameWorld>(GameObject gameObject, TGameWorld gameWorld)
        where TGameWorld : GameWorld
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600967A token=0x600967A RVA=unavailable");
    }

    [Token(Token = "0x60096B9")]
    [Address(RVA = "0x24FD810", Offset = "0x24FC210", VA = "0x1824FD810")]
    public Player GetEverExistedPlayerByID(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096B9 token=0x60096B9 RVA=0x24FD810");
    }

    [Token(Token = "0x60096BA")]
    [Address(RVA = "0x24FD890", Offset = "0x24FC290", VA = "0x1824FD890")]
    public Player GetEverExistedPlayerByProfileId(string playerProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096BA token=0x60096BA RVA=0x24FD890");
    }

    [Token(Token = "0x60096BB")]
    [Address(RVA = "0x24FD920", Offset = "0x24FC320", VA = "0x1824FD920")]
    public ObservedPlayerView GetObservedPlayerByRaidID(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096BB token=0x60096BB RVA=0x24FD920");
    }

    [Token(Token = "0x60096BC")]
    [Address(RVA = "0x24FD9A0", Offset = "0x24FC3A0", VA = "0x1824FD9A0")]
    public bool TryGetObservedPlayer(int id, out ObservedPlayerView observedPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096BC token=0x60096BC RVA=0x24FD9A0");
    }

    [Token(Token = "0x60096BD")]
    [Address(RVA = "0x24FDC90", Offset = "0x24FC690", VA = "0x1824FDC90")]
    public IObserverToPlayerBridge GetAlivePlayerBridgeByCollider(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096BD token=0x60096BD RVA=0x24FDC90");
    }

    [Token(Token = "0x60096BE")]
    [Address(RVA = "0x24FDD20", Offset = "0x24FC720", VA = "0x1824FDD20")]
    public bool TryGetAlivePlayer(int id, out Player alivePlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096BE token=0x60096BE RVA=0x24FDD20");
    }

    [Token(Token = "0x60096BF")]
    [Address(RVA = "0x24FE010", Offset = "0x24FCA10", VA = "0x1824FE010")]
    public void FillLampControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096BF token=0x60096BF RVA=0x24FE010");
    }

    [Token(Token = "0x60096C0")]
    [Address(RVA = "0x24FE560", Offset = "0x24FCF60", VA = "0x1824FE560")]
    public int GeneratePlayerRaidId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C0 token=0x60096C0 RVA=0x24FE560");
    }

    [Token(Token = "0x60096C1")]
    [Address(RVA = "0x24FE5D0", Offset = "0x24FCFD0", VA = "0x1824FE5D0")]
    public bool TryGetAlivePlayerByRaidID(int raidId, out IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C1 token=0x60096C1 RVA=0x24FE5D0");
    }

    [Token(Token = "0x60096C2")]
    [Address(RVA = "0x24FE920", Offset = "0x24FD320", VA = "0x1824FE920")]
    public IObserverToPlayerBridge GetAlivePlayerBridgeByRaidID(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C2 token=0x60096C2 RVA=0x24FE920");
    }

    [Token(Token = "0x60096C3")]
    [Address(RVA = "0x24FE9A0", Offset = "0x24FD3A0", VA = "0x1824FE9A0", Slot = "23")]
    protected virtual SynchronizableObjectLogicProcessor SyncObjectProcessorFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C3 token=0x60096C3 RVA=0x24FE9A0");
    }

    [Token(Token = "0x60096C4")]
    [Address(RVA = "0x24FE9F0", Offset = "0x24FD3F0", VA = "0x1824FE9F0")]
    public IObserverToPlayerBridge GetEverExistedBridgeByRaidID(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C4 token=0x60096C4 RVA=0x24FE9F0");
    }

    [Token(Token = "0x60096C5")]
    [Address(RVA = "0x24FEA70", Offset = "0x24FD470", VA = "0x1824FEA70")]
    public Player GetAlivePlayerByRaidID(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C5 token=0x60096C5 RVA=0x24FEA70");
    }

    [Token(Token = "0x60096C6")]
    [Address(RVA = "0x24FEAF0", Offset = "0x24FD4F0", VA = "0x1824FEAF0")]
    public Player GetAlivePlayerByProfileID(string playerProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C6 token=0x60096C6 RVA=0x24FEAF0");
    }

    [Token(Token = "0x60096C7")]
    [Address(RVA = "0x24FEB80", Offset = "0x24FD580", VA = "0x1824FEB80", Slot = "17")]
    public IEnumerator<IPlayer> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C7 token=0x60096C7 RVA=0x24FEB80");
    }

    [Token(Token = "0x60096C8")]
    [Address(RVA = "0x24FEB80", Offset = "0x24FD580", VA = "0x1824FEB80", Slot = "18")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096C8 token=0x60096C8 RVA=0x24FEB80");
    }

    [Token(Token = "0x60096D4")]
    [Address(RVA = "0x24FF080", Offset = "0x24FDA80", VA = "0x1824FF080")]
    [CanBeNull]
    public MovingPlatform GetPlatformAtPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D4 token=0x60096D4 RVA=0x24FF080");
    }

    [Token(Token = "0x60096D5")]
    [Address(RVA = "0x24FF220", Offset = "0x24FDC20", VA = "0x1824FF220")]
    public void BoardIfOnPlatform(MovingPlatform.IPlatformTransportee transportee, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D5 token=0x60096D5 RVA=0x24FF220");
    }

    [Token(Token = "0x60096D6")]
    [Address(RVA = "0x24FF4A0", Offset = "0x24FDEA0", VA = "0x1824FF4A0")]
    public AmmoPoolObject SpawnShellInTheWorld(ref AmmoPoolObject shell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D6 token=0x60096D6 RVA=0x24FF4A0");
    }

    [Token(Token = "0x60096D7")]
    [Address(RVA = "0x80A1D0", Offset = "0x808BD0", VA = "0x18080A1D0")]
    internal void SetWorld(World world)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D7 token=0x60096D7 RVA=0x80A1D0");
    }

    [Token(Token = "0x60096D9")]
    [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990", Slot = "4")]
    private IBallisticsCalculator EFT_002EIGameLevel_002ECreateBallisticCalculator(int seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096D9 token=0x60096D9 RVA=0x809990");
    }

    [Token(Token = "0x60096DA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void RemoveBallisticCalculator(Item weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096DA token=0x60096DA RVA=0x6C2000");
    }

    [Token(Token = "0x60096DB")]
    [Address(RVA = "0x24FF600", Offset = "0x24FE000", VA = "0x1824FF600")]
    public IBallisticsCalculator CreateClientBallisticsCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096DB token=0x60096DB RVA=0x24FF600");
    }

    [Token(Token = "0x60096DC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void RemoveClientBallisticsCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096DC token=0x60096DC RVA=0x6C2000");
    }

    [Token(Token = "0x60096DD")]
    [Address(RVA = "0x24FF710", Offset = "0x24FE110", VA = "0x1824FF710", Slot = "6")]
    public void RegisterGrenade(Throwable grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096DD token=0x60096DD RVA=0x24FF710");
    }

    [Token(Token = "0x60096DE")]
    [Address(RVA = "0x24FF8C0", Offset = "0x24FE2C0", VA = "0x1824FF8C0")]
    private void AddNewGrenade(Throwable throwable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096DE token=0x60096DE RVA=0x24FF8C0");
    }

    [Token(Token = "0x60096DF")]
    [Address(RVA = "0x24FFC80", Offset = "0x24FE680", VA = "0x1824FFC80")]
    private void UnregisterGrenade(Throwable grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096DF token=0x60096DF RVA=0x24FFC80");
    }

    [Token(Token = "0x60096E0")]
    [Address(RVA = "0x24FFE20", Offset = "0x24FE820", VA = "0x1824FFE20", Slot = "7")]
    public void UnregisterGrenade(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E0 token=0x60096E0 RVA=0x24FFE20");
    }

    [Token(Token = "0x60096E1")]
    [Address(RVA = "0x24FFF30", Offset = "0x24FE930", VA = "0x1824FFF30")]
    private void GrenadeDestroyEvent(Throwable grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E1 token=0x60096E1 RVA=0x24FFF30");
    }

    [Token(Token = "0x60096E2")]
    [Address(RVA = "0x24FFF40", Offset = "0x24FE940", VA = "0x1824FFF40")]
    private void WriteGrenadeCriticalPacket(Throwable grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E2 token=0x60096E2 RVA=0x24FFF40");
    }

    [Token(Token = "0x60096E3")]
    [Address(RVA = "0x2500020", Offset = "0x24FEA20", VA = "0x182500020", Slot = "24")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E3 token=0x60096E3 RVA=0x2500020");
    }

    [Token(Token = "0x60096E4")]
    [Address(RVA = "0x25003E0", Offset = "0x24FEDE0", VA = "0x1825003E0", Slot = "25")]
    protected virtual GrenadeFactory CreateGrenadeFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E4 token=0x60096E4 RVA=0x25003E0");
    }

    [Token(Token = "0x60096E5")]
    [Address(RVA = "0x2500420", Offset = "0x24FEE20", VA = "0x182500420", Slot = "26")]
    internal virtual void ConnectWithNetworkWorld(World world)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E5 token=0x60096E5 RVA=0x2500420");
    }

    [Token(Token = "0x60096E6")]
    [Address(RVA = "0x2500620", Offset = "0x24FF020", VA = "0x182500620", Slot = "27")]
    public virtual void RegisterInteractiveObject(Turnable t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E6 token=0x60096E6 RVA=0x2500620");
    }

    [Token(Token = "0x60096E7")]
    [Address(RVA = "0x2500790", Offset = "0x24FF190", VA = "0x182500790")]
    public void ClearInteractiveObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E7 token=0x60096E7 RVA=0x2500790");
    }

    [Token(Token = "0x60096E8")]
    [Address(RVA = "0x25007E0", Offset = "0x24FF1E0", VA = "0x1825007E0", Slot = "28")]
    public virtual void ChangeLampState(Turnable turnable, Turnable.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E8 token=0x60096E8 RVA=0x25007E0");
    }

    [Token(Token = "0x60096E9")]
    [Address(RVA = "0x2500820", Offset = "0x24FF220", VA = "0x182500820")]
    public void RegisterWindow(WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096E9 token=0x60096E9 RVA=0x2500820");
    }

    [Token(Token = "0x60096EA")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "29")]
    public virtual bool IsLocalGame()
    {
        // Reimplemented token=0x060096EA nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x60096EB")]
    public void RegisterLoot<T>(T loot)
        where T : InteractableObject
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096EB token=0x60096EB RVA=unavailable");
    }

    [Token(Token = "0x60096EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    public virtual void InitAirdrop(
        [Optional] string lootTemplateId,
        [Optional] [DefaultParameterValue(false)] bool takeNearbyPoint,
        [Optional] Vector3 position
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096EC token=0x60096EC RVA=0x6C2000");
    }

    [Token(Token = "0x60096ED")]
    [Address(RVA = "0x2500BB0", Offset = "0x24FF5B0", VA = "0x182500BB0")]
    public void RegisterWorldInteractionObject(WorldInteractiveObject worldInteractiveObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096ED token=0x60096ED RVA=0x2500BB0");
    }

    [Token(Token = "0x60096EE")]
    [Address(RVA = "0x2500BE0", Offset = "0x24FF5E0", VA = "0x182500BE0", Slot = "31")]
    [AsyncStateMachine(typeof(_003CInitLevel_003Ed__251))]
    public virtual Task InitLevel(
        ItemFactory itemFactory,
        ObjectsFactoryConfig config,
        [Optional] [DefaultParameterValue(true)] bool loadBundlesAndCreatePools,
        [Optional] List<ResourceKey> resources,
        [Optional] IProgress<InitLevelProgress> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096EE token=0x60096EE RVA=0x2500BE0");
    }

    [Token(Token = "0x60096EF")]
    [Address(RVA = "0x2500F10", Offset = "0x24FF910", VA = "0x182500F10", Slot = "12")]
    public void DestroyLoot(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096EF token=0x60096EF RVA=0x2500F10");
    }

    [Token(Token = "0x60096F0")]
    [Address(RVA = "0x2501190", Offset = "0x24FFB90", VA = "0x182501190")]
    public void UnregisterLoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F0 token=0x60096F0 RVA=0x2501190");
    }

    [Token(Token = "0x60096F1")]
    [Address(RVA = "0x25012A0", Offset = "0x24FFCA0", VA = "0x1825012A0")]
    public void DestroyAllLoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F1 token=0x60096F1 RVA=0x25012A0");
    }

    [Token(Token = "0x60096F2")]
    protected void SpawnLootCorpse<T>(JsonCorpse corpseJson)
        where T : Corpse
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F2 token=0x60096F2 RVA=unavailable");
    }

    [Token(Token = "0x60096F3")]
    [Address(RVA = "0x25013D0", Offset = "0x24FFDD0", VA = "0x1825013D0")]
    public void DestroyLoot(IKillable loot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F3 token=0x60096F3 RVA=0x25013D0");
    }

    [Token(Token = "0x60096F4")]
    [Address(RVA = "0x2501A30", Offset = "0x2500430", VA = "0x182501A30")]
    private IStaticLoot[] DestroyBadLootContainers(LootData lootItems, IStaticLoot[] staticLootSpawns)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F4 token=0x60096F4 RVA=0x2501A30");
    }

    [Token(Token = "0x60096F5")]
    [Address(RVA = "0x2501C30", Offset = "0x2500630", VA = "0x182501C30")]
    internal LootData GetQuestLootReady(LootData lootItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F5 token=0x60096F5 RVA=0x2501C30");
    }

    [Token(Token = "0x60096F6")]
    [Address(RVA = "0x2501EF0", Offset = "0x25008F0", VA = "0x182501EF0", Slot = "32")]
    protected virtual LootItem CreateStaticLoot(
        GameObject lootObject,
        Item item,
        string lootName,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        [Optional] string staticId,
        [Optional] Vector3 shift
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F6 token=0x60096F6 RVA=0x2501EF0");
    }

    [Token(Token = "0x60096F7")]
    [Address(RVA = "0x25020F0", Offset = "0x2500AF0", VA = "0x1825020F0")]
    internal void SpawnLoot(LootData lootItems, bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F7 token=0x60096F7 RVA=0x25020F0");
    }

    [Token(Token = "0x60096F8")]
    [Address(RVA = "0x25032E0", Offset = "0x2501CE0", VA = "0x1825032E0", Slot = "33")]
    protected virtual void SpawnLootCorpse(JsonCorpse lootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F8 token=0x60096F8 RVA=0x25032E0");
    }

    [Token(Token = "0x60096F9")]
    [Address(RVA = "0x2503390", Offset = "0x2501D90", VA = "0x182503390")]
    public void DevelopSetContainerVisibility(int command, string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096F9 token=0x60096F9 RVA=0x2503390");
    }

    [Token(Token = "0x60096FA")]
    [Address(RVA = "0x2503AD0", Offset = "0x25024D0", VA = "0x182503AD0")]
    private void DestroyContainers(LootData lootItems, ref IStaticLoot[] staticLootSpawns)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096FA token=0x60096FA RVA=0x2503AD0");
    }

    [Token(Token = "0x60096FB")]
    [Address(RVA = "0x25042E0", Offset = "0x2502CE0", VA = "0x1825042E0")]
    [IteratorStateMachine(typeof(_003CGetParentList_003Ed__264))]
    private static IEnumerable<Transform> GetParentList(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096FB token=0x60096FB RVA=0x25042E0");
    }

    [Token(Token = "0x60096FC")]
    [Address(RVA = "0x2504390", Offset = "0x2502D90", VA = "0x182504390")]
    internal void DestroyBadLootContainers(LootData lootItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096FC token=0x60096FC RVA=0x2504390");
    }

    [Token(Token = "0x60096FD")]
    [Address(RVA = "0x2504520", Offset = "0x2502F20", VA = "0x182504520", Slot = "34")]
    protected virtual LootItem CreateLootWithRigidbody(
        GameObject lootObject,
        Item item,
        string objectName,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        out BoxCollider objectCollider,
        bool syncable,
        bool performPickUpValidation = true,
        float makeVisibleAfterDelay = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096FD token=0x60096FD RVA=0x2504520");
    }

    [Token(Token = "0x60096FE")]
    [Address(RVA = "0x2504710", Offset = "0x2503110", VA = "0x182504710")]
    private void SpawnLootItem(JsonLootItem lootItem, bool initial, [Optional] Player questPlayer, [Optional] MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096FE token=0x60096FE RVA=0x2504710");
    }

    [Token(Token = "0x60096FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public virtual void OnLootSpawn(Item item, GameObject obj, string src)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060096FF token=0x60096FF RVA=0x6C2000");
    }

    [Token(Token = "0x6009700")]
    [Address(RVA = "0xB0B810", Offset = "0xB0A210", VA = "0x180B0B810", Slot = "36")]
    protected virtual Task PreloadAdditionalData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009700 token=0x6009700 RVA=0xB0B810");
    }

    [Token(Token = "0x6009701")]
    [Address(RVA = "0x2505710", Offset = "0x2504110", VA = "0x182505710", Slot = "9")]
    public LootItem ThrowItem(Item item, IPlayer player, Vector3? direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009701 token=0x6009701 RVA=0x2505710");
    }

    [Token(Token = "0x6009702")]
    [Address(RVA = "0x2505EB0", Offset = "0x25048B0", VA = "0x182505EB0")]
    public LootItem ThrowItem(
        Item item,
        IPlayer player,
        Vector3 position,
        Quaternion rotation,
        Vector3 velocity,
        Vector3 angularVelocity,
        bool syncable,
        bool performPickUpValidation = true,
        float makeVisibleAfterDelay = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009702 token=0x6009702 RVA=0x2505EB0");
    }

    [Token(Token = "0x6009703")]
    [Address(RVA = "0x2506BB0", Offset = "0x25055B0", VA = "0x182506BB0", Slot = "10")]
    public LootItem SetupItem(Item item, IPlayer player, Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009703 token=0x6009703 RVA=0x2506BB0");
    }

    [Token(Token = "0x6009704")]
    [Address(RVA = "0x2507300", Offset = "0x2505D00", VA = "0x182507300", Slot = "37")]
    public virtual void PlantTripwire(Item item, int playerRaidId, Vector3 fromPosition, Vector3 toPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009704 token=0x6009704 RVA=0x2507300");
    }

    [Token(Token = "0x6009705")]
    [Address(RVA = "0x2507770", Offset = "0x2506170", VA = "0x182507770", Slot = "38")]
    public virtual void TriggerTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009705 token=0x6009705 RVA=0x2507770");
    }

    [Token(Token = "0x6009706")]
    [Address(RVA = "0x25077F0", Offset = "0x25061F0", VA = "0x1825077F0", Slot = "39")]
    public virtual void DeActivateTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009706 token=0x6009706 RVA=0x25077F0");
    }

    [Token(Token = "0x6009707")]
    [Address(RVA = "0x2507870", Offset = "0x2506270", VA = "0x182507870", Slot = "40")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009707 token=0x6009707 RVA=0x2507870");
    }

    [Token(Token = "0x6009708")]
    [Address(RVA = "0x2507BA0", Offset = "0x25065A0", VA = "0x182507BA0", Slot = "41")]
    protected virtual void BallisticsTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009708 token=0x6009708 RVA=0x2507BA0");
    }

    [Token(Token = "0x6009709")]
    [Address(RVA = "0x2507C00", Offset = "0x2506600", VA = "0x182507C00", Slot = "42")]
    protected virtual void BeforePlayerTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009709 token=0x6009709 RVA=0x2507C00");
    }

    [Token(Token = "0x600970A")]
    [Address(RVA = "0x2507C60", Offset = "0x2506660", VA = "0x182507C60", Slot = "43")]
    public virtual void ShotDelegate(Shot shotResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600970A token=0x600970A RVA=0x2507C60");
    }

    [Token(Token = "0x600970B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public virtual void NetworkWorldOnGrenadeHit(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600970B token=0x600970B RVA=0x6C2000");
    }

    [Token(Token = "0x600970C")]
    [Address(RVA = "0x2508220", Offset = "0x2506C20", VA = "0x182508220", Slot = "45")]
    public virtual PlayerHitInfo HackShot(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600970C token=0x600970C RVA=0x2508220");
    }

    [Token(Token = "0x600970D")]
    [Address(RVA = "0x25085D0", Offset = "0x2506FD0", VA = "0x1825085D0")]
    protected void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600970D token=0x600970D RVA=0x25085D0");
    }

    [Token(Token = "0x600970E")]
    [Address(RVA = "0x2508940", Offset = "0x2507340", VA = "0x182508940")]
    public void DoWorldTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600970E token=0x600970E RVA=0x2508940");
    }

    [Token(Token = "0x600970F")]
    [Address(RVA = "0x1AC4680", Offset = "0x1AC3080", VA = "0x181AC4680", Slot = "46")]
    protected virtual void BeforeWorldTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600970F token=0x600970F RVA=0x1AC4680");
    }

    [Token(Token = "0x6009710")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    protected virtual void AfterWorldTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009710 token=0x6009710 RVA=0x6C2000");
    }

    [Token(Token = "0x6009711")]
    [Address(RVA = "0x2508A10", Offset = "0x2507410", VA = "0x182508A10", Slot = "48")]
    protected virtual void PlayerTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009711 token=0x6009711 RVA=0x2508A10");
    }

    [Token(Token = "0x6009712")]
    [Address(RVA = "0x2508A20", Offset = "0x2507420", VA = "0x182508A20")]
    public void DoOtherWorldTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009712 token=0x6009712 RVA=0x2508A20");
    }

    [Token(Token = "0x6009713")]
    [Address(RVA = "0x2508A30", Offset = "0x2507430", VA = "0x182508A30", Slot = "49")]
    protected virtual void AfterPlayerTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009713 token=0x6009713 RVA=0x2508A30");
    }

    [Token(Token = "0x6009714")]
    [Address(RVA = "0x2508A40", Offset = "0x2507440", VA = "0x182508A40", Slot = "50")]
    protected virtual void OtherElseWorldTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009714 token=0x6009714 RVA=0x2508A40");
    }

    [Token(Token = "0x6009715")]
    [Address(RVA = "0x2508A70", Offset = "0x2507470", VA = "0x182508A70", Slot = "51")]
    public virtual void LateUpdateWorld(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009715 token=0x6009715 RVA=0x2508A70");
    }

    [Token(Token = "0x6009716")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009716 token=0x6009716 RVA=0x6C2000");
    }

    [Token(Token = "0x6009717")]
    [Address(RVA = "0x2508A90", Offset = "0x2507490", VA = "0x182508A90", Slot = "53")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009717 token=0x6009717 RVA=0x2508A90");
    }

    [Token(Token = "0x6009718")]
    [Address(RVA = "0x2509890", Offset = "0x2508290", VA = "0x182509890")]
    public bool TryGetLampController(string id, out LampController lampController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009718 token=0x6009718 RVA=0x2509890");
    }

    [Token(Token = "0x6009719")]
    [Address(RVA = "0x2509900", Offset = "0x2508300", VA = "0x182509900")]
    private void SafePlayerOperation(EPlayerTickOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009719 token=0x6009719 RVA=0x2509900");
    }

    [Token(Token = "0x600971A")]
    [Address(RVA = "0x2509BC0", Offset = "0x25085C0", VA = "0x182509BC0")]
    private void DisposePlayersLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600971A token=0x600971A RVA=0x2509BC0");
    }

    [Token(Token = "0x600971B")]
    [Address(RVA = "0x2509EB0", Offset = "0x25088B0", VA = "0x182509EB0")]
    public static bool InteractionSense(Vector3 origin, Vector3 direction, float radius, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600971B token=0x600971B RVA=0x2509EB0");
    }

    [Token(Token = "0x600971C")]
    [Address(RVA = "0x250A490", Offset = "0x2508E90", VA = "0x18250A490")]
    public static LootItem FindNearestQuestLoot(LootItem lastNearestLootItem, Vector3 playerPos, float maxSqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600971C token=0x600971C RVA=0x250A490");
    }

    [Token(Token = "0x600971D")]
    [Address(RVA = "0x250AA10", Offset = "0x2509410", VA = "0x18250AA10")]
    [CanBeNull]
    public static GameObject FindInteractable(Ray ray, out RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600971D token=0x600971D RVA=0x250AA10");
    }

    [Token(Token = "0x600971E")]
    [Address(RVA = "0x250AD10", Offset = "0x2509710", VA = "0x18250AD10")]
    public WorldInteractiveObject FindDoor(string doorId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600971E token=0x600971E RVA=0x250AD10");
    }

    [Token(Token = "0x600971F")]
    [Address(RVA = "0x250ADA0", Offset = "0x25097A0", VA = "0x18250ADA0")]
    public IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600971F token=0x600971F RVA=0x250ADA0");
    }

    [Token(Token = "0x6009720")]
    [Address(RVA = "0x250AE00", Offset = "0x2509800", VA = "0x18250AE00")]
    public bool TryGetControlledLampGroup(ulong id, out ControlledLampGroup controlledLampGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009720 token=0x6009720 RVA=0x250AE00");
    }

    [Token(Token = "0x6009721")]
    [Address(RVA = "0x250AE70", Offset = "0x2509870", VA = "0x18250AE70")]
    public StationaryWeapon FindStationaryWeapon(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009721 token=0x6009721 RVA=0x250AE70");
    }

    [Token(Token = "0x6009722")]
    [Address(RVA = "0x250AFE0", Offset = "0x25099E0", VA = "0x18250AFE0", Slot = "54")]
    public virtual void RegisterPlayerCollider(Player player, Collider playerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009722 token=0x6009722 RVA=0x250AFE0");
    }

    [Token(Token = "0x6009723")]
    [Address(RVA = "0x250B070", Offset = "0x2509A70", VA = "0x18250B070")]
    public StationaryWeapon FindStationaryWeaponByItemId(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009723 token=0x6009723 RVA=0x250B070");
    }

    [Token(Token = "0x6009724")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "55")]
    public virtual void RegisterGameOwner(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009724 token=0x6009724 RVA=0x6C2000");
    }

    [Token(Token = "0x6009725")]
    [Address(RVA = "0x250B1E0", Offset = "0x2509BE0", VA = "0x18250B1E0", Slot = "56")]
    public virtual void RegisterPlayer(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009725 token=0x6009725 RVA=0x250B1E0");
    }

    [Token(Token = "0x6009726")]
    [Address(RVA = "0x250BC60", Offset = "0x250A660", VA = "0x18250BC60", Slot = "57")]
    public virtual void UnregisterPlayer(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009726 token=0x6009726 RVA=0x250BC60");
    }

    [Token(Token = "0x6009727")]
    [Address(RVA = "0x250C110", Offset = "0x250AB10", VA = "0x18250C110", Slot = "58")]
    public virtual void UnregisterPlayerCollider(Collider playerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009727 token=0x6009727 RVA=0x250C110");
    }

    [Token(Token = "0x6009728")]
    [Address(RVA = "0x250C170", Offset = "0x250AB70", VA = "0x18250C170")]
    [AsyncStateMachine(typeof(_003CManageQuestLoot_003Ed__310))]
    internal Task ManageQuestLoot(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009728 token=0x6009728 RVA=0x250C170");
    }

    [Token(Token = "0x6009729")]
    [Address(RVA = "0x250C370", Offset = "0x250AD70", VA = "0x18250C370")]
    internal void ManageBattlePassDocumentLoot(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009729 token=0x6009729 RVA=0x250C370");
    }

    [Token(Token = "0x600972A")]
    [Address(RVA = "0x250C880", Offset = "0x250B280", VA = "0x18250C880")]
    [IteratorStateMachine(typeof(_003CSelectRandomBattlePassDocumentLootItems_003Ed__312))]
    private IEnumerable<JsonLootItem> SelectRandomBattlePassDocumentLootItems(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600972A token=0x600972A RVA=0x250C880");
    }

    [Token(Token = "0x600972B")]
    [Address(RVA = "0x250C940", Offset = "0x250B340", VA = "0x18250C940")]
    [CanBeNull]
    public Player GetPlayerByCollider(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600972B token=0x600972B RVA=0x250C940");
    }

    [Token(Token = "0x600972C")]
    [Address(RVA = "0x250CAB0", Offset = "0x250B4B0", VA = "0x18250CAB0")]
    public bool TryGetIPlayerByCollider(Collider col, out IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600972C token=0x600972C RVA=0x250CAB0");
    }

    [Token(Token = "0x600972D")]
    [Address(RVA = "0x250CC20", Offset = "0x250B620", VA = "0x18250CC20")]
    public Option<ItemAddress> ToItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600972D token=0x600972D RVA=0x250CC20");
    }

    [Token(Token = "0x600972E")]
    [Address(RVA = "0x250D420", Offset = "0x250BE20", VA = "0x18250D420")]
    [CanBeNull]
    public IItemOwner FindOwnerById(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600972E token=0x600972E RVA=0x250D420");
    }

    [Token(Token = "0x600972F")]
    [Address(RVA = "0x250D480", Offset = "0x250BE80", VA = "0x18250D480")]
    public KeyValuePair<IItemOwner, ItemOwnerWorldData> FindOwnerWithWorldData(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600972F token=0x600972F RVA=0x250D480");
    }

    [Token(Token = "0x6009730")]
    [Address(RVA = "0x250D670", Offset = "0x250C070", VA = "0x18250D670")]
    public Option<Item> FindItemById(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009730 token=0x6009730 RVA=0x250D670");
    }

    [Token(Token = "0x6009731")]
    [Address(RVA = "0x250D8E0", Offset = "0x250C2E0", VA = "0x18250D8E0")]
    public Option<(Item, ItemOwnerWorldData)> FindItemWithWorldData(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009731 token=0x6009731 RVA=0x250D8E0");
    }

    [Token(Token = "0x6009732")]
    [Address(RVA = "0x250E3B0", Offset = "0x250CDB0", VA = "0x18250E3B0")]
    private void RememberRecentItemOwner(IItemOwner itemOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009732 token=0x6009732 RVA=0x250E3B0");
    }

    [Token(Token = "0x6009733")]
    [Address(RVA = "0x250E490", Offset = "0x250CE90", VA = "0x18250E490")]
    public int CulledPlayersCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009733 token=0x6009733 RVA=0x250E490");
    }

    [Token(Token = "0x6009734")]
    [Address(RVA = "0x250E6D0", Offset = "0x250D0D0", VA = "0x18250E6D0")]
    public int TotalPlayersCountToCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009734 token=0x6009734 RVA=0x250E6D0");
    }

    [Token(Token = "0x6009737")]
    [Address(RVA = "0x250E8F0", Offset = "0x250D2F0", VA = "0x18250E8F0")]
    public void OnSmokeGrenadesDeserialized(List<SmokeGrenadeNetworkData> netGrenadeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009737 token=0x6009737 RVA=0x250E8F0");
    }

    [Token(Token = "0x6009738")]
    [Address(RVA = "0x250EC00", Offset = "0x250D600", VA = "0x18250EC00")]
    public void OnVolumetricGrenadesDeserialized(List<VolumetricGrenadeNetworkData> netGrenadeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009738 token=0x6009738 RVA=0x250EC00");
    }

    [Token(Token = "0x6009739")]
    [Address(RVA = "0x250EF10", Offset = "0x250D910", VA = "0x18250EF10")]
    private void WorldInteractiveObjectOnDoorStateChanged(WorldInteractiveObject door, EDoorState stateBefore, EDoorState stateAfter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009739 token=0x6009739 RVA=0x250EF10");
    }

    [Token(Token = "0x600973A")]
    [Address(RVA = "0x250EFB0", Offset = "0x250D9B0", VA = "0x18250EFB0")]
    public int CanPlayerSeepThrough(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600973A token=0x600973A RVA=0x250EFB0");
    }

    [Token(Token = "0x600973B")]
    [Address(RVA = "0x250F4F0", Offset = "0x250DEF0", VA = "0x18250F4F0")]
    public void RegisterBorderZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600973B token=0x600973B RVA=0x250F4F0");
    }

    [Token(Token = "0x600973C")]
    [Address(RVA = "0x250F6E0", Offset = "0x250E0E0", VA = "0x18250F6E0")]
    public int GetMaxExistingGroupSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600973C token=0x600973C RVA=0x250F6E0");
    }

    [Token(Token = "0x600973D")]
    [Address(RVA = "0x250FC50", Offset = "0x250E650", VA = "0x18250FC50")]
    public void RegisterRestrictableZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600973D token=0x600973D RVA=0x250FC50");
    }

    [Token(Token = "0x600973E")]
    [Address(RVA = "0x250FDB0", Offset = "0x250E7B0", VA = "0x18250FDB0", Slot = "61")]
    public virtual void OnGameStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600973E token=0x600973E RVA=0x250FDB0");
    }

    [Token(Token = "0x600973F")]
    [Address(RVA = "0x250FDD0", Offset = "0x250E7D0", VA = "0x18250FDD0")]
    public void RegisterLocationAudioSourcesInCulling(Transform listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600973F token=0x600973F RVA=0x250FDD0");
    }

    [Token(Token = "0x6009740")]
    [Address(RVA = "0x25102C0", Offset = "0x250ECC0", VA = "0x1825102C0")]
    public void RegisterSourceInAudioCulling(AudioSource source, bool restartSource = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009740 token=0x6009740 RVA=0x25102C0");
    }

    [Token(Token = "0x6009741")]
    [Address(RVA = "0x2510430", Offset = "0x250EE30", VA = "0x182510430")]
    public void RemoveSourceFromAudioCulling(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009741 token=0x6009741 RVA=0x2510430");
    }

    [Token(Token = "0x6009742")]
    [Address(RVA = "0x2510540", Offset = "0x250EF40", VA = "0x182510540")]
    protected GameWorld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009742 token=0x6009742 RVA=0x2510540");
    }

    [Token(Token = "0x6009743")]
    [Address(RVA = "0x2511C70", Offset = "0x2510670", VA = "0x182511C70")]
    static GameWorld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009743 token=0x6009743 RVA=0x2511C70");
    }

    [Token(Token = "0x6009744")]
    [Address(RVA = "0x24FD550", Offset = "0x24FBF50", VA = "0x1824FD550")]
    [CompilerGenerated]
    private float _003CRegisterPlayer_003Eb__307_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009744 token=0x6009744 RVA=0x24FD550");
    }

    [Token(Token = "0x6009745")]
    [Address(RVA = "0x2511D30", Offset = "0x2510730", VA = "0x182511D30")]
    [CompilerGenerated]
    private static bool _003CManageQuestLoot_003Eg__CheckCompletableItemCondition_007C310_0(
        CompletableItem.CompletableCondition[] conditions,
        ref _003C_003Ec__DisplayClass310_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009745 token=0x6009745 RVA=0x2511D30");
    }

    [Token(Token = "0x6009746")]
    [Address(RVA = "0x2511E20", Offset = "0x2510820", VA = "0x182511E20")]
    [CompilerGenerated]
    private static bool _003CManageQuestLoot_003Eg__CheckQuestConditions_007C310_1(
        CompletableItem.QuestStatusCondition[] conditions,
        ref _003C_003Ec__DisplayClass310_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009746 token=0x6009746 RVA=0x2511E20");
    }
}
