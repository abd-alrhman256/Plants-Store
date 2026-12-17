
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Product } from '../../api-services/product';
import { PlantType } from '../../api-services/plant-type';
import { LightRequirement } from '../../api-services/light-requirement';
import { WateringFrequency } from '../../api-services/watering-frequencies';
import { RouterLink, RouterLinkActive } from '@angular/router';
@Component({  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './admin.html',
  styleUrl: './admin.css'
})
export class Admin implements OnInit {

  products: any[] = [];
  plantTypes: any[] = [];
lights: any[] = [];
waterings: any[] = [];

  selectedProductId: number | null = null;

  isLoading = false;
  isSaving = false;

  successMessage = '';
  errorMessage = '';

  // IMAGE UPLOAD
  selectedImage: File | null = null;
  imagePreview: string | null = null;

  
productForm = new FormGroup({
  categoryId: new FormControl<number | null>(null, Validators.required),
  name: new FormControl('', Validators.required),
  description: new FormControl(''),
  price: new FormControl<number | null>(null, [
    Validators.required,
    Validators.min(0)
  ]),
  imageUrl: new FormControl(''),

  isPlant: new FormControl(false),

  // Plant details
  plantTypeId: new FormControl<number | null>(null),
  lightId: new FormControl<number | null>(null),
  wateringId: new FormControl<number | null>(null),
  matureHeightCm: new FormControl<number | null>(null),
  petSafe: new FormControl<boolean | null>(null),
  careInstructions: new FormControl(''),

  isFeatured: new FormControl(false),
  isActive: new FormControl(true)
});


  constructor(
    private productService: Product,
    private plantTypeService: PlantType,
  private lightService: LightRequirement,
  private wateringService: WateringFrequency,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  this.loadPlantTypes();
  this.loadLights();
  this.loadWaterings();
  }

  loadProducts(): void {
  this.isLoading = true;

  this.productService.getProducts().subscribe({
    next: (response: any[]) => {
      this.products = response;
      this.isLoading = false;
      this.cdr.markForCheck();
    },
    error: (error) => {
      console.error(error);
      this.errorMessage = 'Could not load products.';
      this.isLoading = false;
      this.cdr.markForCheck();
    }
  });
}

  // LOAD ALL PRODUCTS
  loadPlantTypes(): void {
  this.plantTypeService.getAllPlantTypes().subscribe({
    next: (data) => {
      this.plantTypes = data;
      this.cdr.markForCheck();
    },
    error: (error) => {
      console.error('Error loading plant types:', error);
    }
  });
}

loadLights(): void {
  this.lightService.getAllLights().subscribe({
    next: (data) => {
      this.lights = data;
      this.cdr.markForCheck();
    },
    error: (error) => {
      console.error('Error loading lights:', error);
    }
  });
}

loadWaterings(): void {
  this.wateringService.getAllWaterings().subscribe({
    next: (data) => {
      this.waterings = data;
      this.cdr.markForCheck();
    },
    error: (error) => {
      console.error('Error loading watering frequencies:', error);
    }
  });
}

