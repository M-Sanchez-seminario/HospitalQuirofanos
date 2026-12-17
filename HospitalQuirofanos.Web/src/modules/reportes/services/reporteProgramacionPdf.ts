import { formatearEdad } from '../../../shared/domain/edadPaciente'
import type { UnidadEdadPaciente } from '../../../shared/domain/edadPaciente'
import { jsPDF } from 'jspdf'
import autoTable, {
  type RowInput,
} from 'jspdf-autotable'
import logoHospital from '../../../assets/hospital-daniel-bracamonte-logo-transparente.png?inline'

export interface RegistroProgramacionPdf {
  fecha: string
  horaInicio: string
  horaFin: string
  paciente: string
  edadPaciente?: number | null
  unidadEdadPaciente?: UnidadEdadPaciente
  tipoPaciente: 'SinEspecificar' | 'Sus' | 'Particular'
  diagnostico?: string | null
  procedimiento: string
  tipoCirugia: 'SinEspecificar' | 'Planificada' | 'Emergencia'
  cirujano: string
  instrumentista?: string | null
  anestesiologo?: string | null
  circulante?: string | null
  contenedorInstrumental?: string | null
  quirofano: string
}

const columnas = [
  'N° de Q',
  'Hora',
  'Nombre del paciente',
  'Edad',
  'Diagnóstico',
  'Procedimiento',
  'Cirujano',
  'Instrumentista y circulante',
  'Anestesiólogo',
  'Contenedor de instrumental',
  'Tiempo estimado',
]

function fechaLegible(fecha: string) {
  const [anio, mes, dia] = fecha.split('-')
  return `${dia}/${mes}/${anio}`
}

function minutos(hora: string) {
  const [horas, minutosHora] = hora
    .slice(0, 5)
    .split(':')
    .map(Number)

  return horas * 60 + minutosHora
}

function tiempoEstimado(
  horaInicio: string,
  horaFin: string,
) {
  const duracion = Math.max(
    0,
    minutos(horaFin) - minutos(horaInicio),
  )
  const horas = Math.floor(duracion / 60)
  const minutosRestantes = duracion % 60

  if (horas === 0) {
    return `${minutosRestantes} min`
  }

  if (minutosRestantes === 0) {
    return `${horas} h`
  }

  return `${horas} h ${minutosRestantes} min`
}

function codigoQuirofano(nombre: string) {
  const numero = nombre.match(/\d+/)?.[0]
  return numero ? `Q${numero}` : nombre
}

function filaCirugia(
  registro: RegistroProgramacionPdf,
): RowInput {
  return [
    codigoQuirofano(registro.quirofano),
    registro.horaInicio.slice(0, 5),
    registro.paciente,
    formatearEdad(registro.edadPaciente, registro.unidadEdadPaciente),
    registro.diagnostico || 'No registrado',
    registro.procedimiento,
    registro.cirujano,
    [
      registro.instrumentista,
      registro.circulante,
    ]
      .filter(Boolean)
      .join(' / ') || 'No registrado',
    registro.anestesiologo || 'No registrado',
    registro.contenedorInstrumental || 'No registrado',
    tiempoEstimado(
      registro.horaInicio,
      registro.horaFin,
    ),
  ]
}

function filaTurno(titulo: string): RowInput {
  return [
    {
      content: titulo,
      colSpan: columnas.length,
      styles: {
        fillColor: [225, 239, 230],
        textColor: [27, 88, 52],
        fontStyle: 'bold',
        fontSize: 8,
        halign: 'center',
        minCellHeight: 7,
      },
    },
  ]
}

function filaVacia(): RowInput {
  return [
    {
      content: 'Sin cirugías programadas',
      colSpan: columnas.length,
      styles: {
        textColor: [105, 117, 126],
        fontStyle: 'italic',
        halign: 'center',
        minCellHeight: 8,
      },
    },
  ]
}

function dibujarEncabezado(
  documento: jsPDF,
  fecha: string,
  fechaFinal = fecha,
) {
  documento.addImage(
    logoHospital,
    'PNG',
    7,
    3.1,
    26,
    16.39,
    'logo-hospital',
    'FAST',
  )

  documento.setTextColor(35, 49, 57)
  documento.setFont('helvetica', 'bold')
  documento.setFontSize(11)
  documento.text(
    `PROGRAMACIONES ${fecha.slice(0, 4)} QUIRÓFANO H.D. BRACAMONTE`,
    148.5,
    10,
    { align: 'center' },
  )
  documento.setFontSize(8)
  documento.setFont('helvetica', 'normal')
  documento.text(
    'PROGRAMACIÓN QUIRÚRGICA - TURNOS MAÑANA Y TARDE',
    148.5,
    16,
    { align: 'center' },
  )

  documento.setFont('helvetica', 'bold')
  const esPeriodo = fecha !== fechaFinal
  if (esPeriodo) documento.setFontSize(6.5)
  documento.text(
    esPeriodo ? `PERÍODO: ${fechaLegible(fecha)} - ${fechaLegible(fechaFinal)}` : `FECHA: ${fechaLegible(fecha)}`,
    289,
    esPeriodo ? 19 : 13,
    { align: 'right' },
  )
  documento.setLineWidth(0.35)
  documento.setDrawColor(53, 107, 60)
  documento.line(7, 22, 290, 22)
  documento.setLineWidth(0.8)
  documento.setDrawColor(177, 26, 45)
  documento.line(7, 22, 17, 22)
  documento.setDrawColor(232, 164, 45)
  documento.line(17, 22, 27, 22)
  documento.setLineWidth(0.2)
}

