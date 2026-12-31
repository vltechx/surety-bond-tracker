export type BondType = 'Bid' | 'Performance' | 'Payment';
export type BondStatus = 'Active' | 'Expiring' | 'Expired' | 'Cancelled';

/** Matches BondResponse in the API. Dates are 'YYYY-MM-DD' strings. */
export interface Bond {
  id: number;
  bondNumber: string;
  type: BondType;
  principalId: number;
  principalName: string;
  obligee: string;
  bondAmount: number;
  premium: number;
  effectiveDate: string;
  expiryDate: string;
  status: BondStatus;
}
