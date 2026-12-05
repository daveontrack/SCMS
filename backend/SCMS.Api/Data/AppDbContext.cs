using Microsoft.EntityFrameworkCore;
using SCMS.Api.Models;

namespace SCMS.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerActivity> CustomerActivities => Set<CustomerActivity>();
    public DbSet<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();
    public DbSet<LoyaltyTransaction> LoyaltyTransactions => Set<LoyaltyTransaction>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<CustomerFeedback> CustomerFeedbacks => Set<CustomerFeedback>();
    public DbSet<FollowUp> FollowUps => Set<FollowUp>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<PurchaseReceiving> PurchaseReceivings => Set<PurchaseReceiving>();
    public DbSet<PurchaseReceivingItem> PurchaseReceivingItems => Set<PurchaseReceivingItem>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(c => c.Name)
                .IsUnique();

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.Property(c => c.IsActive)
                .HasDefaultValue(true);

            entity.Property(c => c.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(c => c.UpdatedAt)
                .HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Sku)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(p => p.Sku)
                .IsUnique();

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(p => p.Name);

            entity.Property(p => p.Unit)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(p => p.CostPrice)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.Property(p => p.SellingPrice)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.Property(p => p.CurrentStock)
                .HasColumnType("numeric(18,3)")
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(p => p.LowStockThreshold)
                .HasColumnType("numeric(18,3)");

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_CurrentStock_NonNegative", "\"CurrentStock\" >= 0");
                t.HasCheckConstraint("CK_Products_LowStockThreshold_NonNegative", "\"LowStockThreshold\" IS NULL OR \"LowStockThreshold\" >= 0");
                t.HasCheckConstraint("CK_Products_CostPrice_NonNegative", "\"CostPrice\" >= 0");
                t.HasCheckConstraint("CK_Products_SellingPrice_NonNegative", "\"SellingPrice\" >= 0");
            });

            entity.Property(p => p.IsActive)
                .HasDefaultValue(true);

            entity.Property(p => p.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(p => p.UpdatedAt)
                .HasDefaultValueSql("NOW()");

            entity.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.CategoryId);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(c => c.Phone)
                .HasMaxLength(30);

            entity.HasIndex(c => c.Phone);

            entity.Property(c => c.Address)
                .HasMaxLength(500);

            entity.Property(c => c.Notes)
                .HasMaxLength(1000);

            entity.Property(c => c.IsActive)
                .HasDefaultValue(true);

            entity.Property(c => c.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(c => c.UpdatedAt)
                .HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<CustomerActivity>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.ActivityType)
                .IsRequired();

            entity.Property(a => a.Subject)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(a => a.Description)
                .HasMaxLength(2000);

            entity.Property(a => a.ActivityDate)
                .IsRequired();

            entity.Property(a => a.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("NOW()");

            entity.HasOne(a => a.Customer)
                .WithMany()
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.CreatedByUser)
                .WithMany()
                .HasForeignKey(a => a.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.AssignedToUser)
                .WithMany()
                .HasForeignKey(a => a.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(a => a.CustomerId);
            entity.HasIndex(a => a.ActivityDate);
            entity.HasIndex(a => new { a.CustomerId, a.ActivityDate });
            entity.HasIndex(a => a.CreatedByUserId);
        });

        modelBuilder.Entity<LoyaltyAccount>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.CustomerId).IsUnique();
            entity.Property(a => a.PointsBalance).HasDefaultValue(0);
            entity.HasOne(a => a.Customer).WithMany().HasForeignKey(a => a.CustomerId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LoyaltyTransaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.HasOne(t => t.LoyaltyAccount).WithMany(a => a.Transactions).HasForeignKey(t => t.LoyaltyAccountId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.Sale).WithMany().HasForeignKey(t => t.SaleId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(t => t.CreatedByUser).WithMany().HasForeignKey(t => t.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(t => t.LoyaltyAccountId);
            entity.HasIndex(t => t.SaleId);
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
            entity.Property(d => d.Value).HasColumnType("numeric(18,4)");
            entity.Property(d => d.MaxDiscount).HasColumnType("numeric(18,4)");
            entity.HasOne(d => d.Product).WithMany().HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.Category).WithMany().HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.CreatedByUser).WithMany().HasForeignKey(d => d.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CustomerFeedback>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Subject).IsRequired().HasMaxLength(200);
            entity.Property(f => f.Description).IsRequired().HasMaxLength(2000);
            entity.Property(f => f.ResolutionNotes).HasMaxLength(2000);
            entity.HasOne(f => f.Customer).WithMany().HasForeignKey(f => f.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(f => f.CreatedByUser).WithMany().HasForeignKey(f => f.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(f => f.AssignedToUser).WithMany().HasForeignKey(f => f.AssignedToUserId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(f => f.CustomerId);
            entity.HasIndex(f => f.Status);
            entity.HasIndex(f => f.CreatedAt);
        });

        modelBuilder.Entity<FollowUp>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Title).IsRequired().HasMaxLength(200);
            entity.Property(f => f.Description).HasMaxLength(2000);
            entity.Property(f => f.CompletionNotes).HasMaxLength(2000);
            entity.Property(f => f.DueDate).IsRequired();
            entity.HasOne(f => f.Customer).WithMany().HasForeignKey(f => f.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(f => f.CreatedByUser).WithMany().HasForeignKey(f => f.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(f => f.AssignedToUser).WithMany().HasForeignKey(f => f.AssignedToUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(f => f.CustomerId);
            entity.HasIndex(f => f.AssignedToUserId);
            entity.HasIndex(f => f.Status);
            entity.HasIndex(f => f.DueDate);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(s => s.Name)
                .IsUnique();

            entity.Property(s => s.ContactPerson)
                .HasMaxLength(100);

            entity.Property(s => s.Phone)
                .HasMaxLength(30);

            entity.Property(s => s.Email)
                .HasMaxLength(200);

            entity.Property(s => s.Address)
                .HasMaxLength(500);

            entity.Property(s => s.Notes)
                .HasMaxLength(1000);

            entity.Property(s => s.IsActive)
                .HasDefaultValue(true);

            entity.Property(s => s.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(s => s.UpdatedAt)
                .HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.MovementType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(m => m.QuantityChange)
                .HasColumnType("numeric(18,3)")
                .IsRequired();

            entity.ToTable(t => t.HasCheckConstraint("CK_StockMovements_QuantityChange_NonZero", "\"QuantityChange\" <> 0"));

            entity.Property(m => m.ReferenceType)
                .HasMaxLength(50);

            entity.Property(m => m.Reason)
                .HasMaxLength(500);

            entity.Property(m => m.Notes)
                .HasMaxLength(1000);

            entity.Property(m => m.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.HasOne(m => m.Product)
                .WithMany()
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.PerformedByUser)
                .WithMany()
                .HasForeignKey(m => m.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.ReversesMovement)
                .WithMany()
                .HasForeignKey(m => m.ReversesMovementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(m => m.ProductId);
            entity.HasIndex(m => m.CreatedAt);
            entity.HasIndex(m => new { m.ProductId, m.CreatedAt });
            entity.HasIndex(m => m.PerformedByUserId);
            entity.HasIndex(m => m.MovementType);
            entity.HasIndex(m => new { m.ReferenceType, m.ReferenceId });

            // Prevent reversing the same movement twice.
            entity.HasIndex(m => m.ReversesMovementId)
                .IsUnique()
                .HasFilter("\"ReversesMovementId\" IS NOT NULL");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.PurchaseNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(p => p.PurchaseNumber).IsUnique();

            entity.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(p => p.Subtotal).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(p => p.DiscountAmount).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(p => p.TotalAmount).HasColumnType("numeric(18,2)").IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PurchaseOrders_Subtotal_NonNegative", "\"Subtotal\" >= 0");
                t.HasCheckConstraint("CK_PurchaseOrders_DiscountAmount_NonNegative", "\"DiscountAmount\" >= 0");
                t.HasCheckConstraint("CK_PurchaseOrders_TotalAmount_NonNegative", "\"TotalAmount\" >= 0");
                t.HasCheckConstraint("CK_PurchaseOrders_Discount_NotExceedSubtotal", "\"DiscountAmount\" <= \"Subtotal\"");
            });

            entity.Property(p => p.SupplierInvoiceNumber).HasMaxLength(100);
            entity.Property(p => p.Reference).HasMaxLength(100);
            entity.Property(p => p.Notes).HasMaxLength(1000);

            entity.Property(p => p.PurchaseDate).IsRequired();
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(p => p.UpdatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(p => p.Supplier)
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.CreatedByUser)
                .WithMany()
                .HasForeignKey(p => p.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.SupplierId);
            entity.HasIndex(p => p.Status);
            entity.HasIndex(p => p.PurchaseDate);
        });

        modelBuilder.Entity<PurchaseOrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.OrderedQuantity)
                .HasColumnType("numeric(18,3)")
                .IsRequired();

            entity.Property(i => i.ReceivedQuantity)
                .HasColumnType("numeric(18,3)")
                .HasDefaultValue(0m)
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PurchaseOrderItems_OrderedQuantity_Positive", "\"OrderedQuantity\" > 0");
                t.HasCheckConstraint("CK_PurchaseOrderItems_ReceivedQuantity_NonNegative", "\"ReceivedQuantity\" >= 0");
                t.HasCheckConstraint("CK_PurchaseOrderItems_Received_NotExceedOrdered", "\"ReceivedQuantity\" <= \"OrderedQuantity\"");
                t.HasCheckConstraint("CK_PurchaseOrderItems_UnitCost_NonNegative", "\"UnitCost\" >= 0");
                t.HasCheckConstraint("CK_PurchaseOrderItems_LineTotal_NonNegative", "\"LineTotal\" >= 0");
            });

            entity.Property(i => i.UnitCost)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.Property(i => i.LineTotal)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.Property(i => i.ReceivedQuantity)
                .HasColumnType("numeric(18,3)")
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(i => i.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(i => i.PurchaseOrder)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => i.PurchaseOrderId);
            entity.HasIndex(i => i.ProductId);
        });

        modelBuilder.Entity<PurchaseReceiving>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.ReceivingNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(r => r.ReceivingNumber).IsUnique();

            entity.Property(r => r.ReceivedAt).IsRequired();
            entity.Property(r => r.SupplierDeliveryReference).HasMaxLength(100);
            entity.Property(r => r.Notes).HasMaxLength(1000);
            entity.Property(r => r.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(r => r.Purchase)
                .WithMany(p => p.Receivings)
                .HasForeignKey(r => r.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.ReceivedByUser)
                .WithMany()
                .HasForeignKey(r => r.ReceivedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(r => r.PurchaseId);
        });

        modelBuilder.Entity<PurchaseReceivingItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.QuantityReceived)
                .HasColumnType("numeric(18,3)")
                .IsRequired();

            entity.Property(i => i.UnitCostSnapshot)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PurchaseReceivingItems_QuantityReceived_Positive", "\"QuantityReceived\" > 0");
                t.HasCheckConstraint("CK_PurchaseReceivingItems_UnitCostSnapshot_NonNegative", "\"UnitCostSnapshot\" >= 0");
            });

            entity.Property(i => i.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(i => i.PurchaseReceiving)
                .WithMany(r => r.Items)
                .HasForeignKey(i => i.PurchaseReceivingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.PurchaseItem)
                .WithMany()
                .HasForeignKey(i => i.PurchaseItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => i.PurchaseReceivingId);
            entity.HasIndex(i => i.PurchaseItemId);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.SaleNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(s => s.SaleNumber).IsUnique();

            entity.Property(s => s.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(s => s.Subtotal).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(s => s.DiscountAmount).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(s => s.TaxAmount).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(s => s.TotalAmount).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(s => s.PaidAmount).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(s => s.ChangeAmount).HasColumnType("numeric(18,2)").IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Sales_Subtotal_NonNegative", "\"Subtotal\" >= 0");
                t.HasCheckConstraint("CK_Sales_DiscountAmount_NonNegative", "\"DiscountAmount\" >= 0");
                t.HasCheckConstraint("CK_Sales_TaxAmount_NonNegative", "\"TaxAmount\" >= 0");
                t.HasCheckConstraint("CK_Sales_TotalAmount_NonNegative", "\"TotalAmount\" >= 0");
                t.HasCheckConstraint("CK_Sales_PaidAmount_NonNegative", "\"PaidAmount\" >= 0");
                t.HasCheckConstraint("CK_Sales_ChangeAmount_NonNegative", "\"ChangeAmount\" >= 0");
            });

            entity.Property(s => s.Notes).HasMaxLength(1000);
            entity.Property(s => s.CancellationReason).HasMaxLength(500);
            entity.Property(s => s.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(s => s.UpdatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.SoldByUser)
                .WithMany()
                .HasForeignKey(s => s.SoldByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.CancelledByUser)
                .WithMany()
                .HasForeignKey(s => s.CancelledByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Discount)
                .WithMany()
                .HasForeignKey(s => s.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(s => s.Status);
            entity.HasIndex(s => s.CustomerId);
            entity.HasIndex(s => s.SoldByUserId);
            entity.HasIndex(s => s.CreatedAt);
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.ProductNameSnapshot)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(i => i.Sku)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(i => i.Unit)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(i => i.Quantity)
                .HasColumnType("numeric(18,3)")
                .IsRequired();

            entity.Property(i => i.UnitPrice)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.Property(i => i.UnitCostSnapshot)
                .HasColumnType("numeric(18,2)");

            entity.Property(i => i.DiscountAmount)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.Property(i => i.LineTotal)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_SaleItems_Quantity_Positive", "\"Quantity\" > 0");
                t.HasCheckConstraint("CK_SaleItems_UnitPrice_NonNegative", "\"UnitPrice\" >= 0");
                t.HasCheckConstraint("CK_SaleItems_DiscountAmount_NonNegative", "\"DiscountAmount\" >= 0");
                t.HasCheckConstraint("CK_SaleItems_LineTotal_NonNegative", "\"LineTotal\" >= 0");
            });

            entity.Property(i => i.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(i => i.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(i => i.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => i.SaleId);
            entity.HasIndex(i => i.ProductId);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.PaymentMethod)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(p => p.Amount)
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Payments_Amount_Positive", "\"Amount\" > 0");
            });

            entity.Property(p => p.ReferenceNumber)
                .HasMaxLength(100);

            entity.Property(p => p.PaymentStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(p => p.PaidAt).IsRequired();
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(p => p.Sale)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.ReceivedByUser)
                .WithMany()
                .HasForeignKey(p => p.ReceivedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.SaleId);
            entity.HasIndex(p => p.PaymentMethod);
            entity.HasIndex(p => p.PaymentStatus);
            entity.Property(p => p.IdempotencyKey).HasMaxLength(100);
            entity.HasIndex(p => new { p.SaleId, p.IdempotencyKey }).IsUnique().HasFilter("\"IdempotencyKey\" IS NOT NULL");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.EntityType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.EntityId).HasMaxLength(100);
            entity.Property(a => a.Username).HasMaxLength(100);
            entity.Property(a => a.RequestId).HasMaxLength(100);
            entity.Property(a => a.IpAddress).HasMaxLength(50);
            entity.Property(a => a.Metadata).HasColumnType("jsonb");
            entity.Property(a => a.Timestamp).IsRequired().HasDefaultValueSql("NOW()");
            entity.Property(a => a.Success).IsRequired().HasDefaultValue(true);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(a => a.Timestamp);
            entity.HasIndex(a => a.UserId);
            entity.HasIndex(a => a.EntityType);
            entity.HasIndex(a => new { a.EntityType, a.EntityId });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(u => u.Username)
                .IsUnique();

            entity.Property(u => u.Email)
                .HasMaxLength(200);

            entity.HasIndex(u => u.Email)
                .IsUnique()
                .HasFilter("\"Email\" IS NOT NULL");

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(u => u.IsActive)
                .HasDefaultValue(true);

            entity.Property(u => u.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(u => u.UpdatedAt)
                .HasDefaultValueSql("NOW()");
        });
    }
}