function nombresAnestesiologos(
  registros: RegistroProgramacionPdf[],
) {
  const nombres = [
    ...new Set(
      registros
        .map((registro) => registro.anestesiologo)
        .filter(
          (nombre): nombre is string =>
            Boolean(nombre),
        ),
    ),
  ]

  return nombres.length > 0
    ? nombres.join(' / ')
    : 'No registrado'
}

export function generarReporteProgramacionPdf(
  registros: RegistroProgramacionPdf[],
  fechaDesde: string,
  fechaHasta: string,
) {
  const documento = new jsPDF({
    orientation: 'landscape',
    unit: 'mm',
    format: 'a4',
  })

  const fechas = [
    ...new Set(
      registros.map((registro) => registro.fecha),
    ),
  ].sort()

  let siguienteY = 26
  dibujarEncabezado(documento, fechaDesde, fechaHasta)
  fechas.forEach((fecha) => {
    if (siguienteY + 48 > 188) {
      documento.addPage('a4', 'landscape')
      dibujarEncabezado(documento, fechaDesde, fechaHasta)
      siguienteY = 26
    }

    const registrosFecha = registros
      .filter((registro) => registro.fecha === fecha)
      .sort((a, b) =>
        a.horaInicio.localeCompare(b.horaInicio),
      )
    const manana = registrosFecha.filter(
      (registro) => minutos(registro.horaInicio) < 14 * 60,
    )
    const tarde = registrosFecha.filter(
      (registro) => minutos(registro.horaInicio) >= 14 * 60,
    )
    const cuerpo: RowInput[] = [
      filaTurno(`FECHA: ${fechaLegible(fecha)}`),
      filaTurno('TURNO MAÑANA'),
      ...(manana.length > 0
        ? manana.map(filaCirugia)
        : [filaVacia()]),
      filaTurno('TURNO TARDE'),
      ...(tarde.length > 0
        ? tarde.map(filaCirugia)
        : [filaVacia()]),
    ]

    autoTable(documento, {
      startY: siguienteY,
      margin: {
        top: 26,
        right: 7,
        bottom: 22,
        left: 7,
      },
      head: [columnas],
      body: cuerpo,
      theme: 'grid',
      showHead: 'everyPage',
      rowPageBreak: 'avoid',
      styles: {
        font: 'helvetica',
        fontSize: 8,
        textColor: [38, 49, 55],
        lineColor: [107, 121, 113],
        lineWidth: 0.25,
        cellPadding: 1.7,
        valign: 'middle',
        overflow: 'linebreak',
        minCellHeight: 10,
      },
      headStyles: {
        fillColor: [242, 245, 243],
        textColor: [34, 65, 47],
        fontStyle: 'bold',
        fontSize: 7.3,
        halign: 'center',
        minCellHeight: 10,
      },
      columnStyles: {
        0: { cellWidth: 9, halign: 'center' },
        1: { cellWidth: 14, halign: 'center' },
        2: { cellWidth: 34 },
        3: { cellWidth: 13, halign: 'center' },
        4: { cellWidth: 34 },
        5: { cellWidth: 36 },
        6: { cellWidth: 29 },
        7: { cellWidth: 35 },
        8: { cellWidth: 29 },
        9: { cellWidth: 31 },
        10: { cellWidth: 19, halign: 'center' },
      },
      willDrawPage: (datos) => {
        if (datos.pageNumber > 1) {
          dibujarEncabezado(documento, fechaDesde, fechaHasta)
        }
      },
    })

    const tabla = documento as jsPDF & {
      lastAutoTable?: { finalY: number }
    }
    const finalTabla = tabla.lastAutoTable?.finalY ?? 30
    documento.setFont('helvetica', 'normal')
    documento.setFontSize(7)
    const lineasAnestesiologos = documento.splitTextToSize(
      nombresAnestesiologos(registrosFecha),
      238,
    ) as string[]
    const altoPie = Math.max(1, lineasAnestesiologos.length) * 3.5
    let yPie = finalTabla + 7

    if (yPie + altoPie > 198) {
      documento.addPage('a4', 'landscape')
      dibujarEncabezado(documento, fechaDesde, fechaHasta)
      yPie = 32
    }

    documento.setFontSize(7)
    documento.setTextColor(42, 55, 48)
    documento.setFont('helvetica', 'bold')
    documento.text(
      'ANESTESIÓLOGOS ASIGNADOS:',
      8,
      yPie,
    )
    documento.setFont('helvetica', 'normal')
    documento.text(
      lineasAnestesiologos,
      51,
      yPie,
    )
    siguienteY = yPie + altoPie + 8
  })

  const totalPaginas = documento.getNumberOfPages()

  for (
    let pagina = 1;
    pagina <= totalPaginas;
    pagina += 1
  ) {
    documento.setPage(pagina)
    documento.setFont('helvetica', 'normal')
    documento.setFontSize(6.5)
    documento.setTextColor(96, 108, 102)
    documento.text(
      `Página ${pagina} de ${totalPaginas}`,
      289,
      204,
      { align: 'right' },
    )
  }

  const rango =
    fechaDesde === fechaHasta
      ? fechaDesde
      : `${fechaDesde}-${fechaHasta}`

  documento.save(
    `programacion-quirofanos-${rango}.pdf`,
  )
}
