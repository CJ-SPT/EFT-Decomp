// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024D3")]
public sealed class ResourceConsumer
{
    [Serializable]
    [Token(Token = "0x20024D4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CFD7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CFD8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<SupplyItem, float> _003C_003E9__52_0;

        [Token(Token = "0x400CFD9")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BarterItem, float> _003C_003E9__52_1;

        [Token(Token = "0x600E7CB")]
        [Address(RVA = "0xCE6F80", Offset = "0xCE5980", VA = "0x180CE6F80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7CB token=0x600E7CB RVA=0xCE6F80");
        }

        [Token(Token = "0x600E7CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7CC token=0x600E7CC RVA=0x6C2000");
        }

        [Token(Token = "0x600E7CD")]
        [Address(RVA = "0xCE7020", Offset = "0xCE5A20", VA = "0x180CE7020")]
        internal float _003CSetItems_003Eb__52_0(SupplyItem supply)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7CD token=0x600E7CD RVA=0xCE7020");
        }

        [Token(Token = "0x600E7CE")]
        [Address(RVA = "0xCE7030", Offset = "0xCE5A30", VA = "0x180CE7030")]
        internal float _003CSetItems_003Eb__52_1(BarterItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7CE token=0x600E7CE RVA=0xCE7030");
        }
    }

    [Token(Token = "0x400CFCA")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Item, int> m_OnItemResourceEnded;

    [Token(Token = "0x400CFCB")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_StateChanged;

    [Token(Token = "0x400CFCC")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_BeforeResourceItemsChanged;

    [Token(Token = "0x400CFCD")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_AfterResourceItemsChanged;

    [Token(Token = "0x400CFCE")]
    [FieldOffset(Offset = "0x30")]
    private bool _isOn;

    [Token(Token = "0x400CFCF")]
    [FieldOffset(Offset = "0x31")]
    private bool _isWorking;

    [Token(Token = "0x400CFD0")]
    [FieldOffset(Offset = "0x34")]
    private float _consumption;

    [Token(Token = "0x400CFD1")]
    [FieldOffset(Offset = "0x38")]
    private float _consumptionReduction;

    [Token(Token = "0x400CFD2")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private double TotalResourceCount__BackingField;

    [Token(Token = "0x400CFD3")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private double TotalResourceCountLeft__BackingField;

    [Token(Token = "0x400CFD4")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private BarterItem[] UsingItems__BackingField;

    [Token(Token = "0x400CFD5")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private SupplyItem[] SupplyItems__BackingField;

    [Token(Token = "0x400CFD6")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly ConsumptionTimer Timer__BackingField;

    [Token(Token = "0x17002173")]
    public bool IsOn
    {
        [Token(Token = "0x600E7B3")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x0600E7B3 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isOn;
        }
        [Token(Token = "0x600E7B4")]
        [Address(RVA = "0xCE58C0", Offset = "0xCE42C0", VA = "0x180CE58C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B4 token=0x600E7B4 RVA=0xCE58C0"); }
    }

    [Token(Token = "0x17002174")]
    public float Consumption
    {
        [Token(Token = "0x600E7B5")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x0600E7B5 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._consumption;
        }
        [Token(Token = "0x600E7B6")]
        [Address(RVA = "0xCE5980", Offset = "0xCE4380", VA = "0x180CE5980")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B6 token=0x600E7B6 RVA=0xCE5980"); }
    }

    [Token(Token = "0x17002175")]
    public float ConsumptionReduction
    {
        [Token(Token = "0x600E7B7")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600E7B7 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._consumptionReduction;
        }
        [Token(Token = "0x600E7B8")]
        [Address(RVA = "0xCE5A00", Offset = "0xCE4400", VA = "0x180CE5A00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B8 token=0x600E7B8 RVA=0xCE5A00"); }
    }

    [Token(Token = "0x17002176")]
    public float ResultConsumption
    {
        [Token(Token = "0x600E7B9")]
        [Address(RVA = "0xCE5A80", Offset = "0xCE4480", VA = "0x180CE5A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B9 token=0x600E7B9 RVA=0xCE5A80"); }
    }

    [Token(Token = "0x17002177")]
    public double TotalResourceCount
    {
        [Token(Token = "0x600E7BA")]
        [Address(RVA = "0xCE5AA0", Offset = "0xCE44A0", VA = "0x180CE5AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7BA nativeRVA=0xCE5AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TotalResourceCount__BackingField;
        }
        [Token(Token = "0x600E7BB")]
        [Address(RVA = "0xCE5AB0", Offset = "0xCE44B0", VA = "0x180CE5AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E7BB nativeRVA=0xCE5AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TotalResourceCount__BackingField = value;
        }
    }

    [Token(Token = "0x17002178")]
    public double TotalResourceCountLeft
    {
        [Token(Token = "0x600E7BC")]
        [Address(RVA = "0xCE5AC0", Offset = "0xCE44C0", VA = "0x180CE5AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7BC nativeRVA=0xCE5AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TotalResourceCountLeft__BackingField;
        }
        [Token(Token = "0x600E7BD")]
        [Address(RVA = "0xCE5AD0", Offset = "0xCE44D0", VA = "0x180CE5AD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E7BD nativeRVA=0xCE5AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TotalResourceCountLeft__BackingField = value;
        }
    }

    [Token(Token = "0x17002179")]
    public BarterItem[] UsingItems
    {
        [Token(Token = "0x600E7BE")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7BE nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsingItems__BackingField;
        }
        [Token(Token = "0x600E7BF")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7BF token=0x600E7BF RVA=0x7226F0"); }
    }

    [Token(Token = "0x1700217A")]
    public SupplyItem[] SupplyItems
    {
        [Token(Token = "0x600E7C0")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7C0 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SupplyItems__BackingField;
        }
        [Token(Token = "0x600E7C1")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C1 token=0x600E7C1 RVA=0x722760"); }
    }

    [Token(Token = "0x1700217B")]
    public bool CanWork
    {
        [Token(Token = "0x600E7C2")]
        [Address(RVA = "0xCE5AE0", Offset = "0xCE44E0", VA = "0x180CE5AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C2 token=0x600E7C2 RVA=0xCE5AE0"); }
    }

    [Token(Token = "0x1700217C")]
    public ConsumptionTimer Timer
    {
        [Token(Token = "0x600E7C3")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7C3 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Timer__BackingField;
        }
    }

    [Token(Token = "0x1700217D")]
    public bool IsWorking
    {
        [Token(Token = "0x600E7C4")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        get
        {
            // Reimplemented token=0x0600E7C4 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isWorking;
        }
        [Token(Token = "0x600E7C5")]
        [Address(RVA = "0xCE5B50", Offset = "0xCE4550", VA = "0x180CE5B50")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C5 token=0x600E7C5 RVA=0xCE5B50"); }
    }

    [Token(Token = "0x140002A7")]
    public event Action<Item, int> OnItemResourceEnded
    {
        [Token(Token = "0x600E7AB")]
        [Address(RVA = "0xCE5100", Offset = "0xCE3B00", VA = "0x180CE5100")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7AB token=0x600E7AB RVA=0xCE5100"); }
        [Token(Token = "0x600E7AC")]
        [Address(RVA = "0xCE5210", Offset = "0xCE3C10", VA = "0x180CE5210")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7AC token=0x600E7AC RVA=0xCE5210"); }
    }

    [Token(Token = "0x140002A8")]
    public event Action StateChanged
    {
        [Token(Token = "0x600E7AD")]
        [Address(RVA = "0xCE5320", Offset = "0xCE3D20", VA = "0x180CE5320")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7AD token=0x600E7AD RVA=0xCE5320"); }
        [Token(Token = "0x600E7AE")]
        [Address(RVA = "0xCE5410", Offset = "0xCE3E10", VA = "0x180CE5410")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7AE token=0x600E7AE RVA=0xCE5410"); }
    }

    [Token(Token = "0x140002A9")]
    public event Action BeforeResourceItemsChanged
    {
        [Token(Token = "0x600E7AF")]
        [Address(RVA = "0xCE5500", Offset = "0xCE3F00", VA = "0x180CE5500")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7AF token=0x600E7AF RVA=0xCE5500"); }
        [Token(Token = "0x600E7B0")]
        [Address(RVA = "0xCE55F0", Offset = "0xCE3FF0", VA = "0x180CE55F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B0 token=0x600E7B0 RVA=0xCE55F0"); }
    }

    [Token(Token = "0x140002AA")]
    public event Action AfterResourceItemsChanged
    {
        [Token(Token = "0x600E7B1")]
        [Address(RVA = "0xCE56E0", Offset = "0xCE40E0", VA = "0x180CE56E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B1 token=0x600E7B1 RVA=0xCE56E0"); }
        [Token(Token = "0x600E7B2")]
        [Address(RVA = "0xCE57D0", Offset = "0xCE41D0", VA = "0x180CE57D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7B2 token=0x600E7B2 RVA=0xCE57D0"); }
    }

    [Token(Token = "0x600E7C6")]
    [Address(RVA = "0xCE5B90", Offset = "0xCE4590", VA = "0x180CE5B90")]
    public void UpdateSlotsData(AdditionalSlotsBonus slots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C6 token=0x600E7C6 RVA=0xCE5B90");
    }

    [Token(Token = "0x600E7C7")]
    [Address(RVA = "0xCE5F10", Offset = "0xCE4910", VA = "0x180CE5F10")]
    public void SetItems(BarterItem[] installedSupplies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C7 token=0x600E7C7 RVA=0xCE5F10");
    }

    [Token(Token = "0x600E7C8")]
    [Address(RVA = "0xCE6730", Offset = "0xCE5130", VA = "0x180CE6730")]
    public bool Work(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C8 token=0x600E7C8 RVA=0xCE6730");
    }

    [Token(Token = "0x600E7C9")]
    [Address(RVA = "0xCE6A50", Offset = "0xCE5450", VA = "0x180CE6A50")]
    private void PrepareTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7C9 token=0x600E7C9 RVA=0xCE6A50");
    }

    [Token(Token = "0x600E7CA")]
    [Address(RVA = "0xCE6EF0", Offset = "0xCE58F0", VA = "0x180CE6EF0")]
    public ResourceConsumer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7CA token=0x600E7CA RVA=0xCE6EF0");
    }
}
