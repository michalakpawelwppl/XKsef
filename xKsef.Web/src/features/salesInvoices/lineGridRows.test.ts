import { describe, expect, it } from 'vitest';
import { emptyLine } from './formState';
import { lineGridRows, lineDetailId } from './lineGridRows';

describe('line grid presentation rows', () => {
  it('inserts full-width rows directly after independently expanded lines without changing business data', () => {
    const lines = [emptyLine(), emptyLine(), emptyLine()];
    const before = structuredClone(lines);
    const rows = lineGridRows(lines, new Set([lines[0].id, lines[2].id]));
    expect(rows.map(r => [r.kind, r.line.id])).toEqual([
      ['line', lines[0].id], ['details', lines[0].id], ['line', lines[1].id], ['line', lines[2].id], ['details', lines[2].id],
    ]);
    expect(rows.filter(r => r.kind === 'line').map(r => r.ordinal)).toEqual([1, 2, 3]);
    expect(lines).toEqual(before);
    expect(rows.filter(r => r.kind === 'line').map(r => r.line)).toEqual(lines);
    expect(new Set(rows.map(r => r.id)).size).toBe(rows.length);
  });

  it('keeps expansion and panel identity with the line ID after reordering', () => {
    const lines = [emptyLine(), emptyLine()];
    const expanded = new Set([lines[0].id, lines[1].id]);
    const original = lineGridRows(lines, expanded);
    const reordered = lineGridRows([...lines].reverse(), expanded);
    expect(reordered.map(r => r.id)).toEqual([lines[1].id, lineDetailId(lines[1].id), lines[0].id, lineDetailId(lines[0].id)]);
    for (const row of reordered) expect(original.find(r => r.id === row.id)?.line).toBe(row.line);
    expect(reordered.map(r => r.ordinal)).toEqual([1, 1, 2, 2]);
  });

  it('omits deleted panels and leaves added and duplicated lines collapsed', () => {
    const original = emptyLine(), added = emptyLine(), duplicate = { ...original, id: crypto.randomUUID() };
    const expanded = new Set([original.id]);
    expect(lineGridRows([original, duplicate, added], expanded).filter(r => r.kind === 'details').map(r => r.line.id)).toEqual([original.id]);
    expect(lineGridRows([duplicate, added], expanded).map(r => r.kind)).toEqual(['line', 'line']);
  });

  it('can expand every line while numbering only business lines', () => {
    const lines = Array.from({ length: 10000 }, emptyLine);
    const rows = lineGridRows(lines, new Set(lines.map(l => l.id)));
    expect(rows).toHaveLength(20000);
    expect(rows.at(-2)).toMatchObject({ kind: 'line', ordinal: 10000, id: lines.at(-1)!.id });
    expect(lines).toHaveLength(10000);
  });
});
