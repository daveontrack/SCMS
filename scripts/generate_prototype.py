# -*- coding: utf-8 -*-
import os
base="docs/ui-prototype"
os.makedirs(base, exist_ok=True)

css = """
*{box-sizing:border-box}body{margin:0;font-family:Inter,system-ui,sans-serif;background:#F3F4F6;color:#111827}
.layout{display:flex;min-height:100vh}.sidebar{width:230px;background:#1E3A8A;color:#fff;padding:16px;flex-shrink:0}
.sidebar h2{margin:0 0 16px;font-size:18px}.sidebar nav a{display:block;color:#fff;text-decoration:none;padding:9px 12px;border-radius:6px;margin-bottom:4px;font-size:14px}
.sidebar nav a:hover,.sidebar nav a.active{background:#3B82F6}.content{flex:1;padding:24px}.topbar{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
.topbar h1{margin:0;font-size:22px}.card{background:#fff;padding:18px;border-radius:8px;box-shadow:0 1px 3px rgba(0,0,0,.08);margin-bottom:16px}
.grid{display:grid;gap:16px}.grid-4{grid-template-columns:repeat(4,1fr)}.grid-2{grid-template-columns:repeat(2,1fr)}.stat{padding:16px}.stat .label{color:#6B7280;font-size:12px}.stat .value{font-size:22px;font-weight:700;margin-top:4px}
.btn{display:inline-block;background:#1E3A8A;color:#fff;padding:8px 14px;border-radius:6px;text-decoration:none;margin-right:8px;font-size:14px;border:none;cursor:pointer}
.btn.secondary{background:#6B7280}.btn.success{background:#16A34A}.btn.warning{background:#D97706}.btn.danger{background:#DC2626}.btn.ghost{background:transparent;color:#1E3A8A;border:1px solid #1E3A8A}
table{width:100%;border-collapse:collapse;background:#fff;border-radius:8px;overflow:hidden}th,td{padding:10px;border-bottom:1px solid #E5E7EB;text-align:left;font-size:14px}th{background:#F9FAFB;font-weight:600}
.badge{display:inline-block;padding:2px 8px;border-radius:999px;font-size:12px;font-weight:600}.badge.success{background:#DCFCE7;color:#166534}.badge.warning{background:#FEF3C7;color:#92400E}.badge.danger{background:#FEE2E2;color:#991B1B}.badge.neutral{background:#E5E7EB;color:#374151}
.form-row{display:grid;grid-template-columns:repeat(2,1fr);gap:12px;margin-bottom:12px}.form-group{display:flex;flex-direction:column}.form-group label{font-size:12px;color:#6B7280;margin-bottom:4px}.form-group input,.form-group select,.form-group textarea{padding:8px;border:1px solid #D1D5DB;border-radius:6px;font-size:14px}
.empty{padding:24px;text-align:center;color:#6B7280}.error{background:#FEE2E2;color:#991B1B;padding:12px;border-radius:6px;margin-bottom:12px}.loading{padding:24px;text-align:center;color:#6B7280}
.chart-placeholder{height:180px;background:linear-gradient(180deg,#DBEAFE,#F3F4F6);border-radius:8px;display:flex;align-items:center;justify-content:center;color:#6B7280}
.modal{background:#fff;border-radius:8px;padding:20px;box-shadow:0 10px 30px rgba(0,0,0,.2);max-width:520px;margin:16px 0}
.sidebar .role{font-size:12px;opacity:.8;margin-bottom:12px}
"""
open(os.path.join(base,"styles.css"),"w").write(css)

nav_items = [
 ("Dashboard","dashboard.html"),
 ("Products","products.html"),
 ("Categories","categories.html"),
 ("Customers","customers.html"),
 ("Suppliers","suppliers.html"),
 ("Sales / Checkout","sales.html"),
 ("Sales History","sales-history.html"),
 ("Inventory","inventory.html"),
 ("Purchases","purchases.html"),
 ("New Purchase","new-purchase.html"),
 ("Purchase Details","purchase-details.html"),
 ("Reports","reports.html"),
 ("Discounts","discounts.html"),
 ("Follow-ups","followups.html"),
 ("Master Data","master-data.html"),
 ("Users","users.html"),
 ("Unauthorized","unauthorized.html"),
 ("Not Found","not-found.html"),
]

