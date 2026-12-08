"""Publish and check original RenderStack render-order bodies without executing the client."""
import json
from pathlib import Path
import re
from recover_renderstack_volumes import member_body, normalized
ROOT = Path(__file__).resolve().parents[1]
BODIES = {6353: 'return _points;',
 6354: '_cameraEvent = cameraEvent;\n_points = points.ToArray();',
 6355: '',
 6356: '',
 6359: 'Order = order;\n'
       '_camera = camera;\n'
       '_cameraEvent = data.CameraEvent;\n'
       'int weight = 0;\n'
       'foreach (InjectionPoint point in data.Points)\n'
       '{\n'
       '    _pointWeights[point] = weight++;\n'
       '}',
 6360: 'var state = new _003C_003Ec__DisplayClass9_0 { point = point, buffer = buffer };\n'
       '_containers.FirstOrDefault(state._003CAddCommandBuffer_003Eb__0);\n'
       'RemoveBuffers();\n'
       '_containers.Add(new Container(state.point, state.buffer, _pointWeights[state.point]));\n'
       '_containers.Sort();\n'
       'AddBuffers();',
 6361: 'var state = new _003C_003Ec__DisplayClass10_0 { point = point, buffer = buffer };\n'
       'Container container = _containers.FirstOrDefault(state._003CRemoveCommandBuffer_003Eb__0);\n'
       'if (container != null)\n'
       '{\n'
       '    _containers.Remove(container);\n'
       '    _camera.RemoveCommandBuffer(_cameraEvent, state.buffer);\n'
       '}',
 6362: 'RemoveBuffers();\n_pointWeights.Clear();\n_containers.Clear();',
 6363: 'return _pointWeights[point];',
 6364: 'if (_camera == null)\n'
       '{\n'
       '    return;\n'
       '}\n'
       'foreach (Container container in _containers)\n'
       '{\n'
       '    _camera.RemoveCommandBuffer(_cameraEvent, container.Buffer);\n'
       '}',
 6365: 'if (_camera == null)\n'
       '{\n'
       '    return;\n'
       '}\n'
       'foreach (Container container in _containers)\n'
       '{\n'
       '    _camera.AddCommandBuffer(_cameraEvent, container.Buffer);\n'
       '}',
 6368: 'Point__BackingField = point;\nBuffer__BackingField = buffer;\n_order = order;',
 6369: 'return other == null ? 1 : _order.CompareTo(other._order);',
 6370: '',
 6371: 'return container.Point == point && container.Buffer == buffer;',
 6372: '',
 6373: 'return container.Point == point && container.Buffer == buffer;',
 6374: 'int order = 0;\n'
       'foreach (InjectionEventData data in orderProfile.Collections)\n'
       '{\n'
       '    var collection = new OrderedBufferCollection(camera, data, unchecked(order * 100));\n'
       '    order++;\n'
       '    foreach (InjectionPoint point in data.Points)\n'
       '    {\n'
       '        _map[point] = collection;\n'
       '    }\n'
       '}',
 6375: 'foreach (KeyValuePair<InjectionPoint, OrderedBufferCollection> pair in _map)\n{\n    pair.Value.Clear();\n}\n_map.Clear();',
 6376: '_map[point].AddCommandBuffer(point, buffer);',
 6377: 'if (_map.TryGetValue(point, out OrderedBufferCollection collection))\n{\n    collection.RemoveCommandBuffer(point, buffer);\n}',
 6378: 'if (point == null)\n'
       '{\n'
       '    return int.MaxValue;\n'
       '}\n'
       'OrderedBufferCollection collection = _map[point];\n'
       'int weight = collection.GetWeight(point);\n'
       'return unchecked(collection.Order + weight);',
 6379: 'return _collections;',
 6380: 'T profile = CreateInstance<T>();\nprofile._collections = collections.ToArray();\nreturn profile;',
 6381: '',
 6596: '_camera = camera;',
 6597: 'if (_camera != null)\n{\n    _camera.RemoveCommandBuffer(cameraEvent, buffer);\n}',
 6598: 'if (_camera != null)\n{\n    _camera.AddCommandBuffer(cameraEvent, buffer);\n}'}
