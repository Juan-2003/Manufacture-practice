import { Component } from '@angular/core';
import { DataTable } from '../../components/data-table/data-table';
import { CustomerService } from '../../services/customer.service';

export interface Customer {
  id: number;
  name: string;
  customerCode: string;
  updated?: string;
  updatedBy?: string;
}

@Component({
  selector: 'app-customers',
  imports: [DataTable],
  templateUrl: './customers.html',
  styleUrl: './customers.scss',
})
export class Customers {
  data : Customer[] = [];

  constructor(private customerService: CustomerService){}

  ngOnInit(): void{
    this.customerService.getAll().subscribe({
      next: (response) => {
        console.log(response);
        this.data = response;
      },
      error: (err) => {
        console.log("Error");
      }
    })
  }

  columns = [
    { header: 'Id', field: 'id' },
    { header: 'Name', field: 'name' },
    { header: 'CustomerCode', field: 'customerCode'},
  ];

  public handleAdd(){
    console.log("Customer maneja Add");
  }
  public handleUpdate(){
    console.log("Customer maneja Update");
  }
  public handleDelete(customer:Customer){
    this.customerService.delete(customer.id).subscribe({
      next: () => {
        console.log('Cliente eliminado:', customer.id);
        this.data = this.data.filter(item => item.id !== customer.id);
      },
      error: (err) => {
        console.log("Unexpected error deleting customer with id:" + customer.id);
      }
    })
  }

}
