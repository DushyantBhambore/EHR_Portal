import { Component, inject, OnInit, ViewChild } from '@angular/core';
import { AppoinmentService } from '../../../../Service/appoinment.service';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { CommonModule } from '@angular/common';
import { MatDialog, MatDialogActions, MatDialogContent } from '@angular/material/dialog';
import { AddViewNotesComponent } from '../add-view-notes/add-view-notes.component';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormField, MatLabel } from '@angular/material/form-field';
@Component({
  selector: 'app-get-provider-appoinment',
  standalone: true,
  imports: [
    MatButtonModule,
        MatCardModule,
        CommonModule,
        MatDialogContent,
        ReactiveFormsModule,
        MatFormField,
        MatLabel
   
  ],
  templateUrl: './get-provider-appoinment.component.html',
  styleUrl: './get-provider-appoinment.component.css'
})
export class GetProviderAppoinmentComponent   implements OnInit {


  soapnotesform : FormGroup<any> = new FormGroup({})

   userdata = JSON.parse(sessionStorage.getItem('logindata') || '{}');
  
    id = this.userdata.userId
    service = inject(AppoinmentService)
    appoinmentdata  : any
    getallpatientdata : any

   getdata : any
  constructor(private dialog: MatDialog, private fb : FormBuilder) {}


    @ViewChild('dialogTemplate') dialogTemplate: any;
    ngOnInit(): void {

      this.getallappoinment()
      this.getallpatient()
     
    }


    


    getallappoinment()
    {
      this.service.getallcurrentappoinment(this.id).subscribe((res: any) => {
        this.appoinmentdata = res.data;
        console.log(this.appoinmentdata)
      });
    }

    getallpatient(){
      this.service.getallpatient().subscribe((res: any) => {
        console.log(res);
        this.getallpatientdata = res.data;

      });
    }

  appointmentData: any;

  appid!: number 
  setform(): void {

    this.soapnotesform = this.fb.group({
      appointmentId: [this.getdata.appoinemntId, Validators.required],
      subjective: ['', Validators.required],
      objective: ['', Validators.required],
      assessment: ['', Validators.required],
      plan: ['', Validators.required]
    });
  }
  

  openDialog(id : number) {
    this.service.getbyappoinmentid(id).subscribe({
      next:(res:any)=>{
        console.log(res.data)
        this.getdata = res.data
        console.log(this.getdata)
        
       this.appid= this.getdata.appoinemntId
       console.log(this.appid)
       this.setform();

      }
    })
    const dialogRef = this.dialog.open(this.dialogTemplate, {
      
      width: '800px',
    
    });

    dialogRef.afterClosed().subscribe((result) => {
      console.log(`Dialog result: ${result}`);
    });
  }

  closeDialog() {
    this.dialog.closeAll();
  }



 submitsoapnotes()
 {

  this.service.addsoapnotes(this.soapnotesform.value).subscribe({
    next:(res:any)=>
    {
      if(res.statusCode===200)
      {
      console.log("success",res);

      }
      else{
        console.log("i am error in soapnotes", res)
      }
    },
    error:(err:any)=>{
      console.log('i am direct error  ')
    }

  })

 }



}
