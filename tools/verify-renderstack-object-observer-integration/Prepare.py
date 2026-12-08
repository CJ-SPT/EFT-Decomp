"""Derive only external fixtures; original game sources are linked unchanged."""
import importlib.util
from pathlib import Path

HERE=Path(__file__).resolve().parent
COORDINATION=HERE.parent/'verify-renderstack-coordination'


def prepare():
    spec=importlib.util.spec_from_file_location('coordination_external_fixtures',COORDINATION/'Prepare.py')
    module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
    module.HERE=HERE;module.prepare()
    changes={'DerivedFixtures.cs':('public class Object','public partial class Object'),
        'DerivedCameraFixtures.cs':('public class Component : Object','public partial class Component : Object')}
    for name,(before,after)in changes.items():
        path=HERE/name;text=path.read_text()
        if text.count(before)!=1:raise ValueError('External partial extension point changed')
        path.write_text(text.replace(before,after).rstrip()+'\n',encoding='utf-8',newline='\n')
    text=(COORDINATION/'CoordinationFixtures.cs').read_text()
    marker='namespace RenderStackStructure.Core\n{\n    // Exact nongeneric host interface boundary used only by unchanged FeatureSet flushing.'
    if text.count(marker)!=1:raise ValueError('Duplicate fixture host removal point changed')
    text=text[:text.index(marker)]
    (HERE/'DerivedCoordinationFixtures.cs').write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')


if __name__=='__main__':prepare()
