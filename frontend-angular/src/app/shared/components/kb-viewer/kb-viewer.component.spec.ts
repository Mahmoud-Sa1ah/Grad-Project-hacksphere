import { ComponentFixture, TestBed } from '@angular/core/testing';

import { KbViewerComponent } from './kb-viewer.component';

describe('KbViewerComponent', () => {
  let component: KbViewerComponent;
  let fixture: ComponentFixture<KbViewerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [KbViewerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(KbViewerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
