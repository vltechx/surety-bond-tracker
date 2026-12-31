import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { Bond } from '../bond';

/** The table of bonds used by the bond list and the report. */
@Component({
  selector: 'app-bond-table',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './bond-table.html',
  styleUrl: './bond-table.css',
})
export class BondTable {
  readonly bonds = input.required<Bond[]>();
  readonly emptyMessage = input.required<string>();
}
