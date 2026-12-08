// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000211")]
public class BotStuckDebuger : MonoBehaviour
{
    [Token(Token = "0x40009E7")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<int, Vector3> _lastFrame;

    [Token(Token = "0x40009E8")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<int, float> _collected;

    [Token(Token = "0x40009E9")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, int> _collectedFrames;

    [Token(Token = "0x40009EA")]
    [FieldOffset(Offset = "0x38")]
    private IBotGame _botsData;

    [Token(Token = "0x40009EB")]
    [FieldOffset(Offset = "0x40")]
    private float _nextError;

    [Token(Token = "0x170002B3")]
    public Dictionary<int, float> Collected
    {
        [Token(Token = "0x6000B7B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000B7B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collected;
        }
    }

    [Token(Token = "0x6000B7C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7C token=0x6000B7C RVA=0x6C2000");
    }

    [Token(Token = "0x6000B7D")]
    [Address(RVA = "0x1FE1170", Offset = "0x1FDFB70", VA = "0x181FE1170")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7D token=0x6000B7D RVA=0x1FE1170");
    }

    [Token(Token = "0x6000B7E")]
    [Address(RVA = "0x1FE1BC0", Offset = "0x1FE05C0", VA = "0x181FE1BC0")]
    public BotStuckDebuger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B7E token=0x6000B7E RVA=0x1FE1BC0");
    }
}
