
import { Component, OnInit, ChangeDetectorRef  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PlantDetails as PlantDetailsService } from '../api-services/plant-details';

@Component({
  selector: 'app-plant-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './plant-details.html',
  styleUrl: './plant-details.css'
})
export class PlantDetails implements OnInit {

  plant: any = null;
  isLoading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private plantDetailsService: PlantDetailsService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
  const id = Number(this.route.snapshot.paramMap.get('id'));

  console.log('Product ID from URL:', id);

  if (!id || isNaN(id)) {
    this.errorMessage = 'Invalid plant ID.';
    this.isLoading = false;
    return;
  }

  this.plantDetailsService.getPlantDetailsByProductId(id).subscribe({

    next: (response: any[]) => {
      console.log('API Response:', response);

      this.plant = response && response.length > 0
        ? response[0]
        : null;

      if (!this.plant) {
        this.errorMessage = 'Plant details not found.';
      }

      this.isLoading = false;
      this.cdr.detectChanges();
    },

    error: (error) => {
      console.error('Plant Details API Error:', error);

      this.errorMessage = 'Could not load plant details.';
      this.isLoading = false;
      this.cdr.detectChanges();
    }

  });
}
}
