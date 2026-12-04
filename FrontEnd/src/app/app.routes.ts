import { Routes } from '@angular/router';
import { Customers } from './pages/customers/customers';
import { Wips } from './pages/wips/wips';
import { RawMaterials } from './pages/raw-materials/raw-materials';
import { WipRawMaterials } from './pages/wip-raw-materials/wip-raw-materials';

export const routes: Routes = [
  { path: "customers", component: Customers },
  { path: "wips", component: Wips },
  { path: "raw-materials", component: RawMaterials },
  { path: "wip-raw-materials", component: WipRawMaterials },
  { path: "", redirectTo: "customers", pathMatch: "full" },
];
