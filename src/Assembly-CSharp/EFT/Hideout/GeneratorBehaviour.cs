// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Communications;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025B0")]
public class GeneratorBehaviour : AreaBehaviour, IConsumer, IGenerator, IHideoutStart, IDisposable, IConsumerAreaBehaviour
{
    [Token(Token = "0x400D3EF")]
    private const int WARNING_THRESHOLD_PERCENTAGE = 5;

    [Token(Token = "0x400D3F0")]
    [FieldOffset(Offset = "0x0")]
    public static readonly BindableEvent<ELightStatus> OnGeneratorInstalledHandler;

    [Token(Token = "0x400D3F1")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static bool IsGeneratorInstalled__BackingField;

    [Token(Token = "0x400D3F2")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<Item, int> m_OnConsumableItemChanged;

    [Token(Token = "0x400D3F3")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<IGenerator, bool> m_OnWorkingStateChanged;

    [Token(Token = "0x400D3F4")]
    [FieldOffset(Offset = "0x78")]
    private HideoutNotification _fuelAlertNotification;

    [Token(Token = "0x400D3F5")]
    [FieldOffset(Offset = "0x80")]
    private HideoutNotification _emptyFuelNotification;

    [Token(Token = "0x400D3F6")]
    [FieldOffset(Offset = "0x88")]
    private ResourceConsumer _resourceConsumer;

    [Token(Token = "0x400D3F7")]
    [FieldOffset(Offset = "0x10")]
    private static AreaDetailsData _fuelDetails;

    [Token(Token = "0x400D3F8")]
    [FieldOffset(Offset = "0x90")]
    private bool _isWorking;

    [Token(Token = "0x1700224E")]
    public static bool IsGeneratorInstalled
    {
        [Token(Token = "0x600ED22")]
        [Address(RVA = "0xD52AD0", Offset = "0xD514D0", VA = "0x180D52AD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED22 token=0x600ED22 RVA=0xD52AD0"); }
        [Token(Token = "0x600ED23")]
        [Address(RVA = "0xD52B30", Offset = "0xD51530", VA = "0x180D52B30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED23 token=0x600ED23 RVA=0xD52B30"); }
    }

    [Token(Token = "0x1700224F")]
    public ResourceConsumer ResourceConsumer
    {
        [Token(Token = "0x600ED28")]
        [Address(RVA = "0xD52FD0", Offset = "0xD519D0", VA = "0x180D52FD0", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED28 token=0x600ED28 RVA=0xD52FD0"); }
    }

    [Token(Token = "0x17002250")]
    public static AreaDetailsData FuelDetails
    {
        [Token(Token = "0x600ED29")]
        [Address(RVA = "0xD53080", Offset = "0xD51A80", VA = "0x180D53080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED29 token=0x600ED29 RVA=0xD53080"); }
    }

    [Token(Token = "0x17002251")]
    public override bool HasError
    {
        [Token(Token = "0x600ED2A")]
        [Address(RVA = "0xD53190", Offset = "0xD51B90", VA = "0x180D53190", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED2A token=0x600ED2A RVA=0xD53190"); }
    }

    [Token(Token = "0x17002252")]
    public bool Changeable
    {
        [Token(Token = "0x600ED2B")]
        [Address(RVA = "0xD4DB30", Offset = "0xD4C530", VA = "0x180D4DB30", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED2B token=0x600ED2B RVA=0xD4DB30"); }
    }

    [Token(Token = "0x17002253")]
    public BarterItem[] UsingItems
    {
        [Token(Token = "0x600ED2C")]
        [Address(RVA = "0xD531D0", Offset = "0xD51BD0", VA = "0x180D531D0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED2C token=0x600ED2C RVA=0xD531D0"); }
    }

    [Token(Token = "0x17002254")]
    public float Consumption
    {
        [Token(Token = "0x600ED2D")]
        [Address(RVA = "0xD531F0", Offset = "0xD51BF0", VA = "0x180D531F0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED2D token=0x600ED2D RVA=0xD531F0"); }
    }

    [Token(Token = "0x17002255")]
    public float ConsumptionReduction
    {
        [Token(Token = "0x600ED2E")]
        [Address(RVA = "0xD53220", Offset = "0xD51C20", VA = "0x180D53220", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED2E token=0x600ED2E RVA=0xD53220"); }
    }

    [Token(Token = "0x17002256")]
    public bool SwitchedOn
    {
        [Token(Token = "0x600ED2F")]
        [Address(RVA = "0xD53240", Offset = "0xD51C40", VA = "0x180D53240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED2F token=0x600ED2F RVA=0xD53240"); }
    }

    [Token(Token = "0x17002257")]
    public bool IsWorking
    {
        [Token(Token = "0x600ED30")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260", Slot = "24")]
        get
        {
            // Reimplemented token=0x0600ED30 nativeRVA=0xD53260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isWorking;
        }
        [Token(Token = "0x600ED31")]
        [Address(RVA = "0xD53270", Offset = "0xD51C70", VA = "0x180D53270")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED31 token=0x600ED31 RVA=0xD53270"); }
    }

    [Token(Token = "0x140002CB")]
    public event Action<Item, int> OnConsumableItemChanged
    {
        [Token(Token = "0x600ED24")]
        [Address(RVA = "0xD52B90", Offset = "0xD51590", VA = "0x180D52B90", Slot = "14")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED24 token=0x600ED24 RVA=0xD52B90"); }
        [Token(Token = "0x600ED25")]
        [Address(RVA = "0xD52CA0", Offset = "0xD516A0", VA = "0x180D52CA0", Slot = "15")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED25 token=0x600ED25 RVA=0xD52CA0"); }
    }

    [Token(Token = "0x140002CC")]
    public event Action<IGenerator, bool> OnWorkingStateChanged
    {
        [Token(Token = "0x600ED26")]
        [Address(RVA = "0xD52DB0", Offset = "0xD517B0", VA = "0x180D52DB0", Slot = "22")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED26 token=0x600ED26 RVA=0xD52DB0"); }
        [Token(Token = "0x600ED27")]
        [Address(RVA = "0xD52EC0", Offset = "0xD518C0", VA = "0x180D52EC0", Slot = "23")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED27 token=0x600ED27 RVA=0xD52EC0"); }
    }

    [Token(Token = "0x600ED32")]
    [Address(RVA = "0xD532C0", Offset = "0xD51CC0", VA = "0x180D532C0", Slot = "10")]
    public override void Init(AreaData area, AreaInfo profileInfo, InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED32 token=0x600ED32 RVA=0xD532C0");
    }

    [Token(Token = "0x600ED33")]
    [Address(RVA = "0xD53660", Offset = "0xD52060", VA = "0x180D53660")]
    private void OnStatusChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED33 token=0x600ED33 RVA=0xD53660");
    }

    [Token(Token = "0x600ED34")]
    [Address(RVA = "0xD536A0", Offset = "0xD520A0", VA = "0x180D536A0", Slot = "12")]
    protected override void Init(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED34 token=0x600ED34 RVA=0xD536A0");
    }

    [Token(Token = "0x600ED35")]
    [Address(RVA = "0xD538B0", Offset = "0xD522B0", VA = "0x180D538B0", Slot = "13")]
    protected override void LevelUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED35 token=0x600ED35 RVA=0xD538B0");
    }

    [Token(Token = "0x600ED36")]
    [Address(RVA = "0xD53A90", Offset = "0xD52490", VA = "0x180D53A90")]
    private void BonusChangedHandler(bool isActive, EBonusType bonusType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED36 token=0x600ED36 RVA=0xD53A90");
    }

    [Token(Token = "0x600ED37")]
    [Address(RVA = "0xD53AA0", Offset = "0xD524A0", VA = "0x180D53AA0")]
    private void UpdateConsumptionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED37 token=0x600ED37 RVA=0xD53AA0");
    }

    [Token(Token = "0x600ED38")]
    [Address(RVA = "0xD53D70", Offset = "0xD52770", VA = "0x180D53D70")]
    private void UpdateSlotsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED38 token=0x600ED38 RVA=0xD53D70");
    }

    [Token(Token = "0x600ED39")]
    [Address(RVA = "0xD53DB0", Offset = "0xD527B0", VA = "0x180D53DB0", Slot = "21")]
    public void InstallConsumableItems(BarterItem[] installedSupplies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED39 token=0x600ED39 RVA=0xD53DB0");
    }

    [Token(Token = "0x600ED3A")]
    [Address(RVA = "0xD53E20", Offset = "0xD52820", VA = "0x180D53E20", Slot = "27")]
    public void Start(float profileDecayTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED3A token=0x600ED3A RVA=0xD53E20");
    }

    [Token(Token = "0x600ED3B")]
    [Address(RVA = "0xD53FB0", Offset = "0xD529B0", VA = "0x180D53FB0", Slot = "25")]
    public bool Work(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED3B token=0x600ED3B RVA=0xD53FB0");
    }

    [Token(Token = "0x600ED3C")]
    [Address(RVA = "0xD54040", Offset = "0xD52A40", VA = "0x180D54040", Slot = "26")]
    public void SetSwitchedStatus(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED3C token=0x600ED3C RVA=0xD54040");
    }

    [Token(Token = "0x600ED3D")]
    [Address(RVA = "0xD54090", Offset = "0xD52A90", VA = "0x180D54090")]
    private void UpdateDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED3D token=0x600ED3D RVA=0xD54090");
    }

    [Token(Token = "0x600ED3E")]
    [Address(RVA = "0xD54460", Offset = "0xD52E60", VA = "0x180D54460", Slot = "28")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED3E token=0x600ED3E RVA=0xD54460");
    }

    [Token(Token = "0x600ED3F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GeneratorBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED3F token=0x600ED3F RVA=0x6C2000");
    }

    [Token(Token = "0x600ED40")]
    [Address(RVA = "0xD54630", Offset = "0xD53030", VA = "0x180D54630")]
    static GeneratorBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED40 token=0x600ED40 RVA=0xD54630");
    }
}
