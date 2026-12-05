export default function Unauthorized() {
  return (
    <div className="flex min-h-screen items-center justify-center bg-bg">
      <div className="text-center">
        <h1 className="text-2xl font-semibold text-primary-dark">403 - Unauthorized</h1>
        <p className="mt-2 text-gray-600">You do not have permission to view this page.</p>
      </div>
    </div>
  )
}