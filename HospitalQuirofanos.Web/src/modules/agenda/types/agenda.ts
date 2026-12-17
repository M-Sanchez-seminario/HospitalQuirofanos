import type { UnidadEdadPaciente } from '../../../shared/domain/edadPaciente'
export type EstadoCirugia =
    | 'Programada'
    | 'Preparacion'
    | 'EnCirugia'
    | 'Finalizada'
    | 'Reprogramada'
    | 'Cancelada'

export type TipoPaciente = 'SinEspecificar' | 'Sus' | 'Particular'
export type TipoCirugia = 'SinEspecificar' | 'Planificada' | 'Emergencia'

export interface QuirofanoAgenda {
    id: number
    nombre: string
    sector: string
    habilitado: boolean
}

export interface CirugiaAgenda {
    id: number
    fecha: string
    quirofanoId: number
    horaInicio: string
    horaFin: string
    pacienteId?: number | null
    paciente: string
    edadPaciente?: number | null
    unidadEdadPaciente?: UnidadEdadPaciente
    tipoPaciente: TipoPaciente
    diagnostico?: string | null
    cirujanoId?: number | null
    procedimiento: string
    especialidad: string
    tipoCirugia: TipoCirugia
    cirujano: string
    instrumentista?: string | null
    anestesiologoId?: number | null
    anestesiologo?: string | null
    circulante?: string | null
    contenedorInstrumental?: string | null
    estado: EstadoCirugia
    observaciones?: string | null
}

export type GuardarCirugiaAgenda = Omit<
    CirugiaAgenda,
    | 'id'
    | 'especialidad'
    | 'pacienteId'
    | 'cirujanoId'
    | 'anestesiologoId'
    | 'edadPaciente'
    | 'diagnostico'
> & {
    edadPaciente: number
    unidadEdadPaciente?: UnidadEdadPaciente
    diagnostico: string
}

export interface PacienteAgenda {
    id: number
    nombreCompleto: string
    numeroHistoriaClinica: string
}

export interface MedicoAgenda {
    id: number
    nombreCompleto: string
    especialidad: string
}
