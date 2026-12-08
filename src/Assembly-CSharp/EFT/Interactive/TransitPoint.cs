// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003519")]
[DisallowMultipleComponent]
public sealed class TransitPoint : MonoBehaviour, IPhysicsTrigger, IInteractive
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200351A")]
    [CompilerGenerated]
    private struct _003CTransit_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x4010FC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010FC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010FC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HashSet<string> players;

        [Token(Token = "0x4010FC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TransitPoint _003C_003E4__this;

        [Token(Token = "0x4010FC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CplayersCount_003E5__2;

        [Token(Token = "0x4010FC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private string _003CtransitionHash_003E5__3;

        [Token(Token = "0x4010FC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Dictionary<string, ProfileKey> _003CprofileKeys_003E5__4;

        [Token(Token = "0x4010FCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private HashSet<string>.Enumerator _003C_003E7__wrap4;

        [Token(Token = "0x4010FCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Player _003Cplayer_003E5__6;

        [Token(Token = "0x4010FCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601457E")]
        [Address(RVA = "0x13625B0", Offset = "0x1360FB0", VA = "0x1813625B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601457E token=0x601457E RVA=0x13625B0");
        }

        [Token(Token = "0x601457F")]
        [Address(RVA = "0x13631D0", Offset = "0x1361BD0", VA = "0x1813631D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601457F token=0x601457F RVA=0x13631D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200351B")]
    [CompilerGenerated]
    private struct _003CUpdateGroupTimers_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x4010FCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010FCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010FCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TransitPoint _003C_003E4__this;

        [Token(Token = "0x4010FD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private List<string>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4010FD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014580")]
        [Address(RVA = "0x1363230", Offset = "0x1361C30", VA = "0x181363230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014580 token=0x6014580 RVA=0x1363230");
        }

        [Token(Token = "0x6014581")]
        [Address(RVA = "0x13638D0", Offset = "0x13622D0", VA = "0x1813638D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014581 token=0x6014581 RVA=0x13638D0");
        }
    }

    [Token(Token = "0x4010FB6")]
    public const int DEFAULT_MAX_GROUP_SIZE = 5;

    [Token(Token = "0x4010FB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public LocationSettings.Location.TransitParameters parameters;

    [Token(Token = "0x4010FB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private TransitController Controller__BackingField;

    [Token(Token = "0x4010FB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public List<TransitRequirement> Requirements;

    [Token(Token = "0x4010FBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly HashSet<string> _confirmedPlayers;

    [Token(Token = "0x4010FBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x4010FBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x4010FBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Dictionary<string, string> _playerGroups;

    [Token(Token = "0x4010FBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly Dictionary<string, int> _groupTimers;

    [Token(Token = "0x4010FBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<string, int> _groupSize;

    [Token(Token = "0x4010FC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Dictionary<string, bool> _groupSavage;

    [Token(Token = "0x4010FC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private double _lastUpdateTime;

    [Token(Token = "0x4010FC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly HashSet<Player> _playerEnterBuffer;

    [Token(Token = "0x17003514")]
    public TransitController Controller
    {
        [Token(Token = "0x601455B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601455B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Controller__BackingField;
        }
        [Token(Token = "0x601455C")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601455C token=0x601455C RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003515")]
    public bool Enabled
    {
        [Token(Token = "0x601455D")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601455D nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x601455E")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601455E nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x17003516")]
    public bool IsActive
    {
        [Token(Token = "0x601455F")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601455F nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6014560")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06014560 nativeRVA=0x8AB150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x17003517")]
    public string Description
    {
        [Token(Token = "0x6014565")]
        [Address(RVA = "0xE33790", Offset = "0xE32190", VA = "0x180E33790", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014565 token=0x6014565 RVA=0xE33790"); }
    }

    [Token(Token = "0x6014561")]
    [Address(RVA = "0x135E940", Offset = "0x135D340", VA = "0x18135E940", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014561 token=0x6014561 RVA=0x135E940");
    }

    [Token(Token = "0x6014562")]
    [Address(RVA = "0x135EB10", Offset = "0x135D510", VA = "0x18135EB10")]
    public bool CheckInitialRequirements(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014562 token=0x6014562 RVA=0x135EB10");
    }

    [Token(Token = "0x6014563")]
    [Address(RVA = "0x135EE20", Offset = "0x135D820", VA = "0x18135EE20")]
    public bool CheckAlivePartySizeRequirement(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014563 token=0x6014563 RVA=0x135EE20");
    }

    [Token(Token = "0x6014564")]
    [Address(RVA = "0x135EEE0", Offset = "0x135D8E0", VA = "0x18135EEE0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014564 token=0x6014564 RVA=0x135EEE0");
    }

    [Token(Token = "0x6014566")]
    [Address(RVA = "0x135F020", Offset = "0x135DA20", VA = "0x18135F020")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014566 token=0x6014566 RVA=0x135F020");
    }

    [Token(Token = "0x6014567")]
    [Address(RVA = "0x135F310", Offset = "0x135DD10", VA = "0x18135F310")]
    private bool IsGroupSavage(string groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014567 token=0x6014567 RVA=0x135F310");
    }

    [Token(Token = "0x6014568")]
    [Address(RVA = "0x135F3C0", Offset = "0x135DDC0", VA = "0x18135F3C0")]
    public void GroupEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014568 token=0x6014568 RVA=0x135F3C0");
    }

    [Token(Token = "0x6014569")]
    [Address(RVA = "0x135FA60", Offset = "0x135E460", VA = "0x18135FA60")]
    private void OnPlayerDead(Player player, IPlayer lastAggressor, DamageInfo damageInfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014569 token=0x6014569 RVA=0x135FA60");
    }

    [Token(Token = "0x601456A")]
    [Address(RVA = "0x135FA70", Offset = "0x135E470", VA = "0x18135FA70")]
    private void CreateGroup(string groupId, bool isSavage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601456A token=0x601456A RVA=0x135FA70");
    }

    [Token(Token = "0x601456B")]
    [Address(RVA = "0x135FB90", Offset = "0x135E590", VA = "0x18135FB90")]
    private void AddPlayerToGroup(Player player, string groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601456B token=0x601456B RVA=0x135FB90");
    }

    [Token(Token = "0x601456C")]
    [Address(RVA = "0x135FDD0", Offset = "0x135E7D0", VA = "0x18135FDD0")]
    public void GroupExit(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601456C token=0x601456C RVA=0x135FDD0");
    }

    [Token(Token = "0x601456D")]
    [Address(RVA = "0x13605D0", Offset = "0x135EFD0", VA = "0x1813605D0")]
    private void ChangeGroupSize(string groupId, int value, string profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601456D token=0x601456D RVA=0x13605D0");
    }

    [Token(Token = "0x601456E")]
    [Address(RVA = "0x1360B10", Offset = "0x135F510", VA = "0x181360B10")]
    private void SendTimer(string profileId, string groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601456E token=0x601456E RVA=0x1360B10");
    }

    [Token(Token = "0x601456F")]
    [Address(RVA = "0x1360C60", Offset = "0x135F660", VA = "0x181360C60")]
    private HashSet<string> SeparateGroupPlayers(
        string groupId,
        out HashSet<string> singlePlayers,
        out HashSet<string> partyPlayers,
        out bool partyIsFull
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601456F token=0x601456F RVA=0x1360C60");
    }

    [Token(Token = "0x6014570")]
    [Address(RVA = "0x13615D0", Offset = "0x135FFD0", VA = "0x1813615D0")]
    [AsyncStateMachine(typeof(_003CTransit_003Ed__38))]
    private Task Transit(HashSet<string> players)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014570 token=0x6014570 RVA=0x13615D0");
    }

    [Token(Token = "0x6014571")]
    [Address(RVA = "0x13617F0", Offset = "0x13601F0", VA = "0x1813617F0")]
    [AsyncStateMachine(typeof(_003CUpdateGroupTimers_003Ed__39))]
    private Task UpdateGroupTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014571 token=0x6014571 RVA=0x13617F0");
    }

    [Token(Token = "0x6014572")]
    [Address(RVA = "0x13619B0", Offset = "0x13603B0", VA = "0x1813619B0")]
    private void UpdateActivation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014572 token=0x6014572 RVA=0x13619B0");
    }

    [Token(Token = "0x6014573")]
    [Address(RVA = "0x1361C20", Offset = "0x1360620", VA = "0x181361C20")]
    public bool IsConfirmed(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014573 token=0x6014573 RVA=0x1361C20");
    }

    [Token(Token = "0x6014574")]
    [Address(RVA = "0x1361CA0", Offset = "0x13606A0", VA = "0x181361CA0")]
    public void SetConfirmed(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014574 token=0x6014574 RVA=0x1361CA0");
    }

    [Token(Token = "0x6014575")]
    [Address(RVA = "0x1361D20", Offset = "0x1360720", VA = "0x181361D20")]
    private static bool TryGetPlayer(Collider col, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014575 token=0x6014575 RVA=0x1361D20");
    }

    [Token(Token = "0x6014576")]
    [Address(RVA = "0x1361EB0", Offset = "0x13608B0", VA = "0x181361EB0")]
    private static IEnumerable<IPlayer> GroupPlayers(string groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014576 token=0x6014576 RVA=0x1361EB0");
    }

    [Token(Token = "0x6014577")]
    [Address(RVA = "0x1361F20", Offset = "0x1360920", VA = "0x181361F20")]
    private int GetMaxGroupSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014577 token=0x6014577 RVA=0x1361F20");
    }

    [Token(Token = "0x6014578")]
    [Address(RVA = "0x1361F50", Offset = "0x1360950", VA = "0x181361F50")]
    private static int GetAliveGroupMembersCount(string groupId, int stopAt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014578 token=0x6014578 RVA=0x1361F50");
    }

    [Token(Token = "0x6014579")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    private static bool IsActiveRaidParticipant(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014579 token=0x6014579 RVA=0x746A10");
    }

    [Token(Token = "0x601457A")]
    [Address(RVA = "0x1362150", Offset = "0x1360B50", VA = "0x181362150")]
    public static int NormalizeMaxGroupSize(int maxGroupSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601457A token=0x601457A RVA=0x1362150");
    }

    [Token(Token = "0x601457B")]
    [Address(RVA = "0x1362160", Offset = "0x1360B60", VA = "0x181362160")]
    public TransitPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601457B token=0x601457B RVA=0x1362160");
    }

    [Token(Token = "0x601457C")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601457C token=0x601457C RVA=0x8209B0");
    }

    [Token(Token = "0x601457D")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601457D token=0x601457D RVA=0x820A50");
    }
}
