import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { claseEstadoCirugia, etiquetaEstadoCirugia, resolverEstadoCirugia } from '../../../shared/domain/estadoCirugia'
import { ApiError } from '../../../shared/services/httpClient'
import type { CirugiaDto, EstadoCirugiaDto } from '../../agenda/services/cirugiasService'
import { quirofanosService, type QuirofanoDto } from '../../agenda/services/quirofanosService'
import { generarReporteProgramacionPdf } from '../services/reporteProgramacionPdf'
import { reportesService, type FiltrosReporte, type ResumenReporte } from '../services/reportesService'

export function useReportes() {
    function convertirISO(fecha: Date) {
        return `${fecha.getFullYear()}-${String(fecha.getMonth() + 1).padStart(2, '0')}-${String(fecha.getDate()).padStart(2, '0')}`
    }

    const ahora = ref(new Date())
    const fechaDesde = ref(convertirISO(ahora.value))
    const fechaHasta = ref(fechaDesde.value)
    const estadoSeleccionado = ref<EstadoCirugiaDto | ''>('')
    const quirofanoSeleccionado = ref('')
    const busqueda = ref('')
    const registros = ref<CirugiaDto[]>([])
    const catalogoQuirofanos = ref<QuirofanoDto[]>([])
    const cargando = ref(false)
    const errorCarga = ref('')
    const ultimaActualizacion = ref<Date | null>(null)
    const resumenVacio = (): ResumenReporte => ({ total: 0, finalizadas: 0, reprogramadas: 0, minutosProgramados: 0 })
    const resumen = ref<ResumenReporte>(resumenVacio())
    const cursores = ref<Array<string | undefined>>([undefined])
    const indicePagina = ref(0)
    const siguiente = ref<string | null>(null)
    const limite = 50
    const generandoDiario = ref(false)
    const errorPdfDiario = ref('')
    let solicitudActual = 0
    let peticionActual: AbortController | undefined
    let peticionPdf: AbortController | undefined
    let temporizadorBusqueda: ReturnType<typeof setTimeout> | undefined
    let temporizadorActualizacion: ReturnType<typeof setInterval> | undefined

    const estados: EstadoCirugiaDto[] = ['Programada', 'Preparacion', 'EnCirugia', 'Finalizada', 'Reprogramada', 'Cancelada']
    const opcionesEstado = computed(() => [
        { value: '', label: 'Todos los estados', tone: 'neutro' },
        ...estados.map(estado => ({ value: estado, label: etiquetaEstadoCirugia(estado), tone: claseEstadoCirugia(estado) })),
    ])
    const opcionesQuirofano = computed(() => [
        { value: '', label: 'Todos los quirófanos', tone: 'neutro' },
        ...catalogoQuirofanos.value.map(sala => ({ value: String(sala.id), label: `Q${sala.id} · ${sala.nombre}`, tone: 'quirofano' })),
    ])
    const registrosFiltrados = computed(() => registros.value)
    const totalRegistros = computed(() => resumen.value.total)
    const cantidadFinalizadas = computed(() => resumen.value.finalizadas)
    const cantidadReprogramadas = computed(() => resumen.value.reprogramadas)
    const porcentajeFinalizadas = computed(() => totalRegistros.value ? Math.round(cantidadFinalizadas.value / totalRegistros.value * 100) : 0)
    const horasProgramadas = computed(() => {
        const horas = Math.floor(resumen.value.minutosProgramados / 60)
        const minutos = resumen.value.minutosProgramados % 60
        return horas === 0 ? `${minutos} min` : minutos === 0 ? `${horas} h` : `${horas} h ${minutos} min`
    })
    const numeroPagina = computed(() => indicePagina.value + 1)
    const hayAnterior = computed(() => indicePagina.value > 0)
    const haySiguiente = computed(() => siguiente.value !== null)
    const inicioPagina = computed(() => registros.value.length ? indicePagina.value * limite + 1 : 0)
    const finPagina = computed(() => registros.value.length ? indicePagina.value * limite + registros.value.length : 0)

    function filtrosActuales(referencia = ahora.value): FiltrosReporte {
        return {
            fechaDesde: fechaDesde.value,
            fechaHasta: fechaHasta.value,
            fechaReferencia: convertirISO(referencia),
            horaReferencia: `${String(referencia.getHours()).padStart(2, '0')}:${String(referencia.getMinutes()).padStart(2, '0')}:${String(referencia.getSeconds()).padStart(2, '0')}`,
            estado: estadoSeleccionado.value,
            quirofanoId: quirofanoSeleccionado.value,
            buscar: busqueda.value.trim(),
        }
    }

    function mensajeApi(error: unknown) {
        if (error instanceof ApiError && error.datos && typeof error.datos === 'object' && 'mensaje' in error.datos && typeof error.datos.mensaje === 'string') return error.datos.mensaje
        return error instanceof Error ? error.message : 'No se pudo cargar el reporte.'
    }

    async function cargarPagina(incluirResumen: boolean) {
        const solicitud = ++solicitudActual
        peticionActual?.abort()
        peticionActual = new AbortController()
        errorCarga.value = ''
        if (!fechaDesde.value || !fechaHasta.value || fechaDesde.value > fechaHasta.value) {
            registros.value = []
            resumen.value = resumenVacio()
            siguiente.value = null
            cargando.value = false
            errorCarga.value = 'Selecciona un período válido para el reporte.'
            return
        }
        cargando.value = true
        try {
            const resultado = await reportesService.obtener({
                ...filtrosActuales(), limite, despues: cursores.value[indicePagina.value], incluirResumen,
            }, peticionActual.signal)
            if (solicitud !== solicitudActual) return
            registros.value = resultado.registros.map(c => ({ ...c, horaInicio: c.horaInicio.slice(0, 5), horaFin: c.horaFin.slice(0, 5) }))
            if (resultado.resumen) resumen.value = resultado.resumen
            siguiente.value = resultado.siguiente
            ultimaActualizacion.value = new Date()
        } catch (error) {
            if (solicitud !== solicitudActual) return
            registros.value = []
            siguiente.value = null
            resumen.value = resumenVacio()
            errorCarga.value = mensajeApi(error)
        } finally {
            if (solicitud === solicitudActual) cargando.value = false
        }
    }

    async function cargarRegistros() {
        clearTimeout(temporizadorBusqueda)
        ahora.value = new Date()
        indicePagina.value = 0
        cursores.value = [undefined]
        await cargarPagina(true)
    }
    async function siguientePagina() {
        if (cargando.value || !siguiente.value) return
        cursores.value = [...cursores.value.slice(0, indicePagina.value + 1), siguiente.value]
        indicePagina.value++
        await cargarPagina(false)
    }
    async function anteriorPagina() {
        if (cargando.value || !hayAnterior.value) return
        indicePagina.value--
        await cargarPagina(false)
    }
    function limpiarFiltros() {
        fechaDesde.value = convertirISO(new Date())
        fechaHasta.value = fechaDesde.value
        estadoSeleccionado.value = ''
        quirofanoSeleccionado.value = ''
        busqueda.value = ''
    }
    function formatearFecha(fecha: string) {
        return new Intl.DateTimeFormat('es-BO', { day: '2-digit', month: 'short', year: 'numeric' }).format(new Date(`${fecha}T12:00:00`))
    }
    function estadoSegunHorario(cirugia: CirugiaDto) {
        return resolverEstadoCirugia(cirugia, cirugia.fecha, ahora.value)
    }
    function etiquetaTipoPaciente(tipo: CirugiaDto['tipoPaciente']) {
        return { SinEspecificar: 'No registrado', Sus: 'SUS', Particular: 'Particular' }[tipo]
    }
    function etiquetaTipoCirugia(tipo: CirugiaDto['tipoCirugia']) {
        return { SinEspecificar: 'No registrado', Planificada: 'Planificada', Emergencia: 'Emergencia' }[tipo]
    }

    async function exportarPdf(filtros: FiltrosReporte) {
        if (generandoDiario.value) return
        generandoDiario.value = true
        errorPdfDiario.value = ''
        peticionPdf = new AbortController()
        try {
            const datos = await reportesService.obtenerParaPdf(filtros, peticionPdf.signal)
            if (!datos.length) throw new Error('No hay cirugías registradas para el período y los filtros seleccionados.')
            const referencia = new Date(`${filtros.fechaReferencia}T${filtros.horaReferencia}`)
            generarReporteProgramacionPdf(datos.map(c => ({ ...c, estado: resolverEstadoCirugia(c, c.fecha, referencia) })), filtros.fechaDesde, filtros.fechaHasta)
        } catch (error) {
            if (!peticionPdf.signal.aborted) errorPdfDiario.value = mensajeApi(error)
        } finally {
            generandoDiario.value = false
        }
    }
    async function generarPDF() {
        if (cargando.value || errorCarga.value) return
        await exportarPdf(filtrosActuales())
    }
    async function generarPDFDeFecha(fecha: string) {
        await exportarPdf({ ...filtrosActuales(new Date()), fechaDesde: fecha, fechaHasta: fecha, estado: '', quirofanoId: '', buscar: '' })
    }
    async function generarPDFDiario() { await generarPDFDeFecha(convertirISO(new Date())) }

    watch([fechaDesde, fechaHasta, quirofanoSeleccionado, estadoSeleccionado, busqueda], () => {
        ++solicitudActual
        peticionActual?.abort()
        clearTimeout(temporizadorBusqueda)
        cargando.value = true
        temporizadorBusqueda = setTimeout(() => { void cargarRegistros() }, 300)
    })
    onMounted(() => {
        void cargarRegistros()
        void quirofanosService.listar().then(salas => { catalogoQuirofanos.value = salas }).catch(error => { errorCarga.value = mensajeApi(error) })
        temporizadorActualizacion = setInterval(() => {
            if (!document.hidden && !cargando.value && !generandoDiario.value && indicePagina.value === 0) void cargarRegistros()
        }, 30_000)
    })
    onBeforeUnmount(() => {
        ++solicitudActual
        peticionActual?.abort()
        peticionPdf?.abort()
        clearTimeout(temporizadorBusqueda)
        clearInterval(temporizadorActualizacion)
    })
    return {
        ultimaActualizacion, cargando, errorCarga, registrosFiltrados, fechaDesde, fechaHasta,
        estadoSeleccionado, quirofanoSeleccionado, busqueda, opcionesEstado, opcionesQuirofano,
        cantidadFinalizadas, porcentajeFinalizadas, cantidadReprogramadas, horasProgramadas,
        totalRegistros, numeroPagina, hayAnterior, haySiguiente, inicioPagina, finPagina,
        siguientePagina, anteriorPagina, cargarRegistros, limpiarFiltros, generarPDF, generarPDFDiario,
        generarPDFDeFecha, generandoDiario, errorPdfDiario, formatearFecha,
        claseEstado: claseEstadoCirugia, estadoSegunHorario, etiquetaEstado: etiquetaEstadoCirugia,
        etiquetaTipoPaciente, etiquetaTipoCirugia,
    }
}
