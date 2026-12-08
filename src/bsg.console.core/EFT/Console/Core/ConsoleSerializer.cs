// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000038")]
public class ConsoleSerializer
{
    [Token(Token = "0x2000039")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400008A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static ConsoleProcessor.ArgumentDeserializer _003C0_003E__ParseByte;

        [Token(Token = "0x400008B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static ConsoleProcessor.ArgumentDeserializer _003C1_003E__ParseInt;

        [Token(Token = "0x400008C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static ConsoleProcessor.ArgumentDeserializer _003C2_003E__ParseFloat;

        [Token(Token = "0x400008D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static ConsoleProcessor.ArgumentDeserializer _003C3_003E__ParseString;

        [Token(Token = "0x400008E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static ConsoleProcessor.ArgumentDeserializer _003C4_003E__ParseVector2;

        [Token(Token = "0x400008F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static ConsoleProcessor.ArgumentDeserializer _003C5_003E__ParseVector3;

        [Token(Token = "0x4000090")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static ConsoleProcessor.ArgumentDeserializer _003C6_003E__ParseBool;

        [Token(Token = "0x4000091")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static ConsoleProcessor.ArgumentSerializer _003C7_003E__SerializeFloat;

        [Token(Token = "0x4000092")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static ConsoleProcessor.ArgumentSerializer _003C8_003E__SerializeVector2;

        [Token(Token = "0x4000093")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static ConsoleProcessor.ArgumentSerializer _003C9_003E__SerializeVector3;

        [Token(Token = "0x4000094")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static ConsoleProcessor.ArgumentSerializer _003C10_003E__SerializeBool;

        [Token(Token = "0x4000095")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static ConsoleProcessor.ArgumentSerializer _003C11_003E__SerializeSimple;
    }

    [Serializable]
    [Token(Token = "0x200003A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000096")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000097")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<char, bool> _003C_003E9__28_0;

        [Token(Token = "0x4000098")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, string> _003C_003E9__29_0;

        [Token(Token = "0x60000F7")]
        [Address(RVA = "0x2631ED0", Offset = "0x26308D0", VA = "0x182631ED0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F7 token=0x60000F7 RVA=0x2631ED0");
        }

        [Token(Token = "0x60000F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F8 token=0x60000F8 RVA=0x6C2000");
        }

        [Token(Token = "0x60000F9")]
        [Address(RVA = "0x2631F70", Offset = "0x2630970", VA = "0x182631F70")]
        internal bool _003CParseEnum_003Eb__28_0(char c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F9 token=0x60000F9 RVA=0x2631F70");
        }

        [Token(Token = "0x60000FA")]
        [Address(RVA = "0x2631FE0", Offset = "0x26309E0", VA = "0x182631FE0")]
        internal string _003CParseArray_003Eb__29_0(string s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FA token=0x60000FA RVA=0x2631FE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200003B")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4000099")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public StringBuilder buffer;

        [Token(Token = "0x400009A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public List<string> result;
    }

    [Token(Token = "0x4000081")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly char SEPARATOR;

    [Token(Token = "0x4000082")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2")]
    public static readonly char COMMAND_NAME_SEPARATOR;

    [Token(Token = "0x4000083")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public static readonly char COMMANDS_SEPARATOR;

    [Token(Token = "0x4000084")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly char[] BRACKETS_OPEN_CHARS;

    [Token(Token = "0x4000085")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly char[] BRACKETS_CLOSE_CHARS;

    [Token(Token = "0x4000086")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly Type STRING_TYPE;

    [Token(Token = "0x4000087")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Dictionary<Type, ConsoleProcessor.ArgumentDeserializer> _deserializers;

    [Token(Token = "0x4000088")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Dictionary<Type, ConsoleProcessor.ArgumentSerializer> _serializers;

    [Token(Token = "0x4000089")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ConsoleProcessor.ArgumentSerializer _defaultSerializer;

    [Token(Token = "0x60000DC")]
    [Address(RVA = "0x262EBC0", Offset = "0x262D5C0", VA = "0x18262EBC0")]
    public ConsoleSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DC token=0x60000DC RVA=0x262EBC0");
    }

    [Token(Token = "0x60000DD")]
    [Address(RVA = "0x262FC70", Offset = "0x262E670", VA = "0x18262FC70")]
    public void RegisterTypeConverter(
        Type t,
        ConsoleProcessor.ArgumentDeserializer deserializer,
        ConsoleProcessor.ArgumentSerializer serializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DD token=0x60000DD RVA=0x262FC70");
    }

    [Token(Token = "0x60000DE")]
    [Address(RVA = "0x262FDF0", Offset = "0x262E7F0", VA = "0x18262FDF0")]
    public string Serialize(object source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DE token=0x60000DE RVA=0x262FDF0");
    }

    [Token(Token = "0x60000DF")]
    [Address(RVA = "0x2630160", Offset = "0x262EB60", VA = "0x182630160")]
    public object Deserialize(string source, Type targetType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DF token=0x60000DF RVA=0x2630160");
    }

    [Token(Token = "0x60000E0")]
    public T Deserialize<T>(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E0 token=0x60000E0 RVA=unavailable");
    }

    [Token(Token = "0x60000E1")]
    public bool TryDeserialize<T>(string source, out T result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E1 token=0x60000E1 RVA=unavailable");
    }

    [Token(Token = "0x60000E2")]
    [Address(RVA = "0x2630330", Offset = "0x262ED30", VA = "0x182630330")]
    public string[] TokenSource(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E2 token=0x60000E2 RVA=0x2630330");
    }

    [Token(Token = "0x60000E3")]
    [Address(RVA = "0x2630780", Offset = "0x262F180", VA = "0x182630780")]
    public string GetDefaultValueForType(Type t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E3 token=0x60000E3 RVA=0x2630780");
    }

    [Token(Token = "0x60000E4")]
    [Address(RVA = "0x2630880", Offset = "0x262F280", VA = "0x182630880")]
    public static string FormatCommandInput(string commandFullName, IEnumerable<string> arguments)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E4 token=0x60000E4 RVA=0x2630880");
    }

    [Token(Token = "0x60000E5")]
    [Address(RVA = "0x26309D0", Offset = "0x262F3D0", VA = "0x1826309D0")]
    private static string SerializeSimple(object source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E5 token=0x60000E5 RVA=0x26309D0");
    }

    [Token(Token = "0x60000E6")]
    [Address(RVA = "0x2630A00", Offset = "0x262F400", VA = "0x182630A00")]
    private static string SerializeFloat(object source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E6 token=0x60000E6 RVA=0x2630A00");
    }

    [Token(Token = "0x60000E7")]
    [Address(RVA = "0x2630B50", Offset = "0x262F550", VA = "0x182630B50")]
    private static string SerializeVector3(object source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E7 token=0x60000E7 RVA=0x2630B50");
    }

    [Token(Token = "0x60000E8")]
    [Address(RVA = "0x2630BE0", Offset = "0x262F5E0", VA = "0x182630BE0")]
    private static string SerializeVector2(object source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E8 token=0x60000E8 RVA=0x2630BE0");
    }

    [Token(Token = "0x60000E9")]
    [Address(RVA = "0x2630C70", Offset = "0x262F670", VA = "0x182630C70")]
    private static string SerializeBool(object source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E9 token=0x60000E9 RVA=0x2630C70");
    }

    [Token(Token = "0x60000EA")]
    [Address(RVA = "0x2630CF0", Offset = "0x262F6F0", VA = "0x182630CF0")]
    private static object ParseBool(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EA token=0x60000EA RVA=0x2630CF0");
    }

    [Token(Token = "0x60000EB")]
    [Address(RVA = "0x2630F00", Offset = "0x262F900", VA = "0x182630F00")]
    private static object ParseByte(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EB token=0x60000EB RVA=0x2630F00");
    }

    [Token(Token = "0x60000EC")]
    [Address(RVA = "0x2630FA0", Offset = "0x262F9A0", VA = "0x182630FA0")]
    private static object ParseInt(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EC token=0x60000EC RVA=0x2630FA0");
    }

    [Token(Token = "0x60000ED")]
    [Address(RVA = "0x2630FD0", Offset = "0x262F9D0", VA = "0x182630FD0")]
    private static object ParseFloat(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000ED token=0x60000ED RVA=0x2630FD0");
    }

    [Token(Token = "0x60000EE")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0")]
    private static object ParseString(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EE token=0x60000EE RVA=0xCE87D0");
    }

    [Token(Token = "0x60000EF")]
    [Address(RVA = "0x2631040", Offset = "0x262FA40", VA = "0x182631040")]
    private static object ParseEnum(string source, Type target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EF token=0x60000EF RVA=0x2631040");
    }

    [Token(Token = "0x60000F0")]
    [Address(RVA = "0x2631210", Offset = "0x262FC10", VA = "0x182631210")]
    private static object ParseArray(string source, Type target, ConsoleProcessor.ArgumentDeserializer parser)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F0 token=0x60000F0 RVA=0x2631210");
    }

    [Token(Token = "0x60000F1")]
    [Address(RVA = "0x2631510", Offset = "0x262FF10", VA = "0x182631510")]
    private static object ParseVector3(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F1 token=0x60000F1 RVA=0x2631510");
    }

    [Token(Token = "0x60000F2")]
    [Address(RVA = "0x26316B0", Offset = "0x26300B0", VA = "0x1826316B0")]
    private static object ParseVector2(string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F2 token=0x60000F2 RVA=0x26316B0");
    }

    [Token(Token = "0x60000F3")]
    [Address(RVA = "0x2631820", Offset = "0x2630220", VA = "0x182631820")]
    private static bool IsDigitLike(string s)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F3 token=0x60000F3 RVA=0x2631820");
    }

    [Token(Token = "0x60000F4")]
    [Address(RVA = "0x26318E0", Offset = "0x26302E0", VA = "0x1826318E0")]
    private static float ParseFloatUnivercal(string f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F4 token=0x60000F4 RVA=0x26318E0");
    }

    [Token(Token = "0x60000F5")]
    [Address(RVA = "0x26319A0", Offset = "0x26303A0", VA = "0x1826319A0")]
    static ConsoleSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F5 token=0x60000F5 RVA=0x26319A0");
    }

    [Token(Token = "0x60000F6")]
    [Address(RVA = "0x2631C40", Offset = "0x2630640", VA = "0x182631C40")]
    [CompilerGenerated]
    private static bool _003CTokenSource_003Eg__AddBuffer_007C15_0(bool denyPostProcessing, ref _003C_003Ec__DisplayClass15_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F6 token=0x60000F6 RVA=0x2631C40");
    }
}
