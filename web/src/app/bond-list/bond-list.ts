import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Bond } from '../bond';
import { BondTable } from '../bond-table/bond-table';

@Component({
  selector: 'app-bond-list',
  imports: [BondTable, RouterLink],
  templateUrl: './bond-list.html',
  styleUrl: './bond-list.css',
})
export class BondList {
  protected readonly bonds = httpResource<Bond[]>(() => '/api/bonds');
}
