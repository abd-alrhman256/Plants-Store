
import { TestBed } from '@angular/core/testing';
import { WateringFrequency } from './watering-frequencies';

describe('WateringFrequency', () => {
  let service: WateringFrequency;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(WateringFrequency);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