def page(title, active, body):
    nav = "".join(f'<a href="{href}" class="{"active" if href==active else ""}">{name}</a>' for name,href in nav_items)
    return f"""<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"/><meta name="viewport" content="width=device-width,initial-scale=1"/><title>{title} - SCMS</title><link rel="stylesheet" href="styles.css"/></head>
<body><div class="layout"><aside class="sidebar"><h2>SCMS</h2><div class="role">Role: Admin</div><nav>{nav}</nav></aside>
<main class="content"><div class="topbar"><h1>{title}</h1><a class="btn ghost" href="index.html">Logout</a></div>{body}</main></div></body></html>"""

# index / login
login_body = """
<div class="card" style="max-width:420px;margin:60px auto">
<h2>Login</h2>
<div class="form-group"><label>Username</label><input type="text" placeholder="admin"/></div>
<div class="form-group"><label>Password</label><input type="password" placeholder="********"/></div>
<a class="btn" href="dashboard.html">Sign in</a>
<p class="empty">Demo: admin / (configured)</p>
</div>
"""
open(os.path.join(base,"index.html"),"w").write(page("Login","",login_body).replace('<aside class="sidebar">','<!-- no sidebar -->').replace('</aside>',''))

# dashboard
dash_body = """
<div class="grid grid-4">
<div class="card stat"><div class="label">Today's Sales (ETB)</div><div class="value">12,450.00</div></div>
<div class="card stat"><div class="label">Transactions</div><div class="value">48</div></div>
<div class="card stat"><div class="label">Low Stock Items</div><div class="value">7</div></div>
<div class="card stat"><div class="label">Customers</div><div class="value">124</div></div>
</div>
<div class="grid grid-2">
<div class="card"><h3>Revenue (last 7 days)</h3><div class="chart-placeholder">Chart</div></div>
<div class="card"><h3>Recent Transactions</h3><table><thead><tr><th>Sale #</th><th>Customer</th><th>Total</th><th>Status</th></tr></thead><tbody>
<tr><td>SL-20261201-AB12</td><td>Abebe K.</td><td>450.00</td><td><span class="badge success">Completed</span></td></tr>
<tr><td>SL-20261201-CD34</td><td>—</td><td>1,200.00</td><td><span class="badge warning">Draft</span></td></tr>
</tbody></table></div>
</div>
<div class="card"><h3>Low Stock Alerts</h3><table><thead><tr><th>Product</th><th>Stock</th><th>Threshold</th></tr></thead><tbody>
<tr><td>Coffee 500g</td><td>3</td><td>10</td></tr><tr><td>Sugar 1kg</td><td>5</td><td>10</td></tr></tbody></table></div>
"""
open(os.path.join(base,"dashboard.html"),"w").write(page("Dashboard","dashboard.html",dash_body))

