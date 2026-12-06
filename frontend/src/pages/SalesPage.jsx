import { useState } from 'react'
import { useQuery, useMutation } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { getProducts } from '../services/productService'
import { getCustomers } from '../services/customerService'
import { getDiscounts } from '../services/discountService'
import { createSale, addSaleItem, removeSaleItem, updateSale, completeSale, getReceipt, addPayment } from '../services/saleService'

export default function SalesPage() {
  const { user } = useAuth()
  const [search, setSearch] = useState('')
  const [categoryId, setCategoryId] = useState('')
  const [cart, setCart] = useState([])
  const [saleId, setSaleId] = useState(null)
  const [error, setError] = useState('')
  const [customerSearch, setCustomerSearch] = useState('')
  const [selectedCustomer, setSelectedCustomer] = useState(null)
  const [selectedDiscountId, setSelectedDiscountId] = useState('')
  const [saleDiscount, setSaleDiscount] = useState(0)
  const [saleTotal, setSaleTotal] = useState(0)
  const [showCheckout, setShowCheckout] = useState(false)
  const [paymentMethod, setPaymentMethod] = useState(0)
  const [paymentAmount, setPaymentAmount] = useState('')
  const [paymentIdempotencyKey, setPaymentIdempotencyKey] = useState('')
  const [checkoutError, setCheckoutError] = useState('')
  const [processing, setProcessing] = useState(false)
  const [successSale, setSuccessSale] = useState(null)
  const [receiptSaleId, setReceiptSaleId] = useState(null)
  const [receiptData, setReceiptData] = useState(null)
  const [receiptLoading, setReceiptLoading] = useState(false)
  const [receiptError, setReceiptError] = useState('')

  const { data: productsData, isLoading } = useQuery({
    queryKey: ['pos-products', search, categoryId],
    queryFn: () => getProducts({ search, categoryId: categoryId || undefined, isActive: true, pageSize: 50 }),
  })

  const { data: customersData } = useQuery({
    queryKey: ['pos-customers', customerSearch],
    queryFn: () => getCustomers({ search: customerSearch, pageSize: 20 }),
    enabled: customerSearch.length > 0,
  })

  const { data: discountsData } = useQuery({
    queryKey: ['pos-discounts'],
    queryFn: () => getDiscounts({ active: true, pageSize: 50 }),
  })

  const createSaleMutation = useMutation({ mutationFn: createSale })
  const addItemMutation = useMutation({ mutationFn: ({ saleId, payload }) => addSaleItem(saleId, payload) })
  const removeItemMutation = useMutation({ mutationFn: ({ saleId, itemId }) => removeSaleItem(saleId, itemId) })

  const products = productsData?.items ?? []

  async function ensureSale() {
    if (saleId) return saleId
    const sale = await createSaleMutation.mutateAsync({ customerId: selectedCustomer?.id ?? null })
    setSaleId(sale.id)
    setSaleDiscount(sale.discountAmount ?? 0)
    setSaleTotal(sale.totalAmount ?? 0)
    return sale.id
  }

  async function selectCustomer(cust) {
    setSelectedCustomer(cust)
    if (!saleId) return
    try {
      const updated = await updateSale(saleId, { customerId: cust ? cust.id : null })
      setSaleDiscount(updated.discountAmount ?? 0)
      setSaleTotal(updated.totalAmount ?? 0)
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to update customer.')
    }
  }

  async function selectDiscount(id) {
    setSelectedDiscountId(id)
    if (!saleId) return
    try {
      const updated = await updateSale(saleId, { discountId: id || null })
      setSaleDiscount(updated.discountAmount ?? 0)
      setSaleTotal(updated.totalAmount ?? 0)
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to apply discount.')
      setSelectedDiscountId('')
    }
  }

  async function loadReceipt(id) {
    setReceiptLoading(true)
    setReceiptError('')
    try {
      const data = await getReceipt(id)
      setReceiptData(data)
    } catch (e) {
      setReceiptError(e?.response?.data?.message || 'Failed to load receipt.')
    } finally {
      setReceiptLoading(false)
    }
  }

  async function handleCheckout() {
    setCheckoutError('')
    if (!saleId) return
    const amount = parseFloat(paymentAmount)
    if (!amount || amount <= 0) {
      setCheckoutError('Enter a valid payment amount.')
      return
    }
    setProcessing(true)
    let key = paymentIdempotencyKey
    if (!key) {
      key = crypto.randomUUID()
      setPaymentIdempotencyKey(key)
    }
    try {
      await addPayment(saleId, { paymentMethod, amount, referenceNumber: null, idempotencyKey: key })
      const completed = await completeSale(saleId)
      setSuccessSale(completed)
      setShowCheckout(false)
      setReceiptSaleId(completed.id)
      loadReceipt(completed.id)
      setCart([])
      setSaleId(null)
      setSelectedCustomer(null)
      setSelectedDiscountId('')
      setSaleDiscount(0)
      setSaleTotal(0)
      setPaymentAmount('')
      setPaymentIdempotencyKey('')
    } catch (e) {
      setCheckoutError(e?.response?.data?.message || 'Checkout failed.')
    } finally {
      setProcessing(false)
    }
  }

  async function addToCart(product) {
    setError('')
    if (product.currentStock <= 0) {
      setError('Product out of stock.')
      return
    }
    const existing = cart.find((c) => c.productId === product.id)
    if (existing) {
      await updateQuantity(existing, existing.quantity + 1)
      return
    }
    try {
      const sid = await ensureSale()
      const item = await addItemMutation.mutateAsync({ saleId: sid, payload: { productId: product.id, quantity: 1 } })
      setCart((prev) => [...prev, {
        productId: product.id,
        saleItemId: item.id,
        name: product.name,
        sku: product.sku,
        unitPrice: product.sellingPrice,
        quantity: 1,
        stock: product.currentStock,
      }])
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to add item.')
    }
  }

  async function updateQuantity(cartItem, newQty) {
    setError('')
    if (newQty < 1) return
    if (newQty > cartItem.stock) {
      setError('Quantity exceeds stock.')
      return
    }
    try {
      const sid = await ensureSale()
      await removeItemMutation.mutateAsync({ saleId: sid, itemId: cartItem.saleItemId })
      const item = await addItemMutation.mutateAsync({ saleId: sid, payload: { productId: cartItem.productId, quantity: newQty } })
      setCart((prev) => prev.map((c) => c.productId === cartItem.productId ? { ...c, saleItemId: item.id, quantity: newQty } : c))
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to update quantity.')
    }
  }

  async function removeItem(cartItem) {
    try {
      if (saleId) await removeItemMutation.mutateAsync({ saleId, itemId: cartItem.saleItemId })
      setCart((prev) => prev.filter((c) => c.productId !== cartItem.productId))
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to remove item.')
    }
  }

  function clearCart() {
    if (!window.confirm('Clear cart?')) return
    setCart([])
    setSaleId(null)
  }

  const subtotal = cart.reduce((sum, c) => sum + c.unitPrice * c.quantity, 0)
  const itemCount = cart.reduce((sum, c) => sum + c.quantity, 0)

  return (
    <div className="space-y-4">
      <header className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold text-primary-dark">Point of Sale</h1>
          <p className="text-sm text-gray-500">Fast checkout for retail transactions.</p>
        </div>
        {user && <div className="text-sm text-gray-600">Cashier: {user.fullName || user.username}</div>}
      </header>

      {error && <p className="text-sm text-red-600">{error}</p>}

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
        <section className="lg:col-span-2 rounded-lg border bg-white p-4">
          <h2 className="mb-3 text-lg font-medium text-primary-dark">Products</h2>
          <input
            type="text"
            placeholder="Search by name or SKU..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full rounded border px-3 py-2"
            aria-label="Product search"
          />
          <div className="mt-3 grid grid-cols-1 gap-2 sm:grid-cols-2">
            {isLoading && <p className="text-sm text-gray-500">Loading...</p>}
            {!isLoading && products.length === 0 && <p className="text-sm text-gray-500">No products found.</p>}
            {products.map((p) => (
              <button
                key={p.id}
                onClick={() => addToCart(p)}
                className="rounded border p-3 text-left hover:bg-gray-50"
              >
                <div className="font-medium">{p.name}</div>
                <div className="text-xs text-gray-500">{p.sku}</div>
                <div className="text-sm">ETB {p.sellingPrice} · Stock: {p.currentStock}</div>
              </button>
            ))}
          </div>
        </section>

        <aside className="rounded-lg border bg-white p-4">
          <h2 className="mb-3 text-lg font-medium text-primary-dark">Cart ({itemCount})</h2>
          <div className="mb-3">
            <label className="text-xs text-gray-500">Customer</label>
            <input
              type="text"
              placeholder="Search customer..."
              value={customerSearch}
              onChange={(e) => setCustomerSearch(e.target.value)}
              className="w-full rounded border px-2 py-1 text-sm"
            />
            {customerSearch && (
              <ul className="mt-1 max-h-32 overflow-auto rounded border text-sm">
                <li className="cursor-pointer p-1 hover:bg-gray-50" onClick={() => { selectCustomer(null); setCustomerSearch('') }}>Walk-in customer</li>
                {(customersData?.items ?? []).map((c) => (
                  <li key={c.id} className="cursor-pointer p-1 hover:bg-gray-50" onClick={() => { selectCustomer(c); setCustomerSearch('') }}>
                    {c.name}
                  </li>
                ))}
              </ul>
            )}
            {selectedCustomer && <p className="mt-1 text-xs text-gray-600">Selected: {selectedCustomer.name}</p>}
          </div>
          <div className="mb-3">
            <label className="text-xs text-gray-500">Discount</label>
            <select value={selectedDiscountId} onChange={(e) => selectDiscount(e.target.value)} className="w-full rounded border px-2 py-1 text-sm">
              <option value="">No discount</option>
              {(discountsData?.items ?? []).map((d) => (
                <option key={d.id} value={d.id}>{d.name}</option>
              ))}
            </select>
          </div>
          {cart.length === 0 && <p className="text-sm text-gray-500">Cart is empty.</p>}
          <ul className="space-y-2">
            {cart.map((c) => (
              <li key={c.productId} className="rounded border p-2 text-sm">
                <div className="flex justify-between">
                  <span className="font-medium">{c.name}</span>
                  <button onClick={() => removeItem(c)} className="text-red-600">Remove</button>
                </div>
                <div className="flex items-center gap-2 mt-1">
                  <button onClick={() => updateQuantity(c, c.quantity - 1)} className="rounded border px-2">-</button>
                  <input
                    type="number"
                    min="1"
                    value={c.quantity}
                    onChange={(e) => updateQuantity(c, Number(e.target.value))}
                    className="w-12 rounded border px-1 text-center"
                  />
                  <button onClick={() => updateQuantity(c, c.quantity + 1)} className="rounded border px-2">+</button>
                  <span className="ml-auto">ETB {(c.unitPrice * c.quantity).toFixed(2)}</span>
                </div>
              </li>
            ))}
          </ul>
          <div className="mt-4 space-y-1 text-sm">
            <div className="flex justify-between">
              <span>Subtotal</span>
              <span>ETB {subtotal.toFixed(2)}</span>
            </div>
            <div className="flex justify-between">
              <span>Discount</span>
              <span>ETB {saleDiscount.toFixed(2)}</span>
            </div>
            <div className="flex justify-between font-medium">
              <span>Total</span>
              <span>ETB {(saleId ? saleTotal : subtotal).toFixed(2)}</span>
            </div>
          </div>
          <div className="mt-4 flex gap-2">
            <button onClick={clearCart} disabled={cart.length === 0} className="rounded border px-3 py-2 text-sm disabled:opacity-50">Clear</button>
            <button onClick={() => setShowCheckout(true)} disabled={cart.length === 0} className="flex-1 rounded bg-primary px-4 py-2 text-white disabled:opacity-50">Checkout</button>
          </div>
        </aside>
      </div>
      {showCheckout && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <div className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">Checkout</h3>
            <div className="space-y-3 text-sm">
              <div className="flex justify-between"><span>Total due</span><span>ETB {(saleId ? saleTotal : subtotal).toFixed(2)}</span></div>
              <label className="block">
                <span className="text-xs text-gray-500">Payment method</span>
                <select value={paymentMethod} onChange={(e) => setPaymentMethod(Number(e.target.value))} className="w-full rounded border px-2 py-1">
                  <option value={0}>Cash</option>
                  <option value={1}>Bank Transfer</option>
                  <option value={2}>Telebirr</option>
                  <option value={3}>Chapa</option>
                </select>
              </label>
              <label className="block">
                <span className="text-xs text-gray-500">Amount</span>
                <input type="number" step="0.01" value={paymentAmount} onChange={(e) => setPaymentAmount(e.target.value)} className="w-full rounded border px-2 py-1" />
              </label>
              {paymentMethod === 0 && paymentAmount && (
                <div className="flex justify-between text-xs text-gray-600">
                  <span>Change due</span>
                  <span>ETB {(parseFloat(paymentAmount || 0) - (saleId ? saleTotal : subtotal)).toFixed(2)}</span>
                </div>
              )}
            </div>
            {checkoutError && <p className="mt-2 text-sm text-red-600">{checkoutError}</p>}
            <div className="mt-4 flex justify-end gap-2">
              <button onClick={() => setShowCheckout(false)} className="rounded border px-3 py-2">Cancel</button>
              <button onClick={handleCheckout} disabled={processing} className="rounded bg-primary px-3 py-2 text-white disabled:opacity-50">
                {processing ? 'Processing...' : 'Complete Sale'}
              </button>
            </div>
          </div>
        </div>
      )}

      {successSale && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <div className="w-full max-w-md rounded-lg bg-white p-6 shadow text-center">
            <h3 className="text-lg font-semibold text-primary-dark">Sale Completed</h3>
            <p className="mt-2 text-sm">{successSale.saleNumber}</p>
            <p className="text-sm">Total: ETB {successSale.totalAmount}</p>
            <button onClick={() => setSuccessSale(null)} className="mt-4 rounded bg-primary px-4 py-2 text-white">Close</button>
          </div>
        </div>
      )}

      {receiptSaleId && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 print:bg-white">
          <div className="w-full max-w-md rounded-lg bg-white p-6 shadow print:shadow-none">
            <div className="print:block">
              <h3 className="text-lg font-semibold text-primary-dark">Receipt</h3>
              {receiptLoading && <p>Loading...</p>}
              {receiptError && <p className="text-red-600">{receiptError}</p>}
              {receiptData && (
                <div className="text-sm">
                  <p>Sale: {receiptData.saleNumber}</p>
                  <p>Date: {new Date(receiptData.completedAt || receiptData.createdAt).toLocaleString()}</p>
                  {receiptData.customerName && <p>Customer: {receiptData.customerName}</p>}
                  <table className="mt-2 w-full text-xs">
                    <thead><tr><th className="text-left">Item</th><th>Qty</th><th>Price</th><th>Total</th></tr></thead>
                    <tbody>
                      {receiptData.items.map((i) => (
                        <tr key={i.id}>
                          <td>{i.productNameSnapshot}</td>
                          <td className="text-center">{i.quantity}</td>
                          <td className="text-right">{i.unitPrice}</td>
                          <td className="text-right">{i.lineTotal}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                  <div className="mt-2 space-y-1">
                    <div className="flex justify-between"><span>Subtotal</span><span>ETB {receiptData.subtotal}</span></div>
                    <div className="flex justify-between"><span>Discount</span><span>ETB {receiptData.discountAmount}</span></div>
                    <div className="flex justify-between font-medium"><span>Total</span><span>ETB {receiptData.totalAmount}</span></div>
                    <div className="flex justify-between"><span>Paid</span><span>ETB {receiptData.paidAmount}</span></div>
                    <div className="flex justify-between"><span>Change</span><span>ETB {receiptData.changeAmount}</span></div>
                  </div>
                  <div className="mt-2">
                    {receiptData.payments.map((p) => (
                      <p key={p.id} className="text-xs">{p.paymentMethod}: ETB {p.amount}</p>
                    ))}
                  </div>
                </div>
              )}
            </div>
            <div className="mt-4 flex justify-end gap-2 print:hidden">
              <button onClick={() => window.print()} className="rounded bg-primary px-3 py-2 text-white">Print Receipt</button>
              <button onClick={() => { setReceiptSaleId(null); setReceiptData(null) }} className="rounded border px-3 py-2">Close</button>
            </div>
          </div>
        </div>
      )}

    </div>
  )
}