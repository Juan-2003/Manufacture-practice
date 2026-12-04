import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Customer } from "../models/customer.model";
import { RawMaterial } from "../models/rawMaterial.model";

@Injectable({
    providedIn: 'root'
})

export class RawMaterialService{
    private apiUrl = "http://localhost:5282/api/rawmaterial";
    constructor(private http: HttpClient) {}

    getAll(): Observable<RawMaterial[]>{
        return this.http.get<RawMaterial[]>(this.apiUrl + "/getAllRawMaterials")
    }

    getUnitOfMeasureTypes() : Observable<string[]>{
        return this.http.get<string[]>(this.apiUrl + "/getUnitOfMeasureTypes")
    }

    create(rawMaterial:RawMaterial): Observable<RawMaterial>{
        return this.http.post<RawMaterial>(this.apiUrl + "/createRawMaterial", rawMaterial)
    }
    
    update(id : number, createRawMaterial : RawMaterial) : Observable<RawMaterial>{
        return this.http.put<RawMaterial>(this.apiUrl + "/" + id, createRawMaterial)
    }
    
    delete(id:number): Observable<any[]>{
        return this.http.delete<any[]>(this.apiUrl + "/" + id);
    }
}