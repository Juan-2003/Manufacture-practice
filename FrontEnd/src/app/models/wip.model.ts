import { Customer } from "./customer.model";

export interface Wip {
  id: number;
  serialNumber: string;
  workOrder: string;
  customer: Customer;
  partNumber : string,
  Operation : string;
  status: string;
  updated?: string;
  updatedBy?: string;
}