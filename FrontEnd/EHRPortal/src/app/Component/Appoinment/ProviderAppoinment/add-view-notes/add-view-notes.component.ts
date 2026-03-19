import { Component, inject, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogActions, MatDialogClose, MatDialogContent, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';

@Component({
  selector: 'app-add-view-notes',
  standalone: true,
  imports: [MatDialogContent,
    MatDialogTitle,
    MatDialogActions,
    MatButtonModule,
    MatDialogClose
  ],
  templateUrl: './add-view-notes.component.html',
  styleUrl: './add-view-notes.component.css'
})
export class AddViewNotesComponent implements OnInit {
 
  dialogRef!: MatDialogRef<AddViewNotesComponent>;

      dialog = inject(MatDialog);

      onClose() {
        this.dialogRef.close();
      }

      ngOnInit(): void {
        
      }
      
}
