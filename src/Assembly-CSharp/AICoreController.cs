// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x2000107")]
public class AICoreController
{
    [Token(Token = "0x4000681")]
    [FieldOffset(Offset = "0x10")]
    private bool _enable;

    [Token(Token = "0x4000682")]
    [FieldOffset(Offset = "0x14")]
    private int _errorsPrinted;

    [Token(Token = "0x4000683")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<AICoreAgentBase> _listAgents;

    [Token(Token = "0x4000684")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<AICoreAgentBase> _listToDel;

    [Token(Token = "0x4000685")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<AICoreAgentBase> _listOfErrors;

    [Token(Token = "0x4000686")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stopwatch _agentUpdateMeasureSw;

    [Token(Token = "0x60006A4")]
    [Address(RVA = "0x1709A20", Offset = "0x1708420", VA = "0x181709A20")]
    public void AddNodeController(AICoreAgentBase aiCoreAgentM)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A4 token=0x60006A4 RVA=0x1709A20");
    }

    [Token(Token = "0x60006A5")]
    [Address(RVA = "0x1709A90", Offset = "0x1708490", VA = "0x181709A90")]
    public void RemoveNodeController(AICoreAgentBase nodesController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A5 token=0x60006A5 RVA=0x1709A90");
    }

    [Token(Token = "0x60006A6")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
    public HashSet<AICoreAgentBase> ListAgents()
    {
        // Reimplemented token=0x060006A6 nativeRVA=0x765DD0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._listAgents;
    }

    [Token(Token = "0x60006A7")]
    [Address(RVA = "0x1709B00", Offset = "0x1708500", VA = "0x181709B00")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A7 token=0x60006A7 RVA=0x1709B00");
    }

    [Token(Token = "0x60006A8")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A8 token=0x60006A8 RVA=0xF0B7E0");
    }

    [Token(Token = "0x60006A9")]
    [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A9 token=0x60006A9 RVA=0x93BD00");
    }

    [Token(Token = "0x60006AA")]
    [Address(RVA = "0x1709F40", Offset = "0x1708940", VA = "0x181709F40")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AA token=0x60006AA RVA=0x1709F40");
    }

    [Token(Token = "0x60006AB")]
    [Address(RVA = "0x1709FA0", Offset = "0x17089A0", VA = "0x181709FA0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AB token=0x60006AB RVA=0x1709FA0");
    }

    [Token(Token = "0x60006AC")]
    [Address(RVA = "0x170A110", Offset = "0x1708B10", VA = "0x18170A110")]
    public AICoreController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AC token=0x60006AC RVA=0x170A110");
    }

    [Token(Token = "0x60006AD")]
    [Address(RVA = "0x170A2C0", Offset = "0x1708CC0", VA = "0x18170A2C0")]
    static AICoreController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AD token=0x60006AD RVA=0x170A2C0");
    }
}
