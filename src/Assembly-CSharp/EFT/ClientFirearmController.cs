// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200219A")]
internal sealed class ClientFirearmController : Player.FirearmController
{
    [Token(Token = "0x200219B")]
    public class ClientBoltActionFireOperation : BoltActionFireOperation
    {
        [Token(Token = "0x400C1BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private readonly ClientFirearmController _clientFirearmController;

        [Token(Token = "0x400C1BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private bool _boltActionReloadSended;

        [Token(Token = "0x600D954")]
        [Address(RVA = "0xBBE980", Offset = "0xBBD380", VA = "0x180BBE980")]
        public ClientBoltActionFireOperation(Player.FirearmController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D954 token=0x600D954 RVA=0xBBE980");
        }

        [Token(Token = "0x600D955")]
        [Address(RVA = "0xBBEA40", Offset = "0xBBD440", VA = "0x180BBEA40", Slot = "87")]
        public override void Start()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D955 token=0x600D955 RVA=0xBBEA40");
        }

        [Token(Token = "0x600D956")]
        [Address(RVA = "0xBBEB40", Offset = "0xBBD540", VA = "0x180BBEB40", Slot = "33")]
        public override void SetTriggerPressed(bool pressed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D956 token=0x600D956 RVA=0xBBEB40");
        }

        [Token(Token = "0x600D957")]
        [Address(RVA = "0xBBEC50", Offset = "0xBBD650", VA = "0x180BBEC50", Slot = "35")]
        public override void SetInventoryOpened(bool opened)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D957 token=0x600D957 RVA=0xBBEC50");
        }

        [Token(Token = "0x600D958")]
        [Address(RVA = "0xBBECA0", Offset = "0xBBD6A0", VA = "0x180BBECA0", Slot = "47")]
        public override void ReloadMag(Magazine magazine, ItemAddress itemAddress, Callback finishCallback, Callback startCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D958 token=0x600D958 RVA=0xBBECA0");
        }

        [Token(Token = "0x600D959")]
        [Address(RVA = "0xBBED10", Offset = "0xBBD710", VA = "0x180BBED10", Slot = "48")]
        public override void QuickReloadMag(Magazine magazine, Callback finishCallback, Callback startCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D959 token=0x600D959 RVA=0xBBED10");
        }

        [Token(Token = "0x600D95A")]
        [Address(RVA = "0xBBED70", Offset = "0xBBD770", VA = "0x180BBED70", Slot = "50")]
        public override void ReloadWithAmmo(AmmoPack ammoPack, Callback finishCallback, Callback startCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D95A token=0x600D95A RVA=0xBBED70");
        }

        [Token(Token = "0x600D95B")]
        [Address(RVA = "0xBBEDD0", Offset = "0xBBD7D0", VA = "0x180BBEDD0")]
        private void SendBoltActionReloadInPacket(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D95B token=0x600D95B RVA=0xBBEDD0");
        }

        [Token(Token = "0x600D95C")]
        [Address(RVA = "0xBBEE10", Offset = "0xBBD810", VA = "0x180BBEE10", Slot = "7")]
        public override void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D95C token=0x600D95C RVA=0xBBEE10");
        }
    }

    [Token(Token = "0x200219C")]
    public class ClientPlayerReloadCylinderMagOperation : ReloadCylinderMagOperation
    {
        [Token(Token = "0x400C1BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private readonly ClientFirearmController _clientFirearmController;

        [Token(Token = "0x600D95D")]
        [Address(RVA = "0xBBEE30", Offset = "0xBBD830", VA = "0x180BBEE30")]
        public ClientPlayerReloadCylinderMagOperation(Player.FirearmController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D95D token=0x600D95D RVA=0xBBEE30");
        }

        [Token(Token = "0x600D95E")]
        [Address(RVA = "0xBBEEE0", Offset = "0xBBD8E0", VA = "0x180BBEEE0", Slot = "33")]
        public override void SetTriggerPressed(bool pressed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D95E token=0x600D95E RVA=0xBBEEE0");
        }

        [Token(Token = "0x600D95F")]
        [Address(RVA = "0xBBEF50", Offset = "0xBBD950", VA = "0x180BBEF50", Slot = "87")]
        protected override void SwitchToIdle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D95F token=0x600D95F RVA=0xBBEF50");
        }
    }

