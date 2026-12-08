// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

[Token(Token = "0x2000927")]
public class Stamina
{
    [Token(Token = "0x2000928")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x40035BA")]
        [FieldOffset(Offset = "0x10")]
        public Stamina _003C_003E4__this;

        [Token(Token = "0x40035BB")]
        [FieldOffset(Offset = "0x18")]
        public Physical.Consumption consumption;

        [Token(Token = "0x600420A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600420A token=0x600420A RVA=0x6C2000");
        }

        [Token(Token = "0x600420B")]
        [Address(RVA = "0x1D5EC50", Offset = "0x1D5D650", VA = "0x181D5EC50")]
        internal void _003CAddConsumption_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600420B token=0x600420B RVA=0x1D5EC50");
        }
    }

    [Token(Token = "0x40035A8")]
    public const float EXHAUSTED_THRESHOLD = 15f;

    [Token(Token = "0x40035A9")]
    [FieldOffset(Offset = "0x10")]
    public float Current;

    [Token(Token = "0x40035AA")]
    [FieldOffset(Offset = "0x14")]
    public float Overuse;

    [Token(Token = "0x40035AB")]
    [FieldOffset(Offset = "0x18")]
    public readonly Compute<float> TotalCapacity;

    [Token(Token = "0x40035AC")]
    [FieldOffset(Offset = "0x20")]
    public readonly Compute<float> SelfRestoration;

    [Token(Token = "0x40035AD")]
    [FieldOffset(Offset = "0x28")]
    public float DisableRestoration;

    [Token(Token = "0x40035AE")]
    [FieldOffset(Offset = "0x30")]
    public BindableList<Physical.Consumption> Consumptions;

    [Token(Token = "0x40035AF")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float BuffRestoration__BackingField;

    [Token(Token = "0x40035B0")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float ConsumptionMultiplier__BackingField;

    [Token(Token = "0x40035B1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float Multiplier__BackingField;

    [Token(Token = "0x40035B2")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnExpired;

    [Token(Token = "0x40035B3")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnThresholdPass;

    [Token(Token = "0x40035B4")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnChanged;

    [Token(Token = "0x40035B5")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_OnValueChanged;

    [Token(Token = "0x40035B6")]
    [FieldOffset(Offset = "0x68")]
    private bool _forceMode;

    [Token(Token = "0x40035B7")]
    [FieldOffset(Offset = "0x6C")]
    private int _lastOnValueChanged;

    [Token(Token = "0x40035B8")]
    [FieldOffset(Offset = "0x70")]
    private float _restoreDelay;

    [Token(Token = "0x40035B9")]
    [FieldOffset(Offset = "0x74")]
    private bool _restoreDelayExtended;

    [Token(Token = "0x17000A53")]
    public float BuffRestoration
    {
        [Token(Token = "0x60041EC")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060041EC nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BuffRestoration__BackingField;
        }
        [Token(Token = "0x60041ED")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060041ED nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BuffRestoration__BackingField = value;
        }
    }

    [Token(Token = "0x17000A54")]
    public float ConsumptionMultiplier
    {
        [Token(Token = "0x60041EE")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060041EE nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConsumptionMultiplier__BackingField;
        }
        [Token(Token = "0x60041EF")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060041EF nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ConsumptionMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x17000A55")]
    public float Multiplier
    {
        [Token(Token = "0x60041F0")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060041F0 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Multiplier__BackingField;
        }
        [Token(Token = "0x60041F1")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060041F1 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Multiplier__BackingField = value;
        }
    }

    [Token(Token = "0x17000A56")]
    public float NormalValue
    {
        [Token(Token = "0x60041FA")]
        [Address(RVA = "0x1D5DC90", Offset = "0x1D5C690", VA = "0x181D5DC90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041FA token=0x60041FA RVA=0x1D5DC90"); }
    }

    [Token(Token = "0x17000A57")]
    public bool ForceMode
    {
        [Token(Token = "0x60041FB")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        get
        {
            // Reimplemented token=0x060041FB nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._forceMode;
        }
        [Token(Token = "0x60041FC")]
        [Address(RVA = "0x1D5DD00", Offset = "0x1D5C700", VA = "0x181D5DD00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041FC token=0x60041FC RVA=0x1D5DD00"); }
    }

    [Token(Token = "0x17000A58")]
    private float ExcessiveUsePenalty
    {
        [Token(Token = "0x60041FD")]
        [Address(RVA = "0x1D5DD10", Offset = "0x1D5C710", VA = "0x181D5DD10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041FD token=0x60041FD RVA=0x1D5DD10"); }
    }

    [Token(Token = "0x17000A59")]
    public bool Exhausted
    {
        [Token(Token = "0x60041FE")]
        [Address(RVA = "0x1D5DD30", Offset = "0x1D5C730", VA = "0x181D5DD30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041FE token=0x60041FE RVA=0x1D5DD30"); }
    }

    [Token(Token = "0x140000B5")]
    public event Action OnExpired
    {
        [Token(Token = "0x60041F2")]
        [Address(RVA = "0x1D5D510", Offset = "0x1D5BF10", VA = "0x181D5D510")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F2 token=0x60041F2 RVA=0x1D5D510"); }
        [Token(Token = "0x60041F3")]
        [Address(RVA = "0x1D5D600", Offset = "0x1D5C000", VA = "0x181D5D600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F3 token=0x60041F3 RVA=0x1D5D600"); }
    }

    [Token(Token = "0x140000B6")]
    public event Action OnThresholdPass
    {
        [Token(Token = "0x60041F4")]
        [Address(RVA = "0x1D5D6F0", Offset = "0x1D5C0F0", VA = "0x181D5D6F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F4 token=0x60041F4 RVA=0x1D5D6F0"); }
        [Token(Token = "0x60041F5")]
        [Address(RVA = "0x1D5D7E0", Offset = "0x1D5C1E0", VA = "0x181D5D7E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F5 token=0x60041F5 RVA=0x1D5D7E0"); }
    }

    [Token(Token = "0x140000B7")]
    public event Action OnChanged
    {
        [Token(Token = "0x60041F6")]
        [Address(RVA = "0x1D5D8D0", Offset = "0x1D5C2D0", VA = "0x181D5D8D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F6 token=0x60041F6 RVA=0x1D5D8D0"); }
        [Token(Token = "0x60041F7")]
        [Address(RVA = "0x1D5D9C0", Offset = "0x1D5C3C0", VA = "0x181D5D9C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F7 token=0x60041F7 RVA=0x1D5D9C0"); }
    }

    [Token(Token = "0x140000B8")]
    public event Action OnValueChanged
    {
        [Token(Token = "0x60041F8")]
        [Address(RVA = "0x1D5DAB0", Offset = "0x1D5C4B0", VA = "0x181D5DAB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F8 token=0x60041F8 RVA=0x1D5DAB0"); }
        [Token(Token = "0x60041F9")]
        [Address(RVA = "0x1D5DBA0", Offset = "0x1D5C5A0", VA = "0x181D5DBA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041F9 token=0x60041F9 RVA=0x1D5DBA0"); }
    }

    [Token(Token = "0x60041FF")]
    [Address(RVA = "0x1D5DD40", Offset = "0x1D5C740", VA = "0x181D5DD40")]
    public Stamina(Compute<float> capacityFunc, Compute<float> restorationFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041FF token=0x60041FF RVA=0x1D5DD40");
    }

    [Token(Token = "0x6004200")]
    [Address(RVA = "0x1609C00", Offset = "0x1608600", VA = "0x181609C00")]
    public void InvokeChangedAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004200 token=0x6004200 RVA=0x1609C00");
    }

    [Token(Token = "0x6004201")]
    [Address(RVA = "0x1D5DFA0", Offset = "0x1D5C9A0", VA = "0x181D5DFA0")]
    public float Consume(Physical.Consumption consumption, bool fromDamage = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004201 token=0x6004201 RVA=0x1D5DFA0");
    }

    [Token(Token = "0x6004202")]
    [Address(RVA = "0x1D5E150", Offset = "0x1D5CB50", VA = "0x181D5E150")]
    public Action AddConsumption(Physical.Consumption consumption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004202 token=0x6004202 RVA=0x1D5E150");
    }

    [Token(Token = "0x6004203")]
    [Address(RVA = "0x1D5E310", Offset = "0x1D5CD10", VA = "0x181D5E310")]
    public void RemoveConsumption(Physical.Consumption consumption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004203 token=0x6004203 RVA=0x1D5E310");
    }

    [Token(Token = "0x6004204")]
    [Address(RVA = "0x1D5E370", Offset = "0x1D5CD70", VA = "0x181D5E370")]
    private void ExtendRestoreDelay(float downtime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004204 token=0x6004204 RVA=0x1D5E370");
    }

    [Token(Token = "0x6004205")]
    [Address(RVA = "0x1D5E410", Offset = "0x1D5CE10", VA = "0x181D5E410")]
    public void HandleExpiration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004205 token=0x6004205 RVA=0x1D5E410");
    }

    [Token(Token = "0x6004206")]
    [Address(RVA = "0x1D5E430", Offset = "0x1D5CE30", VA = "0x181D5E430")]
    public void Process(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004206 token=0x6004206 RVA=0x1D5E430");
    }

    [Token(Token = "0x6004207")]
    [Address(RVA = "0x1D5E940", Offset = "0x1D5D340", VA = "0x181D5E940")]
    public bool CanAdd(Physical.Consumption consumption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004207 token=0x6004207 RVA=0x1D5E940");
    }

    [Token(Token = "0x6004208")]
    [Address(RVA = "0x1D5E9D0", Offset = "0x1D5D3D0", VA = "0x181D5E9D0")]
    public void UpdateStamina(float stamina)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004208 token=0x6004208 RVA=0x1D5E9D0");
    }

    [Token(Token = "0x6004209")]
    [Address(RVA = "0x1D5EAC0", Offset = "0x1D5D4C0", VA = "0x181D5EAC0")]
    public void ApplyAuthoritativeValue(float stamina)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004209 token=0x6004209 RVA=0x1D5EAC0");
    }
}
