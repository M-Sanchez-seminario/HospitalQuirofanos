import { auth } from '../../modules/auth/auth'
import {
    createRouter,
    createWebHistory,
} from 'vue-router'

const router = createRouter({
    history: createWebHistory(
        import.meta.env.BASE_URL,
    ),

    routes: [
        { path: '/login', name: 'login', component: () => import('../../modules/auth/pages/LoginPage.vue') },
        { path: '/registro', name: 'registro', component: () => import('../../modules/auth/pages/RegistroPage.vue') },
        { path: '/cuenta', name: 'cuenta', component: () => import('../../modules/auth/pages/CuentaPage.vue') },
        {
            path: '/',
            component: () =>
                import('../layouts/AppLayout.vue'),

            children: [
                {
                    path: '',
                    redirect: '/estadisticas',
                },
                {
                    path: 'estadisticas',
                    name: 'estadisticas',
                    component: () =>
                        import(
                            '../../modules/estadisticas/pages/EstadisticasPage.vue'
                        ),
                },
                {
                    path: 'programaciones',
                    name: 'programaciones',
                    component: () =>
                        import(
                            '../../modules/agenda/pages/AgendaPage.vue'
                        ),
                },
                {
                    path: 'pizarra',
                    name: 'pizarra',
                    component: () =>
                        import(
                            '../../modules/pizarra/pages/PizarraQuirurgicaPage.vue'
                        ),
                },
                {
                    path: 'reportes',
                    name: 'reportes',
                    component: () =>
                        import(
                            '../../modules/reportes/pages/ReportesPage.vue'
                        ),
                },
                {
                    path: 'agenda',
                    redirect: '/programaciones',
                },
            ],
        },
    ],
})

router.beforeEach(async (to) => {
    try { await auth.comprobar() }
    catch { return to.path === '/login' ? true : '/login' }
    if (!auth.usuario.value) return to.path === '/login' ? true : '/login'
    if (to.path === '/login' || to.path === '/') return auth.destino()
    if (auth.usuario.value.rol === 'Registro' && !['/registro', '/cuenta'].includes(to.path)) return '/registro'
    return true
})
window.addEventListener('sesion-expirada', () => {
    auth.expirar()
    void router.replace('/login')
})
export default router
