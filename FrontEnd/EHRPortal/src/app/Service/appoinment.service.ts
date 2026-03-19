import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AppoinmentService {

  patientappoinmenturl ='https://localhost:7161/api/Appoinment/PatientAppoinment'

  getallspecialisationurl ='https://localhost:7161/api/Specialisation/GetAllSpecialisation'

  getproviderbyidurl = 'https://localhost:7161/api/Appoinment/GetAllProviderAppoinment'

  getallproviderurl ='https://localhost:7161/api/Appoinment/GetAllProvider'

  getallpatienturl = 'https://localhost:7161/api/Appoinment/GetAllPatientQuery'

  getallappoinmentpatienturl = 'https://localhost:7161/api/Appoinment/GetPatientAppoinment'

  getallappoinmentproviderurl = 'https://localhost:7161/api/Appoinment/GetAllProviderAppoinment'

  getbyappoinmentidurl ='https://localhost:7161/api/Appoinment/GetByIdAppoinment'

  soapnotesurl = 'https://localhost:7161/api/Appoinment/AddSoapNotes'



  http = inject(HttpClient)
  constructor() { }




  patientappoinment(data :any){
    return this.http.post(this.patientappoinmenturl,data)
  }

  getallspecialisation(){
    return this.http.get(this.getallspecialisationurl)
  }

  getproviderbyid(id :number){
    return this.http.get(this.getproviderbyidurl+'/'+id)
  }

  getallProvider()
  {
    return this.http.get(this.getallproviderurl)
  }

  getallpatientappoinment(id:number){
    return this.http.get(this.getallappoinmentpatienturl+'/'+id)
  }

  getallcurrentappoinment(id:number){
    return this.http.get(this.getallappoinmentproviderurl+'/'+id)
  }

  getallpatient()
  {
    return this.http.get(this.getallpatienturl)
  }

  getbyappoinmentid(id : number)
  {
    return this.http.get(this.getbyappoinmentidurl+'/'+id);
  }


  addsoapnotes(data:any)
  {
    return this.http.post(this.soapnotesurl,data)
  }

}
