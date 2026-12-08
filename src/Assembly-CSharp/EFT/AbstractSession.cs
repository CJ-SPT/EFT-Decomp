// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016DD")]
public abstract class AbstractSession : MonoBehaviour
{
    [Token(Token = "0x20016DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4008894")]
        [FieldOffset(Offset = "0x10")]
        public Action listener;

        [Token(Token = "0x6009510")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009510 token=0x6009510 RVA=0x6C2000");
        }

        [Token(Token = "0x6009511")]
        [Address(RVA = "0x7732C0", Offset = "0x771CC0", VA = "0x1807732C0")]
        internal void _003CAddMessageListener_003Eb__0(
            NetworkChannel _003Cp0_003E,
            short _003Cp1_003E,
            byte[] _003Cp2_003E,
            int _003Cp3_003E,
            int _003Cp4_003E
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009511 token=0x6009511 RVA=0x7732C0");
        }
    }

    [Token(Token = "0x20016DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4008895")]
        [FieldOffset(Offset = "0x10")]
        public Action<byte[], int> listener;

        [Token(Token = "0x6009512")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009512 token=0x6009512 RVA=0x6C2000");
        }

        [Token(Token = "0x6009513")]
        [Address(RVA = "0x24F5300", Offset = "0x24F3D00", VA = "0x1824F5300")]
        internal void _003CAddMessageListener_003Eb__0(NetworkChannel channel, short type, byte[] buffer, int bufferOffset, int bufferCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009513 token=0x6009513 RVA=0x24F5300");
        }
    }

    [Token(Token = "0x20016E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4008896")]
        [FieldOffset(Offset = "0x10")]
        public Action<NetworkMessage> listener;

        [Token(Token = "0x4008897")]
        [FieldOffset(Offset = "0x18")]
        public AbstractSession _003C_003E4__this;

        [Token(Token = "0x6009514")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009514 token=0x6009514 RVA=0x6C2000");
        }

        [Token(Token = "0x6009515")]
        [Address(RVA = "0x24F5470", Offset = "0x24F3E70", VA = "0x1824F5470")]
        internal void _003CAddMessageListener_003Eb__0(NetworkChannel channel, short type, byte[] buffer, int bufferOffset, int bufferCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009515 token=0x6009515 RVA=0x24F5470");
        }
    }

    [Token(Token = "0x20016E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4008898")]
        [FieldOffset(Offset = "0x10")]
        public Action<NetworkChannel, short, byte[], int> listener;

        [Token(Token = "0x6009516")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009516 token=0x6009516 RVA=0x6C2000");
        }

        [Token(Token = "0x6009517")]
        [Address(RVA = "0x24F5650", Offset = "0x24F4050", VA = "0x1824F5650")]
        internal void _003CAddMessageListener_003Eb__0(NetworkChannel channel, short type, byte[] buffer, int bufferOffset, int bufferCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009517 token=0x6009517 RVA=0x24F5650");
        }
    }

    [Token(Token = "0x400888F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EMemberCategory MemberCategory__BackingField;

    [Token(Token = "0x4008890")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string ProfileId__BackingField;

    [Token(Token = "0x4008891")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private string Token__BackingField;

    [Token(Token = "0x4008892")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<short, Action<NetworkChannel, short, byte[], int, int>> _listeners;

    [Token(Token = "0x4008893")]
    [FieldOffset(Offset = "0x40")]
    private NetworkConnection _connection;

    [Token(Token = "0x1700162D")]
    public EMemberCategory MemberCategory
    {
        [Token(Token = "0x60094F8")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060094F8 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MemberCategory__BackingField;
        }
        [Token(Token = "0x60094F9")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060094F9 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MemberCategory__BackingField = value;
        }
    }

    [Token(Token = "0x1700162E")]
    public string ProfileId
    {
        [Token(Token = "0x60094FB")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060094FB nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
        [Token(Token = "0x60094FC")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094FC token=0x60094FC RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700162F")]
    public string Token
    {
        [Token(Token = "0x60094FD")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060094FD nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Token__BackingField;
        }
        [Token(Token = "0x60094FE")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094FE token=0x60094FE RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001630")]
    public NetworkConnection Connection
    {
        [Token(Token = "0x6009501")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06009501 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._connection;
        }
        [Token(Token = "0x6009502")]
        [Address(RVA = "0x24F41F0", Offset = "0x24F2BF0", VA = "0x1824F41F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009502 token=0x6009502 RVA=0x24F41F0"); }
    }

    [Token(Token = "0x60094FA")]
    protected static T CreateSession<T>(Transform parent, string name, string profileId, string token)
        where T : AbstractSession
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094FA token=0x60094FA RVA=unavailable");
    }

    [Token(Token = "0x60094FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void ProfileResourcesLoadProgress(int id, float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094FF token=0x60094FF RVA=0x6C2000");
    }

    [Token(Token = "0x6009500")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009500 token=0x6009500 RVA=0x6C2000");
    }

    [Token(Token = "0x6009503")]
    [Address(RVA = "0x24F4530", Offset = "0x24F2F30", VA = "0x1824F4530")]
    private void OnMessage(NetworkChannel channel, short messageType, byte[] buffer, int bufferOffset, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009503 token=0x6009503 RVA=0x24F4530");
    }

    [Token(Token = "0x6009504")]
    [Address(RVA = "0x24F45F0", Offset = "0x24F2FF0", VA = "0x1824F45F0", Slot = "7")]
    public void AddMessageListener(NetworkMessageType messageType, Action listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009504 token=0x6009504 RVA=0x24F45F0");
    }

    [Token(Token = "0x6009505")]
    [Address(RVA = "0x24F4700", Offset = "0x24F3100", VA = "0x1824F4700", Slot = "8")]
    public void AddMessageListener(NetworkMessageType messageType, Action<byte[], int> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009505 token=0x6009505 RVA=0x24F4700");
    }

    [Token(Token = "0x6009506")]
    [Address(RVA = "0x24F4810", Offset = "0x24F3210", VA = "0x1824F4810", Slot = "9")]
    public void AddMessageListener(NetworkMessageType messageType, Action<NetworkMessage> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009506 token=0x6009506 RVA=0x24F4810");
    }

    [Token(Token = "0x6009507")]
    [Address(RVA = "0x24F4980", Offset = "0x24F3380", VA = "0x1824F4980", Slot = "10")]
    public void AddMessageListener(NetworkMessageType messageType, Action<NetworkChannel, short, byte[], int> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009507 token=0x6009507 RVA=0x24F4980");
    }

    [Token(Token = "0x6009508")]
    [Address(RVA = "0x24F4A90", Offset = "0x24F3490", VA = "0x1824F4A90")]
    private void AddMessageListenerWithOffset(NetworkMessageType messageType, Action<NetworkChannel, short, byte[], int, int> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009508 token=0x6009508 RVA=0x24F4A90");
    }

    [Token(Token = "0x6009509")]
    [Address(RVA = "0x24F4C90", Offset = "0x24F3690", VA = "0x1824F4C90", Slot = "11")]
    public void RemoveMessageListener(NetworkMessageType messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009509 token=0x6009509 RVA=0x24F4C90");
    }

    [Token(Token = "0x600950A")]
    [Address(RVA = "0x24F4E80", Offset = "0x24F3880", VA = "0x1824F4E80")]
    protected void ClearMessageListeners()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600950A token=0x600950A RVA=0x24F4E80");
    }

    [Token(Token = "0x600950B")]
    [Address(RVA = "0x24F4ED0", Offset = "0x24F38D0", VA = "0x1824F4ED0", Slot = "12")]
    public void Send(NetworkChannel channel, NetworkMessageType messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600950B token=0x600950B RVA=0x24F4ED0");
    }

    [Token(Token = "0x600950C")]
    [Address(RVA = "0x24F4F90", Offset = "0x24F3990", VA = "0x1824F4F90", Slot = "13")]
    public void Send(NetworkChannel channel, NetworkMessageType messageType, ISerializableMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600950C token=0x600950C RVA=0x24F4F90");
    }

    [Token(Token = "0x600950D")]
    [Address(RVA = "0x24F51E0", Offset = "0x24F3BE0", VA = "0x1824F51E0", Slot = "14")]
    public void Send(NetworkChannel channel, NetworkMessageType messageType, ArraySegment<byte> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600950D token=0x600950D RVA=0x24F51E0");
    }

    [Token(Token = "0x600950E")]
    [Address(RVA = "0x24F52C0", Offset = "0x24F3CC0", VA = "0x1824F52C0", Slot = "15")]
    public void Send(NetworkChannel channel, NetworkMessageType messageType, byte[] buffer, int bufferOffset, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600950E token=0x600950E RVA=0x24F52C0");
    }

    [Token(Token = "0x600950F")]
    [Address(RVA = "0x24F2280", Offset = "0x24F0C80", VA = "0x1824F2280")]
    protected AbstractSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600950F token=0x600950F RVA=0x24F2280");
    }
}
