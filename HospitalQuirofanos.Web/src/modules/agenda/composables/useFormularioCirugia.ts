import { maximoEdad } from '../../../shared/domain/edadPaciente'
import { computed, nextTick, reactive, ref, watch } from 'vue'
import type { ComponentPublicInstance } from 'vue'
import type {
  CirugiaAgenda,
  GuardarCirugiaAgenda,
  QuirofanoAgenda,
} from '../types/agenda'
export interface FormularioCirugiaProps {
  integrado?: boolean
  soloRegistro?: boolean
  visible: boolean
  fecha: string
  quirofanos: QuirofanoAgenda[]
  cirugia: CirugiaAgenda | null
  mensajeError: string
  guardando: boolean
}

export interface FormularioCirugiaEmit {
  (evento: 'cerrar'): void
  (evento: 'guardar', cirugia: GuardarCirugiaAgenda): void
}

export function useFormularioCirugia(
  props: Readonly<FormularioCirugiaProps>,
  emit: FormularioCirugiaEmit,
) {
const errorLocal = ref('')
const intentoGuardar = ref(false)
const modalFormulario = ref<HTMLElement | null>(null)

function registrarModalFormulario(
  elemento: Element | ComponentPublicInstance | null,
) {
  modalFormulario.value =
    elemento instanceof HTMLElement ? elemento : null
}
type FormularioCirugia = Omit<
  GuardarCirugiaAgenda,
  'edadPaciente' | 'horaFin'
> & {
  edadPaciente: number | null
  duracionMinutos: number
}

const formulario = reactive<FormularioCirugia>({
  fecha: props.fecha,
  quirofanoId: 0,
  horaInicio: '08:00',
  duracionMinutos: 60,
  paciente: '',
  edadPaciente: null,
  unidadEdadPaciente: 'Anos',
  tipoPaciente: 'Sus',
  diagnostico: '',
  cirujano: '',
  instrumentista: null,
  anestesiologo: null,
  circulante: null,
  contenedorInstrumental: null,
  procedimiento: '',
  tipoCirugia: 'Planificada',
  estado: 'Programada',
  observaciones: null,
})

const maximoEdadPermitida = computed(() => maximoEdad(formulario.unidadEdadPaciente))
const editando = computed(() => props.cirugia !== null)

type ClaveCampoObligatorio =
  | 'paciente'
  | 'edadPaciente'
  | 'tipoPaciente'
  | 'diagnostico'
  | 'procedimiento'
  | 'tipoCirugia'
  | 'cirujano'
  | 'estado'
  | 'fecha'
  | 'quirofanoId'
  | 'horaInicio'
  | 'duracionMinutos'

const camposObligatoriosFaltantes = computed(() => [
  {
    clave: 'paciente' as const,
    etiqueta: 'Paciente',
    invalido: !formulario.paciente.trim(),
  },
  {
    clave: 'edadPaciente' as const,
    etiqueta: 'Edad del paciente',
    invalido: formulario.edadPaciente == null || !Number.isInteger(formulario.edadPaciente),
  },
  {
    clave: 'tipoPaciente' as const,
    etiqueta: 'Tipo de paciente',
    invalido: formulario.tipoPaciente === 'SinEspecificar',
  },
  {
    clave: 'diagnostico' as const,
    etiqueta: 'Diagnóstico',
    invalido: !formulario.diagnostico.trim(),
  },
  {
    clave: 'procedimiento' as const,
    etiqueta: 'Procedimiento quirúrgico',
    invalido: !formulario.procedimiento.trim(),
  },
  {
    clave: 'tipoCirugia' as const,
    etiqueta: 'Tipo de cirugía',
    invalido: formulario.tipoCirugia === 'SinEspecificar',
  },
  {
    clave: 'cirujano' as const,
    etiqueta: 'Cirujano responsable',
    invalido: !formulario.cirujano.trim(),
  },
  {
    clave: 'estado' as const,
    etiqueta: 'Estado',
    invalido: !formulario.estado,
  },
  {
    clave: 'fecha' as const,
    etiqueta: 'Fecha',
    invalido: !formulario.fecha,
  },
  {
    clave: 'quirofanoId' as const,
    etiqueta: 'Quirófano',
    invalido: !formulario.quirofanoId,
  },
  {
    clave: 'horaInicio' as const,
    etiqueta: 'Hora de inicio',
    invalido: !formulario.horaInicio,
  },
  {
    clave: 'duracionMinutos' as const,
    etiqueta: 'Tiempo estimado',
    invalido: !formulario.duracionMinutos,
  },
].filter((campo) => campo.invalido))

function campoInvalido(clave: ClaveCampoObligatorio) {
  return intentoGuardar.value && camposObligatoriosFaltantes.value.some(
    (campo) => campo.clave === clave,
  )
}

function mensajeCamposFaltantes() {
  const etiquetas = camposObligatoriosFaltantes.value.map(
    (campo) => campo.etiqueta,
  )

  return etiquetas.length
    ? `Revisa los campos marcados en rojo: ${etiquetas.join(', ')}.`
    : ''
}

const duraciones = Array.from(
  { length: 12 },
  (_, indice) => (indice + 1) * 30,
)

function convertirMinutos(hora: string) {
  const [horas, minutos] = hora.split(':').map(Number)
  return horas * 60 + minutos
}

function calcularDuracion(
  horaInicio: string,
  horaFin: string,
) {
  const duracion =
    convertirMinutos(horaFin) - convertirMinutos(horaInicio)

  return duracion > 0 ? duracion : 60
}

function sumarMinutos(hora: string, cantidad: number) {
  const total = convertirMinutos(hora) + cantidad

  if (total >= 24 * 60) return ''

  const horas = String(Math.floor(total / 60)).padStart(2, '0')
  const minutos = String(total % 60).padStart(2, '0')

  return `${horas}:${minutos}`
}

function etiquetaDuracion(duracion: number) {
  const horas = Math.floor(duracion / 60)
  const minutos = duracion % 60

  if (horas === 0) return `${minutos} minutos`
  if (minutos === 0) return `${horas} ${horas === 1 ? 'hora' : 'horas'}`

  return `${horas} h ${minutos} min`
}

const horaFinCalculada = computed(() =>
  sumarMinutos(formulario.horaInicio, formulario.duracionMinutos),
)

const borradores = new Map<string, FormularioCirugia>()
let claveBorrador: string | null = null

function valoresIniciales(): FormularioCirugia {
  return {
    fecha: props.cirugia?.fecha ?? props.fecha,
    quirofanoId: props.cirugia?.quirofanoId ?? 0,
    horaInicio: props.cirugia?.horaInicio ?? '08:00',
    duracionMinutos: props.cirugia
      ? calcularDuracion(props.cirugia.horaInicio, props.cirugia.horaFin)
      : 60,
    paciente: props.cirugia?.paciente ?? '',
    edadPaciente: props.cirugia?.edadPaciente ?? null,
    unidadEdadPaciente: props.cirugia?.unidadEdadPaciente ?? 'Anos',
    tipoPaciente: props.cirugia?.tipoPaciente ?? 'SinEspecificar',
    diagnostico: props.cirugia?.diagnostico ?? '',
    cirujano: props.cirugia?.cirujano ?? '',
    instrumentista: props.cirugia?.instrumentista ?? null,
    anestesiologo: props.cirugia?.anestesiologo ?? null,
    circulante: props.cirugia?.circulante ?? null,
    contenedorInstrumental: props.cirugia?.contenedorInstrumental ?? null,
    procedimiento: props.cirugia?.procedimiento ?? '',
    tipoCirugia: props.cirugia?.tipoCirugia ?? 'SinEspecificar',
    estado: props.cirugia?.estado ?? 'Programada',
    observaciones: props.cirugia?.observaciones ?? null,
  }
}

function limpiarErrores() {
  errorLocal.value = ''
  intentoGuardar.value = false
}

function descartarBorrador() {
  if (props.guardando) return
  if (claveBorrador) borradores.delete(claveBorrador)
  Object.assign(formulario, valoresIniciales())
  limpiarErrores()
}

function confirmarGuardado() {
  if (claveBorrador) borradores.delete(claveBorrador)
  claveBorrador = null
}

watch(
  () => props.visible,
  (visible) => {
    if (!visible) {
      if (claveBorrador) borradores.set(claveBorrador, { ...formulario })
      return
    }

    claveBorrador = props.cirugia ? `cirugia:${props.cirugia.id}` : 'nueva'
    Object.assign(formulario, borradores.get(claveBorrador) ?? valoresIniciales())
    limpiarErrores()
  },
)

watch(
  camposObligatoriosFaltantes,
  () => {
    if (
      intentoGuardar.value &&
      errorLocal.value.startsWith('Revisa los campos')
    ) {
      errorLocal.value = mensajeCamposFaltantes()
    }
  },
)

async function guardar() {
  if (props.guardando) return
  errorLocal.value = ''
  intentoGuardar.value = true
  const edadPaciente = formulario.edadPaciente

  if (camposObligatoriosFaltantes.value.length) {
    errorLocal.value = mensajeCamposFaltantes()

    await nextTick()
    const primerCampo = modalFormulario.value?.querySelector<HTMLElement>(
      '.campo.invalido input, .campo.invalido select, .campo.invalido textarea, .campo.invalido button',
    )
    primerCampo?.focus({ preventScroll: true })
    primerCampo?.scrollIntoView({ behavior: 'smooth', block: 'center' })
    return
  }

  if (edadPaciente === null) return

  if (!Number.isInteger(edadPaciente) || edadPaciente < 0 || edadPaciente > maximoEdadPermitida.value) {
    errorLocal.value = 'Revisa la edad y la unidad seleccionada.'
    return
  }

  if (!horaFinCalculada.value) {
    errorLocal.value =
      'La duración seleccionada supera el final del día.'
    return
  }

  if (convertirMinutos(formulario.horaInicio) < 8 * 60) {
    errorLocal.value =
      'Las cirugías solo pueden programarse desde las 08:00.'
    return
  }

  if (convertirMinutos(horaFinCalculada.value) > 19 * 60) {
    errorLocal.value =
      'La cirugía debe finalizar hasta las 19:00.'
    return
  }

  const { duracionMinutos: _, ...datosFormulario } = formulario

  emit('guardar', {
    ...datosFormulario,
    horaFin: horaFinCalculada.value,
    paciente: formulario.paciente.trim(),
    edadPaciente,
    diagnostico: formulario.diagnostico.trim(),
    cirujano: formulario.cirujano.trim(),
    instrumentista: formulario.instrumentista?.trim() || null,
    anestesiologo: formulario.anestesiologo?.trim() || null,
    circulante: formulario.circulante?.trim() || null,
    contenedorInstrumental:
      formulario.contenedorInstrumental?.trim() || null,
    procedimiento: formulario.procedimiento.trim(),
    observaciones: formulario.observaciones?.trim() || null,
  })
}
  return {
    errorLocal,
    registrarModalFormulario,
    formulario,
    editando,
    maximoEdadPermitida,
    campoInvalido,
    duraciones,
    etiquetaDuracion,
    horaFinCalculada,
    descartarBorrador,
    confirmarGuardado,
    guardar,
  }
}
