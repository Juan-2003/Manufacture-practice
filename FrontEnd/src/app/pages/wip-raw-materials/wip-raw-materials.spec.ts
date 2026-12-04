import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WipRawMaterials } from './wip-raw-materials';

describe('WipRawMaterials', () => {
  let component: WipRawMaterials;
  let fixture: ComponentFixture<WipRawMaterials>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WipRawMaterials]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WipRawMaterials);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
