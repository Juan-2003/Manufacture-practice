import { Component, ViewChild } from '@angular/core';
import { RawMaterialService } from '../../services/raw-material.service';
import { DataTable } from '../../components/data-table/data-table';
import { RawMaterial } from '../../models/rawMaterial.model';
import { DynamicForm } from '../../components/dynamic-form/dynamic-form';
import { FormField } from '../../models/formField.model';

@Component({
  selector: 'app-raw-materials',
  imports: [DataTable, DynamicForm],
  templateUrl: './raw-materials.html',
  styleUrl: './raw-materials.scss',
})
export class RawMaterials {
  data : RawMaterial[] = [];
  showForm : boolean = false;
  selectedRaw :  RawMaterial | null = null;
  @ViewChild(DynamicForm) dynamicForm!: DynamicForm;

  constructor(private rawMaterialService : RawMaterialService){}

  ngOnInit() : void{
    this.getAllRawMaterials();
    this.getUnitOfMeasureTypes();
  }

  columns = [
    { header: "Part Number", field: "partNumber" },
    { header: "Description", field: "description" },
    { header: "On Hand Qty", field: "onHandQty" },
    { header: "Unit Of Measure", field: "unitOfMeasure" },
    { header: "Updated By", field: "updatedBy" },
    { header: "Updated", field: "updated" },
  ];

  formFields: FormField[] = [
  { name: "partNumber", label: "Part Number", type: "text", required: true },
  { name: "description", label: "Description", type: "text", required: true },
  { name: "onHandQty", label: "On Hand Qty", type: "number", required: true },
  { name: "unitOfMeasure", label: "Unit Of Measure", type: "select", required: true, options: [] },
  { name: "updatedBy", label: "Updated By", type: "text", required: true },
];

  private getAllRawMaterials(){
    this.rawMaterialService.getAll().subscribe({
      next : (response) => {
        this.data = response;
      },
      error: (err) => {
        console.log("Unexpected error getting raw materials list");
      }
    })
  }
  private getUnitOfMeasureTypes(){
    this.rawMaterialService.getUnitOfMeasureTypes().subscribe({
      next : (response) => {
        this.formFields.find(f => f.name === "unitOfMeasure")!.options =
          response.map(op => ({ value: op, label: op }))
      },
      error: (err) => {
        console.log("Unexpected error getting unitOfMeasure list");
      }
    })
  }

  public handleAdd(){
    this.showForm = true;
  }
  public handleUpdate(rawMaterial : RawMaterial){
    this.showForm = true;
    this.selectedRaw = rawMaterial;

  }
  public handleDelete(rawMaterial : RawMaterial){
    this.rawMaterialService.delete(rawMaterial.id).subscribe({
      next: () => {
        this.data = this.data.filter(item => item.id !== rawMaterial.id);
      },
      error: (err) => {
        console.log("Unexpected error deleting customer with id:" + rawMaterial.id);
      }
    })
  }

  public handleSave(rawMaterial : RawMaterial){
    this.showForm = false;
    if(this.selectedRaw){
      this.updateRaw(rawMaterial);
    }
    else{
      this.createRaw(rawMaterial);
    }
  }

  private createRaw(rawMaterial : RawMaterial){
        this.rawMaterialService.create(rawMaterial).subscribe({
          next: (response) => {
            this.data = [...this.data, response];
          },
          error: (err) => {
            console.log("Unexpected error creating raw material with id:" + rawMaterial.id);
          }
        })
      }
    
  private updateRaw(rawMaterial : RawMaterial){
    const id = this.selectedRaw!.id;
    this.rawMaterialService.update(id, rawMaterial).subscribe({
      next: (response) =>{
        this.data = this.data.map(item =>
          item.id === id ? { ...item, ...rawMaterial } : item
        );
        this.selectedRaw = null;
        this.dynamicForm.reset();
      },
      error: (err) => {
        console.log("Unexpected error udpating raw material with id:" + rawMaterial.id);
      }
    })
  }


}
