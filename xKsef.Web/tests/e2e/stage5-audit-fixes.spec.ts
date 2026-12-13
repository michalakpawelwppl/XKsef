import { catalogFixture } from '../fixtures/referenceCatalog';
import { expect } from '@playwright/test';
import { test, loginUser, tenantA, tenantB } from '../fixtures/sharedBrowserSession';
const codes=['23','22','8','7','5','4','3','0 KR','0 WDT','0 EX','zw','np I','np II','oo'];
const data=(code='23')=>({catalog:catalogFixture(),company:null,user:null,companyVersion:null,userVersion:null,effectiveCodes:codes,defaultCode:code,defaultOrigin:'System',defaultExemption:null,exemptionOrigin:'System',canManageCompany:true});
async function open(page:import('@playwright/test').Page){await page.goto('/login');await loginUser(page,'user-A');await page.getByRole('button',{name:'Ustawienia',exact:true}).click();await page.getByRole('link',{name:'VAT',exact:true}).click();}
test('independent audit: saving own preferences retains unsaved company settings',async({page,sessionApi})=>{ sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'}]);
 await page.route('**/api/vat-settings',r=>r.fulfill({json:data()}));
 await page.route('**/api/vat-settings/user',r=>r.fulfill({json:{...data('5'),user:{defaultCode:'5'},userVersion:'AQIDBAUGBwg='}}));
 await open(page);const company=page.getByRole('region',{name:'Ustawienia VAT firmy',exact:true});const own=page.getByRole('region',{name:'Moje preferencje VAT',exact:true});
 await company.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true}).uncheck();await own.getByLabel('Domyślny VAT użytkownika').selectOption('5');
 await own.getByRole('button',{name:'Zapisz moje preferencje',exact:true}).click();await expect(page.getByText('Zapisano ustawienia VAT.',{exact:true})).toBeVisible();
 await expect(company.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true})).not.toBeChecked();
});
for(const mutation of [false,true]) test(`independent audit: tenant switch rejects late ${mutation?'write':'read'} from previous company`,async({page,sessionApi})=>{ sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'}]);
 sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'},{id:tenantB,name:'Firma B',role:'Admin'}]);
 await page.addInitScript(()=>{const original=window.fetch;window.fetch=(input,init)=>original(input,init?{...init,signal:undefined}:init)});
 let release!:()=>void;const held=new Promise<void>(r=>release=r);let arrived!:()=>void;const sent=new Promise<void>(r=>arrived=r);let initial=true;
 await page.route('**/api/vat-settings',async r=>{const tenant=r.request().headers()['x-tenant-id'];if(!mutation&&tenant===tenantA&&initial){initial=false;arrived();await held;}await r.fulfill({json:data(tenant===tenantB?'8':'23')});});
 await page.route('**/api/vat-settings/company',async r=>{expect(r.request().headers()['x-tenant-id']).toBe(tenantA);arrived();await held;await r.fulfill({json:data('5')});});
 await open(page);if(mutation){await page.getByLabel('Domyślny VAT firmy').selectOption('5');await page.getByRole('button',{name:'Zapisz ustawienia firmy',exact:true}).click();}await sent;
 await page.getByRole('combobox',{name:'Aktywny tenant',exact:true}).selectOption(tenantB);await expect(page.getByText('Domyślny VAT dla nowych pozycji:')).toContainText('8');
 release();await page.waitForResponse(r=>r.url().includes('/api/vat-settings')&&r.request().headers()['x-tenant-id']===tenantA);
 await expect(page.getByRole('combobox',{name:'Aktywny tenant',exact:true})).toHaveValue(tenantB);await expect(page.getByText('Domyślny VAT dla nowych pozycji:')).toContainText('8');await expect(page.getByText('Zapisano ustawienia VAT.',{exact:true})).toHaveCount(0);
});
test('independent audit: malformed settings JSON produces a controlled error',async({page,sessionApi})=>{ sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'}]);
 await page.route('**/api/vat-settings',r=>r.fulfill({json:{...data(),catalog:null}}));
 await open(page);await expect(page.getByRole('alert')).toBeVisible();
});
for(const companySave of [false,true])for(const reset of [false,true])test(`preserves other panel while ${companySave?'company':'user'} ${reset?'resets':'saves'}`,async({page,sessionApi})=>{
 sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'}]);
 await page.route('**/api/vat-settings',r=>r.fulfill({json:data()}));await page.route(`**/api/vat-settings/${companySave?'company':'user'}`,r=>r.fulfill({json:data(reset?'23':'5')}));await open(page);
 const company=page.getByRole('region',{name:'Ustawienia VAT firmy',exact:true}),own=page.getByRole('region',{name:'Moje preferencje VAT',exact:true});
 await company.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true}).uncheck();await own.getByLabel('Domyślny VAT użytkownika').selectOption('8');
 const panel=companySave?company:own;await panel.getByRole('button',{name:reset?(companySave?'Przywróć ustawienia systemowe':'Resetuj moje preferencje'):(companySave?'Zapisz ustawienia firmy':'Zapisz moje preferencje'),exact:true}).click();
 await expect(page.getByText(reset?'Przywrócono ustawienia odziedziczone.':'Zapisano ustawienia VAT.',{exact:true})).toBeVisible();
 if(companySave)await expect(own.getByLabel('Domyślny VAT użytkownika')).toHaveValue('8');else await expect(company.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true})).not.toBeChecked();
});
test('409 preserves edits in both VAT panels',async({page,sessionApi})=>{
 sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'}]);await page.route('**/api/vat-settings',r=>r.fulfill({json:data()}));await page.route('**/api/vat-settings/user',r=>r.fulfill({status:409,json:{title:'Conflict'}}));await open(page);
 await page.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true}).uncheck();await page.getByLabel('Domyślny VAT użytkownika').selectOption('5');await page.getByRole('button',{name:'Zapisz moje preferencje',exact:true}).click();await expect(page.getByRole('alert')).toBeVisible();await expect(page.getByLabel('Domyślny VAT użytkownika')).toHaveValue('5');await expect(page.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true})).not.toBeChecked();
});
test('dirty panel keeps its original version when the other save observes concurrent changes',async({page,sessionApi})=>{
 sessionApi.setTenants('user-A',[{id:tenantA,name:'Firma A',role:'Admin'}]);await page.route('**/api/vat-settings',r=>r.fulfill({json:data()}));await page.route('**/api/vat-settings/user',r=>r.fulfill({json:{...data('5'),company:{defaultCode:'8'},companyVersion:'AQIDBAUGBwg='}}));await page.route('**/api/vat-settings/company',r=>{expect(r.request().postDataJSON().version).toBeNull();return r.fulfill({status:409,json:{title:'Conflict'}})});await open(page);
 await page.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true}).uncheck();await page.getByLabel('Domyślny VAT użytkownika').selectOption('5');await page.getByRole('button',{name:'Zapisz moje preferencje',exact:true}).click();await expect(page.getByText('Zapisano ustawienia VAT.',{exact:true})).toBeVisible();await page.getByRole('button',{name:'Zapisz ustawienia firmy',exact:true}).click();await expect(page.getByRole('alert')).toBeVisible();await expect(page.getByRole('checkbox',{name:'Dostępność VAT 8',exact:true})).not.toBeChecked();
});
