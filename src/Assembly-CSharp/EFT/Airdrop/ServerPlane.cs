// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Airdrop;

[Token(Token = "0x20027F2")]
public class ServerPlane : ISynchronizableLogic
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20027F3")]
    [CompilerGenerated]
    private struct _003CAwaitContainerLoot_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x400DF9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DF9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DFA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ServerPlane _003C_003E4__this;

        [Token(Token = "0x400DFA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string containerTemplateId;

        [Token(Token = "0x400DFA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ClientSynchronizableObjectLogicProcessor _003CsynchronizableObjectLogicProcessor_003E5__2;

        [Token(Token = "0x400DFA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private AirplaneSynchronizableObject _003C_003E7__wrap2;

        [Token(Token = "0x400DFA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600F985")]
        [Address(RVA = "0xE69520", Offset = "0xE67F20", VA = "0x180E69520", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F985 token=0x600F985 RVA=0xE69520");
        }

        [Token(Token = "0x600F986")]
        [Address(RVA = "0xE69BD0", Offset = "0xE685D0", VA = "0x180E69BD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F986 token=0x600F986 RVA=0xE69BD0");
        }
    }

    [Token(Token = "0x400DF7E")]
    private const float AIRDROP_SPAWN_POS_Y_OFFSET = 5f;

    [Token(Token = "0x400DF7F")]
    private const float START_POINT_ADDITIONAL_HEIGHT = -50f;

    [Token(Token = "0x400DF80")]
    private const float DISTANCE_TO_CHANGE_TARGET = 0.3f;

    [Token(Token = "0x400DF81")]
    private const float HORIZONTAL_ROTATE_SPEED = 0.13f;

    [Token(Token = "0x400DF82")]
    private const float MIN_ROTATE_DEGREE = 105f;

    [Token(Token = "0x400DF83")]
    private const float MAX_ROTATE_DEGREE = 115f;

    [Token(Token = "0x400DF84")]
    private const float ROLL_TIME_MULTIPLIER = 0.5f;

    [Token(Token = "0x400DF85")]
    private const float MIN_ROLL = 55f;

    [Token(Token = "0x400DF86")]
    private const float MAX_ROLL = 60f;

    [Token(Token = "0x400DF87")]
    private const float ADDITIONAL_SPEED = 60f;

    [Token(Token = "0x400DF88")]
    private const float ADDITIONAL_HEIGHT = 200f;

    [Token(Token = "0x400DF89")]
    private const float ADDITIONAL_TIME_MULTIPLIER = 0.03f;

    [Token(Token = "0x400DF8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public string ContainerTemplateId;

    [Token(Token = "0x400DF8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Vector3 _startPosition;

    [Token(Token = "0x400DF8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private Vector3 _exitPosition;

    [Token(Token = "0x400DF8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Vector3 _airdropPosition;

    [Token(Token = "0x400DF8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private bool _flyToAirdrop;

    [Token(Token = "0x400DF8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D")]
    private bool _flyToExit;

    [Token(Token = "0x400DF90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Vector3 _velocity;

    [Token(Token = "0x400DF91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private SynchronizableObjectType _objectType;

    [Token(Token = "0x400DF92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private AirplaneSynchronizableObject _syncObject;

    [Token(Token = "0x400DF93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _destinationHeight;

    [Token(Token = "0x400DF94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private float _fullDistance;

    [Token(Token = "0x400DF95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _isLastObjectPacket;

    [Token(Token = "0x400DF96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private Vector3 _prevPosition;

    [Token(Token = "0x400DF97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private float _airplanePercent;

    [Token(Token = "0x400DF98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private float _initialPlaneRoll;

    [Token(Token = "0x400DF99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _currentRoll;

    [Token(Token = "0x400DF9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float _timeModified;

    [Token(Token = "0x400DF9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private EFTHardSettings _eftHardSettings;

    [Token(Token = "0x400DF9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private AirdropSynchronizableObject _airdrop;

    [Token(Token = "0x400DF9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private SynchronizableObjectPacket _offlineSyncPacket;

    [Token(Token = "0x1700246F")]
    private float MoveSpeedInMeters
    {
        [Token(Token = "0x600F970")]
        [Address(RVA = "0xE64DD0", Offset = "0xE637D0", VA = "0x180E64DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F970 token=0x600F970 RVA=0xE64DD0"); }
    }

    [Token(Token = "0x17002470")]
    private Transform SyncObjectTransform
    {
        [Token(Token = "0x600F971")]
        [Address(RVA = "0xE64E30", Offset = "0xE63830", VA = "0x180E64E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F971 token=0x600F971 RVA=0xE64E30"); }
    }

    [Token(Token = "0x17002471")]
    private GlobalConfiguration.AirdropSettings AirdropSettings
    {
        [Token(Token = "0x600F972")]
        [Address(RVA = "0xE64E50", Offset = "0xE63850", VA = "0x180E64E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F972 token=0x600F972 RVA=0xE64E50"); }
    }

    [Token(Token = "0x600F973")]
    [Address(RVA = "0xE64EC0", Offset = "0xE638C0", VA = "0x180E64EC0", Slot = "4")]
    public void Init(int objectID, Vector3 airdropPos, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F973 token=0x600F973 RVA=0xE64EC0");
    }

    [Token(Token = "0x600F974")]
    [Address(RVA = "0xE66100", Offset = "0xE64B00", VA = "0x180E66100")]
    [AsyncStateMachine(typeof(_003CAwaitContainerLoot_003Ed__39))]
    private Task AwaitContainerLoot(string containerTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F974 token=0x600F974 RVA=0xE66100");
    }

    [Token(Token = "0x600F975")]
    [Address(RVA = "0xE66310", Offset = "0xE64D10", VA = "0x180E66310", Slot = "7")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F975 token=0x600F975 RVA=0xE66310");
    }

    [Token(Token = "0x600F976")]
    [Address(RVA = "0xE66330", Offset = "0xE64D30", VA = "0x180E66330")]
    private void ProcessFlyToAirdrop(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F976 token=0x600F976 RVA=0xE66330");
    }

    [Token(Token = "0x600F977")]
    [Address(RVA = "0xE67460", Offset = "0xE65E60", VA = "0x180E67460")]
    private void ProcessFlyToExit(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F977 token=0x600F977 RVA=0xE67460");
    }

    [Token(Token = "0x600F978")]
    [Address(RVA = "0xE67B20", Offset = "0xE66520", VA = "0x180E67B20")]
    private void ProcessPlanePosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F978 token=0x600F978 RVA=0xE67B20");
    }

    [Token(Token = "0x600F979")]
    [Address(RVA = "0xE686F0", Offset = "0xE670F0", VA = "0x180E686F0")]
    private void ProcessPlaneRoll(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F979 token=0x600F979 RVA=0xE686F0");
    }

    [Token(Token = "0x600F97A")]
    [Address(RVA = "0xE68C60", Offset = "0xE67660", VA = "0x180E68C60")]
    private float GetClampedAngle(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F97A token=0x600F97A RVA=0xE68C60");
    }

    [Token(Token = "0x600F97B")]
    [Address(RVA = "0xE68CA0", Offset = "0xE676A0", VA = "0x180E68CA0", Slot = "6")]
    public void SetSyncObject(SynchronizableObject syncObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F97B token=0x600F97B RVA=0xE68CA0");
    }

    [Token(Token = "0x600F97C")]
    [Address(RVA = "0xE68D80", Offset = "0xE67780", VA = "0x180E68D80")]
    public void UpdateOfflineClientLogic(ClientAirPlane clientAirDrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F97C token=0x600F97C RVA=0xE68D80");
    }

    [Token(Token = "0x600F97D")]
    [Address(RVA = "0xE69020", Offset = "0xE67A20", VA = "0x180E69020", Slot = "8")]
    public void UpdateSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F97D token=0x600F97D RVA=0xE69020");
    }

    [Token(Token = "0x600F97E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ReadSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F97E token=0x600F97E RVA=0x6C2000");
    }

    [Token(Token = "0x600F97F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void CollisionEnter(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F97F token=0x600F97F RVA=0x6C2000");
    }

    [Token(Token = "0x600F980")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void InitStaticObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F980 token=0x600F980 RVA=0x6C2000");
    }

    [Token(Token = "0x600F981")]
    [Address(RVA = "0xE69290", Offset = "0xE67C90", VA = "0x180E69290", Slot = "9")]
    public void TakeFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F981 token=0x600F981 RVA=0xE69290");
    }

    [Token(Token = "0x600F982")]
    [Address(RVA = "0xE692E0", Offset = "0xE67CE0", VA = "0x180E692E0", Slot = "10")]
    public void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F982 token=0x600F982 RVA=0xE692E0");
    }

    [Token(Token = "0x600F983")]
    [Address(RVA = "0xE69340", Offset = "0xE67D40", VA = "0x180E69340")]
    private void AirdropReached()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F983 token=0x600F983 RVA=0xE69340");
    }

    [Token(Token = "0x600F984")]
    [Address(RVA = "0xE694B0", Offset = "0xE67EB0", VA = "0x180E694B0")]
    public ServerPlane()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F984 token=0x600F984 RVA=0xE694B0");
    }
}