# products
prod_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Search</label><input placeholder="name or SKU"/></div><div class="form-group"><label>Category</label><select><option>All</option><option>Beverages</option></select></div></div>
<a class="btn" href="#">Add Product</a></div>
<div class="card"><table><thead><tr><th>SKU</th><th>Name</th><th>Category</th><th>Price (ETB)</th><th>Stock</th><th>Status</th><th>Actions</th></tr></thead><tbody>
<tr><td>SKU-001</td><td>Coffee 500g</td><td>Beverages</td><td>120.00</td><td>3</td><td><span class="badge warning">Low</span></td><td><a href="#">Edit</a> <a href="#">Deactivate</a></td></tr>
<tr><td>SKU-002</td><td>Sugar 1kg</td><td>Groceries</td><td>80.00</td><td>50</td><td><span class="badge success">Active</span></td><td><a href="#">Edit</a> <a href="#">Deactivate</a></td></tr>
</tbody></table><p class="empty">No products found.</p></div>
<div class="card"><h3>Add/Edit Product</h3><div class="form-row"><div class="form-group"><label>SKU</label><input/></div><div class="form-group"><label>Name</label><input/></div></div>
<div class="form-row"><div class="form-group"><label>Category</label><select><option>Beverages</option></select></div><div class="form-group"><label>Unit</label><input/></div></div>
<div class="form-row"><div class="form-group"><label>Cost Price</label><input/></div><div class="form-group"><label>Selling Price</label><input/></div></div>
<a class="btn success" href="#">Save</a><a class="btn secondary" href="#">Cancel</a></div>
"""
open(os.path.join(base,"products.html"),"w").write(page("Products","products.html",prod_body))

# categories
cat_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Name</label><input/></div><div class="form-group"><label>Description</label><input/></div></div><a class="btn success" href="#">Save</a></div>
<div class="card"><table><thead><tr><th>Name</th><th>Description</th><th>Status</th><th>Actions</th></tr></thead><tbody>
<tr><td>Beverages</td><td>Drinks</td><td><span class="badge success">Active</span></td><td><a href="#">Edit</a> <a href="#">Deactivate</a></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"categories.html"),"w").write(page("Categories","categories.html",cat_body))

# customers
cust_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Search</label><input placeholder="name or phone"/></div></div><a class="btn" href="#">Add Customer</a></div>
<div class="card"><table><thead><tr><th>Name</th><th>Phone</th><th>Status</th><th>Actions</th></tr></thead><tbody>
<tr><td>Abebe Kebede</td><td>0911000000</td><td><span class="badge success">Active</span></td><td><a href="#">Edit</a> <a href="#">History</a></td></tr>
</tbody></table></div>
<div class="card"><h3>Purchase History</h3><table><thead><tr><th>Sale #</th><th>Date</th><th>Total</th><th>Status</th></tr></thead><tbody>
<tr><td>SL-20261201-AB12</td><td>2026-12-01</td><td>450.00</td><td><span class="badge success">Completed</span></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"customers.html"),"w").write(page("Customers","customers.html",cust_body))

# suppliers
sup_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Name</label><input/></div><div class="form-group"><label>Contact Person</label><input/></div></div><a class="btn success" href="#">Save</a></div>
<div class="card"><table><thead><tr><th>Name</th><th>Contact</th><th>Phone</th><th>Status</th></tr></thead><tbody>
<tr><td>ABC Suppliers</td><td>Abebe</td><td>0911223344</td><td><span class="badge success">Active</span></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"suppliers.html"),"w").write(page("Suppliers","suppliers.html",sup_body))

# sales checkout
sales_body = """
<div class="grid grid-2">
<div class="card"><h3>Product Search</h3><input placeholder="search product" style="width:100%;padding:8px;margin-bottom:8px"/>
<table><thead><tr><th>Product</th><th>Price</th><th>Stock</th><th></th></tr></thead><tbody>
<tr><td>Coffee 500g</td><td>120.00</td><td>3</td><td><a class="btn" href="#">Add</a></td></tr>
</tbody></table></div>
<div class="card"><h3>Cart</h3><table><thead><tr><th>Item</th><th>Qty</th><th>Line Total</th><th></th></tr></thead><tbody>
<tr><td>Coffee 500g</td><td><input type="number" value="1" style="width:60px"/></td><td>120.00</td><td><a href="#">Remove</a></td></tr>
</tbody></table>
<div style="margin-top:12px"><strong>Subtotal:</strong> 120.00 ETB<br/><strong>Total:</strong> 120.00 ETB</div>
<div style="margin-top:12px"><label>Customer</label><select style="width:100%;padding:8px"><option>Walk-in</option><option>Abebe Kebede</option></select></div>
<div style="margin-top:12px"><h4>Payments</h4><div class="form-row"><div class="form-group"><label>Method</label><select><option>Cash</option><option>Bank Transfer</option><option>Telebirr</option><option>Chapa</option></select></div><div class="form-group"><label>Amount</label><input/></div></div><a class="btn" href="#">Add Payment</a></div>
<div style="margin-top:12px"><a class="btn success" href="#">Complete Sale</a><a class="btn secondary" href="#">Save Draft</a></div>
</div>
</div>
<div class="card modal"><h3>Receipt</h3><p>Sale # SL-20261201-AB12</p><p>Total: 120.00 ETB</p><p>Paid: 120.00 ETB</p><a class="btn" href="#">Print</a><a class="btn secondary" href="#">Close</a></div>
"""
open(os.path.join(base,"sales.html"),"w").write(page("Sales / Checkout","sales.html",sales_body))

# sales history
sh_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Status</label><select><option>All</option><option>Draft</option><option>Completed</option><option>Cancelled</option></select></div><div class="form-group"><label>Sale #</label><input/></div></div></div>
<div class="card"><table><thead><tr><th>Sale #</th><th>Customer</th><th>Total</th><th>Paid</th><th>Status</th><th>Actions</th></tr></thead><tbody>
<tr><td>SL-20261201-AB12</td><td>Abebe K.</td><td>450.00</td><td>450.00</td><td><span class="badge success">Completed</span></td><td><a href="#">View</a> <a href="#">Cancel</a></td></tr>
<tr><td>SL-20261201-CD34</td><td>—</td><td>1,200.00</td><td>0.00</td><td><span class="badge warning">Draft</span></td><td><a href="#">View</a></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"sales-history.html"),"w").write(page("Sales History","sales-history.html",sh_body))

# inventory
inv_body = """
<div class="card"><table><thead><tr><th>Product</th><th>Current Stock</th><th>Threshold</th><th>Status</th></tr></thead><tbody>
<tr><td>Coffee 500g</td><td>3</td><td>10</td><td><span class="badge warning">Low</span></td></tr>
<tr><td>Sugar 1kg</td><td>50</td><td>10</td><td><span class="badge success">OK</span></td></tr>
</tbody></table></div>
<div class="card"><h3>Stock Adjustment</h3><div class="form-row"><div class="form-group"><label>Product</label><select><option>Coffee 500g</option></select></div><div class="form-group"><label>Quantity (+/-)</label><input/></div></div>
<div class="form-group"><label>Reason</label><input/></div><a class="btn success" href="#">Submit</a></div>
<div class="card"><h3>Movement History</h3><table><thead><tr><th>Date</th><th>Product</th><th>Type</th><th>Qty Change</th><th>By</th></tr></thead><tbody>
<tr><td>2026-12-01</td><td>Coffee 500g</td><td>Sale</td><td>-2</td><td>cashier</td></tr>
</tbody></table></div>
<div class="card"><h3>Reconciliation</h3><p>Ledger vs cached balance check (read-only).</p><a class="btn" href="#">Run</a></div>
"""
open(os.path.join(base,"inventory.html"),"w").write(page("Inventory","inventory.html",inv_body))

# purchases
pur_body = """
<div class="card"><a class="btn" href="new-purchase.html">New Purchase</a></div>
<div class="card"><table><thead><tr><th>Purchase #</th><th>Supplier</th><th>Status</th><th>Total</th><th>Actions</th></tr></thead><tbody>
<tr><td>PO-20261201-001</td><td>ABC Suppliers</td><td><span class="badge warning">Draft</span></td><td>5,000.00</td><td><a href="purchase-details.html">View</a> <a href="#">Receive</a></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"purchases.html"),"w").write(page("Purchases","purchases.html",pur_body))

