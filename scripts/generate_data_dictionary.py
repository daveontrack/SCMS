# -*- coding: utf-8 -*-
from reportlab.lib.pagesizes import A4
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import cm
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak

import utils.transport
import utils.session
OUT = "docs/data-dictionary.pdf"

doc = SimpleDocTemplate(OUT, pagesize=A4, leftMargin=1.5*cm, rightMargin=1.5*cm,
                        topMargin=1.5*cm, bottomMargin=1.5*cm)
styles = getSampleStyleSheet()
H1 = ParagraphStyle("H1", parent=styles["Heading1"], fontSize=15, spaceAfter=8)
H2 = ParagraphStyle("H2", parent=styles["Heading2"], fontSize=12, spaceAfter=4, spaceBefore=10)
BODY = ParagraphStyle("BODY", parent=styles["BodyText"], fontSize=9.5, leading=12, spaceAfter=6)
SMALL = ParagraphStyle("SMALL", parent=BODY, fontSize=8.5, leading=10)

story = []
story.append(Paragraph("SCMS Logical Database Schema and Data Dictionary", H1))
story.append(Paragraph("Engine: PostgreSQL (Supabase). Source of truth: EF Core migrations in backend/SCMS.Api/Migrations. "
                       "Types are PostgreSQL types. All primary keys are UUID.", BODY))
story.append(Spacer(1, 4))

