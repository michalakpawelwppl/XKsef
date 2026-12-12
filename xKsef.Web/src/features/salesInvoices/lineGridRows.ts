import type { Line } from './types';

export type LineGridRow = { kind: 'line'; id: string; line: Line; ordinal: number } | { kind: 'details'; id: string; line: Line; ordinal: number };
export const lineDetailId = (id: string) => `sales-line-details-${id}`;
export function lineGridRows(lines: Line[], expanded: ReadonlySet<string>): LineGridRow[] {
  return lines.flatMap((line, index): LineGridRow[] => {
    const row: LineGridRow = { kind: 'line', id: line.id, line, ordinal: index + 1 };
    return expanded.has(line.id) ? [row, { kind: 'details', id: lineDetailId(line.id), line, ordinal: index + 1 }] : [row];
  });
}
