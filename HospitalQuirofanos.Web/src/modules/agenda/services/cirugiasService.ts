import type { UnidadEdadPaciente } from '../../../shared/domain/edadPaciente'
import {
    httpClient,
} from '../../../shared/services/httpClient'

export type TipoPacienteDto = 'SinEspecificar' | 'Sus' | 'Particular'
export type TipoCirugiaDto = 'SinEspecificar' | 'Planificada' | 'Emergencia'

export type EstadoCirugiaDto =
    | 'Programada'
    | 'Preparacion'
    | 'EnCirugia'
    | 'Finalizada'
    | 'Reprogramada'
    | 'Cancelada'

export interface CirugiaDto {
    id: number
    fecha: string
    horaInicio: string
    horaFin: string

    pacienteId?: number | null
    paciente: string
    edadPaciente?: number | null
    unidadEdadPaciente?: UnidadEdadPaciente
    tipoPaciente: TipoPacienteDto
    diagnostico?: string | null

    cirujanoId?: number | null
    cirujano: string
    instrumentista?: string | null
    anestesiologoId?: number | null
    anestesiologo?: string | null
    circulante?: string | null
    contenedorInstrumental?: string | null

    quirofanoId: number
    quirofano: string

    procedimiento: string
    especialidad: string
    tipoCirugia: TipoCirugiaDto
    estado: EstadoCirugiaDto

    observaciones?: string | null
    fechaCreacion: string
    fechaActualizacion?: string | null
}

export interface CrearCirugiaRequest {
    fecha: string
    horaInicio: string
    horaFin: string

    paciente: string
    edadPaciente: number
    unidadEdadPaciente?: UnidadEdadPaciente
    tipoPaciente: TipoPacienteDto
    diagnostico: string
    cirujano: string
    instrumentista?: string | null
    anestesiologo?: string | null
    circulante?: string | null
    contenedorInstrumental?: string | null
    quirofanoId: number

    procedimiento: string
    tipoCirugia: TipoCirugiaDto
    estado: EstadoCirugiaDto
    observaciones?: string | null
}

export interface ActualizarCirugiaRequest {
    fecha: string
    horaInicio: string
    horaFin: string

    paciente: string
    edadPaciente: number
    unidadEdadPaciente?: UnidadEdadPaciente
    tipoPaciente: TipoPacienteDto
    diagnostico: string
    cirujano: string
    instrumentista?: string | null
    anestesiologo?: string | null
    circulante?: string | null
    contenedorInstrumental?: string | null
    quirofanoId: number

    procedimiento: string
    tipoCirugia: TipoCirugiaDto
    estado: EstadoCirugiaDto
    observaciones?: string | null
}

export interface CambiarEstadoRequest {
    estado: EstadoCirugiaDto
    motivo?: string | null
}

export interface FiltrosCirugia {
    fecha?: string
    fechaDesde?: string
    fechaHasta?: string
    estado?: EstadoCirugiaDto
    quirofanoId?: number
    paciente?: string
}

function construirConsulta(
    filtros: FiltrosCirugia,
) {
    const parametros =
        new URLSearchParams()

    if (filtros.fecha) {
        parametros.set(
            'fecha',
            filtros.fecha,
        )
    }

    if (filtros.fechaDesde) {
        parametros.set(
            'fechaDesde',
            filtros.fechaDesde,
        )
    }

    if (filtros.fechaHasta) {
        parametros.set(
            'fechaHasta',
            filtros.fechaHasta,
        )
    }

    if (filtros.estado) {
        parametros.set(
            'estado',
            filtros.estado,
        )
    }

    if (
        filtros.quirofanoId !== undefined
    ) {
        parametros.set(
            'quirofanoId',
            String(filtros.quirofanoId),
        )
    }

    if (filtros.paciente) {
        parametros.set(
            'paciente',
            filtros.paciente,
        )
    }

    const consulta =
        parametros.toString()

    return consulta
        ? `?${consulta}`
        : ''
}

export const cirugiasService = {
    listar(
        filtros: FiltrosCirugia = {},
    ) {
        return httpClient.get<CirugiaDto[]>(
            `/cirugias${construirConsulta(
                filtros,
            )}`,
        )
    },

    obtenerPorId(id: number) {
        return httpClient.get<CirugiaDto>(
            `/cirugias/${id}`,
        )
    },

    crear(
        solicitud: CrearCirugiaRequest,
    ) {
        return httpClient.post<CirugiaDto>(
            '/cirugias',
            solicitud,
        )
    },

    actualizar(
        id: number,
        solicitud:
            ActualizarCirugiaRequest,
    ) {
        return httpClient.put<CirugiaDto>(
            `/cirugias/${id}`,
            solicitud,
        )
    },

    cambiarEstado(
        id: number,
        solicitud:
            CambiarEstadoRequest,
    ) {
        return httpClient.patch<CirugiaDto>(
            `/cirugias/${id}/estado`,
            solicitud,
        )
    },

    eliminar(id: number) {
        return httpClient.delete<void>(
            `/cirugias/${id}`,
        )
    },
}
