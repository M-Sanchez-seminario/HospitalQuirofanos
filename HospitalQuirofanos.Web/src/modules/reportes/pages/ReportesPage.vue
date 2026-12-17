<script setup lang="ts">
import { ref, watch } from 'vue'
import { formatearEdad } from '../../../shared/domain/edadPaciente'
import {
    CalendarRange,
    CheckCircle2,
    Clock3,
    Download,
    RefreshCw,
    Ellipsis,
    Search,
} from 'lucide-vue-next'
import SelectorFecha from '../../../shared/components/SelectorFecha.vue'
import SelectorOpciones from '../../../shared/components/SelectorOpciones.vue'
import { useReportes } from '../composables/useReportes'

const {
    ultimaActualizacion,
    cargando,
    errorCarga,
    registrosFiltrados,
    totalRegistros,
    numeroPagina,
    hayAnterior,
    haySiguiente,
    inicioPagina,
    finPagina,
    siguientePagina,
    anteriorPagina,
    fechaDesde,
    fechaHasta,
    estadoSeleccionado,
    quirofanoSeleccionado,
    busqueda,
    opcionesEstado,
    opcionesQuirofano,
    cantidadFinalizadas,
    porcentajeFinalizadas,
    cantidadReprogramadas,
    horasProgramadas,
    cargarRegistros,
    generarPDF,
    generarPDFDiario,
    generarPDFDeFecha,
    generandoDiario,
    errorPdfDiario,
    formatearFecha,
    claseEstado,
    estadoSegunHorario,
    etiquetaEstado,
    etiquetaTipoPaciente,
    etiquetaTipoCirugia,
} = useReportes()

const mostrarDetalle = ref(false)
function restablecerFiltros() {
    estadoSeleccionado.value = ''
    quirofanoSeleccionado.value = ''
    busqueda.value = ''
}
const fechaReporte = ref(fechaDesde.value)
watch(fechaReporte, fecha => {
    if (!fecha) return
    fechaDesde.value = fecha
    fechaHasta.value = fecha
})
</script>