  // SELECT IMAGE
  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];

    const allowedTypes = [
      'image/jpeg',
      'image/png',
      'image/webp'
    ];

    if (!allowedTypes.includes(file.type)) {
      this.errorMessage = 'Please select a JPG, PNG or WEBP image.';
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.errorMessage = 'Image size must not exceed 5 MB.';
      input.value = '';
      return;
    }

    this.selectedImage = file;

    if (this.imagePreview?.startsWith('blob:')) {
      URL.revokeObjectURL(this.imagePreview);
    }

    this.imagePreview = URL.createObjectURL(file);
    this.errorMessage = '';
  }

  // SAVE PRODUCT
  saveProduct(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.successMessage = '';
    this.errorMessage = '';

    // Upload image first if a new image was selected
    if (this.selectedImage) {
      this.productService.uploadImage(this.selectedImage).subscribe({
        next: (response) => {
          this.productForm.patchValue({
            imageUrl: response.imageUrl
          });

          this.saveProductData();
        },
        error: (error) => {
          console.error(error);
          this.errorMessage = 'Could not upload image.';
          this.isSaving = false;
          this.cdr.markForCheck();
        }
      });
    } else {
      // Keep the existing image URL if no new image was selected
      this.saveProductData();
    }
  }

  // CREATE OR UPDATE PRODUCT AFTER IMAGE UPLOAD
  private saveProductData(): void {
    const formValue = this.productForm.getRawValue();

    const productData = {
  categoryId: Number(formValue.categoryId),
  name: formValue.name,
  description: formValue.description,
  price: Number(formValue.price),
  imageUrl: formValue.imageUrl,
  isPlant: formValue.isPlant,
  isFeatured: formValue.isFeatured,
  isActive: formValue.isActive,

  plantDetail: formValue.isPlant ? {
    plantTypeId: formValue.plantTypeId,
    lightId: formValue.lightId,
    wateringId: formValue.wateringId,
    careInstructions: formValue.careInstructions,
    matureHeightCm: formValue.matureHeightCm,
    petSafe: formValue.petSafe
  } : null
};

    const product = this.selectedProductId === null
      ? productData
      : { ...productData, productId: this.selectedProductId };

    const isNewProduct = this.selectedProductId === null;

    const request = isNewProduct
      ? this.productService.createProduct(product)
      : this.productService.updateProduct(product);

    request.subscribe({
      next: () => {
        this.successMessage = isNewProduct
          ? 'Product added successfully!'
          : 'Product updated successfully!';

        this.finishSaving();
      },
      error: (error) => {
        console.error(error);

        this.errorMessage = isNewProduct
          ? 'Could not add product.'
          : 'Could not update product.';

        this.isSaving = false;
        this.cdr.markForCheck();
      }
    });
  }

  private finishSaving(): void {
    this.isSaving = false;
    this.resetForm();
    this.loadProducts();
    this.cdr.markForCheck();
  }

  // EDIT PRODUCT
  editProduct(product: any): void {
    this.selectedProductId = Number(product.productId);

    this.productForm.patchValue({
      categoryId: Number(product.categoryId),
      name: product.name,
      description: product.description,
      price: product.price,
      imageUrl: product.imageUrl,
      isPlant: product.isPlant,
      isFeatured: product.isFeatured,
      isActive: product.isActive
    });

    this.selectedImage = null;

    this.imagePreview = product.imageUrl
      ? `https://localhost:7128/${product.imageUrl}`
      : null;

    this.successMessage = '';
    this.errorMessage = '';

    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  // DELETE PRODUCT
  deleteProduct(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to delete this product?'
    );

    if (!confirmed) return;

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully!';
        this.loadProducts();
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Could not delete product.';
        this.cdr.markForCheck();
      }
    });
  }

  // CLEAR FORM
  
resetForm(): void {
  this.selectedProductId = null;
  this.selectedImage = null;

  if (this.imagePreview?.startsWith('blob:')) {
    URL.revokeObjectURL(this.imagePreview);
  }

  this.imagePreview = null;

  this.productForm.reset({
    categoryId: null,
    name: '',
    description: '',
    price: null,
    imageUrl: '',
    isPlant: false,
    plantTypeId: null,
    lightId: null,
    wateringId: null,
    matureHeightCm: null,
    petSafe: null,
    careInstructions: '',
    isFeatured: false,
    isActive: true
  });
}

  get selectedPlantType(): any {
  const id = this.productForm.controls.plantTypeId.value;

  return this.plantTypes.find(
    item => Number(item.plantTypeId) === Number(id)
  );
}

get selectedWatering(): any {
  const id = this.productForm.controls.wateringId.value;

  return this.waterings.find(
    item => Number(item.wateringId) === Number(id)
  );
}
}