SOURCES = {
 **{rid: 'InjectionEventData.cs' for rid in [0x18D1,0x18D2,0x18D3]},
 0x18D4: 'InjectionPoint.cs',
 **{rid: 'OrderedBufferCollection.cs' for rid in range(0x18D7,0x18E6)},
 **{rid: 'RenderOrderManager.cs' for rid in range(0x18E6,0x18EB)},
 **{rid: 'RenderOrderProfile.cs' for rid in range(0x18EB,0x18EE)},
 **{rid: 'UnityCameraHandle.cs' for rid in range(0x19C4,0x19C7)},
}
INITIALIZERS = {
 'OrderedBufferCollection.cs': {
  'private readonly Dictionary<InjectionPoint, int> _pointWeights;': 'private readonly Dictionary<InjectionPoint, int> _pointWeights = new();',
  'private readonly List<Container> _containers;': 'private readonly List<Container> _containers = new();',
 },
 'RenderOrderManager.cs': {
  'private readonly Dictionary<InjectionPoint, OrderedBufferCollection> _map;': 'private readonly Dictionary<InjectionPoint, OrderedBufferCollection> _map = new();',
 },
}
def path(rid): return ROOT / 'src/RenderStack/RenderStackStructure/Core' / SOURCES[rid]
def main():
 native = json.loads((ROOT/'evidence/renderstack-render-order-native.json').read_text())
 for file in sorted(set(SOURCES.values())):
  p=ROOT/'src/RenderStack/RenderStackStructure/Core'/file
  text=p.read_text()
  for rid in sorted(r for r,f in SOURCES.items() if f==file and r in BODIES):
   m=next(m for m in native['methods'] if m['token']&0xffffff==rid)
   attr,start,end=member_body(text,m['token'])
   current=text[start+1:end-1]
   if 'UNRECOVERED IL2CPP BODY' not in current:
    lines=[line for line in current.splitlines() if not line.strip().startswith('//')]
    if normalized('\n'.join(lines))!=normalized(BODIES[rid]): raise ValueError('unexpected existing body '+hex(rid))
   rva=m['nativeRva'] or next(row['nativeRVA'] for row in native['genericRegistrations'] if row['methodDefinitionIndex']==m['methodIndex'])
   lines=['// Reimplemented token='+m['originalToken']+' nativeRVA='+rva+'.','// Evidence: evidence/renderstack-render-order-native.json.']+BODIES[rid].splitlines()
   replacement='{\n'+''.join('        '+line+'\n' if line else '\n' for line in lines)+'    }'
   text=text[:start]+replacement+text[end:]
  for old,new in INITIALIZERS.get(file,{}).items():
   if old in text: text=text.replace(old,new)
   elif new not in text: raise ValueError('source initializer missing '+old)
  if file in {'InjectionEventData.cs','OrderedBufferCollection.cs','RenderOrderProfile.cs'} and 'using System.Linq;' not in text:
   text=text.replace('using System;','using System;\nusing System.Linq;')
  text=text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.','// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.')
  text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.','// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.')
  text=text.replace('// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.','// Evidence: evidence/renderstack-render-order-recovery.json.')
  preamble, separator, remainder = text.partition('using ')
  preamble=preamble.replace('// Evidence: evidence/renderstack-leaf-accessors-recovery.json.', '// Evidence: evidence/renderstack-render-order-recovery.json; existing leaves retain their separate evidence.', 1)
  text=preamble+separator+remainder
  p.write_text(text,encoding='utf-8',newline='\n')
 print(json.dumps({'publishedBodies':len(BODIES),'sourceFiles':len(set(SOURCES.values()))}))
if __name__=='__main__': main()
