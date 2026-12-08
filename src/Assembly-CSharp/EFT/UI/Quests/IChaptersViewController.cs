// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Diz.Binding;
using EFT.Dialogs;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DD2")]
public interface IChaptersViewController
{
    [Token(Token = "0x4013F44")]
    const double READ_ALL_DELAY_SEC = 4.0;

    [Token(Token = "0x17003B6B")]
    IBindableEvent<QuestChapter> OnChapterSelected
    {
        [Token(Token = "0x60177C1")]
        get;
    }

    [Token(Token = "0x17003B6C")]
    QuestChapter SelectedChapter
    {
        [Token(Token = "0x60177C2")]
        get;
    }

    [Token(Token = "0x17003B6D")]
    QuestController QuestController
    {
        [Token(Token = "0x60177C3")]
        get;
    }

    [Token(Token = "0x17003B6E")]
    ItemController ItemController
    {
        [Token(Token = "0x60177C4")]
        get;
    }

    [Token(Token = "0x17003B6F")]
    Profile Profile
    {
        [Token(Token = "0x60177C5")]
        get;
    }

    [Token(Token = "0x17003B70")]
    IImageLoader ImageLoader
    {
        [Token(Token = "0x60177C6")]
        get;
    }

    [Token(Token = "0x17003B71")]
    bool ShowUnread
    {
        [Token(Token = "0x60177C7")]
        get;
    }

    [Token(Token = "0x17003B72")]
    ItemContext SourceContext
    {
        [Token(Token = "0x60177C8")]
        get;
    }

    [Token(Token = "0x17003B73")]
    InventoryScreen.InventoryScreenController ScreenController
    {
        [Token(Token = "0x60177C9")]
        get;
    }

    [Token(Token = "0x60177CA")]
    void DialogStartHandler(DialogStartData dialogStartData);

    [Token(Token = "0x60177CB")]
    bool IsConditionRead(Condition condition);

    [Token(Token = "0x60177CC")]
    bool IsQuestNoteRead(QuestNote note);

    [Token(Token = "0x60177CD")]
    bool IsLinkedItemRead(QuestNoteLinkItemBase linkedItem);

    [Token(Token = "0x60177CE")]
    void SelectChapter(QuestChapter chapter);

    [Token(Token = "0x60177CF")]
    void ReadChapterConditions(QuestChapter chapter, ReadChapterConditionsOperation.EChapterConditionType type);

    [Token(Token = "0x60177D0")]
    void ReadQuestNote(QuestNote note);

    [Token(Token = "0x60177D1")]
    void ReadQuestNoteLink(QuestNoteLinkItemBase link);
}
