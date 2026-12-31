import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Bond } from '../bond';
import { BondList } from './bond-list';

const bond: Bond = {
  id: 1,
  bondNumber: 'BND-0001',
  type: 'Performance',
  principalId: 2,
  principalName: 'Summit Ridge Builders',
  obligee: 'City of Riverton',
  bondAmount: 250000,
  premium: 5000,
  effectiveDate: '2026-03-01',
  expiryDate: '2027-03-01',
  status: 'Active',
};

describe('BondList', () => {
  function setUp() {
    TestBed.configureTestingModule({ providers: [provideHttpClientTesting(), provideRouter([])] });
    const fixture = TestBed.createComponent(BondList);
    fixture.detectChanges();
    const request = TestBed.inject(HttpTestingController).expectOne('/api/bonds');
    return { fixture, request, page: fixture.nativeElement as HTMLElement };
  }

  it('shows each bond with formatted money and dates', async () => {
    const { fixture, request, page } = setUp();
    expect(page.textContent).toContain('Loading bonds');

    request.flush([bond]);
    await fixture.whenStable();

    const cells = [...page.querySelectorAll('tbody td')].map((cell) => cell.textContent?.trim());
    expect(cells).toEqual([
      'BND-0001',
      'Performance',
      'Summit Ridge Builders',
      'City of Riverton',
      '$250,000.00',
      '$5,000.00',
      'Mar 1, 2027',
      'Active',
    ]);
  });

  it('shows a message when the API fails', async () => {
    const { fixture, request, page } = setUp();

    request.flush(null, { status: 500, statusText: 'Server Error' });
    await fixture.whenStable();

    expect(page.querySelector('[role="alert"]')?.textContent).toContain('could not be loaded');
    expect(page.querySelector('table')).toBeNull();
  });
});
