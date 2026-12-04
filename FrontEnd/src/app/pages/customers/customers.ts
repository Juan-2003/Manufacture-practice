import { Component, ViewChild } from '@angular/core';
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
  selectedCustomer : Customer | null = null;
  @ViewChild(DynamicForm) dynamicForm!: DynamicForm;
  showForm : boolean = false;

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
    { header: 'Updated By', field: 'updatedBy' },
    { header: 'Updated', field: 'updated' },
  ];

  formFields: FormField[] = [
    { name: 'name', label: 'Name', type: 'text', required: true },
    { name: 'customerCode', label: 'Customer Code', type: 'text', required: true },
    { name: 'updatedBy', label: 'Updated By', type: 'text', required: true },
  ]

  public handleAdd(){
    this.showForm = true;
  }
  public handleUpdate(customer:Customer){
    this.showForm = true;
    this.selectedCustomer = customer;
  }
  public handleDelete(customer:Customer){
    this.customerService.delete(customer.id).subscribe({
      next: () => {
        this.data = this.data.filter(item => item.id !== customer.id);
      },
      error: (err) => {
        console.log("Unexpected error deleting customer with id:" + customer.id);
      }
    })
  }
  
  public handleSave(customer:Customer){
    this.showForm = false;
    if(this.selectedCustomer){
      this.updateCustomer(customer);
    }
    else{
      this.createCustomer(customer);
    }
  }

  private createCustomer(customer : Customer){
    this.customerService.create(customer).subscribe({
      next: (response) => {
        this.data = [...this.data, response];
      },
      error: (err) => {
        console.log("Unexpected error deleting customer with id:" + customer.id);
      }
    })
  }

  private updateCustomer(customer:Customer){
    const id = this.selectedCustomer!.id;
    this.customerService.update(id, customer).subscribe({
      next: (response) =>{
        this.data = this.data.map(item =>
          item.id === id ? { ...item, ...customer } : item
        );
        this.selectedCustomer = null;
        this.dynamicForm.reset();
      },
      error: (err) => {
        console.log("Unexpected error udpating customer with id:" + customer.id);
      }
    })
  }

}