<template>
    <main class="pagina-reportes">
        <header class="cabecera">
            <div>
                <span class="sobrelinea">
                    CENTRO QUIRÚRGICO · INFORMACIÓN
                </span>

                <h1>Reportes de cirugías</h1>

                <p>
                    Consulta, filtra y exporta la
                    actividad quirúrgica registrada.
                </p>
            </div>

            <div class="acciones">
                <span v-if="ultimaActualizacion"
                      class="estado-actualizacion">
                    Actualizado
                    {{ ultimaActualizacion.toLocaleTimeString('es-BO') }}
                </span>

                <button class="boton principal" type="button" :disabled="generandoDiario" @click="generarPDFDiario">
                    <Download :size="16" />{{ generandoDiario ? 'Generando…' : 'Generar PDF diario' }}
                </button>
            </div>
        </header>
        <p v-if="errorPdfDiario" class="mensaje-error" role="alert">{{ errorPdfDiario }}</p>

        <section class="panel barra-reporte" aria-label="Generar reporte por fecha">
            <label class="fecha-reporte"><span>Fecha del reporte</span><SelectorFecha v-model="fechaReporte" /></label>
            <button class="boton principal" type="button" :disabled="generandoDiario || !fechaReporte" @click="generarPDFDeFecha(fechaReporte)"><Download :size="16" />Generar PDF</button>
        </section>
        <section class="panel filtros filtros-diarios" aria-label="Filtros del reporte">
            <div class="cuadricula-filtros filtros-normales">
                <label><span>Fecha inicio</span><SelectorFecha v-model="fechaDesde" full-width /></label>
                <label><span>Fecha fin</span><SelectorFecha v-model="fechaHasta" full-width /></label>
                <div class="campo-filtro"><span>Estado</span><SelectorOpciones v-model="estadoSeleccionado" :options="opcionesEstado" etiqueta-accesible="Filtrar por estado" /></div>
                <div class="campo-filtro"><span>Quirófano</span><SelectorOpciones v-model="quirofanoSeleccionado" :options="opcionesQuirofano" etiqueta-accesible="Filtrar por quirófano" /></div>
                <label class="campo-busqueda"><span>Buscar</span><div><Search :size="16" /><input v-model="busqueda" type="search" maxlength="200" placeholder="Paciente, cirugía o médico" /></div></label>
            </div>
            <div class="acciones-filtros">
                <button class="limpiar" type="button" @click="restablecerFiltros"><RefreshCw :size="14" />Limpiar filtros</button>
                <button class="boton principal" type="button" :disabled="cargando || generandoDiario || !!errorCarga || !totalRegistros || !fechaDesde || !fechaHasta || fechaDesde > fechaHasta" @click="generarPDF"><Download :size="16" />Generar PDF</button>
            </div>
        </section>
        <p class="fecha-reporte-actual" role="status">{{ cargando ? 'Cargando reporte del' : 'Reporte del' }} {{ formatearFecha(fechaDesde) }}<span v-if="fechaHasta !== fechaDesde"> al {{ formatearFecha(fechaHasta) }}</span> · {{ totalRegistros }} cirugías según los filtros</p>

        <div v-if="errorCarga"
             class="mensaje-error">
            <span>{{ errorCarga }}</span>

            <button type="button"
                    @click="cargarRegistros">
                Reintentar
            </button>
        </div>

        <p v-else-if="cargando"
           class="mensaje-carga">
            Cargando cirugías registradas…
        </p>

        <section class="tarjetas">
            <article>
                <div class="icono azul">
                    <CalendarRange :size="21" />
                </div>

                <div>
                    <span>
                        Total de cirugías
                    </span>

                    <strong>
                        {{
              totalRegistros
                        }}
                    </strong>

                    <small>
                        Según los filtros aplicados
                    </small>
                </div>
            </article>

            <article>
                <div class="icono verde">
                    <CheckCircle2 :size="21" />
                </div>

                <div>
                    <span>Finalizadas</span>

                    <strong>
                        {{ cantidadFinalizadas }}
                    </strong>

                    <small>
                        {{ porcentajeFinalizadas }}%
                        del total
                    </small>
                </div>
            </article>

            <article>
                <div class="icono naranja">
                    <RefreshCw :size="21" />
                </div>

                <div>
                    <span>Reprogramadas</span>

                    <strong>
                        {{ cantidadReprogramadas }}
                    </strong>

                    <small>
                        Cirugías con cambio de fecha
                    </small>
                </div>
            </article>

            <article>
                <div class="icono celeste">
                    <Clock3 :size="21" />
                </div>

                <div>
                    <span>
                        Tiempo programado
                    </span>

                    <strong>
                        {{ horasProgramadas }}
                    </strong>

                    <small>
                        Horas acumuladas
                    </small>
                </div>
            </article>
        </section>

        <section class="panel tabla-panel">
            <header class="titulo-tabla">
                <div>
                    <span>
                        RESULTADOS DEL REPORTE
                    </span>

                    <h2>
                        Detalle de cirugías
                    </h2>
                </div>

                <div class="acciones-tabla">
                    <b class="total-resultados">{{ totalRegistros }}</b>
                    <button class="alternar-detalle" type="button" aria-label="Mostrar información detallada del reporte"
                        :aria-pressed="mostrarDetalle" aria-controls="tabla-reporte"
                        :title="mostrarDetalle ? 'Reducir a resumen' : 'Ver reporte detallado'"
                        @click="mostrarDetalle = !mostrarDetalle"><Ellipsis :size="21" /></button>
                </div>
            </header>

            <div id="tabla-reporte" class="contenedor-tabla tabla-resumen">
                <table v-if="registrosFiltrados.length > 0">
                    <colgroup><col style="width: 13%" /><col style="width: 22%" /><col style="width: 25%" /><col style="width: 17%" /><col style="width: 10%" /><col style="width: 13%" /></colgroup>
                    <thead><tr><th>Fecha y horario</th><th>Paciente</th><th>Procedimiento</th><th>Cirujano</th><th>Quirófano</th><th>Estado</th></tr></thead>
                    <tbody>
                        <template v-for="registro in registrosFiltrados" :key="registro.id">
                            <tr class="fila-resumen">
                                <td data-label="Fecha y horario"><strong>{{ formatearFecha(registro.fecha) }}</strong><small>{{ registro.horaInicio }}–{{ registro.horaFin }}</small></td>
                                <td data-label="Paciente"><strong>{{ registro.paciente }}</strong><small>{{ formatearEdad(registro.edadPaciente, registro.unidadEdadPaciente) }} · {{ etiquetaTipoPaciente(registro.tipoPaciente) }}</small></td>
                                <td data-label="Procedimiento"><strong>{{ registro.procedimiento }}</strong><small>{{ etiquetaTipoCirugia(registro.tipoCirugia) }}</small></td>
                                <td data-label="Cirujano">{{ registro.cirujano }}</td>
                                <td data-label="Quirófano"><span class="notranslate" translate="no">Q{{ registro.quirofanoId }}</span></td>
                                <td data-label="Estado"><span class="estado" :class="claseEstado(estadoSegunHorario(registro))">{{ etiquetaEstado(estadoSegunHorario(registro)) }}</span></td>
                            </tr>
                            <tr v-if="mostrarDetalle" class="fila-detalle">
                                <td colspan="6">
                                    <dl class="detalle-registro">
                                        <div><dt>Diagnóstico</dt><dd>{{ registro.diagnostico || 'No registrado' }}</dd></div>
                                        <div><dt>Especialidad</dt><dd>{{ registro.especialidad || 'No registrada' }}</dd></div>
                                        <div><dt>Anestesiólogo</dt><dd>{{ registro.anestesiologo || 'No registrado' }}</dd></div>
                                        <div><dt>Instrumentista</dt><dd>{{ registro.instrumentista || 'No registrado' }}</dd></div>
                                        <div><dt>Circulante</dt><dd>{{ registro.circulante || 'No registrado' }}</dd></div>
                                        <div><dt>Contenedor instrumental</dt><dd>{{ registro.contenedorInstrumental || 'No registrado' }}</dd></div>
                                        <div class="observaciones-detalle"><dt>Observaciones</dt><dd>{{ registro.observaciones || 'Sin observaciones' }}</dd></div>
                                    </dl>
                                </td>
                            </tr>
                        </template>
                    </tbody>
                </table>
                <div v-else
                     class="sin-resultados">
                    No se encontraron cirugías con
                    los filtros seleccionados.
                </div>
            </div>
            <nav class="paginacion-reporte" aria-label="Páginas del reporte">
                <span role="status">{{ inicioPagina }}–{{ finPagina }} de {{ totalRegistros }} cirugías · Página {{ numeroPagina }}</span>
                <div>
                    <button class="boton" type="button" :disabled="cargando" @click="cargarRegistros"><RefreshCw :size="14" />Actualizar</button>
                    <button class="boton" type="button" :disabled="cargando || !hayAnterior || !!errorCarga" @click="anteriorPagina">Anterior</button>
                    <button class="boton" type="button" :disabled="cargando || !haySiguiente || !!errorCarga" @click="siguientePagina">Siguiente</button>
                </div>
            </nav>
        </section>

    </main>
</template>

<style scoped src="./ReportesPage.css"></style>
<style scoped src="./ReportesPage.theme.css"></style>
<style scoped src="./ReportesPage.details.css"></style>
