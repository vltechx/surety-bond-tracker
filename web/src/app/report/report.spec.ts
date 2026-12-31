import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Report } from './report';

describe('Report', () => {
  function setUp() {
    TestBed.configureTestingModule({ providers: [provideHttpClientTesting()] });
    const fixture = TestBed.createComponent(Report);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    return {
      fixture,
      summary: http.expectOne('/api/reports/bond-summary'),
      expiring: http.expectOne('/api/reports/expiring-bonds'),
      page: fixture.nativeElement as HTMLElement,
    };
  }

  it('shows the count and premium for each type', async () => {
    const { fixture, summary, expiring, page } = setUp();

    summary.flush([
      { type: 'Bid', bondCount: 16, totalPremium: 428685 },
      { type: 'Payment', bondCount: 15, totalPremium: 434484.5 },
    ]);
    expiring.flush([]);
    await fixture.whenStable();

    const rows = [...page.querySelectorAll('.summary tbody tr')].map((row) =>
      [...row.querySelectorAll('td')].map((cell) => cell.textContent?.trim()),
    );
    expect(rows).toEqual([
      ['Bid', '16', '$428,685.00'],
      ['Payment', '15', '$434,484.50'],
    ]);
    expect(page.textContent).toContain('No bonds expire in the next 30 days.');
  });

  it('still shows the expiring bonds when the summary fails', async () => {
    const { fixture, summary, expiring, page } = setUp();

    summary.flush(null, { status: 500, statusText: 'Server Error' });
    expiring.flush([
      {
        id: 1,
        bondNumber: 'BND-0001',
        type: 'Bid',
        principalId: 2,
        principalName: 'Summit Ridge Builders',
        obligee: 'City of Riverton',
        bondAmount: 250000,
        premium: 5000,
        effectiveDate: '2026-02-01',
        expiryDate: '2027-01-15',
        status: 'Expiring',
      },
    ]);
    await fixture.whenStable();

    expect(page.querySelector('[role="alert"]')?.textContent).toContain('summary could not');
    expect(page.querySelector('app-bond-table')?.textContent).toContain('BND-0001');
  });
});
