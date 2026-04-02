import { ComponentFixture, TestBed } from '@angular/core/testing';

import { KbEditorComponent } from './kb-editor.component';

describe('KbEditorComponent', () => {
  let component: KbEditorComponent;
  let fixture: ComponentFixture<KbEditorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [KbEditorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(KbEditorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
