
import { HttpClient,HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
@Injectable({
 providedIn :'root'
}
)

export class Profile {
    constructor(private http:HttpClient){}
    private url='https://localhost:7128/api/Admin/Getbyusername';
    private urlupdat='https://localhost:7128/api/Admin';
    private urlupdatpassword='https://localhost:7128/api/Admin/Updetpassword';

    getbyadminusername(name:string):Observable<any>{
       return this.http.get<any>(`${this.url}/${name}`);
    }
    updatadmin(admin:any):Observable<any> {
     return this.http.put(this.urlupdat,admin); 
    }
    updatpasswprd(id:number,newpassword:string,oldpassword:string):Observable<any>{
       const  parametr=new HttpParams();
        parametr .set('id', String(id));
        parametr .set('oldPassword', oldpassword);
        parametr .set('newPassword', newpassword);
      return this.http.put(this.urlupdatpassword,parametr);
    }


      


}
