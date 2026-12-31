import { Routes } from '@angular/router';
import { BondForm } from './bond-form/bond-form';
import { BondList } from './bond-list/bond-list';
import { Report } from './report/report';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'bonds' },
  { path: 'bonds', component: BondList, title: 'Bonds | Surety Bond Tracker' },
  { path: 'bonds/new', component: BondForm, title: 'New bond | Surety Bond Tracker' },
  { path: 'report', component: Report, title: 'Report | Surety Bond Tracker' },
];
