import { useEffect, useRef, useState } from 'react';
import type { GridApi } from 'ag-grid-community';
import type { LineGridRow } from './lineGridRows';

export function useLineGridLayout(grid: { current: GridApi<LineGridRow> | null }) {
  const container = useRef<HTMLDivElement>(null);
  const [overflow, setOverflow] = useState(false);
  const [ready, setReady] = useState(false);
  useEffect(() => {
    const element = container.current, api = grid.current;
    if (!element || !api) return;
    let frame = 0;
    const measure = () => {
      if (api.isDestroyed()) return;
      const viewport = element.querySelector<HTMLElement>('.ag-grid-viewport');
      const horizontal = !!viewport && viewport.scrollWidth > viewport.clientWidth + 1;
      setOverflow(horizontal);
      const last = api.getDisplayedRowAtIndex(api.getDisplayedRowCount() - 1);
      const content = last ? (last.rowTop ?? 0) + (last.rowHeight ?? 32) : 0;
      const header = element.querySelector('.ag-header')?.getBoundingClientRect().height ?? 38;
      const height = Math.min(520, Math.ceil(header + content + (horizontal ? 16 : 0) + 2));
      element.style.height = `${height}px`;
    };
    const schedule = () => { cancelAnimationFrame(frame); frame = requestAnimationFrame(measure); };
    const observer = new ResizeObserver(schedule);
    observer.observe(element);
    for (const child of element.querySelectorAll('.ag-header, .ag-grid-scrolling-container')) observer.observe(child);
    const events = ['modelUpdated', 'gridSizeChanged', 'displayedColumnsChanged', 'columnResized'] as const;
    events.forEach(event => api.addEventListener(event, schedule));
    schedule();
    return () => { observer.disconnect(); cancelAnimationFrame(frame); if (!api.isDestroyed()) events.forEach(event => api.removeEventListener(event, schedule)); };
  }, [grid, ready]);
  return { container, overflow, onReady: () => setReady(true) };
}