    [Token(Token = "0x200219D")]
    public class ClientPlayerReloadInternalMagOperation : ReloadInternalMagOperation
    {
        [Token(Token = "0x400C1BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private readonly ClientFirearmController _clientFirearmController;

        [Token(Token = "0x600D960")]
        [Address(RVA = "0xBBEFA0", Offset = "0xBBD9A0", VA = "0x180BBEFA0")]
        public ClientPlayerReloadInternalMagOperation(Player.FirearmController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D960 token=0x600D960 RVA=0xBBEFA0");
        }

        [Token(Token = "0x600D961")]
        [Address(RVA = "0xBBF050", Offset = "0xBBDA50", VA = "0x180BBF050", Slot = "33")]
        public override void SetTriggerPressed(bool pressed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D961 token=0x600D961 RVA=0xBBF050");
        }

        [Token(Token = "0x600D962")]
        [Address(RVA = "0xBBF0C0", Offset = "0xBBDAC0", VA = "0x180BBF0C0", Slot = "86")]
        protected override void SwitchToIdle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D962 token=0x600D962 RVA=0xBBF0C0");
        }
    }

    [Token(Token = "0x200219E")]
    public class ClientPlayerReloadInternalMagWithOpenBoltOperation : ReloadInternalMagWithOpenBoltOperation
    {
        [Token(Token = "0x400C1C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private readonly ClientFirearmController _clientFirearmController;

        [Token(Token = "0x600D963")]
        [Address(RVA = "0xBBF100", Offset = "0xBBDB00", VA = "0x180BBF100")]
        public ClientPlayerReloadInternalMagWithOpenBoltOperation(Player.FirearmController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D963 token=0x600D963 RVA=0xBBF100");
        }

        [Token(Token = "0x600D964")]
        [Address(RVA = "0xBBF050", Offset = "0xBBDA50", VA = "0x180BBF050", Slot = "33")]
        public override void SetTriggerPressed(bool pressed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D964 token=0x600D964 RVA=0xBBF050");
        }

        [Token(Token = "0x600D965")]
        [Address(RVA = "0xBBF1B0", Offset = "0xBBDBB0", VA = "0x180BBF1B0", Slot = "86")]
        protected override void SwitchToIdle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D965 token=0x600D965 RVA=0xBBF1B0");
        }
    }

