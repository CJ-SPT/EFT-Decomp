// REVIEWED GAME SOURCE. Target identifier pooling recovered from native code.
// Evidence: evidence/renderstack-utility-next-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002C5")]
public class TargetPool
{
    [Token(Token = "0x4001276")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<int> m_Pool;

    [Token(Token = "0x4001277")]
    [FieldOffset(Offset = "0x18")]
    private int m_Current;

    [Token(Token = "0x60012AB")]
    [Address(RVA = "0x4B79C80", Offset = "0x4B78680", VA = "0x184B79C80")]
    internal TargetPool()
    {
        // Reimplemented token=0x060012AB nativeRVA=0x4B79C80.
        // Evidence: evidence/renderstack-utility-next-native.json.
        m_Pool = new List<int>();
        Get(m_Current);
        m_Current = unchecked(m_Current + 1);
    }

    [Token(Token = "0x60012AC")]
    [Address(RVA = "0x4B79D50", Offset = "0x4B78750", VA = "0x184B79D50")]
    internal int Get()
    {
        // Reimplemented token=0x060012AC nativeRVA=0x4B79D50.
        // Evidence: evidence/renderstack-utility-next-native.json.
        int result = Get(m_Current);
        m_Current = unchecked(m_Current + 1);
        return result;
    }

    [Token(Token = "0x60012AD")]
    [Address(RVA = "0x4B79D70", Offset = "0x4B78770", VA = "0x184B79D70")]
    private int Get(int i)
    {
        // Reimplemented token=0x060012AD nativeRVA=0x4B79D70.
        // Evidence: evidence/renderstack-utility-next-native.json.
        while (m_Pool.Count <= i)
        {
            m_Pool.Add(Shader.PropertyToID("_TargetPool" + i));
        }
        return m_Pool[i];
    }

    [Token(Token = "0x60012AE")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910")]
    internal void Reset()
    {
        // Reimplemented token=0x060012AE nativeRVA=0x121E910.
        // Evidence: evidence/renderstack-utility-next-native.json.
        m_Current = 0;
    }
}
