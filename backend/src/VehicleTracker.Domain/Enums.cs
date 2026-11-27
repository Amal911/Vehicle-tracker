namespace VehicleTracker.Domain;

public enum VehicleType { Car, Bike }

public enum FuelType { Petrol, Diesel, CNG, Electric, Hybrid }

public enum ServiceType { Periodic, Repair, Accident, Other }

public enum FuelUnit { Litre, KWh, Kg }

public enum DocumentType { RC, Insurance, PUC, Permit, Loan, Other }

public enum ExpenseCategory { Toll, Parking, Fine, Accessory, Wash, Other }

public enum ReminderSource { Document, Service, Custom }

public enum AttachmentEntityType { Vehicle, Service, Document, Expense, Fuel }
