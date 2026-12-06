# -*- coding: utf-8 -*-
from reportlab.lib.pagesizes import A4, landscape
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import cm
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle

OUT = "docs/database/erd.pdf"
doc = SimpleDocTemplate(OUT, pagesize=landscape(A4), leftMargin=1.2*cm, rightMargin=1.2*cm,
                        topMargin=1.2*cm, bottomMargin=1.2*cm)
styles = getSampleStyleSheet()
H1 = ParagraphStyle("H1", parent=styles["Heading1"], fontSize=14, spaceAfter=6)
H2 = ParagraphStyle("H2", parent=styles["Heading2"], fontSize=11, spaceAfter=4, spaceBefore=8)
BODY = ParagraphStyle("BODY", parent=styles["BodyText"], fontSize=9, leading=11, spaceAfter=4)
SMALL = ParagraphStyle("SMALL", parent=BODY, fontSize=8, leading=9)

story = []
story.append(Paragraph("SCMS Logical Entity-Relationship Diagram (ERD) – Summary", H1))
story.append(Paragraph("Full renderable ERD: docs/database/logical-erd.mmd / logical-erd.md. "
                       "Cardinalities reflect actual EF Core constraints.", BODY))

story.append(Paragraph("Entities (20)", H2))
ents = ["Users","Categories","Products","Customers","Suppliers","StockMovements","PurchaseOrders",
        "PurchaseOrderItems","PurchaseReceivings","PurchaseReceivingItems","Sales","SaleItems",
        "Payments","AuditLogs","CustomerActivities","LoyaltyAccounts","LoyaltyTransactions",
        "Discounts","CustomerFeedbacks","FollowUps"]
story.append(Paragraph(", ".join(ents), BODY))

rels = [
 ("Categories","Products","CategoryId","1..*","Restrict"),
 ("Products","StockMovements","ProductId","1..*","Restrict"),
 ("Products","PurchaseOrderItems","ProductId","1..*","Restrict"),
 ("Products","SaleItems","ProductId","1..*","Restrict"),
 ("Products","Discounts","ProductId","0..*","SetNull"),
 ("Customers","Sales","CustomerId","0..*","Restrict"),
 ("Customers","LoyaltyAccounts","CustomerId","0..1","Restrict"),
 ("Customers","CustomerActivities","CustomerId","1..*","Restrict"),
 ("Customers","CustomerFeedbacks","CustomerId","1..*","Restrict"),
 ("Customers","FollowUps","CustomerId","1..*","Restrict"),
 ("Suppliers","PurchaseOrders","SupplierId","1..*","Restrict"),
 ("PurchaseOrders","PurchaseOrderItems","PurchaseOrderId","1..*","Cascade"),
 ("PurchaseOrders","PurchaseReceivings","PurchaseId","1..*","Cascade"),
 ("PurchaseOrderItems","PurchaseReceivingItems","PurchaseItemId","1..*","Restrict"),
 ("PurchaseReceivings","PurchaseReceivingItems","PurchaseReceivingId","1..*","Cascade"),
 ("Sales","SaleItems","SaleId","0..*","Cascade"),
 ("Sales","Payments","SaleId","0..*","Cascade"),
 ("Sales","Discounts","DiscountId","0..1","SetNull"),
 ("LoyaltyAccounts","LoyaltyTransactions","LoyaltyAccountId","1..*","Restrict"),
 ("StockMovements","StockMovements","ReversesMovementId","0..1","Restrict"),
 ("Users","Sales","SoldByUserId","1..*","Restrict"),
 ("Users","Payments","ReceivedByUserId","1..*","Restrict"),
 ("Users","PurchaseOrders","CreatedByUserId","1..*","Restrict"),
 ("Users","StockMovements","PerformedByUserId","1..*","Restrict"),
 ("Users","AuditLogs","UserId","0..*","SetNull"),
 ("Users","CustomerActivities","CreatedByUserId","1..*","Restrict"),
 ("Users","CustomerActivities","AssignedToUserId","0..*","SetNull"),
 ("Users","CustomerFeedbacks","CreatedByUserId","1..*","Restrict"),
 ("Users","CustomerFeedbacks","AssignedToUserId","0..*","SetNull"),
 ("Users","FollowUps","CreatedByUserId","1..*","Restrict"),
 ("Users","FollowUps","AssignedToUserId","1..*","Restrict"),
 ("Users","Discounts","CreatedByUserId","1..*","Restrict"),
 ("Users","LoyaltyTransactions","CreatedByUserId","1..*","Restrict"),
 ("Categories","Discounts","CategoryId","0..*","SetNull"),
 ("Sales","LoyaltyTransactions","SaleId","0..*","SetNull"),
]
story.append(Paragraph("Relationships and cardinality", H2))
data = [["Parent","Child","Foreign key","Cardinality","Delete behavior"]]
for r in rels:
    data.append(list(r))
t = Table(data, colWidths=[4.5*cm,4.5*cm,5.5*cm,2.5*cm,3.0*cm], repeatRows=1)
t.setStyle(TableStyle([
    ("BACKGROUND",(0,0),(-1,0),colors.lightgrey),
    ("FONTNAME",(0,0),(-1,0),"Helvetica-Bold"),
    ("FONTSIZE",(0,0),(-1,-1),8),
    ("GRID",(0,0),(-1,-1),0.3,colors.grey),
    ("VALIGN",(0,0),(-1,-1),"TOP"),
]))
story.append(t)
story.append(Spacer(1,6))
story.append(Paragraph("Notes: Draft sales may have 0 sale items/payments. Customer-Loyalty is optional. "
                       "Discounts ProductId/CategoryId are nullable. Self-referencing reversal is optional.", SMALL))

doc.build(story)
# also keep legacy path
import shutil
shutil.copyfile(OUT, "docs/erd.pdf")
print("Generated", OUT)
