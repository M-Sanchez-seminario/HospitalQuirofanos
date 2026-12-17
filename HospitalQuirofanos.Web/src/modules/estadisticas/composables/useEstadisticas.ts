import type { UnidadEdadPaciente } from '../../../shared/domain/edadPaciente'
import {
  computed,
  onBeforeUnmount,
  onMounted,
  ref,
  watch,
} from 'vue'
import type { Component } from 'vue'
import { AlertTriangle, CalendarDays, Clock3, DoorOpen } from 'lucide-vue-next'
import {
  claseEstadoCirugia,
  etiquetaEstadoCirugia,
  resolverEstadoCirugia,
} from '../../../shared/domain/estadoCirugia'
import { ApiError } from '../../../shared/services/httpClient'
import { cirugiasService } from '../../agenda/services/cirugiasService'
import type {
  CirugiaDto,
  EstadoCirugiaDto,
} from '../../agenda/services/cirugiasService'
import { quirofanosService } from '../../agenda/services/quirofanosService'
import type { QuirofanoDto } from '../../agenda/services/quirofanosService'

export function useEstadisticas() {

interface CirugiaResumen {
  id: number
  horaInicio: string
  horaFin: string
  paciente: string
  edadPaciente?: number | null
  unidadEdadPaciente?: UnidadEdadPaciente
  tipoPaciente: CirugiaDto['tipoPaciente']
  tipoCirugia: CirugiaDto['tipoCirugia']
  diagnostico?: string | null
  procedimiento: string
  cirujano: string
  instrumentista?: string | null
  anestesiologo?: string | null
  circulante?: string | null
  contenedorInstrumental?: string | null
  quirofano: string
  estado: EstadoCirugiaDto
}

interface TarjetaIndicador {
  titulo: string
  valor: string | number
  detalle: string
  icono: Component
  clase: string
}

const hoy = formatearFecha(new Date())
const ahora = ref(new Date())
const fechaSeleccionada = ref(hoy)
const cirugias = ref<CirugiaResumen[]>([])
const quirofanos = ref<QuirofanoDto[]>([])
const cargando = ref(false)
const errorCarga = ref('')
let temporizadorEstados:
  | ReturnType<typeof setInterval>
  | undefined

const estados: EstadoCirugiaDto[] = [
  'Programada',
  'Preparacion',
  'EnCirugia',
  'Finalizada',
  'Reprogramada',
  'Cancelada',
]

const cirugiasDelDia = computed(
  () => cirugias.value,
)

const quirofanosActivos = computed(() =>
  quirofanos.value.filter(
    (quirofano) => quirofano.habilitado,
  ).length,
)

const pacientesSus = computed(() =>
  cirugiasDelDia.value.filter(
    (cirugia) =>
      estadoSegunHorario(cirugia) !== 'Cancelada' &&
      cirugia.tipoPaciente === 'Sus',
  ).length,
)

const pacientesParticulares = computed(() =>
  cirugiasDelDia.value.filter(
    (cirugia) =>
      estadoSegunHorario(cirugia) !== 'Cancelada' &&
      cirugia.tipoPaciente === 'Particular',
  ).length,
)

const fechaLegible = computed(() =>
  new Intl.DateTimeFormat('es-BO', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  }).format(
    new Date(
      `${fechaSeleccionada.value}T12:00:00`,
    ),
  ),
)

const tarjetas = computed<TarjetaIndicador[]>(() => [
  {
    titulo: 'Cirugías del día',
    valor: cirugiasDelDia.value.length,
    detalle: 'Programación registrada',
    icono: CalendarDays,
    clase: 'verde',
  },
  {
    titulo: 'Quirófanos activos',
    valor:
      `${quirofanosActivos.value}/${quirofanos.value.length}`,
    detalle: quirofanos.value.some(
      (x) => !x.habilitado,
    )
      ? 'Existen salas inhabilitadas'
      : 'Todas las salas están disponibles',
    icono: DoorOpen,
    clase: 'verde',
  },
  {
    titulo: 'Cirugías en preparación',
    valor: cirugiasDelDia.value.filter(
      (cirugia) =>
        estadoSegunHorario(cirugia) === 'Preparacion',
    ).length,
    detalle: 'En preparación para la cirugía',
    icono: Clock3,
    clase: 'amarillo',
  },
  {
    titulo: 'Cirugías de emergencia',
    valor: cirugiasDelDia.value.filter(
      (cirugia) =>
        estadoSegunHorario(cirugia) !== 'Cancelada' &&
        cirugia.tipoCirugia === 'Emergencia',
    ).length,
    detalle: 'Ingresos quirúrgicos de emergencia',
    icono: AlertTriangle,
    clase: 'rojo',
  },
])

const resumenEstados = computed(() =>
  estados.map((estado) => {
    const cantidad =
      cirugiasDelDia.value.filter(
        (cirugia) =>
          estadoSegunHorario(cirugia) === estado,
      ).length

    const porcentaje =
      cirugiasDelDia.value.length === 0
        ? 0
        : Math.round(
            (cantidad /
              cirugiasDelDia.value.length) *
              100,
          )

    return {
      estado,
      etiqueta: etiquetaEstado(estado),
      cantidad,
      porcentaje,
      clase: claseEstado(estado),
    }
  }),
)

