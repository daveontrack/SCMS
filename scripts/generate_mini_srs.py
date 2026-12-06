# -*- coding: utf-8 -*-
from reportlab.lib.pagesizes import A4
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import cm
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, KeepTogether
)
from reportlab.graphics.shapes import Drawing, Rect, String, Line, Polygon
from reportlab.graphics import renderPDF

OUT = "docs/mini-srs.pdf"

doc = SimpleDocTemplate(OUT, pagesize=A4, leftMargin=1.8*cm, rightMargin=1.8*cm,
                        topMargin=1.8*cm, bottomMargin=1.8*cm)
styles = getSampleStyleSheet()
H1 = ParagraphStyle("H1", parent=styles["Heading1"], fontSize=16, spaceAfter=8, spaceBefore=12)
H2 = ParagraphStyle("H2", parent=styles["Heading2"], fontSize=13, spaceAfter=6, spaceBefore=10)
H3 = ParagraphStyle("H3", parent=styles["Heading3"], fontSize=11, spaceAfter=4, spaceBefore=8)
BODY = ParagraphStyle("BODY", parent=styles["BodyText"], fontSize=10.5, leading=14, spaceAfter=6)
BULLET = ParagraphStyle("BULLET", parent=BODY, leftIndent=16, bulletIndent=6, spaceAfter=3)
SMALL = ParagraphStyle("SMALL", parent=BODY, fontSize=9, leading=11)

story = []

story.append(Paragraph("Mini Software Requirements Specification (Mini SRS)", H1))
story.append(Paragraph("Sales and Customer Management System (SCMS)", H2))
story.append(Paragraph("Course: Event-Driven Programming | Department of Software Engineering", BODY))
story.append(Paragraph("Prepared for scope approval. Version 1.0 – December 2026.", BODY))
story.append(Spacer(1, 6))

# A. General Objective
# Document control
story.append(Paragraph("Document Control", H2))
dc = [
    ("Document title", "Mini Software Requirements Specification (Mini SRS)"),
    ("Project name", "Sales and Customer Management System (SCMS)"),
    ("Version", "1.1 (final revision)"),
    ("Preparation date", "December 2026"),
    ("Status", "Final for scope approval"),
    ("Prepared for", "Event-Driven Programming course project"),
]
tdc = Table(dc, colWidths=[4*cm, 13*cm])
tdc.setStyle(TableStyle([
    ("GRID", (0, 0), (-1, -1), 0.4, colors.grey),
    ("FONTNAME", (0, 0), (0, -1), "Helvetica-Bold"),
    ("FONTSIZE", (0, 0), (-1, -1), 9.5),
    ("VALIGN", (0, 0), (-1, -1), "TOP"),
]))
story.append(tdc)
story.append(Spacer(1, 6))
story.append(Paragraph("Revision history", H3))
rh = Table([["Version", "Date", "Description"],
            ["1.0", "Dec 2026", "Initial Mini SRS generated."],
            ["1.1", "Dec 2026", "Final revision: document control, tech/payment scope, assumptions, traceability."]],
           colWidths=[2*cm, 3*cm, 12*cm])
rh.setStyle(TableStyle([
    ("BACKGROUND", (0, 0), (-1, 0), colors.lightgrey),
    ("FONTNAME", (0, 0), (-1, 0), "Helvetica-Bold"),
    ("GRID", (0, 0), (-1, -1), 0.4, colors.grey),
    ("FONTSIZE", (0, 0), (-1, -1), 9),
]))
story.append(rh)
story.append(Spacer(1, 8))

story.append(Paragraph("A. General Objective", H2))
story.append(Paragraph(
    "SCMS is a web-based sales and customer management system for a single-branch Ethiopian retail shop. "
    "It digitizes product, stock, customer, sales, purchase, and payment operations that are currently tracked "
    "on paper, giving staff accurate real-time stock levels and reliable financial records in Ethiopian Birr (ETB).",
    BODY))

# B. Specific Objectives
story.append(Paragraph("B. Specific Objectives", H2))
objs = [
    "To authenticate users and enforce role-based access for Administrator, Manager, Cashier, and Inventory Staff.",
    "To manage products, categories, customers, and suppliers with validated, unique identifiers.",
    "To process sales and payments end to end while decreasing stock accurately and transactionally.",
    "To record purchases and receiving so that stock increases and supplier/cost history is preserved.",
    "To track all stock movements and prevent negative stock through transactional updates and constraints.",
    "To generate sales, stock, and payment reports for decision-making and audit.",
]
for o in objs:
    story.append(Paragraph(o, BULLET, bulletText="\u2022"))

