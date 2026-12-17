import { httpClient } from '../../../shared/services/httpClient'
import type { CirugiaDto, EstadoCirugiaDto } from '../../agenda/services/cirugiasService'

export interface FiltrosReporte {
    fechaDesde: string
    fechaHasta: string
    fechaReferencia: string
    horaReferencia: string
    estado?: EstadoCirugiaDto | ''
    quirofanoId?: string
    buscar?: string
    despues?: string
    limite?: number
    incluirResumen?: boolean
}

export interface ResumenReporte {
    total: number
    finalizadas: number
    reprogramadas: number
    minutosProgramados: number
}

export interface PaginaReporte {
    registros: CirugiaDto[]
    resumen: ResumenReporte | null
    siguiente: string | null
}

function obtener(filtros: FiltrosReporte, signal?: AbortSignal) {
    const parametros = new URLSearchParams()
    for (const [clave, valor] of Object.entries(filtros)) {
        if (valor !== undefined && valor !== '') parametros.set(clave, String(valor))
    }
    return httpClient.get<PaginaReporte>(`/reportes/cirugias?${parametros}`, { signal })
}

export const reportesService = {
    obtener,
    async obtenerParaPdf(filtros: FiltrosReporte, signal?: AbortSignal) {
        const maximo = 5000
        const registros: CirugiaDto[] = []
        let despues: string | undefined
        do {
            const pagina = await obtener({ ...filtros, limite: 200, despues, incluirResumen: !despues }, signal)
            if ((pagina.resumen?.total ?? 0) > maximo || registros.length + pagina.registros.length > maximo) {
                throw new Error('Para generar el PDF, selecciona un período con hasta 5000 cirugías.')
            }
            registros.push(...pagina.registros)
            despues = pagina.siguiente ?? undefined
        } while (despues)
        return registros
    },
}
