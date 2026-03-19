import { Component, inject, OnInit } from '@angular/core';
import { AppoinmentService } from '../../../../Service/appoinment.service';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { CommonModule, DatePipe } from '@angular/common';

@Component({
  selector: 'app-get-patient-appoinment',
  standalone: true,
  imports: [MatButtonModule,
    MatCardModule,
    CommonModule,

  ],
  templateUrl: './get-patient-appoinment.component.html',
  styleUrl: './get-patient-appoinment.component.css'
})
export class GetPatientAppoinmentComponent implements OnInit {
  

  userdata = JSON.parse(sessionStorage.getItem('logindata') || '{}');

  id = this.userdata.userId
  service = inject(AppoinmentService)
  providerbyspecialisationdata : any
  specialisationdata : any
  appoinmentdata : any

  ngOnInit(): void {

    this.getallappoinment()
    this.getallprovider()
    this.getallspecialisation()
  }


  getallappoinment(): void {
    this.service.getallpatientappoinment(this.id).subscribe((res: any) => {
      this.appoinmentdata = res.data;
      console.log(this.appoinmentdata);
    })
  }

  getallprovider()
{
  this.service.getallProvider().subscribe((res: any) => {
    this.providerbyspecialisationdata = res.data;
    console.log(this.providerbyspecialisationdata)
  });
}

getallspecialisation()
{
  this.service.getallspecialisation().subscribe((res : any) => {
   console.log(res);
   this.specialisationdata = res;
   console.log(this.specialisationdata);
  })
}




}
