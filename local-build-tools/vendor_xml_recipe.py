"""Apply authored tree edits to an exact original vendor XML document."""

from __future__ import annotations

import copy
import hashlib
import io
import json
import xml.etree.ElementTree as ET


def parse(data):
    # Keep namespace prefixes used in XSLT XPath expressions.
    for _, (prefix, uri) in ET.iterparse(io.BytesIO(data), events=('start-ns',)):
        if prefix != 'xml':
            ET.register_namespace(prefix, uri)
    return ET.fromstring(data, parser=ET.XMLParser(target=ET.TreeBuilder(insert_comments=True)))


def value(text):
    return text if text and text.strip() else None


def node_value(element, field):
    text = getattr(element, field)
    if field == 'text' and (element.tag == '{http://www.w3.org/1999/XSL/Transform}text' or
                            element.get('{http://www.w3.org/XML/1998/namespace}space') == 'preserve'):
        return text
    return value(text)


def signature(element):
    tag = '#comment' if element.tag is ET.Comment else element.tag
    return [tag, sorted(element.attrib.items()), node_value(element, 'text'), node_value(element, 'tail'),
            [signature(child) for child in element]]


def fingerprint(element):
    return hashlib.sha256(json.dumps(signature(element), ensure_ascii=False, separators=(',', ':')).encode()).hexdigest()


def new_element(spec, original):
    if 'copy' in spec:
        node = original
        for index in spec['copy']:
            node = node[index]
        return copy.deepcopy(node)
    node = ET.Comment(spec.get('text') or '') if spec['tag'] == '#comment' else ET.Element(spec['tag'], spec.get('attributes', {}))
    node.text = spec.get('text')
    node.tail = spec.get('tail')
    node.extend(new_element(child, original) for child in spec.get('children', []))
    return node


def edit(element, recipe, original):
    if not recipe:
        return element
    if 'replace' in recipe:
        return new_element(recipe['replace'], original)
    for key in recipe.get('remove_attributes', []):
        del element.attrib[key]
    for key, prefix, suffix in recipe.get('extend_attributes', []):
        element.set(key, prefix + element.attrib[key] + suffix)
    element.attrib.update(recipe.get('attributes', {}))
    for field in ('text', 'tail'):
        if field in recipe:
            setattr(element, field, recipe[field])
    if 'children' in recipe:
        old = list(element)
        element[:] = [edit(old[child['from']], child.get('edit'), original) if 'from' in child
                      else new_element(child['new'], original) for child in recipe['children']]
    else:
        for index, patch in recipe.get('edits', []):
            element[index] = edit(element[index], patch, original)
    return element


def apply_xml(data, recipe):
    if hashlib.sha256(data).hexdigest() != recipe['source_sha256']:
        raise ValueError(f"Unexpected original XML file: {recipe['path']}")
    original = parse(data)
    result = edit(copy.deepcopy(original), recipe['edit'], original)
    if fingerprint(result) != recipe['target_tree_sha256']:
        raise ValueError(f"XML tree reconstruction failed: {recipe['path']}")
    output = ET.tostring(result, encoding='utf-8', xml_declaration=True)
    if fingerprint(parse(output)) != recipe['target_tree_sha256']:
        raise ValueError(f"Serialized XML differs: {recipe['path']}")
    return output
