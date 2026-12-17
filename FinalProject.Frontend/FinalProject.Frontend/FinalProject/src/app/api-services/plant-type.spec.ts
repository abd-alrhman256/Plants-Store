import { TestBed } from '@angular/core/testing';
import { PlantType } from './plant-type';

describe('PlantType', () => {
  let service: PlantType;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PlantType);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
