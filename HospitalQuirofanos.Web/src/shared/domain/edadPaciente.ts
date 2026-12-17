export type UnidadEdadPaciente = 'Anos' | 'Meses' | 'Dias'
export function maximoEdad(unidad: UnidadEdadPaciente = 'Anos') {
  return unidad === 'Meses' ? 1560 : unidad === 'Dias' ? 47482 : 130
}
export function formatearEdad(edad?: number | null, unidad: UnidadEdadPaciente = 'Anos') {
  if (edad == null || !Number.isFinite(edad)) return '—'
  if (unidad === 'Dias') return `${edad} ${edad === 1 ? 'día' : 'días'}`
  if (unidad === 'Meses') {
    const anos = Math.floor(edad / 12), meses = edad % 12
    if (anos === 0) return `${meses} ${meses === 1 ? 'mes' : 'meses'}`
    const principal = `${anos} ${anos === 1 ? 'año' : 'años'}`
    return meses ? `${principal} y ${meses} ${meses === 1 ? 'mes' : 'meses'}` : principal
  }
  return `${edad} ${edad === 1 ? 'año' : 'años'}`
}
