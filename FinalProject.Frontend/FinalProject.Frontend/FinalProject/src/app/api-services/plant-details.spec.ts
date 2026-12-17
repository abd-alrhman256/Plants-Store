import { TestBed } from '@angular/core/testing';
import { PlantDetails } from './plant-details';

describe('PlantDetails', () => {
  let service: PlantDetails;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PlantDetails);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
