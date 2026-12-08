// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace EFT;

[Token(Token = "0x20020BF")]
public class NPCObject : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020C0")]
    [CompilerGenerated]
    private struct _003CPlayAction_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400BDBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BDBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BDBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NPCObject _003C_003E4__this;

        [Token(Token = "0x400BDC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x400BDC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D35F")]
        [Address(RVA = "0xB3E8B0", Offset = "0xB3D2B0", VA = "0x180B3E8B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D35F token=0x600D35F RVA=0xB3E8B0");
        }

        [Token(Token = "0x600D360")]
        [Address(RVA = "0xB3EB60", Offset = "0xB3D560", VA = "0x180B3EB60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D360 token=0x600D360 RVA=0xB3EB60");
        }
    }

    [Token(Token = "0x400BDB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Profile.ETraderType, NPCObject> _npcs;

    [Token(Token = "0x400BDB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Profile.ETraderType _npc;

    [Token(Token = "0x400BDBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private SequenceReader _reader;

    [Token(Token = "0x400BDBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private UnityEvent<EftGamePlayerOwner, Transform> _onEnter;

    [Token(Token = "0x400BDBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private UnityEvent _onExit;

    [Token(Token = "0x17001E69")]
    public Profile.ETraderType NPC
    {
        [Token(Token = "0x600D356")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0600D356 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._npc;
        }
    }

    [Token(Token = "0x600D357")]
    [Address(RVA = "0xB3E260", Offset = "0xB3CC60", VA = "0x180B3E260")]
    public static NPCObject Get(Profile.ETraderType source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D357 token=0x600D357 RVA=0xB3E260");
    }

    [Token(Token = "0x600D358")]
    [Address(RVA = "0xB3E380", Offset = "0xB3CD80", VA = "0x180B3E380")]
    [AsyncStateMachine(typeof(_003CPlayAction_003Ed__8))]
    public Task PlayAction(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D358 token=0x600D358 RVA=0xB3E380");
    }

    [Token(Token = "0x600D359")]
    [Address(RVA = "0xB3E580", Offset = "0xB3CF80", VA = "0x180B3E580")]
    public void GoIn(EftGamePlayerOwner playerOwner, Transform cameraTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D359 token=0x600D359 RVA=0xB3E580");
    }

    [Token(Token = "0x600D35A")]
    [Address(RVA = "0xB3E5F0", Offset = "0xB3CFF0", VA = "0x180B3E5F0")]
    public void GoOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D35A token=0x600D35A RVA=0xB3E5F0");
    }

    [Token(Token = "0x600D35B")]
    [Address(RVA = "0xB3E610", Offset = "0xB3D010", VA = "0x180B3E610")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D35B token=0x600D35B RVA=0xB3E610");
    }

    [Token(Token = "0x600D35C")]
    [Address(RVA = "0xB3E740", Offset = "0xB3D140", VA = "0x180B3E740")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D35C token=0x600D35C RVA=0xB3E740");
    }

    [Token(Token = "0x600D35D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NPCObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D35D token=0x600D35D RVA=0x6C3700");
    }

    [Token(Token = "0x600D35E")]
    [Address(RVA = "0xB3E7D0", Offset = "0xB3D1D0", VA = "0x180B3E7D0")]
    static NPCObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D35E token=0x600D35E RVA=0xB3E7D0");
    }
}