# new purchase
np_body = """
<div class="card"><h3>Create Purchase</h3><div class="form-row"><div class="form-group"><label>Supplier</label><select><option>ABC Suppliers</option></select></div><div class="form-group"><label>Purchase Date</label><input type="date"/></div></div>
<div class="form-group"><label>Product</label><select><option>Coffee 500g</option></select></div>
<div class="form-row"><div class="form-group"><label>Ordered Qty</label><input/></div><div class="form-group"><label>Unit Cost</label><input/></div></div>
<a class="btn success" href="#">Save</a><a class="btn secondary" href="purchases.html">Cancel</a></div>
"""
open(os.path.join(base,"new-purchase.html"),"w").write(page("New Purchase","new-purchase.html",np_body))

# purchase details
pd_body = """
<div class="card"><h3>Purchase PO-20261201-001</h3><p>Supplier: ABC Suppliers | Status: Draft</p>
<table><thead><tr><th>Product</th><th>Ordered</th><th>Received</th><th>Unit Cost</th></tr></thead><tbody>
<tr><td>Coffee 500g</td><td>50</td><td>0</td><td>100.00</td></tr>
</tbody></table>
<div style="margin-top:12px"><div class="form-row"><div class="form-group"><label>Qty Receiving</label><input/></div><div class="form-group"><label>Delivery Ref</label><input/></div></div><a class="btn success" href="#">Receive</a></div>
</div>
"""
open(os.path.join(base,"purchase-details.html"),"w").write(page("Purchase Details","purchase-details.html",pd_body))

