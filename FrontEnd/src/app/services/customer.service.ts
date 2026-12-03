import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Customer } from "../pages/customers/customers";

@Injectable({
    providedIn: 'root'
})

export class CustomerService{
    private apiUrl = "http://localhost:5282/api/customer";

    constructor(private http: HttpClient) {}

    getAll(): Observable<Customer[]>{
        return this.http.get<any[]>(this.apiUrl + "/getAllCustomers")
    }
    
    delete(id:number): Observable<any[]>{
        return this.http.delete<any[]>(this.apiUrl + "/" + id);
    }
}