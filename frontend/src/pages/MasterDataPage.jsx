import { useState, useEffect } from 'react'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'

export default function MasterDataPage() {
  const { user } = useAuth()
  const isAdminOrManager = user?.role === ROLE.Administrator || user?.role === ROLE.Manager
  const isInventoryStaffOrCashier = user?.role === ROLE.InventoryStaff || user?.role === ROLE.Cashier

  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">Master Data</h1>

      <p className="text-sm text-gray-500">
        Organize and manage the system{''}s master data categories. Select a section below to navigate.
      </p>

      <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
        <div>
          <h2 className="text-lg font-medium text-primary-dark">Products</h2>
          {isAdminOrManager && (
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/products" className="underline text-primary cursor-pointer">
                Manage products and inventory levels
              </a>
            </p>
          )}
          {(!isAdminOrManager || true) && (
            <p className="mt-2 text-sm">
              <a href="/app/products" className="text-primary cursor-pointer">
                View product catalog
              </a>
            </p>
          )}
        </div>

        <div>
          <h2 className="text-lg font-medium text-primary-dark">Categories</h2>
          {isAdminOrManager && (
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/categories" className="underline text-primary cursor-pointer">
                Manage product categories
              </a>
            </p>
          )}
          {(!isAdminOrManager || true) && (
            <p className="mt-2 text-sm">
              <a href="/app/categories" className="text-primary cursor-pointer">
                View category list
              </a>
            </p>
          )}
        </div>

        <div>
          <h2 className="text-lg font-medium text-primary-dark">Customers</h2>
          {isAdminOrManager && (
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/customers" className="underline text-primary cursor-pointer">
                Manage customer records
              </a>
            </p>
          )}
          {(!isAdminOrManager || true) && (
            <p className="mt-2 text-sm">
              <a href="/app/customers" className="text-primary cursor-pointer">
                View customer list
              </a>
            </p>
          )}
        </div>

        <div>
          <h2 className="text-lg font-medium text-primary-dark">Suppliers</h2>
          {isAdminOrManager && (
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/suppliers" className="underline text-primary cursor-pointer">
                Manage supplier information
              </a>
            </p>
          )}
          {(!isAdminOrManager || true) && (
            <p className="mt-2 text-sm">
              <a href="/app/suppliers" className="text-primary cursor-pointer">
                View supplier list
              </a>
            </p>
          )}
        </div>

        {isAdminOrManager && (
          <div>
            <h2 className="text-lg font-medium text-primary-dark">Users</h2>
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/users" className="underline text-primary cursor-pointer">
                Manage user accounts
              </a>
            </p>
          </div>
        )}

        {isInventoryStaffOrCashier && (
          <div>
            <h2 className="text-lg font-medium text-primary-dark">Inventory</h2>
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/inventory" className="underline text-primary cursor-pointer">
                View and adjust stock levels
              </a>
            </p>
          </div>
        )}

        {isAdminOrManager && (
          <div>
            <h2 className="text-lg font-medium text-primary-dark">Reports</h2>
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/reports" className="underline text-primary cursor-pointer">
                View sales reports and analytics
              </a>
            </p>
          </div>
        )}

        {/* Discounts section for managers/cashiers who can view/apply */}
        {user?.role !== ROLE.InventoryStaff && (
          <div>
            <h2 className="text-lg font-medium text-primary-dark">Discounts</h2>
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/discounts" className="text-primary cursor-pointer">
                View and manage discounts
              </a>
            </p>
          </div>
        )}

        {/* Follow-ups section */}
        {user?.role !== ROLE.InventoryStaff && (
          <div>
            <h2 className="text-lg font-medium text-primary-dark">Follow-ups</h2>
            <p className="mt-2 text-xs text-gray-500">
              <a href="/app/followups" className="text-primary cursor-pointer">
                View and manage customer follow-ups
              </a>
            </p>
          </div>
        )}
      </div>
    </div>
  )
}