const ocupacionQuirofanos = computed(() =>
  quirofanos.value.map((quirofano) => {
    const cirugiasSala =
      cirugiasDelDia.value.filter(
        (cirugia) =>
          cirugia.quirofano ===
            quirofano.nombre &&
          estadoSegunHorario(cirugia) !== 'Cancelada',
      )

    const minutosOcupados =
      cirugiasSala.reduce(
        (total, cirugia) =>
          total +
          convertirMinutos(
            cirugia.horaFin,
          ) -
          convertirMinutos(
            cirugia.horaInicio,
          ),
        0,
      )

    const porcentaje = Math.min(
      100,
      Math.round(
        (minutosOcupados / 720) * 100,
      ),
    )

    return {
      nombre: quirofano.nombre,
      porcentaje,
      detalle: quirofano.habilitado
        ? `${formatearDuracion(
            minutosOcupados,
          )} programadas`
        : quirofano.motivoInhabilitacion ??
          'Inhabilitado',
      habilitado: quirofano.habilitado,
    }
  }),
)

function formatearFecha(fecha: Date) {
  const anio = fecha.getFullYear()
  const mes = String(
    fecha.getMonth() + 1,
  ).padStart(2, '0')
  const dia = String(
    fecha.getDate(),
  ).padStart(2, '0')

  return `${anio}-${mes}-${dia}`
}

function abreviarPaciente(nombre: string): string {
  if (nombre.trim().endsWith('[DEMO]')) {
    return `${abreviarPaciente(nombre.trim().slice(0, -6).trim())} [DEMO]`
  }
  const partes = nombre.trim().split(/\s+/)

  if (partes.length < 2) {
    return partes[0] ?? ''
  }

  return `${partes[0]} ${partes.at(-1)?.charAt(0)}.`
}

function mapearCirugia(
  cirugia: CirugiaDto,
): CirugiaResumen {
  return {
    id: cirugia.id,
    horaInicio:
      cirugia.horaInicio.slice(0, 5),
    horaFin: cirugia.horaFin.slice(0, 5),
    paciente:
      abreviarPaciente(cirugia.paciente),
    edadPaciente: cirugia.edadPaciente,
    unidadEdadPaciente: cirugia.unidadEdadPaciente,
    tipoPaciente: cirugia.tipoPaciente,
    tipoCirugia: cirugia.tipoCirugia,
    diagnostico: cirugia.diagnostico,
    procedimiento: cirugia.procedimiento,
    cirujano: cirugia.cirujano,
    instrumentista: cirugia.instrumentista,
    anestesiologo: cirugia.anestesiologo,
    circulante: cirugia.circulante,
    contenedorInstrumental: cirugia.contenedorInstrumental,
    quirofano: cirugia.quirofano,
    estado: cirugia.estado,
  }
}

function convertirMinutos(hora: string) {
  const [horas, minutos] = hora
    .split(':')
    .map(Number)

  return horas * 60 + minutos
}

function formatearDuracion(minutos: number) {
  const horas = Math.floor(minutos / 60)
  const resto = minutos % 60

  if (horas === 0) {
    return `${resto} min`
  }

  if (resto === 0) {
    return `${horas} h`
  }

  return `${horas} h ${resto} min`
}

function estadoSegunHorario(
    cirugia: CirugiaResumen,
): EstadoCirugiaDto {
    return resolverEstadoCirugia(
        cirugia,
        fechaSeleccionada.value,
        ahora.value,
    )
}

function claseEstado(estado: EstadoCirugiaDto) {
    return claseEstadoCirugia(estado)
}

function etiquetaEstado(estado: EstadoCirugiaDto) {
    return etiquetaEstadoCirugia(estado)
}

function mensajeApi(error: unknown) {
  if (
    error instanceof ApiError &&
    error.datos &&
    typeof error.datos === 'object' &&
    'mensaje' in error.datos &&
    typeof error.datos.mensaje === 'string'
  ) {
    return error.datos.mensaje
  }

  return error instanceof Error
    ? error.message
    : 'No se pudieron cargar las estadísticas.'
}

async function cargarDatos() {
  cargando.value = true
  errorCarga.value = ''

  try {
    const [resultado, salas] =
      await Promise.all([
        cirugiasService.listar({
          fecha: fechaSeleccionada.value,
        }),
        quirofanosService.listar(),
      ])

    cirugias.value =
      resultado.map(mapearCirugia)
    quirofanos.value = salas
  } catch (error) {
    errorCarga.value = mensajeApi(error)
  } finally {
    cargando.value = false
  }
}

function irHoy() {
  if (fechaSeleccionada.value === hoy) {
    void cargarDatos()
    return
  }

  fechaSeleccionada.value = hoy
}

watch(fechaSeleccionada, () => {
  void cargarDatos()
})

onMounted(() => {
  ahora.value = new Date()
  void cargarDatos()

  temporizadorEstados = setInterval(() => {
    ahora.value = new Date()
  }, 30_000)
})

onBeforeUnmount(() => {
  if (temporizadorEstados) {
    clearInterval(temporizadorEstados)
  }
})

  return {
    fechaSeleccionada,
    quirofanos,
    cargando,
    errorCarga,
    cirugiasDelDia,
    quirofanosActivos,
    pacientesSus,
    pacientesParticulares,
    fechaLegible,
    tarjetas,
    resumenEstados,
    ocupacionQuirofanos,
    irHoy,
    claseEstado,
    estadoSegunHorario,
    etiquetaEstado,
  }
}
