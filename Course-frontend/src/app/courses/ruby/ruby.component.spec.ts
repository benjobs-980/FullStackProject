import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RubyComponent } from './ruby.component';

describe('RubyComponent', () => {
  let component: RubyComponent;
  let fixture: ComponentFixture<RubyComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RubyComponent]
    });
    fixture = TestBed.createComponent(RubyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
