// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004149")]
public class ExplosionModel : IExplosionModel
{
    [Token(Token = "0x200414A")]
    [CompilerGenerated]
    private sealed class _003CExplode_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40153E3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40153E4")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40153E5")]
        [FieldOffset(Offset = "0x20")]
        public ExplosionModel _003C_003E4__this;

        [Token(Token = "0x40153E6")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 epicenter;

        [Token(Token = "0x17003DF6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018E1E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E1E token=0x6018E1E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DF7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018E20")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E20 token=0x6018E20 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018E1B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CExplode_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E1B token=0x6018E1B RVA=0x6C2010");
        }

        [Token(Token = "0x6018E1C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E1C token=0x6018E1C RVA=0x6C2000");
        }

        [Token(Token = "0x6018E1D")]
        [Address(RVA = "0x19C78B0", Offset = "0x19C62B0", VA = "0x1819C78B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E1D token=0x6018E1D RVA=0x19C78B0");
        }

        [Token(Token = "0x6018E1F")]
        [Address(RVA = "0x19C7B10", Offset = "0x19C6510", VA = "0x1819C7B10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E1F token=0x6018E1F RVA=0x19C7B10");
        }
    }

    [Token(Token = "0x40153DE")]
    [FieldOffset(Offset = "0x10")]
    private readonly IExplosionSettings _explosionSettings;

    [Token(Token = "0x40153DF")]
    [FieldOffset(Offset = "0x18")]
    private readonly ParticleRenderer _renderer;

    [Token(Token = "0x40153E0")]
    [FieldOffset(Offset = "0x20")]
    private readonly ExplosionPropagationModel _explosionPropagation;

    [Token(Token = "0x40153E1")]
    [FieldOffset(Offset = "0x28")]
    private readonly CollisionsHandlerModel _collidersHandler;

    [Token(Token = "0x40153E2")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnExplosionCompleatedEvent;

    [Token(Token = "0x14000506")]
    public event Action OnExplosionCompleatedEvent
    {
        [Token(Token = "0x6018E0E")]
        [Address(RVA = "0x19C6620", Offset = "0x19C5020", VA = "0x1819C6620", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E0E token=0x6018E0E RVA=0x19C6620"); }
        [Token(Token = "0x6018E0F")]
        [Address(RVA = "0x19C6710", Offset = "0x19C5110", VA = "0x1819C6710", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E0F token=0x6018E0F RVA=0x19C6710"); }
    }

    [Token(Token = "0x6018E10")]
    [Address(RVA = "0x19C6800", Offset = "0x19C5200", VA = "0x1819C6800")]
    public ExplosionModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E10 token=0x6018E10 RVA=0x19C6800");
    }

    [Token(Token = "0x6018E11")]
    [Address(RVA = "0x19C6AA0", Offset = "0x19C54A0", VA = "0x1819C6AA0")]
    public void Initialize(Weapon weapon, IPlayer player, IExplosionSettings settings, Material material, Gradient thermalGradient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E11 token=0x6018E11 RVA=0x19C6AA0");
    }

    [Token(Token = "0x6018E12")]
    [Address(RVA = "0x19C6FE0", Offset = "0x19C59E0", VA = "0x1819C6FE0", Slot = "6")]
    [IteratorStateMachine(typeof(_003CExplode_003Ed__9))]
    public IEnumerator Explode(Vector3 epicenter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E12 token=0x6018E12 RVA=0x19C6FE0");
    }

    [Token(Token = "0x6018E13")]
    [Address(RVA = "0x19C7090", Offset = "0x19C5A90", VA = "0x1819C7090")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E13 token=0x6018E13 RVA=0x19C7090");
    }

    [Token(Token = "0x6018E14")]
    [Address(RVA = "0x19C7330", Offset = "0x19C5D30", VA = "0x1819C7330")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E14 token=0x6018E14 RVA=0x19C7330");
    }

    [Token(Token = "0x6018E15")]
    [Address(RVA = "0x19C75D0", Offset = "0x19C5FD0", VA = "0x1819C75D0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E15 token=0x6018E15 RVA=0x19C75D0");
    }

    [Token(Token = "0x6018E16")]
    [Address(RVA = "0x19C75F0", Offset = "0x19C5FF0", VA = "0x1819C75F0")]
    private void OnCollectionUpdated(IEnumerable<ComputableUnit> collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E16 token=0x6018E16 RVA=0x19C75F0");
    }

    [Token(Token = "0x6018E17")]
    [Address(RVA = "0x19C76B0", Offset = "0x19C60B0", VA = "0x1819C76B0")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E17 token=0x6018E17 RVA=0x19C76B0");
    }

    [Token(Token = "0x6018E18")]
    [Address(RVA = "0x19C7730", Offset = "0x19C6130", VA = "0x1819C7730")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__8_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E18 token=0x6018E18 RVA=0x19C7730");
    }

    [Token(Token = "0x6018E19")]
    [Address(RVA = "0x19C77B0", Offset = "0x19C61B0", VA = "0x1819C77B0")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__8_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E19 token=0x6018E19 RVA=0x19C77B0");
    }

    [Token(Token = "0x6018E1A")]
    [Address(RVA = "0x19C7830", Offset = "0x19C6230", VA = "0x1819C7830")]
    [CompilerGenerated]
    private ComputableUnitType _003CInitialize_003Eb__8_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E1A token=0x6018E1A RVA=0x19C7830");
    }
}
