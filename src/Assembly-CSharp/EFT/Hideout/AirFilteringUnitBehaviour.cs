// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025A2")]
public class AirFilteringUnitBehaviour : AreaBehaviour, IConsumer, IUpdate, IHideoutStart, IEnergyDependentBehaviour, IConsumerAreaBehaviour
{
    [Token(Token = "0x400D3D8")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<Item, int> m_OnConsumableItemChanged;

    [Token(Token = "0x400D3D9")]
    [FieldOffset(Offset = "0x70")]
    private ResourceConsumer _resourceConsumer;

    [Token(Token = "0x1700223F")]
    public ResourceConsumer ResourceConsumer
    {
        [Token(Token = "0x600ECC8")]
        [Address(RVA = "0xD4DA80", Offset = "0xD4C480", VA = "0x180D4DA80", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECC8 token=0x600ECC8 RVA=0xD4DA80"); }
    }

    [Token(Token = "0x17002240")]
    public bool Changeable
    {
        [Token(Token = "0x600ECC9")]
        [Address(RVA = "0xD4DB30", Offset = "0xD4C530", VA = "0x180D4DB30", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECC9 token=0x600ECC9 RVA=0xD4DB30"); }
    }

    [Token(Token = "0x17002241")]
    public BarterItem[] UsingItems
    {
        [Token(Token = "0x600ECCA")]
        [Address(RVA = "0xD4DB60", Offset = "0xD4C560", VA = "0x180D4DB60", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECCA token=0x600ECCA RVA=0xD4DB60"); }
    }

    [Token(Token = "0x17002242")]
    public float Consumption
    {
        [Token(Token = "0x600ECCB")]
        [Address(RVA = "0xD4DB80", Offset = "0xD4C580", VA = "0x180D4DB80", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECCB token=0x600ECCB RVA=0xD4DB80"); }
    }

    [Token(Token = "0x17002243")]
    public float ConsumptionReduction
    {
        [Token(Token = "0x600ECCC")]
        [Address(RVA = "0xD4DBB0", Offset = "0xD4C5B0", VA = "0x180D4DBB0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECCC token=0x600ECCC RVA=0xD4DBB0"); }
    }

    [Token(Token = "0x140002C9")]
    public event Action<Item, int> OnConsumableItemChanged
    {
        [Token(Token = "0x600ECC6")]
        [Address(RVA = "0xD4D860", Offset = "0xD4C260", VA = "0x180D4D860", Slot = "14")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECC6 token=0x600ECC6 RVA=0xD4D860"); }
        [Token(Token = "0x600ECC7")]
        [Address(RVA = "0xD4D970", Offset = "0xD4C370", VA = "0x180D4D970", Slot = "15")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECC7 token=0x600ECC7 RVA=0xD4D970"); }
    }

    [Token(Token = "0x600ECCD")]
    [Address(RVA = "0xD4DBD0", Offset = "0xD4C5D0", VA = "0x180D4DBD0", Slot = "10")]
    public override void Init(AreaData area, AreaInfo profileInfo, InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECCD token=0x600ECCD RVA=0xD4DBD0");
    }

    [Token(Token = "0x600ECCE")]
    [Address(RVA = "0xD4DF30", Offset = "0xD4C930", VA = "0x180D4DF30", Slot = "24")]
    public void EnergyGenerationChanged(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECCE token=0x600ECCE RVA=0xD4DF30");
    }

    [Token(Token = "0x600ECCF")]
    [Address(RVA = "0xD4DF60", Offset = "0xD4C960", VA = "0x180D4DF60")]
    private void OnStatusChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECCF token=0x600ECCF RVA=0xD4DF60");
    }

    [Token(Token = "0x600ECD0")]
    [Address(RVA = "0xD4DFA0", Offset = "0xD4C9A0", VA = "0x180D4DFA0")]
    private void OnItemResourceEndedHandler(Item item, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD0 token=0x600ECD0 RVA=0xD4DFA0");
    }

    [Token(Token = "0x600ECD1")]
    [Address(RVA = "0xD4E160", Offset = "0xD4CB60", VA = "0x180D4E160")]
    private void UpdateConsumptionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD1 token=0x600ECD1 RVA=0xD4E160");
    }

    [Token(Token = "0x600ECD2")]
    [Address(RVA = "0xD4E470", Offset = "0xD4CE70", VA = "0x180D4E470", Slot = "13")]
    protected override void LevelUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD2 token=0x600ECD2 RVA=0xD4E470");
    }

    [Token(Token = "0x600ECD3")]
    [Address(RVA = "0xD4E4B0", Offset = "0xD4CEB0", VA = "0x180D4E4B0")]
    private void UpdateSlotsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD3 token=0x600ECD3 RVA=0xD4E4B0");
    }

    [Token(Token = "0x600ECD4")]
    [Address(RVA = "0xD4E4E0", Offset = "0xD4CEE0", VA = "0x180D4E4E0", Slot = "21")]
    public void InstallConsumableItems(BarterItem[] installedSupplies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD4 token=0x600ECD4 RVA=0xD4E4E0");
    }

    [Token(Token = "0x600ECD5")]
    [Address(RVA = "0xD4E530", Offset = "0xD4CF30", VA = "0x180D4E530", Slot = "23")]
    public void Start(float profileDecayTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD5 token=0x600ECD5 RVA=0xD4E530");
    }

    [Token(Token = "0x600ECD6")]
    [Address(RVA = "0xD4E6B0", Offset = "0xD4D0B0", VA = "0x180D4E6B0", Slot = "22")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD6 token=0x600ECD6 RVA=0xD4E6B0");
    }

    [Token(Token = "0x600ECD7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AirFilteringUnitBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECD7 token=0x600ECD7 RVA=0x6C2000");
    }
}
