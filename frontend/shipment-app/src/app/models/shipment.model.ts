// HillebrandGori API Models
export interface Location {
  [key: string]: any;
}

export interface Equipment {
  [key: string]: any;
}

export interface Emission {
  [key: string]: any;
}

export interface Favourite {
  [key: string]: any;
}

export interface LastEvent {
  [key: string]: any;
}

export interface Links {
  href?: string;
  rel?: string;
}

export interface Reference {
  reference: string;
  role: string;
}

export interface Shipment {
  _links: Links;
  id: number;
  modifiedTimeStamp: number;
  shipFromPartyName: string;
  shipFromLocation: Location;
  shipFromLocationStatus: string | null;
  estimatedDepartureDate: string;
  actualDepartureDate: string;
  departureDate: string;
  shipToPartyName: string;
  shipToLocation: Location;
  shipToLocationStatus: string | null;
  estimatedArrivalDate: string;
  actualArrivalDate: string;
  arrivalDate: string;
  soldBy: string;
  soldTo: string;
  lastEvent: LastEvent;
  status: string;
  references: Reference[];
  equipment: Equipment;
  progress: number;
  onTimeStatus: string;
  emission: Emission;
  favourite: Favourite;
  readyDate: string;
  mainModality: string;
}



export type ShipmentStatus = 
  | 'notReady' 
  | 'ready' 
  | 'collected' 
  | 'loaded' 
  | 'shipped' 
  | 'arrived' 
  | 'unloaded' 
  | 'delivered';

export type OnTimeStatus = 'onTime' | 'late';

export interface PagingInfo {
  totalItems: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
  itemsOnPage: number;
  pageNumber: number;
  pageSize: number;
}

export interface HillebrandGoriResponse {
  _pagingInfo: PagingInfo;
  items: Shipment[];
}

// Backend API Response Models (converted from Hillebrand Gori)
export interface ApiShipment {
  id: string;
  mainModality: string;
  origin: string;
  destination: string;
  references: string[];
  status: string;
  createdDate?: Date;
  updatedDate?: Date;
  
  // Additional properties for detailed view
  modifiedTimeStamp: number;
  shipFromPartyName: string;
  shipToPartyName: string;
  soldBy: string;
  soldTo: string;
  progress: number;
  onTimeStatus: string;
  estimatedDepartureDate?: string;
  actualDepartureDate?: string;
  departureDate?: string;
  estimatedArrivalDate?: string;
  actualArrivalDate?: string;
  arrivalDate?: string;
  readyDate?: string;
  references_Detailed: Reference[];
  lastEvent?: any;
}

// Legacy interfaces for compatibility with our current components
export interface PaginationInfo {
  currentPage: number;
  pageSize: number;
  totalPages: number;
  totalItems: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface ShipmentListResponse {
  data: ApiShipment[];
  pagination: PaginationInfo;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message: string;
  errors: string[];
}

export interface ShipmentQueryParameters {
  references?: string[];
  fromCountries?: string[];
  toCountries?: string[];
  shipDateFrom?: string; // date format
  shipDateTo?: string; // date format
  arrivalDateFrom?: string; // date format
  arrivalDateTo?: string; // date format
  status?: ShipmentStatus[];
  includeInactiveShipments?: boolean;
  onTimeStatus?: OnTimeStatus;
  favourite?: boolean;
  units?: 'metric' | 'imperial' | 'imperialUk';
  modifiedSinceTimeStamp?: number;
  sortBy?: string[];
  pageNumber?: number;
  pageSize?: number;
  
  // Legacy fields for backward compatibility
  mainModality?: string;
  page: number;
}
