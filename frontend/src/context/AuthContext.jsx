import React, { createContext, useContext, useState, useCallback, useEffect } from 'react'
import { useQueryClient } from '@tanstack/react-query'

const STORAGE_KEY = 'scms_auth'

const AuthContext = createContext(null)

function readStored() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (!raw) return { token: null, user: null, expiresAt: null }
    const parsed = JSON.parse(raw)
    return {
      token: parsed.token ?? null,
      user: parsed.user ?? null,
      expiresAt: parsed.expiresAt ?? null,
    }
  } catch {
    return { token: null, user: null, expiresAt: null }
  }
}

function isExpired(expiresAt) {
  if (!expiresAt) return false
  const t = new Date(expiresAt).getTime()
  return Number.isFinite(t) && t <= Date.now()
}

export function AuthProvider({ children }) {
  const queryClient = useQueryClient()
  const [state, setState] = useState(() => {
    const s = readStored()
    if (s.token && isExpired(s.expiresAt)) {
      localStorage.removeItem(STORAGE_KEY)
      return { token: null, user: null, expiresAt: null }
    }
    return s
  })

  const login = useCallback((token, user, expiresAt) => {
    const next = { token, user, expiresAt }
    localStorage.setItem(STORAGE_KEY, JSON.stringify(next))
    setState(next)
  }, [])

  const logout = useCallback(() => {
    localStorage.removeItem(STORAGE_KEY)
    setState({ token: null, user: null, expiresAt: null })
    queryClient.clear()
  }, [queryClient])

  useEffect(() => {
    const handler = () => logout()
    window.addEventListener('scms:unauthorized', handler)
    return () => window.removeEventListener('scms:unauthorized', handler)
  }, [logout])

  const value = {
    token: state.token,
    user: state.user,
    expiresAt: state.expiresAt,
    isAuthenticated: Boolean(state.token) && !isExpired(state.expiresAt),
    login,
    logout,
  }

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}