import { Component, ViewChild } from '@angular/core';
import { WipService } from '../../services/wip.service';
import { DataTable } from '../../components/data-table/data-table';
import { Wip } from '../../models/wip.model';
import { DynamicForm } from '../../components/dynamic-form/dynamic-form';
import { FormField } from '../../models/formField.model';
import { Customers } from '../customers/customers';
import { CustomerService } from '../../services/customer.service';

@Component({
  selector: 'app-wips',
  imports: [DataTable, DynamicForm],
  templateUrl: './wips.html',
  styleUrl: './wips.scss',
})
export class Wips {
  data : Wip[] = [];
  showForm : boolean = false
  selectedWip : Wip | null = null;
  @ViewChild(DynamicForm) dynamicForm!: DynamicForm

  constructor(private wipService : WipService, private customerService : CustomerService){}

  ngOnInit():void{
    this.getAllWips();
    this.getOperationTypes();
    this.getStatusTypes();
    this.getAllCustomers();
  }

  columns = [
    { header: 'Id', field: 'id' },
    { header: 'Serial Number', field: 'serialNumber' },
    { header: 'Work Order', field: 'workOrder' },
    { header: 'Customer', field: 'customer' },
    { header: 'Part Number', field: 'partNumber' },
    { header: 'Operation', field: 'operation' },
    { header: 'Status', field: 'status' },
    { header: 'Updated By', field: 'updatedBy' },
    { header: 'Updated', field: 'updated' },
  ];

  formFields: FormField[] = [
      { name: 'serialNumber', label: 'Serial Number', type: 'text', required: true },
      { name: 'workOrder', label: 'Work Order', type: 'text', required: true },
      { name: 'customerId', label: 'Customer', type: 'select', required: true,  options:[] },
      { name: 'partNumber', label: 'Part Number', type: 'text', required: true },
      { name: 'operation', label: 'Operation', type: 'select', required: true, options:[] },
      { name: 'status', label: 'Status', type: 'select', required: true, options:[] },
      { name: 'updatedBy', label: 'Updated By', type: 'text', required: true },
    ]

  public handleAdd(){
    this.showForm = true;
  }

  public handleUpdate(wip : Wip){
    this.showForm = true;
    this.selectedWip = wip;
  }

  public handleDelete(wip : Wip){
    this.wipService.delete(wip.id).subscribe({
      next : () => {
        this.data = this.data.filter(item => item.id !== wip.id);
      },
      error: (err) => {
        console.log("Unexpected error deleting wip with id:" + wip.id);
      }
    })
  }

  public handleSave(wip : Wip){
    this.showForm = false;
    if(this.selectedWip){
      this.updateWip(wip);
    }
    else{
      this.createWip(wip);
    }
  }

  private getAllWips(){
    this.wipService.getAll().subscribe({
      next: (response) =>{
        this.data = response
      },
      error: (err) => {
        console.log("Unexpected error getting wips list");
      }
    })
  }

  private getOperationTypes(){
    this.wipService.getOperationTypes().subscribe({
      next: (response) => {
        this.formFields.find(f => f.name === "operation")!.options =
          response.map(op => ({ value: op, label: op }));
      },
      error: (err) => {
        console.log("Unexpected error getting operations options list");
      }
    })
  }

  private getStatusTypes(){
    this.wipService.getStatusTypes().subscribe({
      next: (response) => {
        this.formFields.find(f => f.name === "status")!.options =
          response.map(op => ({ value: op, label: op }));
      },
      error: (err) => {
        console.log("Unexpected error getting status options list");
      }
    })
  }

  private getAllCustomers(){
      this.customerService.getAll().subscribe({
        next: (response) => {
          this.formFields.find(f => f.name === 'customerId')!.options =
          response.map(c => ({ value: c.id, label: c.name }));
        },
        error: () => console.log('Unexpected error getting customers options list')
      });
  }



  private createWip(wip : Wip){
      this.wipService.create(wip).subscribe({
        next: (response) => {
          this.data = [...this.data, response];
        },
        error: (err) => {
          console.log("Unexpected error deleting customer with id:" + wip.id);
        }
      })
    }
  
    private updateWip(wip:Wip){
      const id = this.selectedWip!.id;
      this.wipService.update(id, wip).subscribe({
        next: (response) =>{
          this.data = this.data.map(item =>
            item.id === id ? { ...item, ...wip } : item
          );
          this.selectedWip = null;
          this.dynamicForm.reset();
        },
        error: (err) => {
          console.log("Unexpected error udpating customer with id:" + wip.id);
        }
      })
    }
}