# (table_name, description, [(col, type, key, null, default_constraint, description)])
TABLES = [
("Users", "Employee accounts and authentication identities.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the user."),
 ("FullName", "varchar(100)", "", "NOT NULL", "", "Display name of the employee."),
 ("Username", "varchar(50)", "Unique", "NOT NULL", "", "Login username; unique across users."),
 ("Email", "varchar(200)", "Unique (filtered)", "NULL", "", "Optional login/contact email; unique when present."),
 ("PasswordHash", "text", "", "NOT NULL", "", "BCrypt hash of the password; never plaintext."),
 ("Role", "varchar(30)", "", "NOT NULL", "", "User role (Administrator, Manager, Cashier, InventoryStaff)."),
 ("IsActive", "boolean", "", "NOT NULL", "default true", "Whether the account can log in."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Record creation timestamp (UTC)."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp (UTC)."),
 ("TokenVersion", "integer", "", "NOT NULL", "default 0", "Incremented on password change to invalidate tokens."),
]),
("Categories", "Product categories.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the category."),
 ("Name", "varchar(100)", "Unique", "NOT NULL", "", "Category name; unique."),
 ("Description", "varchar(500)", "", "NULL", "", "Optional description."),
 ("IsActive", "boolean", "", "NOT NULL", "default true", "Whether the category is active."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Record creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("Products", "Products sold/purchased, with cached current stock.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the product."),
 ("Sku", "varchar(50)", "Unique", "NOT NULL", "", "Stock keeping unit; unique within business."),
 ("Name", "varchar(200)", "Indexed", "NOT NULL", "", "Product name."),
 ("CategoryId", "uuid", "FK -> Categories.Id", "NOT NULL", "", "Owning category; restrict delete."),
 ("Unit", "varchar(20)", "", "NOT NULL", "", "Unit of measure (e.g., pcs, kg)."),
 ("CostPrice", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Cost price in ETB."),
 ("SellingPrice", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Selling price in ETB."),
 ("CurrentStock", "numeric(18,3)", "", "NOT NULL", "default 0; CHECK >= 0", "Cached current stock quantity."),
 ("LowStockThreshold", "numeric(18,3)", "", "NULL", "CHECK >= 0 if not null", "Threshold for low-stock alerts."),
 ("IsActive", "boolean", "", "NOT NULL", "default true", "Whether product can be sold."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Record creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("Customers", "Customer records for sales tracking.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the customer."),
 ("Name", "varchar(200)", "", "NOT NULL", "", "Customer name."),
 ("Phone", "varchar(30)", "Indexed", "NULL", "", "Phone number; duplicates flagged."),
 ("Address", "varchar(500)", "", "NULL", "", "Optional address."),
 ("Notes", "varchar(1000)", "", "NULL", "", "Optional notes."),
 ("IsActive", "boolean", "", "NOT NULL", "default true", "Whether customer is active."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Record creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("Suppliers", "Supplier records.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the supplier."),
 ("Name", "varchar(200)", "Unique", "NOT NULL", "", "Supplier name; unique."),
 ("ContactPerson", "varchar(100)", "", "NULL", "", "Contact person."),
 ("Phone", "varchar(30)", "", "NULL", "", "Phone number."),
 ("Email", "varchar(200)", "", "NULL", "", "Email address."),
 ("Address", "varchar(500)", "", "NULL", "", "Address."),
 ("Notes", "varchar(1000)", "", "NULL", "", "Notes."),
 ("IsActive", "boolean", "", "NOT NULL", "default true", "Whether supplier is active."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Record creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("StockMovements", "Ledger of all stock changes (source of truth).", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the movement."),
 ("ProductId", "uuid", "FK -> Products.Id", "NOT NULL", "ON DELETE RESTRICT", "Affected product."),
 ("MovementType", "varchar(30)", "Indexed", "NOT NULL", "", "OpeningStock/StockIncrease/StockDecrease/StockCorrection/DamagedGoods/ExpiredGoods/StockReturn/Reversal."),
 ("QuantityChange", "numeric(18,3)", "", "NOT NULL", "CHECK <> 0", "Signed quantity change."),
 ("ReferenceType", "varchar(50)", "Indexed (with ReferenceId)", "NULL", "", "Type of referencing document (Sale/Purchase/Adjustment)."),
 ("ReferenceId", "uuid", "", "NULL", "", "Identifier of referencing document."),
 ("Reason", "varchar(500)", "", "NULL", "", "Reason for adjustment."),
 ("Notes", "varchar(1000)", "", "NULL", "", "Additional notes."),
 ("PerformedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who performed the movement."),
 ("ReversesMovementId", "uuid", "FK -> StockMovements.Id, unique filtered", "NULL", "", "Original movement being reversed (if reversal)."),
 ("CreatedAt", "timestamptz", "Indexed", "NOT NULL", "default NOW()", "Movement timestamp."),
]),
("PurchaseOrders", "Purchase orders to suppliers.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the purchase order."),
 ("PurchaseNumber", "varchar(50)", "Unique", "NOT NULL", "", "Human-readable purchase number."),
 ("SupplierId", "uuid", "FK -> Suppliers.Id", "NOT NULL", "ON DELETE RESTRICT", "Supplier for this purchase."),
 ("Status", "varchar(30)", "Indexed", "NOT NULL", "", "Draft/Ordered/Received/Cancelled."),
 ("PurchaseDate", "timestamptz", "Indexed", "NOT NULL", "", "Purchase date."),
 ("ExpectedDeliveryDate", "timestamptz", "", "NULL", "", "Expected delivery date."),
 ("SupplierInvoiceNumber", "varchar(100)", "", "NULL", "", "Supplier invoice reference."),
 ("Reference", "varchar(100)", "", "NULL", "", "Optional reference."),
 ("Notes", "varchar(1000)", "", "NULL", "", "Notes."),
 ("Subtotal", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Subtotal amount."),
 ("DiscountAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0 and <= Subtotal", "Discount amount."),
 ("TotalAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Total amount."),
 ("CreatedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who created the purchase."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("PurchaseOrderItems", "Line items of a purchase order.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the line item."),
 ("PurchaseOrderId", "uuid", "FK -> PurchaseOrders.Id", "NOT NULL", "ON DELETE CASCADE", "Parent purchase order."),
 ("ProductId", "uuid", "FK -> Products.Id", "NOT NULL", "ON DELETE RESTRICT", "Purchased product."),
 ("OrderedQuantity", "numeric(18,3)", "", "NOT NULL", "CHECK > 0", "Ordered quantity."),
 ("ReceivedQuantity", "numeric(18,3)", "", "NOT NULL", "default 0; CHECK 0..Ordered", "Received quantity."),
 ("UnitCost", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Unit cost in ETB."),
 ("LineTotal", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Line total."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("PurchaseReceivings", "Receiving records against a purchase order.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the receiving record."),
 ("ReceivingNumber", "varchar(50)", "Unique", "NOT NULL", "", "Human-readable receiving number."),
 ("PurchaseId", "uuid", "FK -> PurchaseOrders.Id", "NOT NULL", "ON DELETE CASCADE", "Parent purchase order."),
 ("ReceivedAt", "timestamptz", "", "NOT NULL", "", "Receiving timestamp."),
 ("SupplierDeliveryReference", "varchar(100)", "", "NULL", "", "Supplier delivery reference."),
 ("Notes", "varchar(1000)", "", "NULL", "", "Notes."),
 ("ReceivedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who received."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
]),
("PurchaseReceivingItems", "Line items of a receiving record.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the receiving line item."),
 ("PurchaseReceivingId", "uuid", "FK -> PurchaseReceivings.Id", "NOT NULL", "ON DELETE CASCADE", "Parent receiving record."),
 ("PurchaseItemId", "uuid", "FK -> PurchaseOrderItems.Id", "NOT NULL", "ON DELETE RESTRICT", "Related purchase order item."),
 ("QuantityReceived", "numeric(18,3)", "", "NOT NULL", "CHECK > 0", "Quantity received in this receiving."),
 ("UnitCostSnapshot", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Unit cost snapshot at receiving."),
 ("InventoryMovementId", "uuid", "", "NULL", "", "Linked stock movement (if created)."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
]),
("Sales", "Sales transactions.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the sale."),
 ("SaleNumber", "varchar(50)", "Unique", "NOT NULL", "", "Human-readable sale number."),
 ("CustomerId", "uuid", "FK -> Customers.Id", "NULL", "ON DELETE RESTRICT", "Optional customer."),
 ("Status", "varchar(20)", "Indexed", "NOT NULL", "", "Draft/Completed/Cancelled."),
 ("Subtotal", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Subtotal amount."),
 ("DiscountAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Discount amount."),
 ("TaxAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Tax amount."),
 ("TotalAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Total amount."),
 ("PaidAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Paid amount."),
 ("ChangeAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Change returned."),
 ("DiscountId", "uuid", "FK -> Discounts.Id", "NULL", "ON DELETE SET NULL", "Applied discount (optional)."),
 ("Notes", "varchar(1000)", "", "NULL", "", "Notes."),
 ("SoldByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Cashier/employee who sold."),
 ("CancelledByUserId", "uuid", "FK -> Users.Id", "NULL", "ON DELETE RESTRICT", "Employee who cancelled."),
 ("CancellationReason", "varchar(500)", "", "NULL", "", "Cancellation reason."),
 ("CreatedAt", "timestamptz", "Indexed", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("CompletedAt", "timestamptz", "", "NULL", "", "Completion timestamp."),
 ("CancelledAt", "timestamptz", "", "NULL", "", "Cancellation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("SaleItems", "Line items of a sale.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the sale line item."),
 ("SaleId", "uuid", "FK -> Sales.Id", "NOT NULL", "ON DELETE CASCADE", "Parent sale."),
 ("ProductId", "uuid", "FK -> Products.Id", "NOT NULL", "ON DELETE RESTRICT", "Sold product."),
 ("ProductNameSnapshot", "varchar(200)", "", "NOT NULL", "", "Product name snapshot at sale time."),
 ("Sku", "varchar(50)", "", "NOT NULL", "", "SKU snapshot at sale time."),
 ("Unit", "varchar(20)", "", "NOT NULL", "", "Unit snapshot at sale time."),
 ("Quantity", "numeric(18,3)", "", "NOT NULL", "CHECK > 0", "Quantity sold."),
 ("UnitPrice", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Unit price at sale time."),
 ("UnitCostSnapshot", "numeric(18,2)", "", "NULL", "", "Cost snapshot for margin."),
 ("DiscountAmount", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Line discount amount."),
 ("LineTotal", "numeric(18,2)", "", "NOT NULL", "CHECK >= 0", "Line total."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
]),
("Payments", "Payments applied to a sale.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the payment."),
 ("SaleId", "uuid", "FK -> Sales.Id", "NOT NULL", "ON DELETE CASCADE", "Parent sale."),
 ("PaymentMethod", "varchar(20)", "Indexed", "NOT NULL", "", "Cash/BankTransfer/Telebirr/Chapa."),
 ("Amount", "numeric(18,2)", "", "NOT NULL", "CHECK > 0", "Payment amount."),
 ("ReferenceNumber", "varchar(100)", "", "NULL", "", "Reference/transaction id for non-cash."),
 ("PaymentStatus", "varchar(20)", "Indexed", "NOT NULL", "", "Pending/Completed/Failed."),
 ("ReceivedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who received payment."),
 ("PaidAt", "timestamptz", "", "NOT NULL", "", "Payment timestamp."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("IdempotencyKey", "varchar(100)", "Unique (per sale, filtered)", "NULL", "", "Idempotency key to prevent duplicate payments."),
]),
("AuditLogs", "Audit trail of system actions.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the audit entry."),
 ("UserId", "uuid", "FK -> Users.Id", "NULL", "ON DELETE SET NULL", "Actor user (if still exists)."),
 ("Username", "varchar(100)", "", "NULL", "", "Actor username snapshot."),
 ("Action", "varchar(100)", "", "NOT NULL", "", "Action performed."),
 ("EntityType", "varchar(100)", "Indexed", "NOT NULL", "", "Type of entity affected."),
 ("EntityId", "varchar(100)", "Indexed (with EntityType)", "NULL", "", "Identifier of affected entity."),
 ("Timestamp", "timestamptz", "Indexed", "NOT NULL", "default NOW()", "Action timestamp."),
 ("Success", "boolean", "", "NOT NULL", "default true", "Whether action succeeded."),
 ("RequestId", "varchar(100)", "", "NULL", "", "Correlation request id."),
 ("IpAddress", "varchar(50)", "", "NULL", "", "Client IP address."),
 ("Metadata", "jsonb", "", "NULL", "", "Additional structured metadata."),
]),
("CustomerActivities", "CRM activity records per customer.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the activity."),
 ("CustomerId", "uuid", "FK -> Customers.Id", "NOT NULL", "ON DELETE RESTRICT", "Related customer."),
 ("ActivityType", "varchar(50)", "", "NOT NULL", "", "Type of activity (Note/Call/Email/Meeting/Task)."),
 ("Subject", "varchar(200)", "", "NOT NULL", "", "Subject of activity."),
 ("Description", "varchar(2000)", "", "NULL", "", "Detailed description."),
 ("ActivityDate", "timestamptz", "Indexed", "NOT NULL", "", "Activity date."),
 ("CreatedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who created."),
 ("AssignedToUserId", "uuid", "FK -> Users.Id", "NULL", "ON DELETE SET NULL", "Assigned employee."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
]),
("LoyaltyAccounts", "Loyalty points account per customer (1:1).", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the loyalty account."),
 ("CustomerId", "uuid", "FK -> Customers.Id, unique", "NOT NULL", "ON DELETE RESTRICT", "Owning customer."),
 ("PointsBalance", "integer", "", "NOT NULL", "default 0", "Current points balance."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("LoyaltyTransactions", "Loyalty point movements.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the transaction."),
 ("LoyaltyAccountId", "uuid", "FK -> LoyaltyAccounts.Id", "NOT NULL", "ON DELETE RESTRICT", "Related loyalty account."),
 ("SaleId", "uuid", "FK -> Sales.Id", "NULL", "ON DELETE SET NULL", "Related sale (if any)."),
 ("Type", "varchar(30)", "", "NOT NULL", "", "Earn/Redeem/Adjustment/Expiry."),
 ("Points", "integer", "", "NOT NULL", "", "Signed points change."),
 ("CreatedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who created."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
]),
("Discounts", "Discount rules applicable to products/categories.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the discount."),
 ("Name", "varchar(200)", "", "NOT NULL", "", "Discount name."),
 ("Type", "varchar(30)", "", "NOT NULL", "", "Percentage/Amount."),
 ("Scope", "varchar(30)", "", "NOT NULL", "", "Sale/Product/Category."),
 ("Value", "numeric(18,4)", "", "NOT NULL", "CHECK > 0", "Discount value."),
 ("ProductId", "uuid", "FK -> Products.Id", "NULL", "ON DELETE SET NULL", "Target product (if product scope)."),
 ("CategoryId", "uuid", "FK -> Categories.Id", "NULL", "ON DELETE SET NULL", "Target category (if category scope)."),
 ("StartDate", "timestamptz", "", "NOT NULL", "default NOW()", "Discount start."),
 ("EndDate", "timestamptz", "", "NOT NULL", "default NOW()+30d", "Discount end."),
 ("IsActive", "boolean", "", "NOT NULL", "default true", "Whether discount is active."),
 ("MaxDiscount", "numeric(18,4)", "", "NULL", "", "Maximum discount cap."),
 ("CreatedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who created."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
]),
("CustomerFeedbacks", "Customer feedback records.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the feedback."),
 ("CustomerId", "uuid", "FK -> Customers.Id", "NOT NULL", "ON DELETE RESTRICT", "Related customer."),
 ("Type", "varchar(30)", "", "NOT NULL", "", "Feedback/Complaint/Suggestion."),
 ("Subject", "varchar(200)", "", "NOT NULL", "", "Subject."),
 ("Description", "varchar(2000)", "", "NOT NULL", "", "Description."),
 ("Rating", "integer", "", "NULL", "", "Optional rating (1-5)."),
 ("Category", "varchar(30)", "", "NOT NULL", "", "Feedback category."),
 ("Status", "varchar(30)", "Indexed", "NOT NULL", "", "Open/InProgress/Resolved/Closed."),
 ("ResolutionNotes", "varchar(2000)", "", "NULL", "", "Resolution notes."),
 ("AssignedToUserId", "uuid", "FK -> Users.Id", "NULL", "ON DELETE SET NULL", "Assigned employee."),
 ("CreatedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who created."),
 ("CreatedAt", "timestamptz", "Indexed", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
 ("ResolvedAt", "timestamptz", "", "NULL", "", "Resolution timestamp."),
]),
("FollowUps", "Follow-up tasks on customer feedback.", [
 ("Id", "uuid", "PK", "NOT NULL", "default gen_random_uuid()", "Unique identifier of the follow-up."),
 ("CustomerId", "uuid", "FK -> Customers.Id", "NOT NULL", "ON DELETE RESTRICT", "Related customer."),
 ("Title", "varchar(200)", "", "NOT NULL", "", "Follow-up title."),
 ("Description", "varchar(2000)", "", "NULL", "", "Description."),
 ("AssignedToUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Assigned employee."),
 ("CreatedByUserId", "uuid", "FK -> Users.Id", "NOT NULL", "ON DELETE RESTRICT", "Employee who created."),
 ("DueDate", "timestamptz", "Indexed", "NOT NULL", "", "Due date."),
 ("Priority", "varchar(20)", "", "NOT NULL", "", "Low/Medium/High."),
 ("Status", "varchar(20)", "Indexed", "NOT NULL", "", "Pending/Completed/Cancelled."),
 ("CompletionNotes", "varchar(2000)", "", "NULL", "", "Completion notes."),
 ("CreatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Creation timestamp."),
 ("UpdatedAt", "timestamptz", "", "NOT NULL", "default NOW()", "Last update timestamp."),
 ("CompletedAt", "timestamptz", "", "NULL", "", "Completion timestamp."),
 ("CancelledAt", "timestamptz", "", "NULL", "", "Cancellation timestamp."),
]),
]

for name, desc, cols in TABLES:
    story.append(Paragraph(f"Table: {name}", H2))
    story.append(Paragraph(desc, BODY))
    data = [["Column", "Type", "Key", "Nullability", "Default / Constraints", "Description"]]
    for col, typ, key, null, default, dsc in cols:
        data.append([col, typ, key, null, default, dsc])
    t = Table(data, colWidths=[2.6*cm, 2.2*cm, 2.4*cm, 1.6*cm, 3.0*cm, 5.2*cm], repeatRows=1)
    t.setStyle(TableStyle([
        ("BACKGROUND", (0, 0), (-1, 0), colors.lightgrey),
        ("FONTNAME", (0, 0), (-1, 0), "Helvetica-Bold"),
        ("FONTSIZE", (0, 0), (-1, -1), 7.5),
        ("GRID", (0, 0), (-1, -1), 0.3, colors.grey),
        ("VALIGN", (0, 0), (-1, -1), "TOP"),
    ]))
    story.append(t)
    story.append(Spacer(1, 6))

doc.build(story)
print("Generated", OUT)

# Generate markdown data dictionary
md = []
md.append("# SCMS Logical Database Schema and Data Dictionary\n")
md.append("Engine: PostgreSQL (Supabase). Source of truth: EF Core migrations in `backend/SCMS.Api/Migrations`.\n")
md.append("All primary keys are UUID. Types are PostgreSQL types.\n")
for name, desc, cols in TABLES:
    md.append(f"## Table: {name}\n")
    md.append(f"{desc}\n")
    md.append("| Column | Type | Key | Nullability | Default / Constraints | Description |")
    md.append("| --- | --- | --- | --- | --- | --- |")
    for col, typ, key, null, default, dsc in cols:
        md.append(f"| {col} | {typ} | {key} | {null} | {default} | {dsc} |")
    md.append("")
open("docs/database/data-dictionary.md","w",encoding="utf-8").write("\n".join(md))
print("Generated docs/database/data-dictionary.md")
