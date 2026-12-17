import { TestBed } from '@angular/core/testing';
import { PlantCare } from './plant-care';

describe('PlantCare', () => {
  let service: PlantCare;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PlantCare);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
