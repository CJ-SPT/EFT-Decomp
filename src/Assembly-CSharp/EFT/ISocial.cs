// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT.UI.Chat;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001FE8")]
public interface ISocial : IProfileSession
{
    [Token(Token = "0x17001DF4")]
    SocialNetwork SocialNetwork
    {
        [Token(Token = "0x600CE6E")]
        get;
    }

    [Token(Token = "0x17001DF5")]
    ChatServerState[] ChatServers
    {
        [Token(Token = "0x600CE6F")]
        get;
    }

    [Token(Token = "0x17001DF6")]
    ELinkedPlatform[] LinkedPlatforms
    {
        [Token(Token = "0x600CE70")]
        get;
    }

    [Token(Token = "0x17001DF7")]
    bool ReportAvailable
    {
        [Token(Token = "0x600CE91")]
        get;
    }

    [Token(Token = "0x600CE71")]
    Task<Result<ChatRoomInformation[]>> ChatGetDialogList(int limit, int offset);

    [Token(Token = "0x600CE72")]
    void ChatCreateGroupDialog(string chatName, string[] groupMembers, Callback callback);

    [Token(Token = "0x600CE73")]
    void ChatSendMessage(string id, int type, string text, string replyTo, Callback<string> callback);

    [Token(Token = "0x600CE74")]
    void ChatDeleteMessage(string dialogId, string messageId, Callback<string> callback);

    [Token(Token = "0x600CE75")]
    Task<bool> ChatDeleteAllMessages(string dialogId);

    [Token(Token = "0x600CE76")]
    Task<bool> DeleteDialog(string dialogId);

    [Token(Token = "0x600CE77")]
    void ChatGetDialogMessages(string id, int type, int limit, double time, Callback<ChatMessagesList> callback);

    [Token(Token = "0x600CE78")]
    void PinDialog(string dialogId, Callback callback);

    [Token(Token = "0x600CE79")]
    void UnpinDialog(string dialogId, Callback callback);

    [Token(Token = "0x600CE7A")]
    void AllAttachmentsFromDialog(string dialogId, Callback<ChatMessagesList> callback);

    [Token(Token = "0x600CE7B")]
    void GetDialogInformation(string dialogId, Callback<ChatRoomInformation> callback);

    [Token(Token = "0x600CE7C")]
    Task<bool> RedeemProfileRewards(ChatMessageProfileEvent[] rewards);

    [Token(Token = "0x600CE7D")]
    void MutePlayer(string uid, Callback callback);

    [Token(Token = "0x600CE7E")]
    void UnmutePlayer(string uid, Callback callback);

    [Token(Token = "0x600CE7F")]
    void InviteToDialogue(string dialogId, string[] uid, Callback callback);

    [Token(Token = "0x600CE80")]
    void RemoveFromDialogue(string dialogId, string uid, Callback callback);

    [Token(Token = "0x600CE81")]
    void LeaveChatDialogue(string dialogId, Callback callback);

    [Token(Token = "0x600CE82")]
    void ChatReadDialogues(string[] dialogs, Callback callback);

    [Token(Token = "0x600CE83")]
    void FindAccountByNickname(string nickname, Callback<UpdatableChatMember[]> callback);

    [Token(Token = "0x600CE84")]
    Task<Result<ChatContacts>> GetFriendsList();

    [Token(Token = "0x600CE85")]
    void RemoveFromFriendsList(string id, Callback callback);

    [Token(Token = "0x600CE86")]
    void PinFriend(string friendId, Callback callback);

    [Token(Token = "0x600CE87")]
    void UnpinFriend(string friendId, Callback callback);

    [Token(Token = "0x600CE88")]
    void SendFriendRequest(string id, Callback<FriendsRequestResponse> callback);

    [Token(Token = "0x600CE89")]
    Task<IResult> CancelFriendRequest(string profileId);

    [Token(Token = "0x600CE8A")]
    void AcceptFriendRequest(string profileId, Callback callback);

    [Token(Token = "0x600CE8B")]
    Task<IResult> AcceptAllFriendRequests();

    [Token(Token = "0x600CE8C")]
    void DeclineFriendRequest(string profileId, Callback callback);

    [Token(Token = "0x600CE8D")]
    void TransferChatLeadership(string dialogId, string uid, Callback callback);

    [Token(Token = "0x600CE8E")]
    void GetChatServers(string versionId, Callback<ChatServerState[]> callback);

    [Token(Token = "0x600CE8F")]
    Task<Result<OtherPlayerProfileDescriptor>> GetOtherPlayerProfile(string accountId);

    [Token(Token = "0x600CE90")]
    Task<Result<SteamFriendsResponse>> SyncPlatformFriends(ELinkedPlatform platform);

    [Token(Token = "0x600CE92")]
    bool PlayerAlreadyReported(string accountId, EReportType reportType);

    [Token(Token = "0x600CE93")]
    void ReportNickname(string aId, Callback callback);
}
