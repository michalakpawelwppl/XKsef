import { useEffect, useRef } from 'react';
import { useSession } from '../../platform/session/SessionProvider';

export function useProductDialog() {
 const {api}=useSession();const opening=useRef(api.context.capture('tenant'));
 const opener=useRef(document.activeElement instanceof HTMLElement?document.activeElement:null);
 const dialog=useRef<HTMLDialogElement>(null);
 useEffect(()=>{
  const element=dialog.current;const target=opener.current;const context=opening.current;
  element?.showModal();
  return()=>{
   // Native close can restore focus too; never invoke it against a previous tenant/session.
   if(!api.context.isCurrent(context))return;
   element?.close();
   if(target?.isConnected)target.focus({preventScroll:true});
  };
 },[api]);
 return {dialog,opening};
}