# C. System Scope
story.append(Paragraph("C. System Scope", H2))

story.append(Paragraph("System description", H3))
story.append(Paragraph(
    "SCMS is a layered full-stack web application (React frontend, ASP.NET Core Web API, PostgreSQL database) "
    "used inside a single retail shop. Staff access it through a browser on desktop devices. All monetary values "
    "are stored in ETB with decimal precision. The system replaces manual paper-based sales and stock tracking.",
    BODY))

story.append(Paragraph("User classes", H3))
uc = [
    ("Administrator", "Creates and manages employee accounts and roles; full access to all data and reports."),
    ("Manager", "Oversees sales, inventory, purchases, and reports; cannot manage user accounts."),
    ("Cashier", "Processes sales, payments, and receipts at checkout; limited product/customer view."),
    ("Inventory Staff", "Manages products, categories, stock adjustments, purchases, and receiving."),
]
for name, desc in uc:
    story.append(Paragraph(f"{name} – {desc}", BULLET, bulletText="\u2022"))
story.append(Spacer(1, 6))

story.append(Paragraph("In-scope functions", H3))
inscope = [
    "User authentication (login, logout, change own password) and role-based authorization.",
    "Employee account management by Administrator (create, update, deactivate, reactivate).",
    "Product category and product management (create, update, deactivate, search/filter).",
    "Customer management (create, update, deactivate, view purchase history).",
    "Supplier management (create, update, deactivate).",
    "Sales and checkout: draft sale, line items, totals, payments, completion, cancellation with reversal.",
    "Purchase orders and receiving workflow with stock increase.",
    "Inventory tracking: current stock, stock movements, adjustments, reversal, low-stock flags, reconciliation.",
    "Payments: Cash, Bank Transfer, Telebirr, Chapa with status and reference tracking.",
    "Reporting: daily sales, stock levels, payment summary, dashboard.",
    "Audit logging of create/update/cancel actions with actor, action, entity, and timestamp.",
    "Customer relationship features: feedback, follow-ups, loyalty discounts, customer activity.",
]
for f in inscope:
    story.append(Paragraph(f, BULLET, bulletText="\u2022"))

story.append(Paragraph("Out-of-scope functions", H3))
outscope = [
    "Multi-branch or multi-tenant operation.",
    "Multi-currency support (only ETB).",
    "Offline mode.",
    "Native mobile applications.",
    "External payment gateway API integration (Telebirr/Chapa recorded manually first).",
    "Advanced accounting, tax/VAT engine, and general ledger.",
    "Custom permission groups (single role per user only).",
]
for f in outscope:
    story.append(Paragraph(f, BULLET, bulletText="\u2022"))

# D. User Stories
story.append(PageBreak())
story.append(Paragraph("D. User Stories with Acceptance Criteria", H2))
story.append(Paragraph(
    "Each story is written as: As a [user role], I want [goal], so that [benefit]. "
    "Acceptance criteria are testable statements in Given/When/Then form.", BODY))

