// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004294")]
public interface IConditionalNotificationManager<in TConditional>
    where TConditional : Conditional<TConditional>
{
    [Token(Token = "0x17003F1D")]
    IImageLoader ImageLoader
    {
        [Token(Token = "0x6019457")]
        get;
    }

    [Token(Token = "0x6019458")]
    void NotifyConditionalStatusChanged(TConditional quest);

    [Token(Token = "0x6019459")]
    void NotifyConditionChanged(TConditional quest);

    [Token(Token = "0x601945A")]
    void NotifyReward(TConditional quest, EQuestStatus status);
}
