// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Airdrop;

[Token(Token = "0x20027E6")]
public abstract class AirdropManager : IDisposable
{
    [Serializable]
    [Token(Token = "0x20027E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DF3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DF3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<AirdropPoint> _003C_003E9__14_0;

        [Token(Token = "0x600F923")]
        [Address(RVA = "0xE5C7D0", Offset = "0xE5B1D0", VA = "0x180E5C7D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F923 token=0x600F923 RVA=0xE5C7D0");
        }

        [Token(Token = "0x600F924")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F924 token=0x600F924 RVA=0x6C2000");
        }

        [Token(Token = "0x600F925")]
        [Address(RVA = "0xE5C870", Offset = "0xE5B270", VA = "0x180E5C870")]
        internal bool _003CTakeAirdropPoint_003Eb__14_0(AirdropPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F925 token=0x600F925 RVA=0xE5C870");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20027E8")]
    [CompilerGenerated]
    private struct _003CInitContainerLoot_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400DF40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DF41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x600F926")]
        [Address(RVA = "0xE5C9E0", Offset = "0xE5B3E0", VA = "0x180E5C9E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F926 token=0x600F926 RVA=0xE5C9E0");
        }

        [Token(Token = "0x600F927")]
        [Address(RVA = "0xE5CAA0", Offset = "0xE5B4A0", VA = "0x180E5CAA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F927 token=0x600F927 RVA=0xE5CAA0");
        }
    }

    [Token(Token = "0x400DF38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private List<AirdropPoint> _deactivatedAirdropPoints;

    [Token(Token = "0x400DF39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected List<AirdropPoint> _airdropPoints;

    [Token(Token = "0x400DF3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected Timer _spawnAirdropTimer;

    [Token(Token = "0x400DF3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected LocationSettings.Location.AirdropParameters CachedAirdropParameters;

    [Token(Token = "0x400DF3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public LocationSettings.Location.AirdropParameters[] AirdropParameters;

    [Token(Token = "0x400DF3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected bool _isInited;

    [Token(Token = "0x1700245E")]
    public bool IsInited
    {
        [Token(Token = "0x600F917")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x0600F917 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInited;
        }
    }

    [Token(Token = "0x600F918")]
    [Address(RVA = "0xE5B440", Offset = "0xE59E40", VA = "0x180E5B440", Slot = "5")]
    public virtual void Init(bool enableAirdrops)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F918 token=0x600F918 RVA=0xE5B440");
    }

    [Token(Token = "0x600F919")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F919 token=0x600F919 RVA=0x6C2000");
    }

    [Token(Token = "0x600F91A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void AirdropEvent(long buttonClickLastTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F91A token=0x600F91A RVA=0x6C2000");
    }

    [Token(Token = "0x600F91B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void AddProjectile(GameObject projectile, float expiredTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F91B token=0x600F91B RVA=0x6C2000");
    }

    [Token(Token = "0x600F91C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void OnFlareSuccessEvent(bool canSendAirdrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F91C token=0x600F91C RVA=0x6C2000");
    }

    [Token(Token = "0x600F91D")]
    [Address(RVA = "0xE5B6F0", Offset = "0xE5A0F0", VA = "0x180E5B6F0", Slot = "10")]
    [AsyncStateMachine(typeof(_003CInitContainerLoot_003Ed__13))]
    public virtual Task<bool> InitContainerLoot(AirdropSynchronizableObject container, string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F91D token=0x600F91D RVA=0xE5B6F0");
    }

    [Token(Token = "0x600F91E")]
    [Address(RVA = "0xE5B810", Offset = "0xE5A210", VA = "0x180E5B810")]
    public GameObject TakeAirdropPoint([Optional] [DefaultParameterValue(false)] bool takeNearbyPoint, [Optional] Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F91E token=0x600F91E RVA=0xE5B810");
    }

    [Token(Token = "0x600F91F")]
    [Address(RVA = "0xE5BDE0", Offset = "0xE5A7E0", VA = "0x180E5BDE0")]
    private void RemoveNearbyAirdropPoints(Vector3 pointPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F91F token=0x600F91F RVA=0xE5BDE0");
    }

    [Token(Token = "0x600F920")]
    [Address(RVA = "0xE5C4F0", Offset = "0xE5AEF0", VA = "0x180E5C4F0")]
    private void ActivateAirdropPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F920 token=0x600F920 RVA=0xE5C4F0");
    }

    [Token(Token = "0x600F921")]
    [Address(RVA = "0xA61AA0", Offset = "0xA604A0", VA = "0x180A61AA0", Slot = "11")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F921 token=0x600F921 RVA=0xA61AA0");
    }

    [Token(Token = "0x600F922")]
    [Address(RVA = "0xE5C610", Offset = "0xE5B010", VA = "0x180E5C610")]
    protected AirdropManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F922 token=0x600F922 RVA=0xE5C610");
    }
}