stories = [
 ("US-01", "As an Administrator, I want to create employee accounts with role assignment, so that staff can access the system with appropriate permissions.", [
  "Given valid user data and an Administrator token, when creating a user, then the account is created with a hashed password and assigned role.",
  "Given a non-Administrator token, when attempting to create a user, then the system returns 403.",
  "Given a duplicate username, when creating a user, then the system rejects the request with a validation error.",
 ], "High"),
 ("US-02", "As an Administrator, I want to deactivate and reactivate employee accounts, so that former staff cannot access the system.", [
  "Given an active user, when deactivated, then IsActive is false and login is rejected.",
  "Given a deactivated user, when reactivated, then login succeeds.",
  "Given a non-Administrator, when attempting deactivation, then the system returns 403.",
 ], "High"),
 ("US-03", "As a user, I want to log in with username and password, so that I can access role-appropriate features.", [
  "Given valid credentials, when logging in, then a JWT containing the role claim is issued.",
  "Given invalid credentials, when logging in, then the system returns 401 and no token.",
  "Given a deactivated user, when logging in, then access is denied.",
 ], "High"),
 ("US-04", "As a user, I want to change my own password, so that I can keep my account secure.", [
  "Given the correct current password, when changing password, then the new password is hashed and login with it succeeds.",
  "Given an incorrect current password, when changing password, then the request is rejected.",
 ], "Medium"),
 ("US-05", "As an Inventory Staff, I want to create product categories, so that products can be organized.", [
  "Given a unique category name, when created, then the category is saved.",
  "Given a duplicate category name, when created, then the system rejects the request.",
 ], "Medium"),
 ("US-06", "As an Inventory Staff, I want to create products with SKU, name, category, unit, cost and selling price, and initial stock, so that items can be sold.", [
  "Given a unique SKU and valid prices, when created, then the product is saved with the provided stock.",
  "Given a duplicate SKU, when created, then the system rejects the request.",
  "Given a negative price or negative stock, when created, then a validation error is returned.",
 ], "High"),
 ("US-07", "As an Inventory Staff, I want to update product details and prices, so that the catalog stays accurate.", [
  "Given valid updates, when saved, then the changes are persisted.",
  "Given invalid price values, when saving, then a validation error is returned.",
 ], "Medium"),
 ("US-08", "As a Manager, I want to deactivate a product, so that it cannot be sold but remains in history.", [
  "Given an active product, when deactivated, then it is excluded from sale item selection.",
  "Given a deactivated product, when attempting to add it to a sale, then the system rejects the action.",
 ], "Medium"),
 ("US-09", "As an authorized user, I want to search and filter products by name, SKU, or category, so that I can find items quickly.", [
  "Given a search query, when searching, then matching products are returned.",
  "Given no matches, when searching, then an empty list is returned without error.",
 ], "Medium"),
 ("US-10", "As a Cashier, I want to create customer records, so that sales can be linked to customers.", [
  "Given a required name, when creating a customer, then the record is saved.",
  "Given a duplicate phone number, when creating a customer, then the system flags or rejects the duplicate.",
 ], "High"),
 ("US-11", "As a user, I want to view a customer's purchase history, so that past transactions are visible.", [
  "Given a customer with sales, when viewing history, then the list of sales is displayed.",
  "Given a customer with no sales, when viewing history, then an empty state is shown.",
 ], "Medium"),
 ("US-12", "As a Cashier, I want to create a draft sale, so that I can start a checkout.", [
  "Given an authenticated Cashier, when creating a sale, then a draft sale with status Draft and responsible employee is created.",
  "Given an unauthorized role, when creating a sale, then the system returns 403.",
 ], "High"),
 ("US-13", "As a Cashier, I want to add line items to a draft sale, so that I can build the basket.", [
  "Given an active product with sufficient stock, when adding an item, then the line total is calculated and the sale total is updated.",
  "Given a quantity of zero or less, or insufficient stock, when adding an item, then the request is rejected and no partial change persists.",
  "Given a deactivated product, when adding it, then the system rejects the action.",
 ], "High"),
 ("US-14", "As a Cashier, I want to update or remove line items in a draft sale, so that I can correct the basket.", [
  "Given a draft sale, when updating a quantity, then totals are recalculated.",
  "Given a draft sale, when removing an item, then totals are recalculated.",
 ], "Medium"),
 ("US-15", "As a Cashier, I want to apply one or more payments to a sale, so that I can record how the customer paid.", [
  "Given a valid payment method and amount, when applied, then the payment is recorded with its status.",
  "Given an invalid payment method, when applied, then the request is rejected.",
  "Given a non-cash payment method, when applied, then a reference/transaction id can be stored.",
 ], "High"),
 ("US-16", "As a Cashier, I want to complete a sale only if payment covers the total and stock is sufficient, so that no invalid sale is finalized.", [
  "Given sufficient payment and stock, when completing, then status becomes Completed, stock decreases, and stock movements are created.",
  "Given insufficient payment, when completing, then the request is rejected and no stock change occurs.",
  "Given insufficient stock, when completing, then the transaction is rolled back with no partial changes.",
 ], "High"),
 ("US-17", "As a Manager, I want to cancel a completed sale with a reversal and stock restoration, so that errors can be corrected.", [
  "Given a completed sale, when cancelled with a reason, then status becomes Cancelled and a reversal stock movement restores stock.",
  "Given an already cancelled sale, when cancelling again, then the request is rejected.",
  "Given a Cashier role, when attempting cancellation, then the system returns 403.",
 ], "Medium"),
 ("US-18", "As a Cashier, I want to view sale details and a receipt, so that I can provide proof to the customer.", [
  "Given a completed sale, when viewing, then items, totals, and payments are displayed.",
  "Given a draft sale, when viewing, then the current basket is displayed.",
 ], "Medium"),
 ("US-19", "As an Inventory Staff, I want to create a purchase order with a supplier and items, so that incoming stock can be tracked.", [
  "Given a supplier and at least one item, when created, then the purchase is saved.",
  "Given no items, when creating a purchase, then the request is rejected.",
 ], "High"),
 ("US-20", "As an Inventory Staff, I want to receive purchased items, so that stock increases.", [
  "Given a purchase order, when receiving quantities, then stock increases and status becomes Received.",
  "Given a received quantity greater than ordered, when receiving, then the request is rejected.",
  "Given a receiving action, when completed, then a stock movement is created.",
 ], "High"),
 ("US-21", "As a user, I want to view purchase history, so that incoming stock can be audited.", [
  "Given date or supplier filters, when viewing, then matching purchases are listed.",
  "Given no results, when viewing, then an empty state is shown.",
 ], "Medium"),
 ("US-22", "As an Inventory Staff, I want to record stock adjustments with a reason, so that discrepancies are tracked.", [
  "Given a valid adjustment, when recorded, then stock is updated and a movement with reason is created.",
  "Given an adjustment causing negative stock, when recorded, then the request is rejected.",
  "Given a missing reason, when recording, then a validation error is returned.",
 ], "Medium"),
 ("US-23", "As a user, I want to view stock movement history and current stock, so that inventory is transparent.", [
  "Given a product, when viewing movements, then history with actor and timestamp is listed.",
  "Given stock below the low-stock threshold, when viewing, then the product is flagged.",
 ], "Medium"),
 ("US-24", "As a Manager, I want to reconcile stock against physical counts, so that records match reality.", [
  "Given a reconciliation request, when submitted, then differences are recorded as adjustments.",
  "Given an unauthorized role, when reconciling, then the system returns 403.",
 ], "Medium"),
 ("US-25", "As a Manager, I want to view a daily sales report, so that I can monitor performance.", [
  "Given a date range, when viewing, then totals, count, and payment-method breakdown are displayed.",
  "Given an unauthorized role, when viewing, then the system returns 403.",
 ], "Medium"),
 ("US-26", "As a Manager, I want to view a current stock level report, so that I can identify low stock.", [
  "Given a request, when viewing, then the product stock list is displayed.",
  "Given an unauthorized role, when viewing, then the system returns 403.",
 ], "Medium"),
 ("US-27", "As a Manager, I want to view a payment summary report, so that I can reconcile payments.", [
  "Given a date range, when viewing, then aggregates by method and status are displayed.",
  "Given an unauthorized role, when viewing, then the system returns 403.",
 ], "Medium"),
 ("US-28", "As an Administrator, I want to view audit logs, so that I can track system actions.", [
  "Given filters, when viewing, then entries with actor, action, entity, and timestamp are displayed.",
  "Given a non-authorized role, when viewing, then access is restricted.",
 ], "Low"),
 ("US-29", "As a Cashier, I want to record customer feedback, so that customer issues are tracked.", [
  "Given feedback details, when submitted, then a feedback record linked to the customer is created.",
  "Given missing required fields, when submitting, then a validation error is returned.",
 ], "Low"),
 ("US-30", "As a Manager, I want to manage follow-ups on customer feedback, so that issues are resolved.", [
  "Given a feedback item, when creating a follow-up, then it is assigned with status.",
  "Given a completed follow-up, when updating status, then the change is persisted.",
 ], "Low"),
 ("US-31", "As a Manager, I want to apply loyalty discounts, so that repeat customers are rewarded.", [
  "Given an eligible customer, when applying a discount, then the sale total reflects the discount.",
  "Given an invalid discount value, when applying, then the request is rejected.",
 ], "Low"),
]

