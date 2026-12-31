import { Routes } from '@angular/router';
import { BondList } from './bond-list/bond-list';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'bonds' },
  { path: 'bonds', component: BondList, title: 'Bonds | Surety Bond Tracker' },
];
