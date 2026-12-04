import { Component, ViewChild } from '@angular/core';
import { WipService } from '../../services/wip.service';
import { DataTable } from '../../components/data-table/data-table';
import { Wip } from '../../models/wip.model';
import { DynamicForm } from '../../components/dynamic-form/dynamic-form';
import { FormField } from '../../models/formField.model';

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

  constructor(private wipService : WipService){}

  ngOnInit():void{
    this.wipService.getAll().subscribe({
      next: (response) =>{
        this.data = response
      },
      error: (err) => {
        console.log("Unexpected error geting customers list");
      }
    })
  }

  columns = [
    { header: 'Id', field: 'id' },
    { header: 'Serial Number', field: 'serialNumber' },
    { header: 'Work Order', field: 'workOrder' },
    { header: 'Customer', field: 'customer' },
    { header: 'Part Number', field: 'partNumber' },
    { header: 'Operation', field: 'operation' },
    { header: 'Status', field: 'status' },
    { header: 'Updated', field: 'updated' },
    { header: 'Updated By', field: 'updatedBy' },
  ];

  formFields: FormField[] = [
      { name: 'serialNumber', label: 'Serial Number', type: 'text', required: true },
      { name: 'workOrder', label: 'Work Order', type: 'text', required: true },
      { name: 'customer', label: 'Customer', type: 'text', required: true },
      { name: 'partNumber', label: 'Part Number', type: 'text', required: true },
      { name: 'operation', label: 'Operation', type: 'text', required: true },
      { name: 'status', label: 'Status', type: 'text', required: true },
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
