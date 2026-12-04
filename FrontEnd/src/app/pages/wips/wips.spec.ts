import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Wips } from './wips';

describe('Wips', () => {
  let component: Wips;
  let fixture: ComponentFixture<Wips>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Wips]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Wips);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
