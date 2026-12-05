import { createBrowserRouter, Navigate } from 'react-router-dom'
import ProtectedRoute from '../components/common/ProtectedRoute'
import AppShell from '../components/layout/AppShell'
import LoginPage from '../features/auth/LoginPage'
import DashboardPage from '../pages/DashboardPage'
import ProductsPage from '../pages/ProductsPage'
import CategoriesPage from '../pages/CategoriesPage'
import CustomersPage from '../pages/CustomersPage'
import DiscountsPage from '../pages/DiscountsPage'
import FollowUpsPage from '../pages/FollowUpsPage'
import SuppliersPage from '../pages/SuppliersPage'
import ReportsPage from '../pages/ReportsPage'
import SalesPage from '../pages/SalesPage'
import SalesHistoryPage from '../pages/SalesHistoryPage'
import InventoryPage from '../pages/InventoryPage'
import PurchasesPage from '../pages/PurchasesPage'
import PurchaseDetailsPage from '../pages/PurchaseDetailsPage'
import NewPurchasePage from '../pages/NewPurchasePage'
import MasterDataPage from '../pages/MasterDataPage'
import UsersPage from '../pages/UsersPage'
import Unauthorized from '../pages/Unauthorized'
import NotFound from '../pages/NotFound'

export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  { path: '/unauthorized', element: <Unauthorized /> },
  {
    element: <ProtectedRoute />,
    children: [
      {
        path: '/app',
        element: <AppShell><DashboardPage /></AppShell>,
      },
      { path: '/app/products', element: <AppShell><ProductsPage /></AppShell> },
      { path: '/app/categories', element: <AppShell><CategoriesPage /></AppShell> },
      { path: '/app/customers', element: <AppShell><CustomersPage /></AppShell> },
      { path: '/app/discounts', element: <AppShell><DiscountsPage /></AppShell> },
      { path: '/app/followups', element: <AppShell><FollowUpsPage /></AppShell> },
      { path: '/app/suppliers', element: <AppShell><SuppliersPage /></AppShell> },
      { path: '/app/reports', element: <AppShell><ReportsPage /></AppShell> },
      { path: '/app/sales', element: <AppShell><SalesPage /></AppShell> },
      { path: '/app/sales/history', element: <AppShell><SalesHistoryPage /></AppShell> },
      { path: '/app/inventory', element: <AppShell><InventoryPage /></AppShell> },
      { path: '/app/purchases', element: <AppShell><PurchasesPage /></AppShell> },
      { path: '/app/purchases/new', element: <AppShell><NewPurchasePage /></AppShell> },
      { path: '/app/purchases/:id', element: <AppShell><PurchaseDetailsPage /></AppShell> },
      { path: '/app/master-data', element: <AppShell><MasterDataPage /></AppShell> },
      { path: '/app/users', element: <AppShell><UsersPage /></AppShell> },
    ],
  },
  { path: '/', element: <Navigate to="/app" replace /> },
  { path: '*', element: <NotFound /> },
])