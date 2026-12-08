"""Merge frozen reviewed member proofs into the code-only source ledger.

No original binaries are executed or changed. Historical native build evidence
remains untouched; current evidence identities are refreshed, not rewritten.
"""
from collections import defaultdict
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def read(path):
    return json.loads((ROOT / path).read_text(encoding='utf-8-sig'))


def fingerprint(path):
    p = ROOT / path
    return {'path': str(path), 'sha256': hashlib.sha256(p.read_bytes()).hexdigest(), 'sizeBytes': p.stat().st_size}


def verify_flags(abstract=False):
    return {'nativeReviewed': not abstract, 'implemented': not abstract, 'bodyRequired': not abstract,
            'declarationVerified': True, 'managedVerified': True, 'il2cppVerified': False,
            'clientVerified': False, 'originalNativeExecuted': False}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--format-journal', type=Path)
    args = parser.parse_args()
    target = ROOT / 'evidence/member-ledger.json'
    before = target.read_bytes()
    ledger = json.loads(before)
    records = ledger['records']
    player_current = ROOT / 'evidence/player-enums-managed-validation.json'
    if player_current.exists():
        for row in records:
            if row['image'] == 'PlayerEnums.dll':
                row['currentManagedValidation'] = 'evidence/player-enums-managed-validation.json'
    if args.format_journal:
        journal = json.loads(args.format_journal.read_text(encoding='utf-8-sig'))
        if journal['status'] != 'passed' or journal['skipSyntaxTreeValidation']:
            raise ValueError('formatting journal did not pass syntax validation')
        journal_id = fingerprint(args.format_journal)
        if ledger.get('formatRevision', {}).get('journal', {}).get('sha256') != journal_id['sha256']:
            old_hash = hashlib.sha256(before).hexdigest()
            prior = ROOT / 'out/member-ledger/history' / (old_hash + '.json')
            prior.parent.mkdir(parents=True, exist_ok=True)
            if not prior.exists():
                prior.write_bytes(before)
            ledger['formatRevision'] = {'kind': 'current-ledger-proof-identity-refresh-after-format',
                'journal': journal_id, 'previousLedger': fingerprint(prior.relative_to(ROOT)),
                'scope': 'Current proof identities and current Player managed validation links refreshed. Historical native statuses and original member identities are preserved.'}
    current = {(r['image'], r.get('originalMethodToken')): r for r in records if r.get('originalMethodToken')}
    # Exact per-member Main promotions. Existing records/provenance are preserved.
    for proof, native in [('evidence/intvec2-promotion.json', 'evidence/intvec2-native.json'),
                          ('evidence/leaf-accessors-recovery.json', None)]:
        report = read(proof)
        for m in report['methods']:
            token = f"0x{int(m['originalToken'], 16):08X}"
            key = ('Assembly-CSharp.dll', token)
            if key in current:
                continue
            source = 'src/Assembly-CSharp/' + m['sourceFile']
            type_index = m.get('typeDefinitionIndex', 2185 if m['declaringType'] == 'IntVec2' else None)
            if type_index is None:
                raise ValueError('Main type identity missing')
            evidence = [native, proof] if native else [proof]
            r = {'image': key[0], 'declaringType': m['declaringType'], 'declaringTypeDefinitionIndex': type_index,
                 'signature': m['method'], 'methodIndex': m['methodIndex'], 'originalMethodToken': token,
                 'declarationDummyToken': m['dummyToken'], 'originalNativeRva': m['nativeRva'],
                 'status': 'managed-verified', 'implementationKind': 'reviewed-concrete-method',
                 'source': source, 'sourceProject': 'src/Assembly-CSharp/Assembly-CSharp.csproj',
                 'managedBody': m.get('body', m.get('statement')), 'fieldToken': (m.get('field') or {}).get('token'),
                 'coverage': 'partial-method-only', 'wholeDeclaringTypeReimplemented': False,
                 'wholeAssemblyReimplemented': False, 'evidence': evidence,
                 'verification': verify_flags(),
                 'bodyEvidence': {'report': proof, 'originalToken': token}}
            r['verification']['verificationScope'] = 'Actual promoted source statements execute in isolated focused harnesses; enclosing Main project/types are not compiled.'
            if m.get('bytesHex'):
                r['nativeBodySha256'] = hashlib.sha256(bytes.fromhex(m['bytesHex'])).hexdigest()
                r['nativePattern'] = m['pattern']['kind']
            records.append(r)
            current[key] = r
    # Upgrade the complete NewAssembly. The existing TypesDictionary member
    # provenance remains attached, now within the fully reviewed assembly.
    old_new = {r.get('originalMethodToken'): r for r in records if r['image'] == 'NewAssembly.dll' and r.get('originalMethodToken')}
    old_new_types = {r['declaringType']: r for r in records if r['image'] == 'NewAssembly.dll' and not r.get('originalMethodToken')}
    records = [r for r in records if r['image'] not in {'NewAssembly.dll', 'GlobalEvents.dll'}]
    np = read('evidence/data-provider-recovery.json')
    nn = read('evidence/data-provider-native.json')
    gp = read('evidence/global-events-recovery.json')
    gn = read('evidence/global-events-native.json')
    new_methods = {m['originalToken']: m for m in np['reviewedMethods']}
    global_methods = {m['originalToken']: m for m in gp['methods']}
    global_names = {int(t['originalToken'], 16): t['type'] for t in gp['contractComparison']['typeTokenMap']}
    for assembly, native, proof, method_map in [('NewAssembly', nn['assembly']['types'], np, new_methods),
                                               ('GlobalEvents', gn['declarations'], gp, global_methods)]:
        image = assembly + '.dll'
        evidence = ['evidence/data-provider-native.json', 'evidence/data-provider-recovery.json'] if assembly == 'NewAssembly' else ['evidence/global-events-native.json', 'evidence/global-events-recovery.json']
        for t in native:
            name = ((t['namespace'] + '.') if t['namespace'] else '') + t['name']
            if assembly == 'GlobalEvents':
                name = global_names[t['token']]
            compiler = name == '<Module>' or name.startswith(('Microsoft.CodeAnalysis.', 'System.Runtime.CompilerServices.')) or '/<>c__' in name
            if assembly == 'NewAssembly':
                if name == '<Module>':
                    source = None
                elif compiler:
                    source = 'src/NewAssembly/_ExplicitTypes/' + name.replace('.', '/') + '.cs'
                elif name == 'TypesDictionary`1':
                    source = 'src/NewAssembly/TypesDictionary.cs'
                else:
                    source = 'src/NewAssembly/' + name.replace('.', '/') + '.cs'
            else:
                source = None if name == '<Module>' or name.startswith(('Microsoft.CodeAnalysis.', 'System.Runtime.CompilerServices.')) else 'src/GlobalEvents/EFT/GlobalEvents/' + name.split('/')[0].rsplit('.', 1)[-1] + '.cs'
            kind = 'interface' if t['flags'] & 0x20 else ('enum' if any(f['name'] == 'value__' for f in t['fields']) else 'class')
            tr = {'image': image, 'declaringType': name, 'declaringTypeDefinitionIndex': t['typeDefinitionIndex'],
                  'originalTypeToken': f"0x{t['token']:08X}", 'kind': kind, 'status': 'managed-verified',
                  'source': source, 'implementationKind': 'compiler-generated' if compiler else 'reconstructed-source',
                  'compilerContract': f'src/{assembly}/{assembly}.csproj' if compiler else None,
                  'fieldCount': len(t['fields']), 'methodCount': len(t['methods']), 'evidence': evidence,
                  'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': True, 'clientVerified': False}
            if assembly == 'NewAssembly' and name in old_new_types:
                tr['evidence'] = list(dict.fromkeys(old_new_types[name]['evidence'] + evidence))
            records.append(tr)
            for m in t['methods']:
                token = f"0x{m['token']:08X}"
                abstract = bool(m['flags'] & 0x400)
                if assembly == 'NewAssembly' and token in old_new:
                    mr = old_new[token]
                    mr['coverage'] = 'complete-assembly'
                    mr['wholeAssemblyReimplemented'] = True
                    mr['evidence'] = list(dict.fromkeys(mr['evidence'] + evidence))
                    records.append(mr)
                    continue
                finding = method_map.get(token)
                if not abstract and finding is None:
                    raise ValueError('concrete full-assembly member lacks behavior proof')
                rvas = []
                if assembly == 'NewAssembly':
                    if finding:
                        rvas = [x['nativeRVA'] for x in finding['nativeVariants']]
                else:
                    rvas = sorted({b['rva'] for b in finding['nativeBodies']})
                mr = {'image': image, 'declaringType': name, 'declaringTypeDefinitionIndex': t['typeDefinitionIndex'],
                      'signature': finding.get('signature', m['name']) if finding else m['name'],
                      'methodIndex': m['methodIndex'], 'originalMethodToken': token,
                      'originalNativeRvas': rvas, 'status': 'managed-contract-verified' if abstract else 'managed-verified',
                      'implementationKind': 'abstract-interface-declaration' if abstract else ('compiler-generated' if compiler else 'reviewed-concrete-method'),
                      'source': source, 'sourceProject': f'src/{assembly}/{assembly}.csproj',
                      'coverage': 'complete-assembly', 'wholeDeclaringTypeReimplemented': True,
                      'wholeAssemblyReimplemented': True, 'evidence': evidence, 'verification': verify_flags(abstract),
                      'bodyEvidence': {'report': evidence[-1], 'originalToken': token,
                                       'entry': 'Abstract declaration; no body required or claimed.' if abstract else 'methods' if assembly == 'GlobalEvents' else 'reviewedMethods'}}
                if finding:
                    mr['behavior'] = finding['behavior']
                records.append(mr)
    # Original image identity remains distinct from verifiers/dependency DLLs.
    for assembly_record in ledger['assemblies']:
        if assembly_record['image'] == 'PlayerEnums.dll' and player_current.exists():
            assembly_record['currentManagedValidation'] = 'evidence/player-enums-managed-validation.json'
    assemblies = [a for a in ledger['assemblies'] if a['image'] not in {'NewAssembly.dll', 'GlobalEvents.dll'}]
    for assembly, types, methods, fields, authored_types, generated_types, authored_concrete, constructors, closures, abstract, evidence in [
            ('NewAssembly', 8, 31, 13, 5, 2, 24, 2, 0, 5, 'evidence/data-provider-recovery.json'),
            ('GlobalEvents', 15, 60, 22, 10, 4, 44, 4, 3, 9, 'evidence/global-events-recovery.json')]:
        assemblies.append({'image': assembly + '.dll', 'sourceProject': f'src/{assembly}/{assembly}.csproj',
            'status': 'managed-verified', 'originalTypeDefinitions': types, 'originalMethodDefinitions': methods,
            'originalFields': fields, 'authoredTypes': authored_types, 'compilerGeneratedNamedTypes': generated_types,
            'compilerModuleDefinitions': 1, 'authoredConcreteMethods': authored_concrete,
            'compilerGeneratedConstructors': constructors, 'compilerGeneratedClosureMethods': closures,
            'abstractInterfaceMethodDefinitions': abstract, 'concreteMethodDefinitions': methods - abstract,
            'reconstructedTypes': types, 'reconstructedMethods': methods - abstract,
            'verifiedAbstractMethodDeclarations': abstract, 'coveredMethodDeclarations': methods,
            'outstandingOriginalTypeDefinitions': 0, 'outstandingOriginalMethodDefinitions': 0,
            'outstandingOriginalConcreteBodies': 0, 'wholeAssemblyImplementationComplete': True,
            'wholeAssemblyClientVerified': False, 'frameworkDependenciesReimplemented': False, 'evidence': [evidence]})
    method_records = [r for r in records if r.get('originalMethodToken')]
    keys = [(r['image'], int(r['originalMethodToken'], 16)) for r in method_records]
    if len(keys) != len(set(keys)):
        raise ValueError('duplicate reviewed original member')
    main_records = [r for r in method_records if r['image'] == 'Assembly-CSharp.dll']
    if len(main_records) != 7870 or len(method_records) != 8080:
        raise ValueError('batch method counts differ from frozen proofs')
    partial = defaultdict(list)
    for r in main_records:
        partial[r['declaringTypeDefinitionIndex']].append(r)
    partial_types = [{'image': 'Assembly-CSharp.dll', 'declaringType': group[0]['declaringType'],
        'declaringTypeDefinitionIndex': ti, 'source': group[0]['source'], 'reviewedMethodBodies': len(group),
        'wholeTypeReimplemented': False} for ti, group in sorted(partial.items())]
    manifest = read('src/manifest.json')
    c = manifest['counts']
    if (manifest['reviewedProjectCount'], manifest['mixedProjectCount'], manifest['declarationProjectCount']) != (9, 1, 29):
        raise ValueError('parent manifest promotion must precede ledger merge')
    if (c['reviewedAssemblyMethods'], c['reviewedMemberMethods'], c['explicitUnrecoveredMethods'], c['preservedDeclarationMethods']) != (210, 7870, 101628, 5892):
        raise ValueError('source manifest coverage differs')
    types = [r for r in records if not r.get('originalMethodToken')]
    if len(types) != 72:
        raise ValueError('fully reviewed type coverage differs')
    abstract_count = sum(r.get('implementationKind') == 'abstract-interface-declaration' for r in method_records)
    if abstract_count != 88:
        raise ValueError('abstract declaration count differs')
    total = ledger['coverageTotals']
    total.update({'reviewedReimplementedAssemblies': 9, 'coveredOriginalTypeDefinitions': 72,
        'authoredSourceTypeDefinitions': 43, 'compilerGeneratedNamedTypeDefinitions': 20, 'compilerModuleDefinitions': 9,
        'coveredOriginalMethodDefinitions': 8080, 'compilerGeneratedConstructorDefinitions': 20,
        'compilerGeneratedClosureMethodDefinitions': 3, 'coveredOriginalFields': 336,
        'coveredConcreteMethodDefinitions': 7992, 'coveredAbstractMethodDefinitions': 88,
        'authoredAbstractInterfaceMethodDefinitions': 88, 'fullyReviewedAssemblyMethodDefinitions': 210,
        'fullyReviewedAssemblyConcreteMethodDefinitions': 122, 'partiallyReviewedAssemblies': 1,
        'partialTypeDefinitionsWithReviewedMethods': len(partial_types), 'partialReviewedConcreteMethodDefinitions': 7870,
        'remainingGameSourceAssembliesNotFullyReviewed': 30, 'gameSourceAssembliesWithoutReviewedMembers': 29,
        'allMetadataImagesNotFullyReviewedAsSource': 148, 'allMetadataImagesWithoutReviewedSourceMembers': 147,
        'reviewedConcreteMethodsInMixedAssemblies': 7870, 'partialMainMethodDefinitions': 7870,
        'fullyReviewedMixedTypeDefinitions': 0, 'fullyReviewedMixedTypeFields': 0,
        'allFullyReviewedOriginalTypeDefinitions': 72, 'authoredConcreteMethodsInFullyReviewedAssemblies': 99,
        'remainingExplicitUnrecoveredSourceMethods': 101628, 'preservedUnreviewedSourceDeclarations': 5892})
    # Main promotions include compiler lambdas as well as ordinary accessors;
    # don't call all of them authored business methods.
    total.pop('authoredBusinessMethodDefinitions', None)
    ledger['schemaVersion'] = 7
    ledger['coverageScope'] = f'Game code source only: 39 selected game/support assembly projects and 118 external DLL dependencies. Nine assemblies are fully reviewed. Assembly-CSharp has 7870 reviewed bodies across {len(partial_types)} partial types; no whole Main type or assembly completion is claimed. External dependency implementations are referenced, not reconstructed.'
    ledger['records'] = records
    ledger['assemblies'] = assemblies
    ledger['partialTypeCoverage'] = partial_types
    ledger['partialAssemblies'] = [{'image': 'Assembly-CSharp.dll', 'sourceProject': 'src/Assembly-CSharp/Assembly-CSharp.csproj',
        'role': 'mixed', 'status': 'partially-managed-verified', 'originalTypeDefinitions': 17192,
        'originalMethodDefinitions': 104006, 'reviewedConcreteMethodBodies': 7870,
        'affectedPartialTypes': len(partial_types), 'fullyRecoveredTypes': 0,
        'remainingExplicitUnrecoveredBodies': 91190, 'preservedDeclarationMethods': 4946,
        'wholeAssemblyImplementationComplete': False, 'wholeAssemblyClientVerified': False,
        'evidence': ['evidence/main-simple-methods-promotion.json', 'evidence/inventory-methods-promotion.json',
                     'evidence/intvec2-promotion.json', 'evidence/leaf-accessors-recovery.json']}]
    ledger['reviewedTypesInMixedAssemblies'] = []
    evidence_paths = [item['path'] for item in ledger['sourceCoverageInputs']]
    evidence_paths += ['evidence/data-provider-native.json', 'evidence/data-provider-recovery.json', 'evidence/data-provider-validation.json',
        'evidence/global-events-native.json', 'evidence/global-events-recovery.json', 'evidence/intvec2-native.json',
        'evidence/intvec2-promotion.json', 'evidence/leaf-accessors-recovery.json']
    if player_current.exists():
        evidence_paths.append('evidence/player-enums-managed-validation.json')
    if args.format_journal:
        evidence_paths.append(str(args.format_journal))
    ledger['sourceCoverageInputs'] = [fingerprint(path) for path in dict.fromkeys(evidence_paths)]
    ledger['updateTool'] = fingerprint('tools/update_recovery_ledger.py')
    ledger['batchProofs'] = {'mainReviewedBodies': 7870, 'mainOriginalMethods': 104006,
        'mainRemainingUnknownBodies': 91190, 'mainPreservedDeclarations': 4946,
        'sourceMethodPartition': {'reviewed': 8080, 'explicitUnknown': 101628, 'preservedUnreviewedDeclarations': 5892, 'total': 115600},
        'allCountsDerivedFromOriginalIdentities': True, 'externalDllImplementationsClaimed': 0}
    encoded = (json.dumps(ledger, indent=2) + '\n').encode('utf-8')
    if encoded != before:
        old_hash = hashlib.sha256(before).hexdigest()
        history = ROOT / 'out/member-ledger/history'
        history.mkdir(parents=True, exist_ok=True)
        snapshot = history / (old_hash + '.json')
        if not snapshot.exists():
            snapshot.write_bytes(before)
        target.write_bytes(encoded)
    print(json.dumps({'status': 'updated', 'assembliesFullyReviewed': 9, 'mixedAssemblies': 1,
        'fullyReviewedTypes': 72, 'partialMainTypes': len(partial_types), 'coveredMethodDeclarations': 8080,
        'concreteBodies': 7992, 'abstractDeclarations': 88, 'ledgerRecords': len(records),
        'explicitUnrecoveredSourceMethods': 101628, 'preservedUnreviewedSourceDeclarations': 5892}))


if __name__ == '__main__':
    main()
