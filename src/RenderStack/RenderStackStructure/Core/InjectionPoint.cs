// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.
// Evidence: evidence/renderstack-render-order-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B3")]
[CreateAssetMenu(menuName = "RenderStack/Data/InjectionPoint")]
public class InjectionPoint : ScriptableObject
{
    [Token(Token = "0x60018D4")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public InjectionPoint()
    {
        // Reimplemented token=0x060018D4 nativeRVA=0x9624C0.
        // Evidence: evidence/renderstack-render-order-native.json.
    }
}
