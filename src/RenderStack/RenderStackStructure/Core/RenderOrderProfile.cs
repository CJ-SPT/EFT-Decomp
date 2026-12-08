// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.
// Evidence: evidence/renderstack-render-order-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B9")]
[CreateAssetMenu(menuName = "RenderStack/Data/OrderProfile")]
public class RenderOrderProfile : ScriptableObject
{
    [Token(Token = "0x40018AE")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private InjectionEventData[] _collections;

    [Token(Token = "0x17000926")]
    public IEnumerable<InjectionEventData> Collections
    {
        [Token(Token = "0x60018EB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060018EB nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-render-order-native.json.
            return _collections;
        }
    }

    [Token(Token = "0x60018EC")]
    public static T Create<T>(IEnumerable<InjectionEventData> collections)
        where T : RenderOrderProfile
    {
        // Reimplemented token=0x060018EC nativeRVA=0x2C75460.
        // Evidence: evidence/renderstack-render-order-native.json.
        T profile = CreateInstance<T>();
        profile._collections = collections.ToArray();
        return profile;
    }

    [Token(Token = "0x60018ED")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public RenderOrderProfile()
    {
        // Reimplemented token=0x060018ED nativeRVA=0x9624C0.
        // Evidence: evidence/renderstack-render-order-native.json.
    }
}
