// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B8D")]
public class WeaponTestController : MonoBehaviour
{
    [Token(Token = "0x2000B8E")]
    [CompilerGenerated]
    private sealed class _003CAutoChangeBool_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004585")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004586")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004587")]
        [FieldOffset(Offset = "0x20")]
        public WeaponTestController _003C_003E4__this;

        [Token(Token = "0x4004588")]
        [FieldOffset(Offset = "0x28")]
        public string name;

        [Token(Token = "0x4004589")]
        [FieldOffset(Offset = "0x30")]
        public float time;

        [Token(Token = "0x17000CB6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005223")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005223 token=0x6005223 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CB7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005225")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005225 token=0x6005225 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005220")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAutoChangeBool_003Ed__42(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005220 token=0x6005220 RVA=0x6C2010");
        }

        [Token(Token = "0x6005221")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005221 token=0x6005221 RVA=0x6C2000");
        }

        [Token(Token = "0x6005222")]
        [Address(RVA = "0x1EA2EE0", Offset = "0x1EA18E0", VA = "0x181EA2EE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005222 token=0x6005222 RVA=0x1EA2EE0");
        }

        [Token(Token = "0x6005224")]
        [Address(RVA = "0x1EA3000", Offset = "0x1EA1A00", VA = "0x181EA3000", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005224 token=0x6005224 RVA=0x1EA3000");
        }
    }

    [Token(Token = "0x400456F")]
    [FieldOffset(Offset = "0x20")]
    public Animator Animator;

    [Token(Token = "0x4004570")]
    [FieldOffset(Offset = "0x28")]
    public bool Active;

    [Token(Token = "0x4004571")]
    [FieldOffset(Offset = "0x2C")]
    public float AmmoInChamber;

    [Token(Token = "0x4004572")]
    [FieldOffset(Offset = "0x30")]
    public float AmmoInMag;

    [Token(Token = "0x4004573")]
    [FieldOffset(Offset = "0x34")]
    public bool MagInWeapon;

    [Token(Token = "0x4004574")]
    [FieldOffset(Offset = "0x35")]
    public bool Inventory;

    [Token(Token = "0x4004575")]
    [FieldOffset(Offset = "0x38")]
    public float Idle;

    [Token(Token = "0x4004576")]
    [FieldOffset(Offset = "0x3C")]
    public bool Fire;

    [Token(Token = "0x4004577")]
    [FieldOffset(Offset = "0x40")]
    public int FireModes;

    [Token(Token = "0x4004578")]
    [FieldOffset(Offset = "0x44")]
    private float FireMode;

    [Token(Token = "0x4004579")]
    [FieldOffset(Offset = "0x48")]
    private int MagTypeOld;

    [Token(Token = "0x400457A")]
    [FieldOffset(Offset = "0x4C")]
    public int MagTypes;

    [Token(Token = "0x400457B")]
    [FieldOffset(Offset = "0x50")]
    private int MagTypeNew;

    [Token(Token = "0x400457C")]
    [FieldOffset(Offset = "0x54")]
    private bool inv;

    [Token(Token = "0x400457D")]
    [FieldOffset(Offset = "0x58")]
    public float IdleTime;

    [Token(Token = "0x400457E")]
    [FieldOffset(Offset = "0x5C")]
    public float IdleTimeMax;

    [Token(Token = "0x400457F")]
    [FieldOffset(Offset = "0x60")]
    public float IdleRandomValue;

    [Token(Token = "0x4004580")]
    [FieldOffset(Offset = "0x64")]
    public float IdleRandomMin;

    [Token(Token = "0x4004581")]
    [FieldOffset(Offset = "0x68")]
    public float IdleRandomMax;

    [Token(Token = "0x4004582")]
    [FieldOffset(Offset = "0x70")]
    public List<int> AltFireVars;

    [Token(Token = "0x4004583")]
    [FieldOffset(Offset = "0x78")]
    public int CurrentAltFire;

    [Token(Token = "0x4004584")]
    [FieldOffset(Offset = "0x80")]
    protected Dictionary<string, int> LayerIntDict;

    [Token(Token = "0x6005209")]
    [Address(RVA = "0x1EA0D10", Offset = "0x1E9F710", VA = "0x181EA0D10")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005209 token=0x6005209 RVA=0x1EA0D10");
    }

    [Token(Token = "0x600520A")]
    [Address(RVA = "0x1EA0DE0", Offset = "0x1E9F7E0", VA = "0x181EA0DE0")]
    private int NameToAnimLayer(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600520A token=0x600520A RVA=0x1EA0DE0");
    }

    [Token(Token = "0x600520B")]
    [Address(RVA = "0x1EA0E90", Offset = "0x1E9F890", VA = "0x181EA0E90")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600520B token=0x600520B RVA=0x1EA0E90");
    }

    [Token(Token = "0x600520C")]
    [Address(RVA = "0x1EA0EA0", Offset = "0x1E9F8A0", VA = "0x181EA0EA0")]
    public void FiringBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600520C token=0x600520C RVA=0x1EA0EA0");
    }

    [Token(Token = "0x600520D")]
    [Address(RVA = "0x1EA0FA0", Offset = "0x1E9F9A0", VA = "0x181EA0FA0")]
    public void DelAmmoChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600520D token=0x600520D RVA=0x1EA0FA0");
    }

    [Token(Token = "0x600520E")]
    [Address(RVA = "0x1EA10A0", Offset = "0x1E9FAA0", VA = "0x181EA10A0")]
    public void ShellEject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600520E token=0x600520E RVA=0x1EA10A0");
    }

    [Token(Token = "0x600520F")]
    [Address(RVA = "0x1EA1140", Offset = "0x1E9FB40", VA = "0x181EA1140")]
    public void DelAmmoFromMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600520F token=0x600520F RVA=0x1EA1140");
    }

    [Token(Token = "0x6005210")]
    [Address(RVA = "0x1EA1240", Offset = "0x1E9FC40", VA = "0x181EA1240")]
    public void AddAmmoInChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005210 token=0x6005210 RVA=0x1EA1240");
    }

    [Token(Token = "0x6005211")]
    [Address(RVA = "0x1EA1340", Offset = "0x1E9FD40", VA = "0x181EA1340")]
    public void OnBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005211 token=0x6005211 RVA=0x1EA1340");
    }

    [Token(Token = "0x6005212")]
    [Address(RVA = "0x1EA1410", Offset = "0x1E9FE10", VA = "0x181EA1410")]
    public void OffBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005212 token=0x6005212 RVA=0x1EA1410");
    }

    [Token(Token = "0x6005213")]
    [Address(RVA = "0x1EA14E0", Offset = "0x1E9FEE0", VA = "0x181EA14E0")]
    public void FiremodeSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005213 token=0x6005213 RVA=0x1EA14E0");
    }

    [Token(Token = "0x6005214")]
    [Address(RVA = "0x1EA15D0", Offset = "0x1E9FFD0", VA = "0x181EA15D0")]
    public void MagOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005214 token=0x6005214 RVA=0x1EA15D0");
    }

    [Token(Token = "0x6005215")]
    [Address(RVA = "0x1EA16D0", Offset = "0x1EA00D0", VA = "0x181EA16D0")]
    public void MagIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005215 token=0x6005215 RVA=0x1EA16D0");
    }

    [Token(Token = "0x6005216")]
    [Address(RVA = "0x1EA17D0", Offset = "0x1EA01D0", VA = "0x181EA17D0")]
    public void Arm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005216 token=0x6005216 RVA=0x1EA17D0");
    }

    [Token(Token = "0x6005217")]
    [Address(RVA = "0x1EA18A0", Offset = "0x1EA02A0", VA = "0x181EA18A0")]
    public void Disarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005217 token=0x6005217 RVA=0x1EA18A0");
    }

    [Token(Token = "0x6005218")]
    [Address(RVA = "0x1EA1970", Offset = "0x1EA0370", VA = "0x181EA1970")]
    public void MisfireOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005218 token=0x6005218 RVA=0x1EA1970");
    }

    [Token(Token = "0x6005219")]
    [Address(RVA = "0x1EA1A40", Offset = "0x1EA0440", VA = "0x181EA1A40")]
    public void AddAmmoInMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005219 token=0x6005219 RVA=0x1EA1A40");
    }

    [Token(Token = "0x600521A")]
    [Address(RVA = "0x1EA1B40", Offset = "0x1EA0540", VA = "0x181EA1B40")]
    public void MagSwapEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600521A token=0x600521A RVA=0x1EA1B40");
    }

    [Token(Token = "0x600521B")]
    [Address(RVA = "0x1EA1C10", Offset = "0x1EA0610", VA = "0x181EA1C10")]
    public void RemoveShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600521B token=0x600521B RVA=0x1EA1C10");
    }

    [Token(Token = "0x600521C")]
    [Address(RVA = "0x1EA1CD0", Offset = "0x1EA06D0", VA = "0x181EA1CD0")]
    public void NullShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600521C token=0x600521C RVA=0x1EA1CD0");
    }

    [Token(Token = "0x600521D")]
    [Address(RVA = "0x1EA1D70", Offset = "0x1EA0770", VA = "0x181EA1D70")]
    [IteratorStateMachine(typeof(_003CAutoChangeBool_003Ed__42))]
    private IEnumerator AutoChangeBool(string name, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600521D token=0x600521D RVA=0x1EA1D70");
    }

    [Token(Token = "0x600521E")]
    [Address(RVA = "0x1EA1E90", Offset = "0x1EA0890", VA = "0x181EA1E90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600521E token=0x600521E RVA=0x1EA1E90");
    }

    [Token(Token = "0x600521F")]
    [Address(RVA = "0x1EA2D10", Offset = "0x1EA1710", VA = "0x181EA2D10")]
    public WeaponTestController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600521F token=0x600521F RVA=0x1EA2D10");
    }
}
