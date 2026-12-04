import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Customer } from "../models/customer.model";
import { RawMaterial } from "../models/rawMaterial.model";
import { WipRawMaterial } from "../models/wipRawMaterial.model";

@Injectable({
    providedIn: 'root'
})

export class WipRawMaterialService{
    private apiUrl = "http://localhost:5282/api/wiprawmaterial";
    constructor(private http: HttpClient) {}

    getAll(): Observable<WipRawMaterial[]>{
        return this.http.get<WipRawMaterial[]>(this.apiUrl + "/getAllWipRawMaterials")
    }

    assignMaterialToWip(wipRawMaterial:WipRawMaterial): Observable<WipRawMaterial>{
        return this.http.post<WipRawMaterial>(this.apiUrl, wipRawMaterial)
    }
    
    update(wipRawMaterial : any) : Observable<any>{
        return this.http.put(this.apiUrl, wipRawMaterial)
    }
    
    delete(wipId: number, rawMaterialId: number, updatedBy: string): Observable<any>{
        return this.http.delete(this.apiUrl, {params: { wipId, rawMaterialId, updatedBy }})
    }
}