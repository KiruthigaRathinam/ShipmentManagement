import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { 
  Shipment, 
  ShipmentListResponse, 
  ApiResponse, 
  ShipmentQueryParameters
} from '../models/shipment.model';

@Injectable({
  providedIn: 'root'
})
export class ShipmentService {
  
  private readonly apiUrl = 'https://localhost:44394/api'; // backend API URL

  constructor(private http: HttpClient) {}

  getShipments(params: ShipmentQueryParameters): Observable<ApiResponse<ShipmentListResponse>> {
    let httpParams = new HttpParams()
      .set('page', params.page.toString())
      .set('pageSize', (params.pageSize || 10).toString());

    if (params.mainModality) {
      httpParams = httpParams.set('mainModality', params.mainModality);
    }

    if (params.references?.length) {
      params.references.forEach(ref => {
        httpParams = httpParams.append('references', ref);
      });
    }

    if (params.status?.length) {
      params.status.forEach(s => {
        httpParams = httpParams.append('status', s);
      });
    }

    if (params.includeInactiveShipments !== undefined) {
      httpParams = httpParams.set('includeInactiveShipments', params.includeInactiveShipments);
    }

    if (params.modifiedSinceTimeStamp) {
      httpParams = httpParams.set('modifiedSinceTimeStamp', params.modifiedSinceTimeStamp.toString());
    }

    return this.http
      .get<ApiResponse<ShipmentListResponse>>(`${this.apiUrl}/Shipments`, { params: httpParams })
      .pipe(map(res => res));
  }

  getShipmentById(id: string): Observable<ApiResponse<Shipment>> {
    return this.http
      .get<ApiResponse<Shipment>>(`${this.apiUrl}/Shipments/${id}`)
      .pipe(map(res => res));
  }

  getModalityOptions(): string[] {
    return ['maritime', 'air', 'rail', 'truck'];
  }

  getStatusOptions(): string[] {
    return ['notReady', 'ready', 'collected', 'loaded', 'shipped', 'arrived', 'unloaded', 'delivered'];
  }

  getStatusDisplayName(status: string): string {
    const statusMap: Record<string, string> = {
      notReady: 'Not Ready',
      ready: 'Ready',
      collected: 'Collected',
      loaded: 'Loaded',
      shipped: 'Shipped',
      arrived: 'Arrived',
      unloaded: 'Unloaded',
      delivered: 'Delivered'
    };
    return statusMap[status] || status;
  }

  formatUnixTimestamp(timestamp?: number): string {
    if (!timestamp) return '';
    return new Date(timestamp * 1000).toLocaleDateString();
  }
}
