// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Logs;

[Token(Token = "0x2000008")]
public interface ILog
{
    [Token(Token = "0x6000029")]
    void Info(object message);

    [Token(Token = "0x600002A")]
    void Info(object message, Exception exception);

    [Token(Token = "0x600002B")]
    void InfoFormat(string format, object message);

    [Token(Token = "0x600002C")]
    void InfoFormat(string format, object message0, object message1);

    [Token(Token = "0x600002D")]
    void InfoFormat(string format, object message0, object message1, object message2);

    [Token(Token = "0x600002E")]
    void InfoFormat(string format, params object[] messages);

    [Token(Token = "0x600002F")]
    void Warn(object message);

    [Token(Token = "0x6000030")]
    void Warn(object message, Exception exception);

    [Token(Token = "0x6000031")]
    void WarnFormat(string format, object message);

    [Token(Token = "0x6000032")]
    void WarnFormat(string format, object message0, object message1);

    [Token(Token = "0x6000033")]
    void WarnFormat(string format, object message0, object message1, object message2);

    [Token(Token = "0x6000034")]
    void WarnFormat(string format, params object[] messages);

    [Token(Token = "0x6000035")]
    void Error(object message);

    [Token(Token = "0x6000036")]
    void Error(object message, Exception exception);

    [Token(Token = "0x6000037")]
    void ErrorFormat(string format, object message);

    [Token(Token = "0x6000038")]
    void ErrorFormat(string format, object message0, object message1);

    [Token(Token = "0x6000039")]
    void ErrorFormat(string format, object message0, object message1, object message2);

    [Token(Token = "0x600003A")]
    void ErrorFormat(string format, params object[] messages);

    [Token(Token = "0x600003B")]
    void Fatal(object message);

    [Token(Token = "0x600003C")]
    void Fatal(object message, Exception exception);

    [Token(Token = "0x600003D")]
    void FatalFormat(string format, object message);

    [Token(Token = "0x600003E")]
    void FatalFormat(string format, object message0, object message1);

    [Token(Token = "0x600003F")]
    void FatalFormat(string format, object message0, object message1, object message2);

    [Token(Token = "0x6000040")]
    void FatalFormat(string format, params object[] messages);
}