def ac_para(items):
    parts = []
    for i, c in enumerate(items, 1):
        parts.append(f"{i}. {c}")
    return Paragraph("<br/>".join(parts), SMALL)

for sid, text, acs, prio in stories:
    row = [sid, Paragraph(text, SMALL), ac_para(acs), prio]
    tbl = Table([["ID", "User story", "Acceptance criteria", "Priority"],
                 [sid, Paragraph(text, SMALL), ac_para(acs), prio]],
                colWidths=[1.6*cm, 6.0*cm, 7.6*cm, 1.8*cm])
    tbl.setStyle(TableStyle([
        ("BACKGROUND", (0, 0), (-1, 0), colors.lightgrey),
        ("FONTNAME", (0, 0), (-1, 0), "Helvetica-Bold"),
        ("FONTSIZE", (0, 0), (-1, -1), 8.5),
        ("GRID", (0, 0), (-1, -1), 0.4, colors.grey),
        ("VALIGN", (0, 0), (-1, -1), "TOP"),
        ("BACKGROUND", (0, 1), (0, 1), colors.whitesmoke),
    ]))
    story.append(KeepTogether([tbl, Spacer(1, 6)]))

# E. Context Diagram
story.append(PageBreak())
story.append(Paragraph("E. Overall Context Diagram", H2))
story.append(Paragraph(
    "Level-0 context diagram: the whole system is shown as one central process with its external entities "
    "and the data flows exchanged in both directions.", BODY))

