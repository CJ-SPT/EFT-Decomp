// ORIGINAL GAME INTERFACE. Native-backed default size callback; abstract effect APIs retain their contracts.
// Evidence: evidence/renderstack-image-effects-recovery.json.
// Original Token/Address attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003AE")]
public interface IImageEffect
{
    [Token(Token = "0x17000918")]
    bool IsEnabled
    {
        [Token(Token = "0x60018B6")]
        get;
        [Token(Token = "0x60018B7")]
        set;
    }

    [Token(Token = "0x60018B8")]
    RenderResult Render(ImageEffectContext context);

    [Token(Token = "0x60018B9")]
    void Dispose();

    [Token(Token = "0x60018BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    void NotifySizeChanged(Vector2Int newSize)
    {
        // Reimplemented token=0x060018BA; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
    }
}