# reports
rep_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>From</label><input type="date"/></div><div class="form-group"><label>To</label><input type="date"/></div></div><a class="btn" href="#">Apply</a></div>
<div class="grid grid-2">
<div class="card"><h3>Daily Sales</h3><div class="chart-placeholder">Chart</div><p>Total: 12,450.00 ETB | Count: 48</p></div>
<div class="card"><h3>Payment Summary</h3><table><thead><tr><th>Method</th><th>Total</th><th>Count</th></tr></thead><tbody>
<tr><td>Cash</td><td>8,000.00</td><td>30</td></tr><tr><td>Telebirr</td><td>4,450.00</td><td>18</td></tr></tbody></table></div>
</div>
<div class="card"><h3>Stock Levels</h3><table><thead><tr><th>Product</th><th>Stock</th></tr></thead><tbody><tr><td>Coffee 500g</td><td>3</td></tr></tbody></table></div>
"""
open(os.path.join(base,"reports.html"),"w").write(page("Reports","reports.html",rep_body))

# discounts
disc_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Name</label><input/></div><div class="form-group"><label>Type</label><select><option>Percentage</option><option>Amount</option></select></div></div>
<div class="form-row"><div class="form-group"><label>Value</label><input/></div><div class="form-group"><label>Scope</label><select><option>Sale</option><option>Product</option><option>Category</option></select></div></div>
<a class="btn success" href="#">Save</a></div>
<div class="card"><table><thead><tr><th>Name</th><th>Type</th><th>Value</th><th>Status</th></tr></thead><tbody>
<tr><td>10% Off</td><td>Percentage</td><td>10</td><td><span class="badge success">Active</span></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"discounts.html"),"w").write(page("Discounts","discounts.html",disc_body))

# followups
fu_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Title</label><input/></div><div class="form-group"><label>Due Date</label><input type="date"/></div></div>
<div class="form-group"><label>Description</label><textarea></textarea></div><a class="btn success" href="#">Save</a></div>
<div class="card"><table><thead><tr><th>Title</th><th>Customer</th><th>Due</th><th>Status</th></tr></thead><tbody>
<tr><td>Follow up on complaint</td><td>Abebe K.</td><td>2026-12-10</td><td><span class="badge warning">Pending</span></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"followups.html"),"w").write(page("Follow-ups","followups.html",fu_body))

# master data
md_body = """
<div class="card"><p>Master data overview: categories, products, customers, suppliers.</p>
<div class="grid grid-2"><div class="card"><h3>Categories</h3><p>3 active</p></div><div class="card"><h3>Products</h3><p>12 active</p></div></div></div>
"""
open(os.path.join(base,"master-data.html"),"w").write(page("Master Data","master-data.html",md_body))

# users
users_body = """
<div class="card"><div class="form-row"><div class="form-group"><label>Username</label><input/></div><div class="form-group"><label>Role</label><select><option>Cashier</option><option>Manager</option><option>InventoryStaff</option></select></div></div>
<div class="form-group"><label>Full Name</label><input/></div><a class="btn success" href="#">Create User</a></div>
<div class="card"><table><thead><tr><th>Username</th><th>Full Name</th><th>Role</th><th>Status</th><th>Actions</th></tr></thead><tbody>
<tr><td>cashier1</td><td>Cashier One</td><td>Cashier</td><td><span class="badge success">Active</span></td><td><a href="#">Deactivate</a></td></tr>
</tbody></table></div>
"""
open(os.path.join(base,"users.html"),"w").write(page("Users","users.html",users_body))

# unauthorized
unauth_body = """
<div class="card" style="text-align:center"><h2>Unauthorized</h2><p>You do not have permission to access this page.</p><a class="btn" href="dashboard.html">Go to Dashboard</a></div>
"""
open(os.path.join(base,"unauthorized.html"),"w").write(page("Unauthorized","unauthorized.html",unauth_body))

# not found
nf_body = """
<div class="card" style="text-align:center"><h2>404 - Not Found</h2><p>The page you requested does not exist.</p><a class="btn" href="dashboard.html">Go to Dashboard</a></div>
"""
open(os.path.join(base,"not-found.html"),"w").write(page("Not Found","not-found.html",nf_body))

# fix index sidebar removal already done
print("generated")
