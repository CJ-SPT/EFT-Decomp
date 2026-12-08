// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200113A")]
public abstract class AudioFilter : MonoBehaviour, IManualUpdated
{
    [Token(Token = "0x4006985")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float FilterLevel__BackingField;

    [Token(Token = "0x4006986")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x4006987")]
    [FieldOffset(Offset = "0x25")]
    protected bool _isActive;

    [Token(Token = "0x17001133")]
    public float FilterLevel
    {
        [Token(Token = "0x600716E")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600716E nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FilterLevel__BackingField;
        }
        [Token(Token = "0x600716F")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600716F nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FilterLevel__BackingField = value;
        }
    }

    [Token(Token = "0x17001134")]
    protected bool Initialized
    {
        [Token(Token = "0x6007174")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007174 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Initialized__BackingField;
        }
        [Token(Token = "0x6007175")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007175 nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Initialized__BackingField = value;
        }
    }

    [Token(Token = "0x6007170")]
    public abstract void ResetFilter();

    [Token(Token = "0x6007171")]
    public abstract void SetFilterParams(
        float value,
        bool applyImmediately = false,
        ESoundOcclusionType occlusionType = ESoundOcclusionType.FullOcclusion
    );

    [Token(Token = "0x6007172")]
    public abstract void SetResonance(float value);

    [Token(Token = "0x6007173")]
    protected abstract void CalculateFrequency(float dt);

    [Token(Token = "0x6007176")]
    [Address(RVA = "0x21D2650", Offset = "0x21D1050", VA = "0x1821D2650", Slot = "10")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007176 token=0x6007176 RVA=0x21D2650");
    }

    [Token(Token = "0x6007177")]
    [Address(RVA = "0x21D26D0", Offset = "0x21D10D0", VA = "0x1821D26D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007177 token=0x6007177 RVA=0x21D26D0");
    }

    [Token(Token = "0x6007178")]
    [Address(RVA = "0x21D2710", Offset = "0x21D1110", VA = "0x1821D2710", Slot = "11")]
    public virtual void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007178 token=0x6007178 RVA=0x21D2710");
    }

    [Token(Token = "0x6007179")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007179 token=0x6007179 RVA=0x6C2000");
    }

    [Token(Token = "0x600717A")]
    [Address(RVA = "0x147E9F0", Offset = "0x147D3F0", VA = "0x18147E9F0", Slot = "13")]
    protected virtual void Enable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600717A token=0x600717A RVA=0x147E9F0");
    }

    [Token(Token = "0x600717B")]
    [Address(RVA = "0x21D2750", Offset = "0x21D1150", VA = "0x1821D2750", Slot = "14")]
    protected virtual void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600717B token=0x600717B RVA=0x21D2750");
    }

    [Token(Token = "0x600717C")]
    [Address(RVA = "0x21D2890", Offset = "0x21D1290", VA = "0x1821D2890", Slot = "15")]
    protected virtual void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600717C token=0x600717C RVA=0x21D2890");
    }

    [Token(Token = "0x600717D")]
    [Address(RVA = "0x21D2A80", Offset = "0x21D1480", VA = "0x1821D2A80", Slot = "16")]
    protected virtual void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600717D token=0x600717D RVA=0x21D2A80");
    }

    [Token(Token = "0x600717E")]
    [Address(RVA = "0x21D2A80", Offset = "0x21D1480", VA = "0x1821D2A80", Slot = "17")]
    public virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600717E token=0x600717E RVA=0x21D2A80");
    }

    [Token(Token = "0x600717F")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected AudioFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600717F token=0x600717F RVA=0x6C3700");
    }
}
