// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using CommonAssets.Scripts.GlobalEventsSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game.Syncable;

[Token(Token = "0x2001578")]
[Obfuscation(Exclude = true)]
public class HandlerStateTimer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001579")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400822F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4008230")]
        [FieldOffset(Offset = "0x8")]
        public static Func<HandlerStateBase, bool> _003C_003E9__8_0;

        [Token(Token = "0x4008231")]
        [FieldOffset(Offset = "0x10")]
        public static Func<HandlerStateBase, bool> _003C_003E9__10_0;

        [Token(Token = "0x4008232")]
        [FieldOffset(Offset = "0x18")]
        public static Func<HandlerStateBase, bool> _003C_003E9__10_1;

        [Token(Token = "0x6008B1C")]
        [Address(RVA = "0x24234A0", Offset = "0x2421EA0", VA = "0x1824234A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B1C token=0x6008B1C RVA=0x24234A0");
        }

        [Token(Token = "0x6008B1D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B1D token=0x6008B1D RVA=0x6C2000");
        }

        [Token(Token = "0x6008B1E")]
        [Address(RVA = "0x2423540", Offset = "0x2421F40", VA = "0x182423540")]
        internal bool _003CValidateTarget_003Eb__8_0(HandlerStateBase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B1E token=0x6008B1E RVA=0x2423540");
        }

        [Token(Token = "0x6008B1F")]
        [Address(RVA = "0x24235D0", Offset = "0x2421FD0", VA = "0x1824235D0")]
        internal bool _003COnValidate_003Eb__10_0(HandlerStateBase go)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B1F token=0x6008B1F RVA=0x24235D0");
        }

        [Token(Token = "0x6008B20")]
        [Address(RVA = "0x24236A0", Offset = "0x24220A0", VA = "0x1824236A0")]
        internal bool _003COnValidate_003Eb__10_1(HandlerStateBase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B20 token=0x6008B20 RVA=0x24236A0");
        }
    }

    [Token(Token = "0x4008227")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private HandlerStateBase[] _handledStates;

    [Token(Token = "0x4008228")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _startDelaySeconds;

    [Token(Token = "0x4008229")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _workDurationSeconds;

    [Token(Token = "0x400822A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _startOnAwake;

    [Token(Token = "0x400822B")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    private bool _targetState;

    [Token(Token = "0x400822C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private string _id;

    [Token(Token = "0x400822D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private int _idHash;

    [Token(Token = "0x400822E")]
    [FieldOffset(Offset = "0x48")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x6008B13")]
    [Address(RVA = "0x2422830", Offset = "0x2421230", VA = "0x182422830")]
    private bool ValidateTarget(HandlerStateBase[] targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B13 token=0x6008B13 RVA=0x2422830");
    }

    [Token(Token = "0x6008B14")]
    [Address(RVA = "0xD8F200", Offset = "0xD8DC00", VA = "0x180D8F200")]
    private bool ValidateID(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B14 token=0x6008B14 RVA=0xD8F200");
    }

    [Token(Token = "0x6008B15")]
    [Address(RVA = "0x2422990", Offset = "0x2421390", VA = "0x182422990")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B15 token=0x6008B15 RVA=0x2422990");
    }

    [Token(Token = "0x6008B16")]
    [Address(RVA = "0x2422EC0", Offset = "0x24218C0", VA = "0x182422EC0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B16 token=0x6008B16 RVA=0x2422EC0");
    }

    [Token(Token = "0x6008B17")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B17 token=0x6008B17 RVA=0x6C2000");
    }

    [Token(Token = "0x6008B18")]
    [Address(RVA = "0x24230A0", Offset = "0x2421AA0", VA = "0x1824230A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B18 token=0x6008B18 RVA=0x24230A0");
    }

    [Token(Token = "0x6008B19")]
    [Address(RVA = "0x2423120", Offset = "0x2421B20", VA = "0x182423120")]
    private void SetState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B19 token=0x6008B19 RVA=0x2423120");
    }

    [Token(Token = "0x6008B1A")]
    [Address(RVA = "0x2423270", Offset = "0x2421C70", VA = "0x182423270")]
    private void HandlerGOStateTimerSyncEventHandler(HandlerGOStateTimerSyncEvent syncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B1A token=0x6008B1A RVA=0x2423270");
    }

    [Token(Token = "0x6008B1B")]
    [Address(RVA = "0x24233D0", Offset = "0x2421DD0", VA = "0x1824233D0")]
    public HandlerStateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B1B token=0x6008B1B RVA=0x24233D0");
    }
}
