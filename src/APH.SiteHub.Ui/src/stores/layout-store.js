import { create } from 'zustand'

export const SIDEBAR_KEY = 'sitehub-sidebar'

/** Whether the desktop sidebar was left collapsed last time. */
function readCollapsed() {
  try {
    return localStorage.getItem(SIDEBAR_KEY) === 'collapsed'
  } catch {
    return false
  }
}

/** App shell state: desktop sidebar, mobile drawer and the tags manager dialog. */
export const useLayoutStore = create((set, get) => ({
  collapsed: readCollapsed(),
  drawerOpen: false,
  tagsOpen: false,
  toggleCollapsed: () => {
    const collapsed = !get().collapsed
    try {
      localStorage.setItem(SIDEBAR_KEY, collapsed ? 'collapsed' : 'expanded')
    } catch {}
    set({ collapsed })
  },
  setDrawerOpen: (drawerOpen) => set({ drawerOpen }),
  setTagsOpen: (tagsOpen) => set({ tagsOpen }),
}))
