import type { UnidadEdadPaciente } from '../../../shared/domain/edadPaciente'
import {
    computed,
    nextTick,
    onMounted,
    onUnmounted,
    ref,
    watch,
} from 'vue'
import type { ComponentPublicInstance } from 'vue'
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

export function usePizarraQuirurgica() {

    interface CirugiaPizarra {
        id: number
        fecha: string
        horaInicio: string
        horaFin: string
        paciente: string
        edadPaciente?: number | null
        unidadEdadPaciente?: UnidadEdadPaciente
        diagnostico?: string | null
        procedimiento: string
        especialidad: string
        cirujano: string
        instrumentista?: string | null
        anestesiologo?: string | null
        circulante?: string | null
        contenedorInstrumental?: string | null
        observaciones?: string | null
        quirofanoId: number
        estado: EstadoCirugiaDto
    }

    const elementoPizarra =
        ref<HTMLElement | null>(null)
    const cuerposTabla =
        ref<Array<HTMLElement | null>>([])

    const ahora = ref(new Date())
    const fechaSeleccionada = ref(
        formatearFecha(new Date()),
    )
    const ultimaActualizacion =
        ref<Date | null>(null)
    const pantallaCompleta = ref(false)
    const actualizando = ref(false)
    const errorCarga = ref('')
    const cirugias = ref<CirugiaPizarra[]>([])

    function registrarElementoPizarra(
        elemento: Element | ComponentPublicInstance | null,
    ) {
        elementoPizarra.value =
            elemento instanceof HTMLElement ? elemento : null
    }
    let temporizadorReloj:
        | ReturnType<typeof setInterval>
        | undefined

    let temporizadorActualizacion:
        | ReturnType<typeof setInterval>
        | undefined

    let temporizadorSincronizacion:
        | ReturnType<typeof setTimeout>
        | undefined

    let fotogramaDesplazamiento:
        | number
        | undefined

    let observadorTamano:
        | ResizeObserver
        | undefined

    let preferenciaMovimientoReducido:
        | MediaQueryList
        | undefined

    interface EstadoDesplazamiento {
        direccion: 1 | -1
        ultimoInstante: number
        pausaHasta: number
        posicion: number
    }

    let estadosDesplazamiento =
        new WeakMap<HTMLElement, EstadoDesplazamiento>()

    const bloquesHorario = computed(() => {
        const cirugiasOrdenadas =
            ordenarPorHora(cirugias.value)

        return [
            cirugiasOrdenadas.filter(
                (cirugia) =>
                    convertirMinutos(cirugia.horaInicio) < 14 * 60,
            ),
            cirugiasOrdenadas.filter(
                (cirugia) =>
                    convertirMinutos(cirugia.horaInicio) >= 14 * 60,
            ),
        ]
    })


    const fechaActual = computed(() =>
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

    const horaActual = computed(() =>
        new Intl.DateTimeFormat('es-BO', {
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
            hour12: false,
        }).format(ahora.value),
    )

    const cantidadEnCirugia = computed(() =>
        cirugias.value.filter(
            (cirugia) =>
                estadoSegunHorario(cirugia) === 'EnCirugia',
        ).length,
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

    function ordenarPorHora(
        lista: CirugiaPizarra[],
    ) {
        return [...lista].sort(
            (a, b) =>
                convertirMinutos(a.horaInicio) -
                convertirMinutos(b.horaInicio),
        )
    }

    function convertirMinutos(hora: string) {
        const [horas, minutos] = hora
            .split(':')
            .map(Number)

        return horas * 60 + minutos
    }

    function abreviarQuirofano(quirofanoId: number) {
        return `Q${quirofanoId}`
    }

    function mapearCirugia(
        cirugia: CirugiaDto,
    ): CirugiaPizarra {
        const horaInicio =
            cirugia.horaInicio.slice(0, 5)

        return {
            id: cirugia.id,
            fecha: cirugia.fecha,
            horaInicio,
            horaFin:
                cirugia.horaFin.slice(0, 5),
            paciente: cirugia.paciente,
            edadPaciente:
                cirugia.edadPaciente,
            unidadEdadPaciente: cirugia.unidadEdadPaciente,
            diagnostico: cirugia.diagnostico,
            procedimiento:
                cirugia.procedimiento,
            especialidad:
                cirugia.especialidad,
            cirujano: cirugia.cirujano,
            instrumentista:
                cirugia.instrumentista,
            anestesiologo:
                cirugia.anestesiologo,
            circulante:
                cirugia.circulante,
            contenedorInstrumental:
                cirugia.contenedorInstrumental,
            observaciones: cirugia.observaciones,
            quirofanoId: cirugia.quirofanoId,
            estado: cirugia.estado,
        }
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
            : 'No se pudo actualizar la pizarra.'
    }

    async function cargarCirugias() {
        if (actualizando.value) return

        actualizando.value = true
        errorCarga.value = ''

        try {
            const resultado =
                await cirugiasService.listar({
                    fecha:
                        fechaSeleccionada.value,
                })

            cirugias.value =
                resultado
                    .filter((cirugia) => cirugia.estado !== 'Cancelada')
                    .map(mapearCirugia)
            ultimaActualizacion.value =
                new Date()
        } catch (error) {
            errorCarga.value =
                mensajeApi(error)
        } finally {
            actualizando.value = false
        }
    }

    function claseEstado(estado: EstadoCirugiaDto) {
        return claseEstadoCirugia(estado)
    }

    function estadoSegunHorario(
        cirugia: CirugiaPizarra,
    ): EstadoCirugiaDto {
        return resolverEstadoCirugia(
            cirugia,
            fechaSeleccionada.value,
            ahora.value,
        )
    }

    function etiquetaEstado(estado: EstadoCirugiaDto) {
        return etiquetaEstadoCirugia(estado)
    }

    async function alternarPantallaCompleta() {
        try {
            if (!document.fullscreenElement) {
                await elementoPizarra.value
                    ?.requestFullscreen()
            } else {
                await document.exitFullscreen()
            }
        } catch (error) {
            console.error(
                'No se pudo cambiar la pantalla completa.',
                error,
            )
        }
    }

    function actualizarPantallaCompleta() {
        pantallaCompleta.value =
            Boolean(document.fullscreenElement)
    }

    function registrarCuerpoTabla(
        elemento: unknown,
        indice: number,
    ) {
        cuerposTabla.value[indice] =
            elemento instanceof HTMLElement
                ? elemento
                : null
    }

    function detenerDesplazamientoAutomatico() {
        if (fotogramaDesplazamiento !== undefined) {
            cancelAnimationFrame(
                fotogramaDesplazamiento,
            )
            fotogramaDesplazamiento = undefined
        }
    }

    function animarDesplazamiento(
        instante: number,
    ) {
        let existeDesbordamiento = false

        cuerposTabla.value.forEach((elemento) => {
            if (!elemento) return

            const limite = Math.max(
                0,
                elemento.scrollHeight - elemento.clientHeight,
            )

            if (limite <= 1) {
                elemento.scrollTop = 0
                return
            }

            existeDesbordamiento = true

            let estado =
                estadosDesplazamiento.get(elemento)

            if (!estado) {
                estado = {
                    direccion: 1,
                    ultimoInstante: instante,
                    pausaHasta: instante + 1800,
                    posicion: elemento.scrollTop,
                }
                estadosDesplazamiento.set(
                    elemento,
                    estado,
                )
            }

            const segundosTranscurridos = Math.min(
                64,
                instante - estado.ultimoInstante,
            ) / 1000

            estado.ultimoInstante = instante

            if (
                document.hidden ||
                elemento.matches(':hover, :focus-within') ||
                instante < estado.pausaHasta
            ) {
                return
            }

            const siguientePosicion =
                estado.posicion +
                estado.direccion *
                28 *
                segundosTranscurridos

            if (siguientePosicion >= limite) {
                estado.posicion = limite
                elemento.scrollTop = limite
                estado.direccion = -1
                estado.pausaHasta = instante + 2300
            } else if (siguientePosicion <= 0) {
                estado.posicion = 0
                elemento.scrollTop = 0
                estado.direccion = 1
                estado.pausaHasta = instante + 2300
            } else {
                estado.posicion = siguientePosicion
                elemento.scrollTop = siguientePosicion
            }
        })

        fotogramaDesplazamiento = existeDesbordamiento
            ? requestAnimationFrame(animarDesplazamiento)
            : undefined
    }

    function iniciarDesplazamientoAutomatico() {
        detenerDesplazamientoAutomatico()
        estadosDesplazamiento =
            new WeakMap<HTMLElement, EstadoDesplazamiento>()

        cuerposTabla.value.forEach((elemento) => {
            if (elemento) elemento.scrollTop = 0
        })

        if (preferenciaMovimientoReducido?.matches) {
            return
        }

        const existeDesbordamiento =
            cuerposTabla.value.some(
                (elemento) =>
                    Boolean(
                        elemento &&
                        elemento.scrollHeight - elemento.clientHeight > 1,
                    ),
            )

        if (existeDesbordamiento) {
            fotogramaDesplazamiento =
                requestAnimationFrame(animarDesplazamiento)
        }
    }

    function programarSincronizacion(
        demora = 160,
    ) {
        if (temporizadorSincronizacion) {
            clearTimeout(temporizadorSincronizacion)
        }

        temporizadorSincronizacion = setTimeout(() => {
            void nextTick().then(
                iniciarDesplazamientoAutomatico,
            )
        }, demora)
    }

    function alCambiarPreferenciaMovimiento() {
        programarSincronizacion(0)
    }

    watch(fechaSeleccionada, () => {
        void cargarCirugias()
    })

    watch(
        () => bloquesHorario.value
            .map((bloque) => bloque
                .map((cirugia) =>
                    `${cirugia.id}:${cirugia.horaInicio}`,
                )
                .join(','),
            )
            .join('|'),
        () => programarSincronizacion(),
        { flush: 'post' },
    )

    onMounted(() => {
        ahora.value = new Date()
        void cargarCirugias()

        temporizadorReloj = setInterval(() => {
            ahora.value = new Date()
        }, 1000)

        temporizadorActualizacion =
            setInterval(() => {
                void cargarCirugias()
            }, 15000)

        document.addEventListener(
            'fullscreenchange',
            actualizarPantallaCompleta,
        )

        preferenciaMovimientoReducido =
            window.matchMedia(
                '(prefers-reduced-motion: reduce)',
            )
        preferenciaMovimientoReducido.addEventListener(
            'change',
            alCambiarPreferenciaMovimiento,
        )

        void nextTick().then(() => {
            observadorTamano = new ResizeObserver(() => {
                programarSincronizacion()
            })

            cuerposTabla.value.forEach((elemento) => {
                if (elemento) {
                    observadorTamano?.observe(elemento)
                }
            })

            programarSincronizacion(0)
        })
    })

    onUnmounted(() => {
        if (temporizadorReloj) {
            clearInterval(temporizadorReloj)
        }

        if (temporizadorActualizacion) {
            clearInterval(
                temporizadorActualizacion,
            )
        }

        if (temporizadorSincronizacion) {
            clearTimeout(temporizadorSincronizacion)
        }

        detenerDesplazamientoAutomatico()
        observadorTamano?.disconnect()
        preferenciaMovimientoReducido?.removeEventListener(
            'change',
            alCambiarPreferenciaMovimiento,
        )

        document.removeEventListener(
            'fullscreenchange',
            actualizarPantallaCompleta,
        )
    })

    return {
        registrarElementoPizarra,
        actualizando,
        pantallaCompleta,
        errorCarga,
        cirugias,
        ultimaActualizacion,
        bloquesHorario,
        fechaActual,
        horaActual,
        cantidadEnCirugia,
        cargarCirugias,
        alternarPantallaCompleta,
        registrarCuerpoTabla,
        abreviarQuirofano,
        claseEstado,
        estadoSegunHorario,
        etiquetaEstado,
    }
}
