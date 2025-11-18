import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ShipmentService } from '../../services/shipment.service';
import { Shipment } from '../../models/shipment.model';

@Component({
  selector: 'app-shipment-detail',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './shipment-detail.component.html',
  styleUrls: ['./shipment-detail.component.css']
})
export class ShipmentDetailComponent implements OnInit {
  shipment: Shipment | null = null;
  loading = false;
  error: string | null = null;
  shipmentId: string = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private shipmentService: ShipmentService
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.shipmentId = params['id'];
      if (this.shipmentId) {
        this.loadShipmentDetails();
      }
    });
  }

  loadShipmentDetails(): void {
    this.loading = true;
    this.error = null;

    this.shipmentService.getShipmentById(this.shipmentId).subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.shipment = response.data;
        } else {
          this.error = response.message || 'Failed to load shipment details';
        }
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Error loading shipment details. Please try again.';
        this.loading = false;
        console.error('Error loading shipment details:', err);
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/shipments']);
  }

  formatUnixTimestamp(timestamp: number | undefined): string {
    if (!timestamp) return 'N/A';
    return new Date(timestamp * 1000).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  formatISODate(dateString: string | undefined): string {
    if (!dateString) return 'N/A';
    try {
      const date = new Date(dateString);
      return date.toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
      });
    } catch {
      return 'Invalid Date';
    }
  }
}
