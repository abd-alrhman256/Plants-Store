import { TestBed } from '@angular/core/testing';
import { ProductSpecs } from './product-specs';

describe('ProductSpecs', () => {
  let service: ProductSpecs;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProductSpecs);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
