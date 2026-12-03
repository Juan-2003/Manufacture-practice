import { Component } from '@angular/core';
import { DataTable } from '../../components/data-table/data-table';
import { CustomerService } from '../../services/customer.service';
import { Customer } from '../../models/customer.model';
import { FormField } from '../../models/formField.model';
import { DynamicForm } from '../../components/dynamic-form/dynamic-form';


@Component({
  selector: 'app-customers',
  imports: [DataTable, DynamicForm],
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

  formFields: FormField[] = [
    { name: 'name', label: 'Name', type: 'text', required: true },
    { name: 'customerCode', label: 'Customer Code', type: 'text', required: true },
    { name: 'updatedBy', label: 'Updated By', type: 'text', required: true },
  ]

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
  
  public handleSave(customer:any){
    console.log("Recibido: ", customer);
    this.customerService.create(customer).subscribe({
      next: (response) => {
        console.log("Cliente creado: ", response);
      },
      error: (err) => {
        console.log("Unexpected error deleting customer with id:" + customer.id);
      }
    })
  }

}
