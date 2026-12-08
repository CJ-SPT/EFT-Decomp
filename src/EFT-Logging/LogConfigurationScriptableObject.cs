// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000F")]
[CreateAssetMenu]
public class LogConfigurationScriptableObject : ScriptableObject
{
    [Token(Token = "0x2000010")]
    public enum ELogLevel
    {
        [Token(Token = "0x4000036")]
        Trace,

        [Token(Token = "0x4000037")]
        Debug,

        [Token(Token = "0x4000038")]
        Information,

        [Token(Token = "0x4000039")]
        Warning,

        [Token(Token = "0x400003A")]
        Error,

        [Token(Token = "0x400003B")]
        Critical,
    }

    [Token(Token = "0x4000034")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<LoggingRule> _rules;

    [Token(Token = "0x600004E")]
    [Address(RVA = "0x286F5D0", Offset = "0x286DFD0", VA = "0x18286F5D0")]
    public LogConfigurationScriptableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x286F5D0");
    }
}
