export type EstadoCirugia =
  | 'Programada'
  | 'Preparacion'
  | 'EnCirugia'
  | 'Finalizada'
  | 'Reprogramada'
  | 'Cancelada'

export interface CirugiaConHorario {
  estado: EstadoCirugia
  fecha?: string
  horaInicio: string
  horaFin: string
}

const CLASES_ESTADO: Record<EstadoCirugia, string> = {
  Programada: 'programada',
  Preparacion: 'preparacion',
  EnCirugia: 'en-cirugia',
  Finalizada: 'finalizada',
  Reprogramada: 'reprogramada',
  Cancelada: 'cancelada',
}

const ETIQUETAS_ESTADO: Record<EstadoCirugia, string> = {
  Programada: 'Programada',
  Preparacion: 'Preparación',
  EnCirugia: 'En cirugía',
  Finalizada: 'Finalizada',
  Reprogramada: 'Reprogramada',
  Cancelada: 'Cancelada',
}

const ESTADOS_MANUALES = new Set<EstadoCirugia>([
  'Cancelada',
  'Reprogramada',
  'Finalizada',
])

function normalizarHora(hora: string) {
  return hora.length === 5 ? `${hora}:00` : hora
}

export function resolverEstadoCirugia(
  cirugia: CirugiaConHorario,
  fechaReferencia: string,
  instante: Date | number = Date.now(),
): EstadoCirugia {
  if (ESTADOS_MANUALES.has(cirugia.estado)) {
    return cirugia.estado
  }

  const fecha = cirugia.fecha ?? fechaReferencia
  const inicio = new Date(
    `${fecha}T${normalizarHora(cirugia.horaInicio)}`,
  ).getTime()
  const fin = new Date(
    `${fecha}T${normalizarHora(cirugia.horaFin)}`,
  ).getTime()
  const instanteActual =
    instante instanceof Date ? instante.getTime() : instante

  if (instanteActual >= fin) return 'Finalizada'
  if (instanteActual >= inicio) return 'EnCirugia'
  if (instanteActual >= inicio - 30 * 60 * 1000) {
    return 'Preparacion'
  }

  return 'Programada'
}

export function claseEstadoCirugia(estado: EstadoCirugia) {
  return CLASES_ESTADO[estado]
}

export function etiquetaEstadoCirugia(estado: EstadoCirugia) {
  return ETIQUETAS_ESTADO[estado]
}