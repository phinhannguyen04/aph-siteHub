import { create } from 'zustand'
import { createJSONStorage, persist } from 'zustand/middleware'

export const SIDEBAR_KEY = 'sitehub-sidebar'

/** App shell state: desktop sidebar, mobile drawer and the tags manager dialog. */
export const useLayoutStore = create(
  persist(
    (set) => ({
      collapsed: false,
      drawerOpen: false,
      tagsOpen: false,

      toggleCollapsed: () => set((state) => ({collapsed: !state.collapsed})),
      setDrawerOpen: (drawerOpen) => set({ drawerOpen }),
      setTagsOpen: (tagsOpen) => set({ tagsOpen }), 
    }),
    {
      name: SIDEBAR_KEY,
      /** Sử dụng localStorage để lưu trữ trạng thái.*/
      storage: createJSONStorage(() => localStorage), 
      partialize: (state) => ({ collapse: state.collapsed }),
    },
  )
)
