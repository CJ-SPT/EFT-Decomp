// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using UnityEngine;

[Token(Token = "0x2000012")]
public static class LoggerUtils
{
    [Token(Token = "0x2000013")]
    public sealed class EnumIntStringConverter<T> : JsonConverter<T>
        where T : struct, Enum
    {
        [Token(Token = "0x6000062")]
        public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=unavailable");
        }

        [Token(Token = "0x6000063")]
        public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=unavailable");
        }

        [Token(Token = "0x6000064")]
        public EnumIntStringConverter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2000014")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000042")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000043")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, KeyValuePair<object, object>, string> _003C_003E9__2_0;

        [Token(Token = "0x6000065")]
        [Address(RVA = "0x2870480", Offset = "0x286EE80", VA = "0x182870480")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=0x2870480");
        }

        [Token(Token = "0x6000066")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=0x6C2000");
        }

        [Token(Token = "0x6000067")]
        [Address(RVA = "0x2870520", Offset = "0x286EF20", VA = "0x182870520")]
        internal string _003CToFormat_003Eb__2_0(string current, KeyValuePair<object, object> prop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=0x2870520");
        }
    }

    [Token(Token = "0x4000041")]
    [FieldOffset(Offset = "0x0")]
    private static StringBuilder _stringBuilder;

    [Token(Token = "0x600005B")]
    [Address(RVA = "0x286FB20", Offset = "0x286E520", VA = "0x18286FB20")]
    public static LogLevel ToLogLevel(this LogType logType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x286FB20");
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x286FB50", Offset = "0x286E550", VA = "0x18286FB50")]
    public static LogType ToLogType(this LogLevel logType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x286FB50");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x286FBA0", Offset = "0x286E5A0", VA = "0x18286FBA0")]
    public static string ToFormat(this LogEventInfo logEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x286FBA0");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x286FD30", Offset = "0x286E730", VA = "0x18286FD30")]
    private static string Extract(object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x286FD30");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x286FEA0", Offset = "0x286E8A0", VA = "0x18286FEA0")]
    public static string SafeFormat(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x286FEA0");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x2870140", Offset = "0x286EB40", VA = "0x182870140")]
    public static string FormatFields(params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x2870140");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x28703C0", Offset = "0x286EDC0", VA = "0x1828703C0")]
    static LoggerUtils()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x28703C0");
    }
}
