import { useId, useState } from 'react';
import type { RefObject } from 'react';
import type { ContractorDto } from '../contractors/ContractorApiContracts';
import { contractorCaption } from './buyer';

export function BuyerLookup({ contractors, onSelect, inputRef }: { contractors: readonly ContractorDto[]; onSelect: (c: ContractorDto) => void; inputRef: RefObject<HTMLInputElement | null> }) {
  const [text, setText] = useState(''), [open, setOpen] = useState(false), [active, setActive] = useState(0);
  const listId = useId();
  const matches = text ? contractors.filter(c => c.isActive && [c.fullName, c.shortName, c.nip].filter(Boolean).join(' ').toLocaleLowerCase().includes(text.toLocaleLowerCase())) : [];
  const expanded = open && !!text;
  function choose(c: ContractorDto) { onSelect(c); setOpen(false); }
  return <div className="sales-buyer-lookup"><label>Wyszukaj kontrahenta<input ref={inputRef} role="combobox" aria-autocomplete="list" aria-expanded={expanded} aria-controls={listId} aria-activedescendant={expanded && matches[active] ? `${listId}-${matches[active].id}` : undefined}
    value={text} placeholder="NIP lub nazwa" onChange={e => { setText(e.target.value); setActive(0); setOpen(true); }} onFocus={() => setOpen(true)} onBlur={() => setOpen(false)}
    onKeyDown={e => {
      if (e.key === 'Escape') { e.preventDefault(); setOpen(false); }
      if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
        e.preventDefault(); setOpen(true);
        const next = !expanded ? (e.key === 'ArrowDown' ? 0 : matches.length - 1) : Math.max(0, Math.min(matches.length - 1, active + (e.key === 'ArrowDown' ? 1 : -1)));
        setActive(next); document.getElementById(`${listId}-${matches[next]?.id}`)?.scrollIntoView({ block: 'nearest' });
      }
      if (e.key === 'Enter' && expanded && matches[active]) { e.preventDefault(); choose(matches[active]); }
    }} /></label>
    {expanded && <ul id={listId} role="listbox" aria-label="Kontrahenci" className="sales-buyer-results">
      {matches.map((c, i) => <li id={`${listId}-${c.id}`} key={c.id} role="option" aria-selected={i === active} onPointerDown={e => e.preventDefault()} onClick={() => choose(c)}>{contractorCaption(c)}</li>)}
      {!matches.length && <li role="presentation">Brak pasujących kontrahentów</li>}
    </ul>}
  </div>;
}
