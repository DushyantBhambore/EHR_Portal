import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-patient-dashboard',
  standalone: true,
  imports: [
       MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule,
    MatTooltipModule,
    RouterModule,
    CommonModule
  ],
  templateUrl: './patient-dashboard.component.html',
  styleUrl: './patient-dashboard.component.css'
})
export class PatientDashboardComponent {

  dropdownOpen = false;

  name = JSON.parse(sessionStorage.getItem('logindata') || '{}');
  profile = this.name.imageFile;

  ngOnInit(){
   console.log(this.profile)
  }

 router = inject(Router)
 onLogOut(){
   localStorage.removeItem('token');
   this.router.navigateByUrl('login');
 }

 toggleDropdown() { this.dropdownOpen = !this.dropdownOpen; }


   onLogoClick(): void {
    this.router.navigate(['/patient-dashboard/appoinment-list']);
  }
}