    [Token(Token = "0x200219F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x400C1C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemAddress itemAddress;

        [Token(Token = "0x400C1C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClientFirearmController _003C_003E4__this;

        [Token(Token = "0x400C1C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Magazine magazine;

        [Token(Token = "0x600D966")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D966 token=0x600D966 RVA=0x6C2000");
        }

        [Token(Token = "0x600D967")]
        [Address(RVA = "0xBBF1F0", Offset = "0xBBDBF0", VA = "0x180BBF1F0")]
        internal void _003CReloadMag_003Eb__0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D967 token=0x600D967 RVA=0xBBF1F0");
        }
    }

    [Token(Token = "0x20021A0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x400C1C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientFirearmController _003C_003E4__this;

        [Token(Token = "0x400C1C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool quickReload;

        [Token(Token = "0x400C1C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string[] ammoIds;

        [Token(Token = "0x400C1C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<int> shellsIndexes;

        [Token(Token = "0x400C1C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CylinderMagazine cylinderMagazine;

        [Token(Token = "0x600D968")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D968 token=0x600D968 RVA=0x6C2000");
        }

        [Token(Token = "0x600D969")]
        [Address(RVA = "0xBBF490", Offset = "0xBBDE90", VA = "0x180BBF490")]
        internal void _003CReloadCylinderMagazine_003Eb__0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D969 token=0x600D969 RVA=0xBBF490");
        }
    }

    [Token(Token = "0x20021A1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x400C1C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemAddress placeToPutContainedAmmoMagazine;

        [Token(Token = "0x400C1CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClientFirearmController _003C_003E4__this;

        [Token(Token = "0x400C1CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AmmoPack ammoPack;

        [Token(Token = "0x600D96A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D96A token=0x600D96A RVA=0x6C2000");
        }

        [Token(Token = "0x600D96B")]
        [Address(RVA = "0xBBF6C0", Offset = "0xBBE0C0", VA = "0x180BBF6C0")]
        internal void _003CReloadBarrels_003Eb__0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D96B token=0x600D96B RVA=0xBBF6C0");
        }
    }

    [Token(Token = "0x20021A2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x400C1CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientFirearmController _003C_003E4__this;

        [Token(Token = "0x400C1CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string[] ammoIds;

        [Token(Token = "0x600D96C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D96C token=0x600D96C RVA=0x6C2000");
        }

        [Token(Token = "0x600D96D")]
        [Address(RVA = "0xBBF960", Offset = "0xBBE360", VA = "0x180BBF960")]
        internal void _003CReloadWithAmmo_003Eb__0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D96D token=0x600D96D RVA=0xBBF960");
        }
    }

    [Token(Token = "0x20021A3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x400C1CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientFirearmController _003C_003E4__this;

        [Token(Token = "0x400C1CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CylinderMagazine cylinderMagazine;

        [Token(Token = "0x600D96E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D96E token=0x600D96E RVA=0x6C2000");
        }

        [Token(Token = "0x600D96F")]
        [Address(RVA = "0xBBFA70", Offset = "0xBBE470", VA = "0x180BBFA70")]
        internal void _003CRollCylinder_003Eb__0(IResult finishCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D96F token=0x600D96F RVA=0xBBFA70");
        }
    }

    [Token(Token = "0x400C1B4")]
    private const int MAX_SHOTS_FOR_APPROVE = 12;

    [Token(Token = "0x400C1B5")]
    private const int MAX_SPECTATOR_SCOPE_ZOOM_STATUSES = 7;

    [Token(Token = "0x400C1B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    public FirearmPacket FirearmPacket;

    [Token(Token = "0x400C1B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x430")]
    private readonly List<Shot> _firedShots;

    [Token(Token = "0x400C1B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x438")]
    private readonly List<Shot> _shotsWaitingApproval;

    [Token(Token = "0x400C1B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x440")]
    private readonly Shot[] _shotsFragmentsBuffer;

    [Token(Token = "0x400C1BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x448")]
    private byte LastShotId;

    [Token(Token = "0x400C1BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44C")]
    private EShotType LastShotType;

    [Token(Token = "0x600D91E")]
    [Address(RVA = "0xBB9BC0", Offset = "0xBB85C0", VA = "0x180BB9BC0", Slot = "177")]
    protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D91E token=0x600D91E RVA=0xBB9BC0");
    }

    [Token(Token = "0x600D91F")]
    [Address(RVA = "0xBB9E70", Offset = "0xBB8870", VA = "0x180BB9E70")]
    internal static ClientFirearmController Create(ClientPlayer player, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D91F token=0x600D91F RVA=0xBB9E70");
    }

    [Token(Token = "0x600D920")]
    [Address(RVA = "0xBB9EF0", Offset = "0xBB88F0", VA = "0x180BB9EF0")]
    internal static Task<ClientFirearmController> CreateAsync(ClientPlayer player, string itemId, bool isStationaryWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D920 token=0x600D920 RVA=0xBB9EF0");
    }

    [Token(Token = "0x600D921")]
    [Address(RVA = "0xBBA290", Offset = "0xBB8C90", VA = "0x180BBA290", Slot = "228")]
    protected override void InitBallisticCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D921 token=0x600D921 RVA=0xBBA290");
    }

    [Token(Token = "0x600D922")]
    [Address(RVA = "0xBBA470", Offset = "0xBB8E70", VA = "0x180BBA470", Slot = "230")]
    protected override void RemoveBallisticCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D922 token=0x600D922 RVA=0xBBA470");
    }

    [Token(Token = "0x600D923")]
    [Address(RVA = "0xBBA4E0", Offset = "0xBB8EE0", VA = "0x180BBA4E0", Slot = "247")]
    public override bool ChangeFireMode(Weapon.EFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D923 token=0x600D923 RVA=0xBBA4E0");
    }

    [Token(Token = "0x600D924")]
    [Address(RVA = "0xBBA620", Offset = "0xBB9020", VA = "0x180BBA620", Slot = "245")]
    public override void ChangeAimingMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D924 token=0x600D924 RVA=0xBBA620");
    }

    [Token(Token = "0x600D925")]
    [Address(RVA = "0xBBA6B0", Offset = "0xBB90B0", VA = "0x180BBA6B0", Slot = "246")]
    public override void ChangeAimingMode(int modeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D925 token=0x600D925 RVA=0xBBA6B0");
    }

    [Token(Token = "0x600D926")]
    [Address(RVA = "0xBBA7D0", Offset = "0xBB91D0", VA = "0x180BBA7D0", Slot = "175")]
    protected override void CompassStateHandler(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D926 token=0x600D926 RVA=0xBBA7D0");
    }

    [Token(Token = "0x600D927")]
    [Address(RVA = "0xBBA7F0", Offset = "0xBB91F0", VA = "0x180BBA7F0", Slot = "111")]
    public override void SetInventoryOpened(bool opened)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D927 token=0x600D927 RVA=0xBBA7F0");
    }

    [Token(Token = "0x600D928")]
    [Address(RVA = "0xBBA970", Offset = "0xBB9370", VA = "0x180BBA970", Slot = "244")]
    public override void SetAim(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D928 token=0x600D928 RVA=0xBBA970");
    }

    [Token(Token = "0x600D929")]
    [Address(RVA = "0xBBAA60", Offset = "0xBB9460", VA = "0x180BBAA60", Slot = "123")]
    protected override void AimingChanged(bool newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D929 token=0x600D929 RVA=0xBBAA60");
    }

    [Token(Token = "0x600D92A")]
    [Address(RVA = "0xBBAAC0", Offset = "0xBB94C0", VA = "0x180BBAAC0", Slot = "253")]
    public override void ReloadMag(Magazine magazine, [CanBeNull] ItemAddress itemAddress, [CanBeNull] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D92A token=0x600D92A RVA=0xBBAAC0");
    }

    [Token(Token = "0x600D92B")]
    [Address(RVA = "0xBBAD10", Offset = "0xBB9710", VA = "0x180BBAD10", Slot = "254")]
    public override void QuickReloadMag(Magazine magazine, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D92B token=0x600D92B RVA=0xBBAD10");
    }

    [Token(Token = "0x600D92C")]
    [Address(RVA = "0xBBAFA0", Offset = "0xBB99A0", VA = "0x180BBAFA0", Slot = "256")]
    public override void ReloadCylinderMagazine(AmmoPack ammoPack, Callback callback, bool quickReload = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D92C token=0x600D92C RVA=0xBBAFA0");
    }

    [Token(Token = "0x600D92D")]
    [Address(RVA = "0xBBB280", Offset = "0xBB9C80", VA = "0x180BBB280", Slot = "258")]
    public override void ReloadBarrels(AmmoPack ammoPack, ItemAddress placeToPutContainedAmmoMagazine, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D92D token=0x600D92D RVA=0xBBB280");
    }

    [Token(Token = "0x600D92E")]
    [Address(RVA = "0xBBB520", Offset = "0xBB9F20", VA = "0x180BBB520", Slot = "257")]
    public override void ReloadWithAmmo(AmmoPack ammoPack, [CanBeNull] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D92E token=0x600D92E RVA=0xBBB520");
    }

    [Token(Token = "0x600D92F")]
    [Address(RVA = "0xBBB760", Offset = "0xBBA160", VA = "0x180BBB760", Slot = "255")]
    public override void ReloadGrenadeLauncher(AmmoPack ammoPack, [CanBeNull] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D92F token=0x600D92F RVA=0xBBB760");
    }

    [Token(Token = "0x600D930")]
    [Address(RVA = "0xBBB8D0", Offset = "0xBBA2D0", VA = "0x180BBB8D0", Slot = "249")]
    public override bool ExamineWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D930 token=0x600D930 RVA=0xBBB8D0");
    }

    [Token(Token = "0x600D931")]
    [Address(RVA = "0xBBB900", Offset = "0xBBA300", VA = "0x180BBB900", Slot = "250")]
    public override void RollCylinder(bool rollToZeroCamora)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D931 token=0x600D931 RVA=0xBBB900");
    }

    [Token(Token = "0x600D932")]
    [Address(RVA = "0xBBBBF0", Offset = "0xBBA5F0", VA = "0x180BBBBF0", Slot = "99")]
    public override void ShowGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D932 token=0x600D932 RVA=0xBBBBF0");
    }

    [Token(Token = "0x600D933")]
    [Address(RVA = "0xBBBC00", Offset = "0xBBA600", VA = "0x180BBBC00", Slot = "251")]
    public override bool CheckAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D933 token=0x600D933 RVA=0xBBBC00");
    }

    [Token(Token = "0x600D934")]
    [Address(RVA = "0xBBBC30", Offset = "0xBBA630", VA = "0x180BBBC30", Slot = "252")]
    public override bool CheckChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D934 token=0x600D934 RVA=0xBBBC30");
    }

    [Token(Token = "0x600D935")]
    [Address(RVA = "0xBBBDC0", Offset = "0xBBA7C0", VA = "0x180BBBDC0", Slot = "248")]
    public override bool CheckFireMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D935 token=0x600D935 RVA=0xBBBDC0");
    }

    [Token(Token = "0x600D936")]
    [Address(RVA = "0xBBBEE0", Offset = "0xBBA8E0", VA = "0x180BBBEE0", Slot = "261")]
    public override bool SetLightsState(LightsState[] lightsStates, bool force = false, bool animated = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D936 token=0x600D936 RVA=0xBBBEE0");
    }

    [Token(Token = "0x600D937")]
    [Address(RVA = "0xBBC1F0", Offset = "0xBBABF0", VA = "0x180BBC1F0", Slot = "262")]
    public override void SetScopeMode(ScopeState[] scopeStates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D937 token=0x600D937 RVA=0xBBC1F0");
    }

    [Token(Token = "0x600D938")]
    [Address(RVA = "0xBBC220", Offset = "0xBBAC20", VA = "0x180BBC220", Slot = "232")]
    public override void UnderbarrelSightingRangeUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D938 token=0x600D938 RVA=0xBBC220");
    }

    [Token(Token = "0x600D939")]
    [Address(RVA = "0xBBC2A0", Offset = "0xBBACA0", VA = "0x180BBC2A0", Slot = "231")]
    public override void UnderbarrelSightingRangeDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D939 token=0x600D939 RVA=0xBBC2A0");
    }

    [Token(Token = "0x600D93A")]
    [Address(RVA = "0xBBC320", Offset = "0xBBAD20", VA = "0x180BBC320", Slot = "271")]
    public override void OpticCalibrationSwitchUp(ScopeState[] scopeStates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D93A token=0x600D93A RVA=0xBBC320");
    }

    [Token(Token = "0x600D93B")]
    [Address(RVA = "0xBBC390", Offset = "0xBBAD90", VA = "0x180BBC390", Slot = "272")]
    public override void OpticCalibrationSwitchDown(ScopeState[] scopeStates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D93B token=0x600D93B RVA=0xBBC390");
    }

    [Token(Token = "0x600D93C")]
    [Address(RVA = "0xBBC400", Offset = "0xBBAE00", VA = "0x180BBC400")]
    private void RefreshSightsStatusInFirearmPacket(ScopeState[] scopeStates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D93C token=0x600D93C RVA=0xBBC400");
    }

    [Token(Token = "0x600D93D")]
    [Address(RVA = "0xBBC710", Offset = "0xBBB110", VA = "0x180BBC710", Slot = "226")]
    protected override void SmoothScopeZoomValueChanged(SightComponent sightComponent, float scopeZoomValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D93D token=0x600D93D RVA=0xBBC710");
    }

    [Token(Token = "0x600D93E")]
    [Address(RVA = "0xBBCC70", Offset = "0xBBB670", VA = "0x180BBCC70", Slot = "234")]
    public override bool ToggleLauncher(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D93E token=0x600D93E RVA=0xBBCC70");
    }

    [Token(Token = "0x600D93F")]
    [Address(RVA = "0xBBCCD0", Offset = "0xBBB6D0", VA = "0x180BBCCD0", Slot = "235")]
    public override void ChangeLeftStance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D93F token=0x600D93F RVA=0xBBCCD0");
    }

    [Token(Token = "0x600D940")]
    [Address(RVA = "0xBBCDB0", Offset = "0xBBB7B0", VA = "0x180BBCDB0", Slot = "268")]
    protected override void ProcessShotInPacket(
        IWeapon weapon,
        int chamberIndex,
        float overheat,
        Vector3 shotPosition,
        Vector3 shotDirection,
        Vector3 fireportPosition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D940 token=0x600D940 RVA=0xBBCDB0");
    }

    [Token(Token = "0x600D941")]
    [Address(RVA = "0xBBD040", Offset = "0xBBBA40", VA = "0x180BBD040")]
    private void SendCylinderMagPacket(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D941 token=0x600D941 RVA=0xBBD040");
    }

    [Token(Token = "0x600D942")]
    [Address(RVA = "0xBBD150", Offset = "0xBBBB50", VA = "0x180BBD150", Slot = "267")]
    protected override void SendStartOneShotFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D942 token=0x600D942 RVA=0xBBD150");
    }

    [Token(Token = "0x600D943")]
    [Address(RVA = "0xBBD160", Offset = "0xBBBB60", VA = "0x180BBD160", Slot = "269")]
    protected override void CreateFlareShot(Ammo ammo, Vector3 shotPosition, Vector3 shotForward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D943 token=0x600D943 RVA=0xBBD160");
    }

    [Token(Token = "0x600D944")]
    [Address(RVA = "0xBBD1E0", Offset = "0xBBBBE0", VA = "0x180BBD1E0", Slot = "270")]
    protected override void CreateRocketShot(Ammo ammo, Vector3 shotPosition, Vector3 shotForward, [Optional] Transform smokeport)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D944 token=0x600D944 RVA=0xBBD1E0");
    }

    [Token(Token = "0x600D945")]
    [Address(RVA = "0xBBD260", Offset = "0xBBBC60", VA = "0x180BBD260", Slot = "265")]
    protected override void ShotMisfired(Ammo ammo, Weapon.EMalfunctionState malfunctionState, float overheat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D945 token=0x600D945 RVA=0xBBD260");
    }

    [Token(Token = "0x600D946")]
    [Address(RVA = "0xBBD3F0", Offset = "0xBBBDF0", VA = "0x180BBD3F0", Slot = "264")]
    protected internal override void DryShot(int chamberIndex = 0, bool underbarrelShot = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D946 token=0x600D946 RVA=0xBBD3F0");
    }

    [Token(Token = "0x600D947")]
    [Address(RVA = "0xBBD560", Offset = "0xBBBF60", VA = "0x180BBD560", Slot = "117")]
    public override void BallisticUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D947 token=0x600D947 RVA=0xBBD560");
    }

    [Token(Token = "0x600D948")]
    [Address(RVA = "0xBBD5D0", Offset = "0xBBBFD0", VA = "0x180BBD5D0", Slot = "266")]
    protected override void RegisterShot(Item weapon, Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D948 token=0x600D948 RVA=0xBBD5D0");
    }

    [Token(Token = "0x600D949")]
    [Address(RVA = "0xBBD630", Offset = "0xBBC030", VA = "0x180BBD630")]
    private void UpdateShotsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D949 token=0x600D949 RVA=0xBBD630");
    }

    [Token(Token = "0x600D94A")]
    [Address(RVA = "0xBBDDB0", Offset = "0xBBC7B0", VA = "0x180BBDDB0")]
    private void AbortInternalMagReloadOperation(int ammoToLoadIntoMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D94A token=0x600D94A RVA=0xBBDDB0");
    }

    [Token(Token = "0x600D94B")]
    [Address(RVA = "0xBBDE30", Offset = "0xBBC830", VA = "0x180BBDE30")]
    private void ReloadInternalMagFinished(int ammoToLoadIntoMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D94B token=0x600D94B RVA=0xBBDE30");
    }

    [Token(Token = "0x600D94C")]
    [Address(RVA = "0xBBDEB0", Offset = "0xBBC8B0", VA = "0x180BBDEB0", Slot = "259")]
    public override bool CanStartReload(bool checkWeaponMalfunctions = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D94C token=0x600D94C RVA=0xBBDEB0");
    }

    [Token(Token = "0x600D94D")]
    [Address(RVA = "0xBBDF60", Offset = "0xBBC960", VA = "0x180BBDF60", Slot = "238")]
    public override bool CanPressTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D94D token=0x600D94D RVA=0xBBDF60");
    }

    [Token(Token = "0x600D94E")]
    [Address(RVA = "0xBBDFF0", Offset = "0xBBC9F0", VA = "0x180BBDFF0", Slot = "236")]
    public override bool ToggleBipod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D94E token=0x600D94E RVA=0xBBDFF0");
    }

    [Token(Token = "0x600D94F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "273")]
    protected override void LightAndSoundShot(Vector3 point, Vector3 direction, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D94F token=0x600D94F RVA=0x6C2000");
    }

    [Token(Token = "0x600D950")]
    [Address(RVA = "0xBBE020", Offset = "0xBBCA20", VA = "0x180BBE020")]
    public ClientFirearmController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D950 token=0x600D950 RVA=0xBBE020");
    }

    [Token(Token = "0x600D951")]
    [Address(RVA = "0xBBE2E0", Offset = "0xBBCCE0", VA = "0x180BBE2E0")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__0_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D951 token=0x600D951 RVA=0xBBE2E0");
    }

    [Token(Token = "0x600D952")]
    [Address(RVA = "0xBBE4C0", Offset = "0xBBCEC0", VA = "0x180BBE4C0")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__0_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D952 token=0x600D952 RVA=0xBBE4C0");
    }

    [Token(Token = "0x600D953")]
    [Address(RVA = "0xBBE5A0", Offset = "0xBBCFA0", VA = "0x180BBE5A0")]
    [CompilerGenerated]
    private Player.ObjectInHandsOperation _003CGetOperationFactoryDelegates_003Eb__0_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D953 token=0x600D953 RVA=0xBBE5A0");
    }
}
