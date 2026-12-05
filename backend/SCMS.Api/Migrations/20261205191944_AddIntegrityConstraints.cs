using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCMS.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIntegrityConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Sales_ChangeAmount_NonNegative",
                table: "Sales",
                sql: "\"ChangeAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sales_DiscountAmount_NonNegative",
                table: "Sales",
                sql: "\"DiscountAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sales_PaidAmount_NonNegative",
                table: "Sales",
                sql: "\"PaidAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sales_Subtotal_NonNegative",
                table: "Sales",
                sql: "\"Subtotal\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sales_TaxAmount_NonNegative",
                table: "Sales",
                sql: "\"TaxAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sales_TotalAmount_NonNegative",
                table: "Sales",
                sql: "\"TotalAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SaleItems_DiscountAmount_NonNegative",
                table: "SaleItems",
                sql: "\"DiscountAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SaleItems_LineTotal_NonNegative",
                table: "SaleItems",
                sql: "\"LineTotal\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SaleItems_Quantity_Positive",
                table: "SaleItems",
                sql: "\"Quantity\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SaleItems_UnitPrice_NonNegative",
                table: "SaleItems",
                sql: "\"UnitPrice\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseReceivingItems_QuantityReceived_Positive",
                table: "PurchaseReceivingItems",
                sql: "\"QuantityReceived\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseReceivingItems_UnitCostSnapshot_NonNegative",
                table: "PurchaseReceivingItems",
                sql: "\"UnitCostSnapshot\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrders_Discount_NotExceedSubtotal",
                table: "PurchaseOrders",
                sql: "\"DiscountAmount\" <= \"Subtotal\"");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrders_DiscountAmount_NonNegative",
                table: "PurchaseOrders",
                sql: "\"DiscountAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrders_Subtotal_NonNegative",
                table: "PurchaseOrders",
                sql: "\"Subtotal\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrders_TotalAmount_NonNegative",
                table: "PurchaseOrders",
                sql: "\"TotalAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrderItems_LineTotal_NonNegative",
                table: "PurchaseOrderItems",
                sql: "\"LineTotal\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrderItems_OrderedQuantity_Positive",
                table: "PurchaseOrderItems",
                sql: "\"OrderedQuantity\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrderItems_Received_NotExceedOrdered",
                table: "PurchaseOrderItems",
                sql: "\"ReceivedQuantity\" <= \"OrderedQuantity\"");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrderItems_ReceivedQuantity_NonNegative",
                table: "PurchaseOrderItems",
                sql: "\"ReceivedQuantity\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PurchaseOrderItems_UnitCost_NonNegative",
                table: "PurchaseOrderItems",
                sql: "\"UnitCost\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_CostPrice_NonNegative",
                table: "Products",
                sql: "\"CostPrice\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_SellingPrice_NonNegative",
                table: "Products",
                sql: "\"SellingPrice\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Payments_Amount_Positive",
                table: "Payments",
                sql: "\"Amount\" > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Sales_ChangeAmount_NonNegative",
                table: "Sales");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sales_DiscountAmount_NonNegative",
                table: "Sales");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sales_PaidAmount_NonNegative",
                table: "Sales");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sales_Subtotal_NonNegative",
                table: "Sales");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sales_TaxAmount_NonNegative",
                table: "Sales");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sales_TotalAmount_NonNegative",
                table: "Sales");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SaleItems_DiscountAmount_NonNegative",
                table: "SaleItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SaleItems_LineTotal_NonNegative",
                table: "SaleItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SaleItems_Quantity_Positive",
                table: "SaleItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SaleItems_UnitPrice_NonNegative",
                table: "SaleItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseReceivingItems_QuantityReceived_Positive",
                table: "PurchaseReceivingItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseReceivingItems_UnitCostSnapshot_NonNegative",
                table: "PurchaseReceivingItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrders_Discount_NotExceedSubtotal",
                table: "PurchaseOrders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrders_DiscountAmount_NonNegative",
                table: "PurchaseOrders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrders_Subtotal_NonNegative",
                table: "PurchaseOrders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrders_TotalAmount_NonNegative",
                table: "PurchaseOrders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrderItems_LineTotal_NonNegative",
                table: "PurchaseOrderItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrderItems_OrderedQuantity_Positive",
                table: "PurchaseOrderItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrderItems_Received_NotExceedOrdered",
                table: "PurchaseOrderItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrderItems_ReceivedQuantity_NonNegative",
                table: "PurchaseOrderItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PurchaseOrderItems_UnitCost_NonNegative",
                table: "PurchaseOrderItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_CostPrice_NonNegative",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_SellingPrice_NonNegative",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Payments_Amount_Positive",
                table: "Payments");
        }
    }
}
