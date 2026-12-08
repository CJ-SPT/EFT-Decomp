// NATIVE-BACKED GAME SOURCE. Generic profile factories and quality serialization; abstract contracts retained.
// Evidence: evidence/renderstack-profile-factories-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Data;

[Serializable]
[Token(Token = "0x20003A3")]
public class QualitySettings<TData, TQuality> : ISerializationCallbackReceiver
    where TData : class, new()
    where TQuality : struct, Enum
{
    [Serializable]
    [Token(Token = "0x20003A4")]
    private class Container
    {
        [Token(Token = "0x4001882")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private TQuality _quality;

        [Token(Token = "0x4001883")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private TData _data;

        [Token(Token = "0x17000912")]
        public TData Data
        {
            [Token(Token = "0x600188A")]
            get
            {
                // Reimplemented token=0x0600188A; native variants in evidence/renderstack-profile-factories-native.json.
                // Evidence: evidence/renderstack-profile-factories-recovery.json.
                return _data;
            }
        }

        [Token(Token = "0x600188B")]
        public Container(TQuality quality)
        {
            // Reimplemented token=0x0600188B; native variants in evidence/renderstack-profile-factories-native.json.
            // Evidence: evidence/renderstack-profile-factories-recovery.json.
            _quality = quality;
        }

        [Token(Token = "0x600188C")]
        public bool Matches(TQuality quality)
        {
            // Reimplemented token=0x0600188C; native variants in evidence/renderstack-profile-factories-native.json.
            // Evidence: evidence/renderstack-profile-factories-recovery.json.
            return _quality.CompareTo(quality) == 0;
        }
    }

    [Token(Token = "0x4001880")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TQuality _default;

    [Token(Token = "0x4001881")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Container[] _containers;

    [Token(Token = "0x17000911")]
    public TQuality Default
    {
        [Token(Token = "0x6001884")]
        get
        {
            // Reimplemented token=0x06001884; native variants in evidence/renderstack-profile-factories-native.json.
            // Evidence: evidence/renderstack-profile-factories-recovery.json.
            return _default;
        }
    }

    [Token(Token = "0x6001885")]
    public TData Get()
    {
        // Reimplemented token=0x06001885; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
        return Get(_default);
    }

    [Token(Token = "0x6001886")]
    public TData Get(TQuality key)
    {
        // Reimplemented token=0x06001886; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
        foreach (Container container in _containers)
        {
            if (container.Matches(key))
            {
                return container.Data;
            }
        }
        return null;
    }

    [Token(Token = "0x6001887")]
    public void OnBeforeSerialize()
    {
        // Reimplemented token=0x06001887; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
        Array values = Enum.GetValues(typeof(TQuality));
        if (_containers == null || _containers.Length != values.Length)
        {
            _containers = new Container[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _containers[i] = new Container((TQuality)values.GetValue(i));
            }
        }
    }

    [Token(Token = "0x6001888")]
    public void OnAfterDeserialize()
    {
        // Reimplemented token=0x06001888; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
    }

    [Token(Token = "0x6001889")]
    public QualitySettings()
    {
        // Reimplemented token=0x06001889; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
    }
}