d = Drawing(17*cm, 12*cm)
cx, cy = 8.5*cm, 6*cm
# central process
d.add(Rect(cx-2.2*cm, cy-1.6*cm, 4.4*cm, 3.2*cm, fillColor=colors.lightblue, strokeColor=colors.darkblue))
d.add(String(cx, cy+0.6*cm, "SCMS", textAnchor="middle", fontSize=12, fontName="Helvetica-Bold"))
d.add(String(cx, cy-0.0*cm, "Sales & Customer", textAnchor="middle", fontSize=9))
d.add(String(cx, cy-0.6*cm, "Management System", textAnchor="middle", fontSize=9))

entities = {
 "Administrator": (1.5*cm, 9.5*cm),
 "Manager": (1.5*cm, 6.0*cm),
 "Cashier": (1.5*cm, 2.5*cm),
 "Inventory Staff": (15.0*cm, 9.5*cm),
 "Customer": (15.0*cm, 6.0*cm),
 "Supplier": (15.0*cm, 2.5*cm),
}
for name, (x, y) in entities.items():
    d.add(Rect(x-1.4*cm, y-0.6*cm, 2.8*cm, 1.2*cm, fillColor=colors.lightgrey, strokeColor=colors.black))
    d.add(String(x, y-0.1*cm, name, textAnchor="middle", fontSize=9, fontName="Helvetica-Bold"))

# flows: entity -> system (left side entities to center)
left_flows = {
 "Administrator": ("user account details, role assignments", "status, reports"),
 "Manager": ("management requests", "reports, summaries"),
 "Cashier": ("sale & payment data", "receipts, confirmations"),
}
right_flows = {
 "Inventory Staff": ("product & stock data", "stock levels, alerts"),
 "Customer": ("customer details, purchase requests", "receipts, loyalty info"),
 "Supplier": ("delivery confirmations", "purchase orders"),
}
def arrow(x1, y1, x2, y2):
    d.add(Line(x1, y1, x2, y2, strokeColor=colors.black))
    # arrowhead
    import math
    ang = math.atan2(y2-y1, x2-x1)
    size = 0.15*cm
    p = Polygon(points=[x2, y2,
                        x2-size*math.cos(ang-0.4), y2-size*math.sin(ang-0.4),
                        x2-size*math.cos(ang+0.4), y2-size*math.sin(ang+0.4)],
                fillColor=colors.black, strokeColor=colors.black)
    d.add(p)

for name, (x, y) in entities.items():
    if name in left_flows:
        # entity -> system
        arrow(x+1.4*cm, y, cx-2.2*cm, cy+ (y-cy)*0.3)
        # system -> entity
        arrow(cx-2.2*cm, cy+ (y-cy)*0.3 -0.3*cm, x+1.4*cm, y -0.3*cm)
    else:
        arrow(cx+2.2*cm, cy+ (y-cy)*0.3, x-1.4*cm, y)
        arrow(x-1.4*cm, y -0.3*cm, cx+2.2*cm, cy+ (y-cy)*0.3 -0.3*cm)

# labels
for name, (x, y) in entities.items():
    if name in left_flows:
        a, b = left_flows[name]
        d.add(String((x+cx)/2, y+0.35*cm, a, textAnchor="middle", fontSize=7, fillColor=colors.darkgreen))
        d.add(String((x+cx)/2, y-0.55*cm, b, textAnchor="middle", fontSize=7, fillColor=colors.darkred))
    else:
        a, b = right_flows[name]
        d.add(String((x+cx)/2, y+0.35*cm, a, textAnchor="middle", fontSize=7, fillColor=colors.darkgreen))
        d.add(String((x+cx)/2, y-0.55*cm, b, textAnchor="middle", fontSize=7, fillColor=colors.darkred))

story.append(d)
story.append(Spacer(1, 6))
story.append(Paragraph("Legend: green labels = flow from external entity to system; red labels = flow from system to external entity.", SMALL))

doc.build(story)
print("Generated", OUT)
