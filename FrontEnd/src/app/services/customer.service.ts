import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Customer } from "../models/customer.model";

@Injectable({
    providedIn: 'root'
})

export class CustomerService{
    private apiUrl = "http://localhost:5282/api/customer";

    constructor(private http: HttpClient) {}

    getAll(): Observable<Customer[]>{
        return this.http.get<any[]>(this.apiUrl + "/getAllCustomers")
    }
    
    create(customer:Customer): Observable<Customer>{
        return this.http.post<Customer>(this.apiUrl + "/CreateCustomer", customer)
    }
    
    update(id : number, customer : Customer) : Observable<Customer>{
        return this.http.put<Customer>(this.apiUrl + "/" + id, customer)
    }
    
    delete(id:number): Observable<any[]>{
        return this.http.delete<any[]>(this.apiUrl + "/" + id);
    }


}