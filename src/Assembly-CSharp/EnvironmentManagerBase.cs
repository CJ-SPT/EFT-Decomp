// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading;
using EFT;
using EFT.EnvironmentEffect;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000820")]
public class EnvironmentManagerBase : MonoBehaviour
{
    [Token(Token = "0x2000821")]
    public interface IAABB
    {
        [Token(Token = "0x60039B2")]
        void Reinit();

        [Token(Token = "0x60039B3")]
        IndoorTrigger Check(Vector3 pos);
    }

    [Token(Token = "0x4002F76")]
    [FieldOffset(Offset = "0x20")]
    protected Dictionary<int, IndoorTrigger> _cachedPlayerTrigger;

    [Token(Token = "0x4002F77")]
    [FieldOffset(Offset = "0x28")]
    protected TriggerGroup _rootTriggerGroup;

    [Token(Token = "0x4002F78")]
    [FieldOffset(Offset = "0x30")]
    private bool _haveRoot;

    [Token(Token = "0x4002F79")]
    [FieldOffset(Offset = "0x31")]
    private bool _working;

    [Token(Token = "0x4002F7A")]
    [FieldOffset(Offset = "0x38")]
    private CancellationTokenSource _checkTriggersCancelationToken;

    [Token(Token = "0x4002F7B")]
    [FieldOffset(Offset = "0x0")]
    protected static EnvironmentManagerBase _instance;

    [Token(Token = "0x4002F7C")]
    [FieldOffset(Offset = "0x40")]
    private bool _checkTriggersSubscribed;

    [Token(Token = "0x4002F7D")]
    [FieldOffset(Offset = "0x44")]
    private int _checkTriggersPlayerIndex;

    [Token(Token = "0x17000976")]
    public static EnvironmentManagerBase Instance
    {
        [Token(Token = "0x60039A4")]
        [Address(RVA = "0x1C9B0B0", Offset = "0x1C99AB0", VA = "0x181C9B0B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A4 token=0x60039A4 RVA=0x1C9B0B0"); }
    }

    [Token(Token = "0x60039A5")]
    [Address(RVA = "0xD30740", Offset = "0xD2F140", VA = "0x180D30740")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A5 token=0x60039A5 RVA=0xD30740");
    }

    [Token(Token = "0x60039A6")]
    [Address(RVA = "0x1C9B0F0", Offset = "0x1C99AF0", VA = "0x181C9B0F0", Slot = "4")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A6 token=0x60039A6 RVA=0x1C9B0F0");
    }

    [Token(Token = "0x60039A7")]
    [Address(RVA = "0x1C9B170", Offset = "0x1C99B70", VA = "0x181C9B170", Slot = "5")]
    protected virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A7 token=0x60039A7 RVA=0x1C9B170");
    }

    [Token(Token = "0x60039A8")]
    [Address(RVA = "0x1C9B4B0", Offset = "0x1C99EB0", VA = "0x181C9B4B0")]
    protected void InitIndoors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A8 token=0x60039A8 RVA=0x1C9B4B0");
    }

    [Token(Token = "0x60039A9")]
    [Address(RVA = "0x1C9B590", Offset = "0x1C99F90", VA = "0x181C9B590")]
    private void SubscribeCheckTriggers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A9 token=0x60039A9 RVA=0x1C9B590");
    }

    [Token(Token = "0x60039AA")]
    [Address(RVA = "0x1C9B620", Offset = "0x1C9A020", VA = "0x181C9B620")]
    private void UnsubscribeCheckTriggers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039AA token=0x60039AA RVA=0x1C9B620");
    }

    [Token(Token = "0x60039AB")]
    [Address(RVA = "0x1C9B6B0", Offset = "0x1C9A0B0", VA = "0x181C9B6B0")]
    private void CheckTriggersTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039AB token=0x60039AB RVA=0x1C9B6B0");
    }

    [Token(Token = "0x60039AC")]
    [Address(RVA = "0x1C9B720", Offset = "0x1C9A120", VA = "0x181C9B720")]
    private void CheckNextPlayerTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039AC token=0x60039AC RVA=0x1C9B720");
    }

    [Token(Token = "0x60039AD")]
    [Address(RVA = "0x1C9BB70", Offset = "0x1C9A570", VA = "0x181C9BB70")]
    [CanBeNull]
    public IndoorTrigger TryFindTriggerByPos(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039AD token=0x60039AD RVA=0x1C9BB70");
    }

    [Token(Token = "0x60039AE")]
    [Address(RVA = "0x1C9BBC0", Offset = "0x1C9A5C0", VA = "0x181C9BBC0")]
    public int TryFindEnvironmentIdByPos(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039AE token=0x60039AE RVA=0x1C9BBC0");
    }

    [Token(Token = "0x60039AF")]
    [Address(RVA = "0x1C9BCE0", Offset = "0x1C9A6E0", VA = "0x181C9BCE0", Slot = "6")]
    protected virtual void SetTriggerForPlayer(IPlayer player, IndoorTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039AF token=0x60039AF RVA=0x1C9BCE0");
    }

    [Token(Token = "0x60039B0")]
    [Address(RVA = "0x1C9BD60", Offset = "0x1C9A760", VA = "0x181C9BD60")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B0 token=0x60039B0 RVA=0x1C9BD60");
    }

    [Token(Token = "0x60039B1")]
    [Address(RVA = "0x1C9BD70", Offset = "0x1C9A770", VA = "0x181C9BD70")]
    public EnvironmentManagerBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039B1 token=0x60039B1 RVA=0x1C9BD70");
    }
}
