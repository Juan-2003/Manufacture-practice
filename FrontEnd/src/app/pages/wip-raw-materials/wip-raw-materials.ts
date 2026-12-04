import { Component } from '@angular/core';
import { DataTable } from '../../components/data-table/data-table';
import { WipRawMaterial } from '../../models/wipRawMaterial.model';
import { WipRawMaterialService } from '../../services/wip-raw-material.service';
import { FormField } from '../../models/formField.model';
import { RawMaterialService } from '../../services/raw-material.service';
import { WipService } from '../../services/wip.service';
import { DynamicForm } from '../../components/dynamic-form/dynamic-form';

@Component({
  selector: 'app-wip-raw-materials',
  imports: [DataTable, DynamicForm],
  templateUrl: './wip-raw-materials.html',
  styleUrl: './wip-raw-materials.scss',
})
export class WipRawMaterials {
  data : WipRawMaterial[] = [];
  showForm: boolean = false;
  selectedWipRawMaterial : any = null;

  constructor(
    private wipRawMaterialService : WipRawMaterialService,
    private rawMaterialService : RawMaterialService,
    private wipService : WipService
  ){}

  ngOnInit() : void{
    this.getAllWipRawMaterials();
    this.loadWipOptions();
    this.loadRawMaterialOptions();
  }

  columns = [
    { header: "Wip Serial Number", field: "wip.serialNumber" },
    { header: "Raw Material Part Number", field: "rawMaterial.partNumber" },
    { header: "Quantity Used", field: "quantityUsed" },
    { header: "Updated By", field: "updatedBy" },
    { header: "Updated", field: "updated" },
  ];

  formFields: FormField[] = [
    { name: "wipId", label: "Wip Serial Number", type: "select", required: true, options: [] },
    { name: "rawMaterialId", label: "Raw Material Part Number", type: "select", required: true, options: [] },
    { name: "quantityUsed", label: "Quantity to use", type: "number", required: true },
    { name: "updatedBy", label: "Updated By", type: "text", required: true },
  ];

  public getAllWipRawMaterials(){
    this.wipRawMaterialService.getAll().subscribe({
      next : (response) => {
        this.data = response;
      },
      error: (err) => {
        console.log("Unexpected error getting wip raw materials list");
      }
    })
  }

  public handleAdd(){
    this.selectedWipRawMaterial = null;
    this.showForm = true;
  }

  public handleUpdate(wipRawMaterial : WipRawMaterial){
    this.showForm = true;
    this.selectedWipRawMaterial = {
      ...wipRawMaterial,
      wipId: wipRawMaterial.wip.id,
      rawMaterialId: wipRawMaterial.rawMaterial.id
    };
  }

  public handleDelete(wipRawMaterial : WipRawMaterial){
    const wipId = wipRawMaterial.wip.id;
    const rawMaterialId = wipRawMaterial.rawMaterial.id;

    this.wipRawMaterialService
      .delete(wipId, rawMaterialId, wipRawMaterial.updatedBy)
      .subscribe({
        next: () => {
          this.data = this.data.filter(item =>
            !(item.wip.id === wipId && item.rawMaterial.id === rawMaterialId)
          );
        },
        error: () => {
          console.log("Unexpected error deleting wip raw material");
        }
    });
  }

  public handleSave(wipRawMaterial : WipRawMaterial){
    this.showForm = false;
    if(this.selectedWipRawMaterial){
      this.updateWipRawMaterial(wipRawMaterial);
    }
    else{
      this.createWipRawMaterial(wipRawMaterial);
    }
  }

   private createWipRawMaterial(wipRawMaterial : WipRawMaterial){
      this.wipRawMaterialService.assignMaterialToWip(wipRawMaterial).subscribe({
        next: (response) => {
          this.data = [...this.data, response];
        },
        error: (err) => {
          console.log("Unexpected error creating wip raw material");
        }
      })
    }
      
    private updateWipRawMaterial(wipRawMaterial : WipRawMaterial){
      this.wipRawMaterialService.update(wipRawMaterial).subscribe({
        next: () => {
          this.getAllWipRawMaterials();
          this.selectedWipRawMaterial = null;
          this.showForm = false;
        },
        error: () => {
          console.log("Unexpected error updating wip raw material");
        }
      });
    }

  private loadWipOptions(): void {
  this.wipService.getAll().subscribe({
    next: (response) => {
      this.formFields.find(f => f.name === "wipId")!.options =
        response.map(w => ({ value: w.id, label: w.serialNumber }));
    },
    error: () => console.log("Unexpected error getting wips options list")
  });
}

private loadRawMaterialOptions(): void {
  this.rawMaterialService.getAll().subscribe({
    next: (response) => {
      this.formFields.find(f => f.name === "rawMaterialId")!.options =
        response.map(r => ({ value: r.id, label: r.partNumber }));
    },
    error: () => console.log("Unexpected error getting raw materials options list")
  });
}

}
