// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F74")]
public interface IBrowserLogic
{
    [Token(Token = "0x17003C9F")]
    bool DeferNavigation
    {
        [Token(Token = "0x6018321")]
        get;
    }

    [Token(Token = "0x17003CA0")]
    bool CanBeClosedManually
    {
        [Token(Token = "0x6018322")]
        get;
    }

    [Token(Token = "0x6018323")]
    void Initialize(BrowserWindow window);

    [Token(Token = "0x6018324")]
    void OnShow();

    [Token(Token = "0x6018325")]
    void OnClose();

    [Token(Token = "0x6018326")]
    void OnWebViewReady(WebViewWrapper webView);

    [Token(Token = "0x6018327")]
    void OnPageLoadFinished(bool succeeded);

    [Token(Token = "0x6018328")]
    void HandleMessage(JObject obj, EBrowserEventType type);
}
