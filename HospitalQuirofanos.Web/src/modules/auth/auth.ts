import { ref } from 'vue'
import { httpClient, ApiError } from '../../shared/services/httpClient'
export interface UsuarioSesion { id: number; cuenta: string; nombre: string; rol: 'Administrador' | 'Registro' }
const usuario = ref<UsuarioSesion | null>(null)
let comprobada = false
let pendiente: Promise<void> | null = null
export const auth = {
  usuario,
  async comprobar() {
    if (comprobada) return
    pendiente ??= (async () => {
      try { usuario.value = await httpClient.get<UsuarioSesion>('/auth/sesion'); comprobada = true }
      catch (e) {
        if (e instanceof ApiError && e.status === 401) { usuario.value = null; comprobada = true }
        else throw e
      }
      finally { pendiente = null }
    })()
    await pendiente
  },
  async entrar(cuenta: string, password: string, recordarme: boolean) {
    usuario.value = await httpClient.post<UsuarioSesion>('/auth/login', { cuenta, password, recordarme })
    comprobada = true
  },
  async salir() {
    await httpClient.post('/auth/logout')
    usuario.value = null
    comprobada = true
  },
  expirar() { usuario.value = null; comprobada = true },
  destino() { return usuario.value?.rol === 'Administrador' ? '/estadisticas' : '/registro' },
}
