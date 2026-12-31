import { CurrencyPipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { Bond } from '../bond';
import { BondTable } from '../bond-table/bond-table';
import { BondTypeSummary } from '../bond-type-summary';

@Component({
  selector: 'app-report',
  imports: [BondTable, CurrencyPipe],
  templateUrl: './report.html',
  styleUrl: './report.css',
})
export class Report {
  protected readonly summary = httpResource<BondTypeSummary[]>(() => '/api/reports/bond-summary');
  protected readonly expiring = httpResource<Bond[]>(() => '/api/reports/expiring-bonds');
}
