import {
    computed,
    nextTick,
    onBeforeUnmount,
    onMounted,
    ref,
    useTemplateRef,
    watch,
} from 'vue'
import type { ComponentPublicInstance } from 'vue'
import { useRoute } from 'vue-router'
import {
    claseEstadoCirugia,
    etiquetaEstadoCirugia,
    resolverEstadoCirugia,
} from '../../../shared/domain/estadoCirugia'
import { ApiError } from '../../../shared/services/httpClient'
import { cirugiasService } from '../services/cirugiasService'
import type { CirugiaDto } from '../services/cirugiasService'
import { quirofanosService } from '../services/quirofanosService'
import type {
    CirugiaAgenda,
    EstadoCirugia,
    GuardarCirugiaAgenda,
    QuirofanoAgenda,
} from '../types/agenda'

export function usePlanificadorQuirofanos() {
    const ruta = useRoute()

    const HORA_INICIAL = 8
    const HORA_FINAL = 19
    const MINUTOS_AGENDA =
        (HORA_FINAL - HORA_INICIAL) * 60

    const hoyClave = formatearClave(new Date())

    const fechaEnlace = typeof ruta.query.fecha === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(ruta.query.fecha)
        ? ruta.query.fecha : hoyClave
    const fechaSeleccionada = ref(fechaEnlace)
    const fechaMostrada = ref(fechaEnlace)
    const direccionDia = ref('adelante')
    let solicitudAgenda = 0
    const busqueda = ref('')
    const cirugiaSeleccionada =
        ref<CirugiaAgenda | null>(null)
    const mostrarFormulario = ref(false)
    const errorFormulario = ref('')
    const errorCarga = ref('')
    const cargando = ref(false)
    const guardando = ref(false)
    const cirugiaEditada = ref<CirugiaAgenda | null>(null)
    const formularioCirugia = useTemplateRef<{ confirmarGuardado(): void }>('formularioCirugia')
    const reloj = ref(Date.now())
    const vistaSemanal = ref(false)
    const panelSemanal = ref<HTMLElement | null>(null)
    let intervaloReloj: number | undefined

    function registrarPanelSemanal(
        elemento: Element | ComponentPublicInstance | null,
    ) {
        panelSemanal.value =
            elemento instanceof HTMLElement ? elemento : null
    }
    const horas = Array.from(
        { length: HORA_FINAL - HORA_INICIAL },
        (_, indice) =>
            `${String(HORA_INICIAL + indice).padStart(
                2,
                '0',
            )}:00`,
    )

    const quirofanos = ref<QuirofanoAgenda[]>([])
    const cirugias = ref<CirugiaAgenda[]>([])

    const fechaLegible = computed(() =>
        new Intl.DateTimeFormat('es-BO', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
            year: 'numeric',
        }).format(
            new Date(`${fechaSeleccionada.value}T12:00:00`),
        ),
    )

    const diasSemana = computed(() => crearDiasSemana(fechaSeleccionada.value))

    const rangoSemanaLegible = computed(() => {
        const dias = diasSemana.value
        const inicio = new Date(`${dias[0].clave}T12:00:00`)
        const fin = new Date(`${dias[6].clave}T12:00:00`)
        const formato = new Intl.DateTimeFormat('es-BO', {
            day: 'numeric',
            month: 'short',
        })

        return `${formato.format(inicio)} – ${formato.format(fin)} de ${fin.getFullYear()}`
    })

    const cirugiasDelDia = computed(() =>
        cirugias.value.filter(
            (cirugia) =>
                cirugia.fecha === fechaMostrada.value,
        ),
    )

    const cirugiasFiltradas = computed(() => {
        const texto = busqueda.value
            .trim()
            .toLocaleLowerCase()

        if (!texto) {
            return cirugiasDelDia.value
        }

        return cirugiasDelDia.value.filter((cirugia) =>
            [
                cirugia.paciente,
                cirugia.procedimiento,
                cirugia.especialidad,
                cirugia.cirujano,
            ].some((campo) =>
                campo.toLocaleLowerCase().includes(texto),
            ),
        )
    })

    const cirugiasFiltradasSemana = computed(() => {
        const texto = busqueda.value.trim().toLocaleLowerCase()

        if (!texto) return cirugias.value

        return cirugias.value.filter((cirugia) =>
            [
                cirugia.paciente,
                cirugia.procedimiento,
                cirugia.especialidad,
                cirugia.cirujano,
            ].some((campo) => campo.toLocaleLowerCase().includes(texto)),
        )
    })

    function formatearClave(fecha: Date) {
        const anio = fecha.getFullYear()
        const mes = String(fecha.getMonth() + 1).padStart(
            2,
            '0',
        )
        const dia = String(fecha.getDate()).padStart(2, '0')

        return `${anio}-${mes}-${dia}`
    }

    function crearDiasSemana(clave: string) {
        const seleccionada = new Date(`${clave}T12:00:00`)
        const desplazamiento = (seleccionada.getDay() + 6) % 7
        const lunes = new Date(seleccionada)
        lunes.setDate(seleccionada.getDate() - desplazamiento)

        return Array.from({ length: 7 }, (_, indice) => {
            const fecha = new Date(lunes)
            fecha.setDate(lunes.getDate() + indice)
            const claveDia = formatearClave(fecha)

            return {
                clave: claveDia,
                nombre: new Intl.DateTimeFormat('es-BO', {
                    weekday: 'short',
                }).format(fecha).replace('.', ''),
                fechaCorta: new Intl.DateTimeFormat('es-BO', {
                    day: 'numeric',
                    month: 'short',
                }).format(fecha).replace('.', ''),
                esHoy: claveDia === hoyClave,
                seleccionado: claveDia === fechaSeleccionada.value,
            }
        })
    }

    function cambiarDia(cantidad: number) {
        const fecha = new Date(
            `${fechaSeleccionada.value}T12:00:00`,
        )

        fecha.setDate(fecha.getDate() + cantidad * (vistaSemanal.value ? 7 : 1))

        fechaSeleccionada.value = formatearClave(fecha)
        cirugiaSeleccionada.value = null
    }

    function irHoy() {
        fechaSeleccionada.value = formatearClave(
            new Date(),
        )
        cirugiaSeleccionada.value = null
    }

    function abrirVistaSemanal() {
        if (vistaSemanal.value) return
        vistaSemanal.value = true
        cirugiaSeleccionada.value = null
        void cargarCirugias()
    }

    function cerrarVistaSemanal() {
        vistaSemanal.value = false
        cirugiaSeleccionada.value = null
    }

    function abrirDiaSemana(fecha: string) {
        vistaSemanal.value = false
        cirugiaSeleccionada.value = null
        fechaSeleccionada.value = fecha
    }

    async function abrirCirugiaSemana(cirugia: CirugiaAgenda) {
        vistaSemanal.value = false
        fechaSeleccionada.value = cirugia.fecha
        await nextTick()
        cirugiaSeleccionada.value = cirugia
    }

    function cerrarSemanaFuera(event: MouseEvent) {
        if (
            vistaSemanal.value &&
            !panelSemanal.value?.contains(event.target as Node)
        ) {
            cerrarVistaSemanal()
        }
    }

    function cerrarSemanaEscape(event: KeyboardEvent) {
        if (event.key === 'Escape') cerrarVistaSemanal()
    }

    function convertirMinutos(hora: string) {
        const [horasValor, minutosValor] = hora
            .split(':')
            .map(Number)

        return horasValor * 60 + minutosValor
    }

    function abrirFormulario() {
        errorFormulario.value = ''
        cirugiaEditada.value = null
        mostrarFormulario.value = true
    }

    function editarCirugia() {
        if (!cirugiaSeleccionada.value) return

        errorFormulario.value = ''
        cirugiaEditada.value = cirugiaSeleccionada.value
        mostrarFormulario.value = true
    }

    function cerrarFormulario() {
        if (guardando.value) return
        mostrarFormulario.value = false
        errorFormulario.value = ''
    }

    function mensajeApi(error: unknown) {
        if (error instanceof ApiError &&
            error.datos && typeof error.datos === 'object' &&
            'mensaje' in error.datos &&
            typeof error.datos.mensaje === 'string') {
            return error.datos.mensaje
        }

        return error instanceof Error
            ? error.message
            : 'Ocurrió un error inesperado.'
    }

    function mapearCirugia(dto: CirugiaDto): CirugiaAgenda {
        return {
            id: dto.id,
            fecha: dto.fecha,
            horaInicio: dto.horaInicio.slice(0, 5),
            horaFin: dto.horaFin.slice(0, 5),
            pacienteId: dto.pacienteId,
            paciente: dto.paciente,
            edadPaciente: dto.edadPaciente,
            unidadEdadPaciente: dto.unidadEdadPaciente,
            tipoPaciente: dto.tipoPaciente,
            diagnostico: dto.diagnostico,
            cirujanoId: dto.cirujanoId,
            cirujano: dto.cirujano,
            instrumentista: dto.instrumentista,
            anestesiologoId: dto.anestesiologoId,
            anestesiologo: dto.anestesiologo,
            circulante: dto.circulante,
            contenedorInstrumental: dto.contenedorInstrumental,
            quirofanoId: dto.quirofanoId,
            procedimiento: dto.procedimiento,
            especialidad: dto.especialidad,
            tipoCirugia: dto.tipoCirugia,
            estado: dto.estado,
            observaciones: dto.observaciones,
        }
    }

    async function cargarCatalogos() {
        quirofanos.value = await quirofanosService.listar()
    }

    async function cargarCirugias() {
        const solicitud = ++solicitudAgenda
        const fechaSolicitada = fechaSeleccionada.value
        cargando.value = true
        errorCarga.value = ''

        try {
            const filtros = vistaSemanal.value
                ? {
                    fechaDesde: diasSemana.value[0].clave,
                    fechaHasta: diasSemana.value[6].clave,
                }
                : { fecha: fechaSolicitada }

            const resultado = await cirugiasService.listar(filtros)
            if (solicitud !== solicitudAgenda) return
            cirugias.value = resultado.map(mapearCirugia)
            fechaMostrada.value = fechaSolicitada

            if (cirugiaSeleccionada.value) {
                cirugiaSeleccionada.value = cirugias.value.find(
                    x => x.id === cirugiaSeleccionada.value?.id,
                ) ?? null
            }
        } catch (error) {
            if (solicitud !== solicitudAgenda) return
            cirugias.value = []
            fechaMostrada.value = fechaSolicitada
            errorCarga.value = mensajeApi(error)
        } finally {
            if (solicitud === solicitudAgenda) cargando.value = false
        }
    }
    async function guardarCirugia(
        datos: GuardarCirugiaAgenda,
    ) {
        if (guardando.value) return
        errorFormulario.value = ''
        guardando.value = true

        try {
            const solicitud = { ...datos }
            const guardada = cirugiaEditada.value
                ? await cirugiasService.actualizar(cirugiaEditada.value.id, solicitud)
                : await cirugiasService.crear(solicitud)

            formularioCirugia.value?.confirmarGuardado()
            fechaSeleccionada.value = guardada.fecha
            await cargarCirugias()
            cirugiaSeleccionada.value = mapearCirugia(guardada)
            mostrarFormulario.value = false
            cirugiaEditada.value = null
        } catch (error) {
            errorFormulario.value = mensajeApi(error)
        } finally {
            guardando.value = false
        }
    }

    async function eliminarCirugia() {
        const seleccionada = cirugiaSeleccionada.value
        if (!seleccionada || !window.confirm(
            `¿Eliminar la cirugía “${seleccionada.procedimiento}”?`,
        )) return

        errorCarga.value = ''

        try {
            await cirugiasService.eliminar(seleccionada.id)
            cirugiaSeleccionada.value = null
            await cargarCirugias()
        } catch (error) {
            errorCarga.value = mensajeApi(error)
        }
    }

    function estiloCirugia(cirugia: CirugiaAgenda) {
        const inicioAgenda = HORA_INICIAL * 60
        const inicio = convertirMinutos(
            cirugia.horaInicio,
        )
        const fin = convertirMinutos(cirugia.horaFin)
        const porcentajeInicio =
            ((inicio - inicioAgenda) / MINUTOS_AGENDA) * 100
        const porcentajeDuracion =
            ((fin - inicio) / MINUTOS_AGENDA) * 100

        return {
            left: `${porcentajeInicio}%`,
            width: `max(calc(${porcentajeDuracion}% - 6px), 72px)`,
        }
    }

    function claseEstado(estado: EstadoCirugia) {
        return claseEstadoCirugia(estado)
    }

    function estadoSegunHorario(
        cirugia: CirugiaAgenda,
    ): EstadoCirugia {
        return resolverEstadoCirugia(
            cirugia,
            fechaSeleccionada.value,
            reloj.value,
        )
    }

    function etiquetaEstado(estado: EstadoCirugia) {
        return etiquetaEstadoCirugia(estado)
    }

    function etiquetaTipoPaciente(tipo: CirugiaAgenda['tipoPaciente']) {
        return {
            SinEspecificar: 'No registrado',
            Sus: 'SUS',
            Particular: 'Particular',
        }[tipo]
    }

    function etiquetaTipoCirugia(tipo: CirugiaAgenda['tipoCirugia']) {
        return {
            SinEspecificar: 'No registrado',
            Planificada: 'Planificada',
            Emergencia: 'Emergencia',
        }[tipo]
    }

    function cirugiasDelQuirofano(
        idQuirofano: number,
    ) {
        return cirugiasFiltradas.value.filter(
            (cirugia) =>
                cirugia.quirofanoId === idQuirofano,
        )
    }

    function cirugiasDeSemana(idQuirofano: number, fecha: string) {
        return cirugiasFiltradasSemana.value
            .filter((cirugia) =>
                cirugia.quirofanoId === idQuirofano && cirugia.fecha === fecha,
            )
            .sort((a, b) => a.horaInicio.localeCompare(b.horaInicio))
    }

    function cantidadCirugiasDia(fecha: string) {
        return cirugiasFiltradasSemana.value.filter(
            (cirugia) => cirugia.fecha === fecha,
        ).length
    }

    watch(fechaSeleccionada, (fecha, anterior) => {
        direccionDia.value = fecha < anterior ? 'atras' : 'adelante'
        cirugiaSeleccionada.value = null
        void cargarCirugias()
    })

    onMounted(async () => {
        document.addEventListener('click', cerrarSemanaFuera)
        document.addEventListener('keydown', cerrarSemanaEscape)
        intervaloReloj = window.setInterval(() => {
            reloj.value = Date.now()
        }, 30_000)

        cargando.value = true
        try {
            await cargarCatalogos()
            await cargarCirugias()
            const idEnlace = typeof ruta.query.cirugia === 'string' && /^\d+$/.test(ruta.query.cirugia)
                ? Number(ruta.query.cirugia) : null
            if (idEnlace !== null) {
                cirugiaSeleccionada.value = cirugias.value.find(x => x.id === idEnlace) ?? null
                if (!cirugiaSeleccionada.value && !errorCarga.value) {
                    errorCarga.value = 'La cirugía seleccionada ya no está disponible para esta fecha.'
                }
            }
        } catch (error) {
            errorCarga.value = mensajeApi(error)
        } finally {
            if (solicitudAgenda === 0) cargando.value = false
        }
    })

    onBeforeUnmount(() => {
        solicitudAgenda++
        document.removeEventListener('click', cerrarSemanaFuera)
        document.removeEventListener('keydown', cerrarSemanaEscape)
        if (intervaloReloj !== undefined) {
            window.clearInterval(intervaloReloj)
        }
    })

    return {
        fechaSeleccionada,
        fechaMostrada,
        direccionDia,
        busqueda,
        cirugiaSeleccionada,
        mostrarFormulario,
        errorFormulario,
        errorCarga,
        cargando,
        guardando,
        cirugiaEditada,
        vistaSemanal,
        registrarPanelSemanal,
        horas,
        quirofanos,
        fechaLegible,
        diasSemana,
        rangoSemanaLegible,
        cirugiasFiltradasSemana,
        cambiarDia,
        irHoy,
        abrirVistaSemanal,
        cerrarVistaSemanal,
        abrirDiaSemana,
        abrirCirugiaSemana,
        abrirFormulario,
        editarCirugia,
        cerrarFormulario,
        guardarCirugia,
        eliminarCirugia,
        estiloCirugia,
        claseEstado,
        estadoSegunHorario,
        etiquetaEstado,
        etiquetaTipoPaciente,
        etiquetaTipoCirugia,
        cirugiasDelQuirofano,
        cirugiasDeSemana,
        cantidadCirugiasDia,
    }
}
