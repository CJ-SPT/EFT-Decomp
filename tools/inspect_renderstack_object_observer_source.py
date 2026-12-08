"""Reviewed native-backed object/observer source bodies; no native execution."""
from pathlib import Path
import re
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
PROOF='evidence/renderstack-object-observer-recovery.json'
NATIVE='evidence/renderstack-object-observer-native.json'
SOURCES={name:'RenderStackStructure/Core/'+name+'.cs'for name in ['RenderStackObject','IRenderStackObjectHost','VolumeValueObserver','ResolutionSettings']}
BODIES={
0x18B5:('IRenderStackObjectHost','''foreach (T item in UnityEngine.Object.FindObjectsByType<T>())
{
    Register(item);
}'''),
0x1968:('RenderStackObject','return enabled && gameObject.activeInHierarchy;'),
0x196A:('RenderStackObject','return true;'),
0x196B:('RenderStackObject',''),
0x196C:('RenderStackObject','return RenderStackInstance.GetFeature<THost>();'),
0x196D:('RenderStackObject','Host?.Changed((TSelf)this);'),
0x196E:('RenderStackObject','Host?.Register((TSelf)this);'),
0x196F:('RenderStackObject','Host?.Unregister((TSelf)this);'),
0x1970:('RenderStackObject',''),
0x19BF:('ResolutionSettings','return Width__BackingField;'),
0x19C0:('ResolutionSettings','return Heights__BackingField;'),
0x19C1:('ResolutionSettings','return Mode__BackingField;'),
0x19C2:('ResolutionSettings','return RefreshRate__BackingField;'),
0x19C3:('ResolutionSettings','''RefreshRate__BackingField = refreshRate;
Width__BackingField = width;
Heights__BackingField = heights;
Mode__BackingField = mode;'''),
0x19D9:('VolumeValueObserver','return _value;'),
0x19DC:('VolumeValueObserver','''if (getValue == null)
{
    throw new ArgumentNullException("getValue");
}
_getValue = getValue;
Refresh();
RenderStackInstance.Changed += Refresh;'''),
0x19DD:('VolumeValueObserver','''RenderStackInstance.Changed -= Refresh;
if (_stack != null)
{
    _stack.CamerasChanged -= Refresh;
}
_stack = null;
if (_value != null)
{
    _value.CurrentChanged -= _valueChanged;
}
_value = null;
_valueChanged = null;
m_CurrentChanged = null;'''),
0x19DE:('VolumeValueObserver','''var state = new _003C_003Ec__DisplayClass11_0 { _003C_003E4__this = this };
RenderStack stack = RenderStackInstance.Instance;
state.value = stack == null ? null : _getValue(stack);
if (!ReferenceEquals(_stack, stack))
{
    if (_stack != null)
    {
        _stack.CamerasChanged -= Refresh;
    }
    _stack = stack;
    if (_stack != null)
    {
        _stack.CamerasChanged += Refresh;
    }
}
if (!ReferenceEquals(_value, state.value))
{
    if (_value != null)
    {
        _value.CurrentChanged -= _valueChanged;
    }
    _value = state.value;
    _valueChanged = null;
    if (_value != null)
    {
        _valueChanged = state._003CRefresh_003Eb__0;
        _value.CurrentChanged += _valueChanged;
        OnCurrentChanged(state.value);
    }
}'''),
0x19DF:('VolumeValueObserver','''if (ReferenceEquals(_value, value))
{
    if (ReferenceEquals(_stack, RenderStackInstance.Instance))
    {
        m_CurrentChanged?.Invoke(value.Current);
    }
    else
    {
        Refresh();
    }
}'''),
0x19E0:('VolumeValueObserver',''),
0x19E1:('VolumeValueObserver','_003C_003E4__this.OnCurrentChanged(value);'),
}
for token,operation in [(0x19DA,'Combine'),(0x19DB,'Remove')]:
    BODIES[token]=('VolumeValueObserver','''Action<T> current = m_CurrentChanged;
Action<T> snapshot;
do
{
    snapshot = current;
    Action<T> updated = (Action<T>)Delegate.OPERATION(snapshot, value);
    current = Interlocked.CompareExchange(ref m_CurrentChanged, updated, snapshot);
} while (!ReferenceEquals(current, snapshot));'''.replace('OPERATION',operation))

def install():
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
    for token,(name,body)in BODIES.items():
        text=texts[name];_,start,end=member_body(text,0x06000000|token)
        text=text[:start]+'{\n// Reimplemented token='+f'0x{0x06000000|token:08X}'+'; native variants in '+NATIVE+'.\n// Evidence: '+PROOF+'.\n'+body+'\n}'+text[end:];texts[name]=text
    for name,text in texts.items():
        if name=='VolumeValueObserver':text=text.replace('using System.Runtime.CompilerServices;','using System.Runtime.CompilerServices;\nusing System.Threading;')
        text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.','// REIMPLEMENTED GAME SOURCE. Original object/observer declarations and native-backed managed bodies.\n// Evidence: '+PROOF+'.')
        (ROOT/'src/RenderStack'/SOURCES[name]).write_text(text,encoding='utf-8',newline='\n')

if __name__=='__main__':install()
