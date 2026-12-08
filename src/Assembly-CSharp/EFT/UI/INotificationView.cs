// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Communications;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20039CD")]
public interface INotificationView<in TNotification> where TNotification : Notification
{
	[Token(Token = "0x60161D0")]
	void Init(TNotification notification);
}
