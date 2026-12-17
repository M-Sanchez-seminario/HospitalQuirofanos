import { readonly, ref } from 'vue'

const clave = 'hospital-tema'
const preferenciaSistema = window.matchMedia('(prefers-color-scheme: dark)')
function leerPreferencia(): string | null {
    try { return localStorage.getItem(clave) } catch { return null }
}
let preferencia = leerPreferencia()
const oscuro = ref(preferencia === 'oscuro' || (preferencia !== 'claro' && preferenciaSistema.matches))

function aplicar() {
    document.documentElement.dataset.tema = oscuro.value ? 'oscuro' : 'claro'
    document.documentElement.style.colorScheme = oscuro.value ? 'dark' : 'light'
}
aplicar()

preferenciaSistema.addEventListener('change', evento => {
    if (preferencia === 'claro' || preferencia === 'oscuro') return
    oscuro.value = evento.matches
    aplicar()
})
window.addEventListener('storage', evento => {
    if (evento.key !== clave && evento.key !== null) return
    preferencia = leerPreferencia()
    oscuro.value = preferencia === 'oscuro' || (preferencia !== 'claro' && preferenciaSistema.matches)
    aplicar()
})

export function useTema() {
    return {
        oscuro: readonly(oscuro),
        alternar() {
            oscuro.value = !oscuro.value
            preferencia = oscuro.value ? 'oscuro' : 'claro'
            try { localStorage.setItem(clave, preferencia) } catch {   }
            aplicar()
        },
    }
}
