import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { Wip } from "../models/wip.model";
import { Injectable } from "@angular/core";

@Injectable({
    providedIn: "root"
})

export class WipService{
    private apiUrl = "http://localhost:5282/api/wip";
    
    constructor(private http: HttpClient) {}
    
    getAll() : Observable<Wip[]>{
        return this.http.get<Wip[]>(this.apiUrl + "/getAllWips")
    }

    getOperationTypes() : Observable<string[]>{
        return this.http.get<string[]>(this.apiUrl + "/getOperationTypes")
    }

    getStatusTypes() : Observable<string[]>{
        return this.http.get<string[]>(this.apiUrl + "/getStatusTypes")
    }
    
    create(wip : Wip) : Observable<Wip>{
        return this.http.post<Wip>(this.apiUrl + "/CreateWip", wip);
    } 
    
    update(id : number, wip : Wip) : Observable<Wip>{
        return this.http.put<Wip>(this.apiUrl + "/" + id, wip);
    }
    
    delete(id : number) : Observable<any[]>{
        return this.http.delete<any[]>(this.apiUrl + "/" + id);
    }

}