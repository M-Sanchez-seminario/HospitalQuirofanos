import {
    httpClient,
} from '../../../shared/services/httpClient'

export interface QuirofanoDto {
    id: number
    nombre: string
    sector: string
    habilitado: boolean
    motivoInhabilitacion?: string | null
}

export interface CrearQuirofanoRequest {
    nombre: string
    sector: string
}

export interface ActualizarQuirofanoRequest {
    nombre: string
    sector: string
    habilitado: boolean
    motivoInhabilitacion?: string | null
}

export const quirofanosService = {
    listar() {
        return httpClient.get<
            QuirofanoDto[]
        >('/quirofanos')
    },

    obtenerPorId(id: number) {
        return httpClient.get<
            QuirofanoDto
        >(`/quirofanos/${id}`)
    },

    crear(
        solicitud:
            CrearQuirofanoRequest,
    ) {
        return httpClient.post<
            QuirofanoDto
        >(
            '/quirofanos',
            solicitud,
        )
    },

    actualizar(
        id: number,
        solicitud:
            ActualizarQuirofanoRequest,
    ) {
        return httpClient.put<
            QuirofanoDto
        >(
            `/quirofanos/${id}`,
            solicitud,
        )
    },
}