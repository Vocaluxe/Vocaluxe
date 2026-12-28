import { watch } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import AppShell from '@/layouts/AppShell.vue'
import { session } from '@/stores/session'
import AdminView from '@/views/AdminView.vue'
import HelpView from '@/views/HelpView.vue'
import LoginView from '@/views/LoginView.vue'
import MoreView from '@/views/MoreView.vue'
import NowView from '@/views/NowView.vue'
import PlayersView from '@/views/PlayersView.vue'
import PlaylistView from '@/views/PlaylistView.vue'
import PlaylistsView from '@/views/PlaylistsView.vue'
import QueueView from '@/views/QueueView.vue'
import RemoteView from '@/views/RemoteView.vue'
import SongsView from '@/views/SongsView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', name: 'login', component: LoginView, meta: { public: true } },
    {
      path: '/',
      component: AppShell,
      children: [
        { path: '', redirect: '/now' },
        { path: 'now', name: 'now', component: NowView },
        { path: 'songs', name: 'songs', component: SongsView },
        { path: 'queue', name: 'queue', component: QueueView },
        { path: 'players', name: 'players', component: PlayersView },
        { path: 'more', name: 'more', component: MoreView },
        { path: 'playlists', name: 'playlists', component: PlaylistsView },
        { path: 'playlists/:id(\\d+)', name: 'playlist', component: PlaylistView, props: (r) => ({ id: Number(r.params.id) }) },
        { path: 'help', name: 'help', component: HelpView },
        { path: 'remote', name: 'remote', component: RemoteView },
        { path: 'admin', name: 'admin', component: AdminView, meta: { admin: true } }
      ]
    },
    { path: '/:pathMatch(.*)*', redirect: '/now' }
  ]
})

let restored: Promise<boolean> | null = null

router.beforeEach(async (to) => {
  restored ??= session.restore().catch(() => false)
  const loggedIn = (await restored) && session.state.session !== null
  if (to.meta.public) return loggedIn && to.name === 'login' ? { name: 'now' } : true
  if (!session.state.session) return { name: 'login', query: to.fullPath !== '/now' ? { next: to.fullPath } : {} }
  if (to.meta.admin && !session.isAdmin.value) return { name: 'more' }
  return true
})

// The session can end at any time (role changed, Vocaluxe restarted): go back to the login page.
watch(
  () => session.state.session,
  (value, old) => {
    if (old && !value) {
      restored = Promise.resolve(false)
      router.replace({ name: 'login' })
    }
  }
)
