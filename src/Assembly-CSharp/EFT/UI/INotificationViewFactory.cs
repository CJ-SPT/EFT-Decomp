// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Communications;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20039CE")]
public interface INotificationViewFactory
{
    [Token(Token = "0x60161D1")]
    BaseNotificationView CreateNotificationView<TNotification>(TNotification notification)
        where TNotification : Notification;

    [Token(Token = "0x60161D2")]
    BaseNotificationView CreateDefaultView(Notification notification);
}
