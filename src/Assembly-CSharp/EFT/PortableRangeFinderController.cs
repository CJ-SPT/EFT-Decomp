// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.CameraControl;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B65")]
internal class PortableRangeFinderController : Player.UsableItemController
{
    [Token(Token = "0x2001B66")]
    internal class PortableRangeFinderDropBackpackOperation : DropBackpackOperation
    {
        [Token(Token = "0x600B345")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public PortableRangeFinderDropBackpackOperation(PortableRangeFinderController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B345 token=0x600B345 RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B346")]
        [Address(RVA = "0x848AE0", Offset = "0x8474E0", VA = "0x180848AE0", Slot = "30")]
        public override void SetAiming(bool isAiming)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B346 token=0x600B346 RVA=0x848AE0");
        }

        [Token(Token = "0x600B347")]
        [Address(RVA = "0x848E00", Offset = "0x847800", VA = "0x180848E00", Slot = "36")]
        protected override void InitiateIdlingOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B347 token=0x600B347 RVA=0x848E00");
        }
    }

    [Token(Token = "0x2001B67")]
    public sealed class ServerPortableRangeFinderDropBackpackOperation : ServerDropBackpackOperation
    {
        [Token(Token = "0x600B348")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public ServerPortableRangeFinderDropBackpackOperation(PortableRangeFinderController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B348 token=0x600B348 RVA=0x7DA6B0");
        }
    }

    [Token(Token = "0x2001B68")]
    internal class PortableRangeFinderIdling : Idling
    {
        [Token(Token = "0x600B349")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public PortableRangeFinderIdling(PortableRangeFinderController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B349 token=0x600B349 RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B34A")]
        [Address(RVA = "0x848E70", Offset = "0x847870", VA = "0x180848E70", Slot = "30")]
        public override void SetAiming(bool isAiming)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B34A token=0x600B34A RVA=0x848E70");
        }

        [Token(Token = "0x600B34B")]
        [Address(RVA = "0x8491C0", Offset = "0x847BC0", VA = "0x1808491C0", Slot = "29")]
        public override void HideWeapon(Action onHidden, bool fastDrop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B34B token=0x600B34B RVA=0x8491C0");
        }

        [Token(Token = "0x600B34C")]
        [Address(RVA = "0x849270", Offset = "0x847C70", VA = "0x180849270", Slot = "35")]
        protected override void InitiateDropBackpackOperation(IOneItemOperation oneItemOperation, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B34C token=0x600B34C RVA=0x849270");
        }
    }

    [Token(Token = "0x2001B69")]
    internal class PortableRangeFinderRemove : Remove
    {
        [Token(Token = "0x600B34D")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public PortableRangeFinderRemove(PortableRangeFinderController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B34D token=0x600B34D RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B34E")]
        [Address(RVA = "0x849320", Offset = "0x847D20", VA = "0x180849320", Slot = "35")]
        public override void Start(Action onHidden, bool fastDrop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B34E token=0x600B34E RVA=0x849320");
        }
    }

    [Token(Token = "0x2001B6A")]
    internal class PortableRangeFinderSpawnOperation : SpawnOperation
    {
        [Token(Token = "0x600B34F")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public PortableRangeFinderSpawnOperation(PortableRangeFinderController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B34F token=0x600B34F RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B350")]
        [Address(RVA = "0x849560", Offset = "0x847F60", VA = "0x180849560", Slot = "35")]
        protected override void SetIdlingOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B350 token=0x600B350 RVA=0x849560");
        }

        [Token(Token = "0x600B351")]
        [Address(RVA = "0x7974F0", Offset = "0x795EF0", VA = "0x1807974F0", Slot = "10")]
        protected override void SetLeftStanceAnimOnStartOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B351 token=0x600B351 RVA=0x7974F0");
        }
    }

    [Token(Token = "0x4009F88")]
    private const float RANGEFINDER_AIM_SPEED = 2f;

    [Token(Token = "0x4009F89")]
    [FieldOffset(Offset = "0xE0")]
    private OpticSight _opticSight;

    [Token(Token = "0x4009F8A")]
    [FieldOffset(Offset = "0xE8")]
    private TacticalRangeFinderController _rangeFinderController;

    [Token(Token = "0x17001AC7")]
    public OpticSight CurrentOpticSight
    {
        [Token(Token = "0x600B33B")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        get
        {
            // Reimplemented token=0x0600B33B nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticSight;
        }
    }

    [Token(Token = "0x600B33C")]
    [Address(RVA = "0x848210", Offset = "0x846C10", VA = "0x180848210", Slot = "177")]
    protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B33C token=0x600B33C RVA=0x848210");
    }

    [Token(Token = "0x600B33D")]
    [Address(RVA = "0x8485B0", Offset = "0x846FB0", VA = "0x1808485B0", Slot = "184")]
    protected override void InitializeController(Player player, WeaponPrefab weaponPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B33D token=0x600B33D RVA=0x8485B0");
    }

    [Token(Token = "0x600B33E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "190")]
    protected override void StateChangedHandler(EPlayerState previousstate, EPlayerState nextstate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B33E token=0x600B33E RVA=0x6C2000");
    }

    [Token(Token = "0x600B33F")]
    [Address(RVA = "0x8488A0", Offset = "0x8472A0", VA = "0x1808488A0", Slot = "189")]
    protected override void InitiateSpawnOperation(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B33F token=0x600B33F RVA=0x8488A0");
    }

    [Token(Token = "0x600B340")]
    [Address(RVA = "0x848910", Offset = "0x847310", VA = "0x180848910")]
    public PortableRangeFinderController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B340 token=0x600B340 RVA=0x848910");
    }

    [Token(Token = "0x600B341")]
    [Address(RVA = "0x848960", Offset = "0x847360", VA = "0x180848960")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B341 token=0x600B341 RVA=0x848960");
    }

    [Token(Token = "0x600B342")]
    [Address(RVA = "0x8489C0", Offset = "0x8473C0", VA = "0x1808489C0")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__5_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B342 token=0x600B342 RVA=0x8489C0");
    }

    [Token(Token = "0x600B343")]
    [Address(RVA = "0x848A20", Offset = "0x847420", VA = "0x180848A20")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__5_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B343 token=0x600B343 RVA=0x848A20");
    }

    [Token(Token = "0x600B344")]
    [Address(RVA = "0x848A80", Offset = "0x847480", VA = "0x180848A80")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__5_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B344 token=0x600B344 RVA=0x848A80");
    }
}
