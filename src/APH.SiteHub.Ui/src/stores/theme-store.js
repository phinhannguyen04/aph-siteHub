import { create } from 'zustand'

export const THEME_KEY = 'sitehub-theme'
const modes = ['light', 'dark', 'system']

function readMode() {
  try {
    const value = localStorage.getItem(THEME_KEY)
    return modes.includes(value) ? value : 'system'
  } catch {
    return 'system'
  }
}

// Keep in sync with the pre-paint script in index.html.
function applyMode(mode) {
  const dark =
    mode === 'dark' || (mode === 'system' && matchMedia('(prefers-color-scheme: dark)').matches)
  const root = document.documentElement
  root.dataset.theme = dark ? 'dark' : 'light'
  root.style.colorScheme = dark ? 'dark' : 'light'
}

export const useThemeStore = create((set) => ({
  mode: readMode(),
  setMode: (mode) => {
    try {
      localStorage.setItem(THEME_KEY, mode)
    } catch {}
    applyMode(mode)
    set({ mode })
  },
}))

applyMode(useThemeStore.getState().mode)
matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
  if (useThemeStore.getState().mode === 'system') applyMode('system')
})
