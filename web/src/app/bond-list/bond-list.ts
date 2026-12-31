import { CurrencyPipe, DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Bond } from '../bond';

@Component({
  selector: 'app-bond-list',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './bond-list.html',
  styleUrl: './bond-list.css',
})
export class BondList {
  protected readonly bonds = httpResource<Bond[]>(() => '/api/bonds');
}
