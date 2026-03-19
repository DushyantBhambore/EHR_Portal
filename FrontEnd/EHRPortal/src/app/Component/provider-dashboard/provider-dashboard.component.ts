import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatIconTestingModule } from '@angular/material/icon/testing';

@Component({
  selector: 'app-provider-dashboard',
  standalone: true,
  imports: [
    RouterOutlet,RouterLink,MatToolbarModule,
    CommonModule,MatIconTestingModule,MatIconModule,MatMenuModule
  ],
  templateUrl: './provider-dashboard.component.html',
  styleUrl: './provider-dashboard.component.css'
})
export class ProviderDashboardComponent implements OnInit {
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
    this.router.navigate(['/provider-dashboard/appoinment-list']);
  }

}
