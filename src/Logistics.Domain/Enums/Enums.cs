namespace Logistics.Domain.Enums;

public enum UserRole { Client, Driver, Operator, Admin }
public enum ShipmentStatus { Created, Assigned, InTransit, Delivered, PendingReview, Incident, Cancelled }
public enum ShipmentPriority { Low, Normal, High, Urgent }
public enum ValidationResult { Approved, Rejected }
