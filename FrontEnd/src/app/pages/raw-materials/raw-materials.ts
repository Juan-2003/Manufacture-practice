import { Component } from '@angular/core';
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

  constructor(private rawMaterialService : RawMaterialService){}

  ngOnInit() : void{
    this.getAllRawMaterials();
  }

  columns = [
    { header: "Part Number", field: "partNumber" },
    { header: "Description", field: "description" },
    { header: "On Hand Qty", field: "onHandQty" },
    { header: "Unit Of Measure", field: "unitOfMeasure" },
    { header: "Updated", field: "updated" },
    { header: "Updated By", field: "updatedBy" },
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
  }


}
