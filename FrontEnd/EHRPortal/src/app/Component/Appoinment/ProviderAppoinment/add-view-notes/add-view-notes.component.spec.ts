import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddViewNotesComponent } from './add-view-notes.component';

describe('AddViewNotesComponent', () => {
  let component: AddViewNotesComponent;
  let fixture: ComponentFixture<AddViewNotesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddViewNotesComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AddViewNotesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
