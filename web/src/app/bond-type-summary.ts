import { BondType } from './bond';

/** Matches BondTypeSummary in the API. */
export interface BondTypeSummary {
  type: BondType;
  bondCount: number;
  totalPremium: number;
}
