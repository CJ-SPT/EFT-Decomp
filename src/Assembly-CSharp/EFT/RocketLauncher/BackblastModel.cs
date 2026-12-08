// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.RocketLauncher.Explosion;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace EFT.RocketLauncher;

[Token(Token = "0x2004141")]
public class BackblastModel
{
    [Token(Token = "0x2004142")]
    [CompilerGenerated]
    private sealed class _003CConeBlast_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40153B1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40153B2")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40153B3")]
        [FieldOffset(Offset = "0x20")]
        public BackblastModel _003C_003E4__this;

        [Token(Token = "0x40153B4")]
        [FieldOffset(Offset = "0x28")]
        public Coroutine coroutine;

        [Token(Token = "0x40153B5")]
        [FieldOffset(Offset = "0x30")]
        private int _003Csteps_003E5__2;

        [Token(Token = "0x40153B6")]
        [FieldOffset(Offset = "0x34")]
        private int _003CconeSteps_003E5__3;

        [Token(Token = "0x40153B7")]
        [FieldOffset(Offset = "0x38")]
        private Vector3 _003CconeDir_003E5__4;

        [Token(Token = "0x40153B8")]
        [FieldOffset(Offset = "0x44")]
        private Quaternion _003CstepRot_003E5__5;

        [Token(Token = "0x40153B9")]
        [FieldOffset(Offset = "0x54")]
        private Quaternion _003CinnerStepRot_003E5__6;

        [Token(Token = "0x40153BA")]
        [FieldOffset(Offset = "0x68")]
        private NativeArray<RaycastCommand> _003CplayerCollisionCommands_003E5__7;

        [Token(Token = "0x40153BB")]
        [FieldOffset(Offset = "0x78")]
        private NativeArray<RaycastCommand> _003ChitColliderCommands_003E5__8;

        [Token(Token = "0x40153BC")]
        [FieldOffset(Offset = "0x88")]
        private NativeArray<RaycastHit> _003CplayerCollisionResults_003E5__9;

        [Token(Token = "0x40153BD")]
        [FieldOffset(Offset = "0x98")]
        private NativeArray<RaycastHit> _003ChitColliderResults_003E5__10;

        [Token(Token = "0x40153BE")]
        [FieldOffset(Offset = "0xA8")]
        private JobHandle _003CplayerCollisionHandler_003E5__11;

        [Token(Token = "0x40153BF")]
        [FieldOffset(Offset = "0xB8")]
        private JobHandle _003ChitColliderHandler_003E5__12;

        [Token(Token = "0x40153C0")]
        [FieldOffset(Offset = "0xC8")]
        private int _003CraysCount_003E5__13;

        [Token(Token = "0x17003DF1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018DE2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE2 token=0x6018DE2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DF2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018DE4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE4 token=0x6018DE4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018DDF")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CConeBlast_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DDF token=0x6018DDF RVA=0x6C2010");
        }

        [Token(Token = "0x6018DE0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE0 token=0x6018DE0 RVA=0x6C2000");
        }

        [Token(Token = "0x6018DE1")]
        [Address(RVA = "0x19BFD10", Offset = "0x19BE710", VA = "0x1819BFD10", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE1 token=0x6018DE1 RVA=0x19BFD10");
        }

        [Token(Token = "0x6018DE3")]
        [Address(RVA = "0x19C15A0", Offset = "0x19BFFA0", VA = "0x1819C15A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE3 token=0x6018DE3 RVA=0x19C15A0");
        }
    }

    [Token(Token = "0x40153AB")]
    [FieldOffset(Offset = "0x10")]
    private IPlayer _player;

    [Token(Token = "0x40153AC")]
    [FieldOffset(Offset = "0x18")]
    private IBackBlastSettings _settings;

    [Token(Token = "0x40153AD")]
    [FieldOffset(Offset = "0x20")]
    private Transform _smokeport;

    [Token(Token = "0x40153AE")]
    [FieldOffset(Offset = "0x28")]
    private float _angleStep;

    [Token(Token = "0x40153AF")]
    [FieldOffset(Offset = "0x30")]
    private Weapon _weapon;

    [Token(Token = "0x40153B0")]
    [FieldOffset(Offset = "0x38")]
    private readonly Queue<RaycastCommand> _tempReflectedRayCommands;

    [Token(Token = "0x6018DD7")]
    [Address(RVA = "0x19BED80", Offset = "0x19BD780", VA = "0x1819BED80")]
    public BackblastModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD7 token=0x6018DD7 RVA=0x19BED80");
    }

    [Token(Token = "0x6018DD8")]
    [Address(RVA = "0x19BEEE0", Offset = "0x19BD8E0", VA = "0x1819BEEE0")]
    public void Initialize(IBackBlastSettings settings, Transform smokeport, IPlayer player, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD8 token=0x6018DD8 RVA=0x19BEEE0");
    }

    [Token(Token = "0x6018DD9")]
    [Address(RVA = "0x19BF030", Offset = "0x19BDA30", VA = "0x1819BF030")]
    [IteratorStateMachine(typeof(_003CConeBlast_003Ed__8))]
    public IEnumerator ConeBlast(Coroutine coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DD9 token=0x6018DD9 RVA=0x19BF030");
    }

    [Token(Token = "0x6018DDA")]
    [Address(RVA = "0x19BF130", Offset = "0x19BDB30", VA = "0x1819BF130")]
    private RaycastCommand CreateReflectRaycastCommand(RaycastHit hit, Vector3 directionIn, LayerMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DDA token=0x6018DDA RVA=0x19BF130");
    }

    [Token(Token = "0x6018DDB")]
    [Address(RVA = "0x19BF320", Offset = "0x19BDD20", VA = "0x1819BF320")]
    private bool TryDetectPlayer(Collider collider, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DDB token=0x6018DDB RVA=0x19BF320");
    }

    [Token(Token = "0x6018DDC")]
    [Address(RVA = "0x19BF4B0", Offset = "0x19BDEB0", VA = "0x1819BF4B0")]
    private bool TryGetBodyPartCollider(Collider collider, out BodyPartCollider bodyPartCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DDC token=0x6018DDC RVA=0x19BF4B0");
    }

    [Token(Token = "0x6018DDD")]
    [Address(RVA = "0x19BF600", Offset = "0x19BE000", VA = "0x1819BF600")]
    private bool TryDamagePlayer(Player player, BodyPartCollider bodyPartCollider, float damageValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DDD token=0x6018DDD RVA=0x19BF600");
    }

    [Token(Token = "0x6018DDE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DDE token=0x6018DDE RVA=0x6C2000");
    }
}
