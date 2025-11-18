import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { ShipmentService } from '../../services/shipment.service';
import { ApiShipment, ShipmentQueryParameters, PaginationInfo } from '../../models/shipment.model';

@Component({
  selector: 'app-shipment-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './shipment-list.component.html',
  styleUrls: ['./shipment-list.component.css']
})
export class ShipmentListComponent implements OnInit {

  shipments: ApiShipment[] = [];
  loading = false;
  error: string | null = null;

  selectedModality = '';
  modalityOptions: string[] = [];

  pagination: PaginationInfo = {
    currentPage: 1,
    pageSize: 2,  // Changed to 2 for testing pagination with 5 items
    totalPages: 0,
    totalItems: 0,
    hasNextPage: false,
    hasPreviousPage: false
  };

  constructor(
    private shipmentService: ShipmentService,
    private router: Router
  ) { }

  private resetPagination(): void {
    this.pagination = {
      currentPage: 1,
      pageSize: 2,
      totalPages: 0,
      totalItems: 0,
      hasNextPage: false,
      hasPreviousPage: false
    };
  }

  ngOnInit(): void {
    this.modalityOptions = this.shipmentService.getModalityOptions();
    this.loadShipments();
  }

  loadShipments(): void {
    this.loading = true;
    this.error = null;

    const params: ShipmentQueryParameters = {
      page: this.pagination.currentPage,
      pageSize: this.pagination.pageSize,
      mainModality: this.selectedModality || undefined
    };

    this.shipmentService.getShipments(params).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.shipments = res.data.data;
          this.pagination = res.data.pagination;
        } else {
          this.error = res.message || 'Failed to load shipments';
          this.shipments = [];
          this.resetPagination();
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading shipments:', err);
        this.error = 'Error loading shipments. Please try again.';
        this.loading = false;
        this.shipments = [];
        this.resetPagination();
      }
    });
  }

  onModalityChange(): void {
    this.pagination.currentPage = 1;
    this.loadShipments();
  }

  onPageChange(page: number): void {
    if (page >= 1 && page <= this.pagination.totalPages) {
      this.pagination.currentPage = page;
      this.loadShipments();
    }
  }

  onShipmentClick(shipment: ApiShipment): void {
    this.router.navigate(['/shipment', shipment.id]);
  }

  getPaginationPages(): number[] {
    // Use the totalPages from API response instead of recalculating
    return Array.from({ length: this.pagination.totalPages }, (_, i) => i + 1);
  }

  getEndRange(): number {
    const endRange = this.pagination.currentPage * this.pagination.pageSize;
    return Math.min(endRange, this.pagination.totalItems);
  }

}
