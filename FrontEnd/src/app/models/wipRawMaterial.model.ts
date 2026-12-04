import { Customer } from "./customer.model";
import { RawMaterial } from "./rawMaterial.model";
import { Wip } from "./wip.model";

export interface WipRawMaterial {
  wip: Wip;
  rawMaterial: RawMaterial;
  quantityUsed: number;
  updated: string;
  updatedBy: string;
}