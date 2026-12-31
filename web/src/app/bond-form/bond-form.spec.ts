import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { BondForm } from './bond-form';

describe('BondForm', () => {
  async function setUp() {
    TestBed.configureTestingModule({
      providers: [provideHttpClientTesting(), provideRouter([])],
    });
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    const fixture = TestBed.createComponent(BondForm);
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http
      .expectOne('/api/principals')
      .flush([{ id: 7, name: 'Summit Ridge Builders', approvedLimit: 500000 }]);
    await fixture.whenStable();

    const page = fixture.nativeElement as HTMLElement;
    const fill = (id: string, value: string) => {
      const input = page.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    };
    const choose = (id: string, text: string) => {
      const select = page.querySelector<HTMLSelectElement>(`#${id}`)!;
      select.selectedIndex = [...select.options].findIndex((o) => o.text.includes(text));
      select.dispatchEvent(new Event('change'));
    };
    const fillAll = () => {
      fill('bondNumber', 'SBT-90001');
      choose('type', 'Performance');
      choose('principalId', 'Summit Ridge Builders');
      fill('obligee', 'City of Riverton');
      fill('bondAmount', '600000');
      fill('premium', '1500.5');
      fill('effectiveDate', '2027-01-15');
      fill('expiryDate', '2028-01-15');
    };
    const save = () => page.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    return { fixture, http, page, navigate, fillAll, save };
  }

  it('sends the bond to the API and returns to the list', async () => {
    const { http, navigate, fillAll, save } = await setUp();

    fillAll();
    save();

    const request = http.expectOne({ method: 'POST', url: '/api/bonds' });
    expect(request.request.body).toEqual({
      bondNumber: 'SBT-90001',
      type: 'Performance',
      principalId: 7,
      obligee: 'City of Riverton',
      bondAmount: 600000,
      premium: 1500.5,
      effectiveDate: '2027-01-15',
      expiryDate: '2028-01-15',
    });
    request.flush({});
    expect(navigate).toHaveBeenCalledWith('/bonds');
  });

  it.each([
    [{ detail: 'Bond amount exceeds the approved limit.' }, 'exceeds the approved limit'],
    [{ errors: { ExpiryDate: ['ExpiryDate must be after EffectiveDate.'] } }, 'must be after'],
    [null, 'could not be saved'],
  ])('shows the reason when the API rejects the bond', async (body, expected) => {
    const { fixture, http, page, navigate, fillAll, save } = await setUp();

    fillAll();
    save();
    http.expectOne('/api/bonds').flush(body, { status: 400, statusText: 'Bad Request' });
    await fixture.whenStable();

    expect(page.querySelector('.api-errors')?.textContent).toContain(expected);
    expect(page.querySelector<HTMLButtonElement>('button[type=submit]')!.disabled).toBe(false);
    expect(navigate).not.toHaveBeenCalled();
  });

  it('marks empty fields and sends nothing', async () => {
    const { fixture, http, page, save } = await setUp();

    save();
    await fixture.whenStable();

    http.expectNone('/api/bonds');
    const errors = [...page.querySelectorAll('.error')].map((e) => e.textContent);
    expect(errors).toEqual(Array(8).fill('Required'));
  });
});
