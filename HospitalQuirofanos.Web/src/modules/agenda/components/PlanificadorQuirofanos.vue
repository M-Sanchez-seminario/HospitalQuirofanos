<script setup lang="ts">
import { formatearEdad } from '../../../shared/domain/edadPaciente'
import FormularioCirugiaModal from './FormularioCirugiaModal.vue'
import SelectorFecha from '../../../shared/components/SelectorFecha.vue'
import { usePlanificadorQuirofanos } from '../composables/usePlanificadorQuirofanos'

const {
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
} = usePlanificadorQuirofanos()
</script>

<template>
    <main
        class="planificador"
        :class="{
            'vista-dia-activa': !vistaSemanal,
            'vista-semana-activa': vistaSemanal,
        }"
    >
        <header class="cabecera-principal">
            <div>
                <span class="sobrelinea">
                    CENTRO QUIRÚRGICO · PROGRAMACIÓN OPERATIVA
                </span>

                <h1>Planificador de quirófanos</h1>

                <p>
                    Control centralizado de salas, horarios,
                    personal y procedimientos.
                </p>
            </div>

            <div class="acciones-principales">
                <button class="boton-nuevo"
                        type="button"
                        @click="abrirFormulario">
                    + Programar cirugía
                </button>
            </div>
        </header>

        <p v-if="errorCarga" class="aviso-conflicto">
            {{ errorCarga }}
        </p>

        <section class="barra-herramientas">
            <Transition name="estado-carga">
                <span v-if="cargando" class="indicador-carga-agenda" role="status">
                    <i aria-hidden="true"></i> Cargando planificación…
                </span>
            </Transition>
            <div class="navegacion-fecha">
                <button type="button"
                        class="flecha-dia anterior" aria-label="Día anterior"
                        @click.stop="cambiarDia(-1)">
                    <span aria-hidden="true">‹</span>
                </button>

                <button class="hoy"
                        type="button"
                        @click.stop="irHoy">
                    Hoy
                </button>

                <button type="button"
                        class="flecha-dia siguiente" aria-label="Día siguiente"
                        @click.stop="cambiarDia(1)">
                    <span aria-hidden="true">›</span>
                </button>

                <SelectorFecha v-model="fechaSeleccionada" compact />

                <div class="fecha-animada" aria-live="polite" aria-atomic="true">
                    <Transition :name="`fecha-${direccionDia}`" mode="out-in">
                        <strong :key="fechaSeleccionada">{{ fechaLegible }}</strong>
                    </Transition>
                </div>
            </div>

            <div class="herramientas-derecha">
                <input v-model="busqueda"
                       class="buscar"
                       type="search"
                       @click.stop
                       placeholder="Buscar paciente, cirugía o médico..." />

                <div class="cambio-vista">
                    <button
                        type="button"
                        :class="{ activo: !vistaSemanal }"
                        :aria-pressed="!vistaSemanal"
                        @click.stop="cerrarVistaSemanal"
                    >
                        Día
                    </button>

                    <button
                        type="button"
                        :class="{ activo: vistaSemanal }"
                        :aria-pressed="vistaSemanal"
                        @click.stop="abrirVistaSemanal"
                    >
                        Semana
                    </button>
                </div>
            </div>
        </section>

        <section
            v-if="vistaSemanal"
            :ref="registrarPanelSemanal"
            class="vista-semanal"
            @click.stop
        >
            <header class="cabecera-semana">
                <div>
                    <span>VISTA SEMANAL DE QUIRÓFANOS</span>
                    <h2>{{ rangoSemanaLegible }}</h2>
                    <p>Selecciona un día o una cirugía para volver al detalle diario.</p>
                </div>

                <div class="resumen-semana">
                    <strong>{{ cirugiasFiltradasSemana.length }}</strong>
                    <span>cirugías programadas</span>
                </div>
            </header>

            <div class="desplazamiento-semana">
                <div class="cuadricula-semana">
                    <div class="esquina-semana">
                        <strong>Quirófano</strong>
                        <span>Agenda semanal</span>
                    </div>

                    <button
                        v-for="dia in diasSemana"
                        :key="dia.clave"
                        class="encabezado-dia"
                        :class="{ hoy: dia.esHoy, seleccionado: dia.seleccionado }"
                        type="button"
                        @click.stop="abrirDiaSemana(dia.clave)"
                    >
                        <span>{{ dia.nombre }}</span>
                        <strong>{{ dia.fechaCorta }}</strong>
                        <small>{{ cantidadCirugiasDia(dia.clave) }} cirugías</small>
                    </button>

                    <template v-for="quirofano in quirofanos" :key="quirofano.id">
                        <div class="sala-semana" :class="{ inhabilitada: !quirofano.habilitado }">
                            <i></i>
                            <div>
                                <strong>Q{{ quirofano.id }}</strong>
                                <span>{{ quirofano.sector }}</span>
                            </div>
                        </div>

                        <div
                            v-for="dia in diasSemana"
                            :key="`${quirofano.id}-${dia.clave}`"
                            class="celda-semana"
                            :class="{ hoy: dia.esHoy, inhabilitada: !quirofano.habilitado }"
                            @click.stop="abrirDiaSemana(dia.clave)"
                        >
                            <button
                                v-for="cirugia in cirugiasDeSemana(quirofano.id, dia.clave)"
                                :key="cirugia.id"
                                class="cirugia-semana"
                                :class="claseEstado(estadoSegunHorario(cirugia))"
                                type="button"
                                @click.stop="abrirCirugiaSemana(cirugia)"
                            >
                                <span>{{ cirugia.horaInicio }}</span>
                                <strong>{{ cirugia.procedimiento }}</strong>
                                <small>{{ cirugia.paciente }}</small>
                            </button>

                            <span
                                v-if="!cirugiasDeSemana(quirofano.id, dia.clave).length"
                                class="sin-cirugias"
                            >
                                {{ quirofano.habilitado ? 'Disponible' : 'No disponible' }}
                            </span>
                        </div>
                    </template>
                </div>
            </div>
        </section>

        <div
            v-else
            class="area-operativa"
            :class="{ 'con-detalle': cirugiaSeleccionada }"
        >
            <section class="tablero" :class="{ actualizando: cargando }" :aria-busy="cargando">
                <div class="scroll-tablero" :inert="cargando">
                    <div class="contenido-tablero cambio-dia" :key="fechaMostrada" :class="direccionDia">
                        <div class="cabecera-tiempo">
                            <div class="esquina">
                                <span>Sala</span>
                                <small>Disponibilidad</small>
                            </div>

                            <div class="horas">
                                <div v-for="hora in horas"
                                     :key="hora"
                                     class="hora">
                                    {{ hora }}
                                </div>
                            </div>
                        </div>

                        <div v-for="quirofano in quirofanos"
                             :key="quirofano.id"
                             class="fila-quirofano">
                            <div class="nombre-quirofano">
                                <div class="indicador-sala"
                                     :class="{
                    inactivo:
                      !quirofano.habilitado,
                  }"></div>

                                <div>
                                    <strong>
                                        {{ quirofano.nombre }}
                                    </strong>

                                    <span>
                                        {{ quirofano.sector }}
                                    </span>
                                </div>

                                <small v-if="!quirofano.habilitado">
                                    Mantenimiento
                                </small>
                            </div>

                            <div class="linea-tiempo"
                                 :class="{
                  bloqueada:
                    !quirofano.habilitado,
                }">
                                <button v-for="cirugia in
                    cirugiasDelQuirofano(
                      quirofano.id,
                    )"
                                        :key="cirugia.id"
                                        class="bloque-cirugia"
                                        :aria-pressed="cirugiaSeleccionada?.id === cirugia.id"
                                        :aria-controls="cirugiaSeleccionada?.id === cirugia.id ? 'detalle-cirugia' : undefined"
                                        :class="claseEstado(estadoSegunHorario(cirugia))"
                                        :style="estiloCirugia(cirugia)"
                                        type="button"
                                        @click="
                    cirugiaSeleccionada = cirugia
                  ">
                                    <span class="hora-bloque">
                                        {{ cirugia.horaInicio }}–{{
                      cirugia.horaFin
                                        }}
                                    </span>

                                    <strong>
                                        {{ cirugia.procedimiento }}
                                    </strong>

                                    <span>
                                        {{ cirugia.paciente }} ·
                                        {{ cirugia.cirujano }}
                                    </span>

                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </section>

            <div class="contenedor-detalle" :inert="!cirugiaSeleccionada">
            <Transition name="detalle-panel">
            <aside
                v-if="cirugiaSeleccionada"
                class="panel-lateral"
                id="detalle-cirugia"
                aria-label="Detalles de la cirugía"
            >
                    <div class="titulo-panel">
                        <div>
                            <span>DETALLE DE CIRUGÍA</span>

                            <h2>
                                {{
                  cirugiaSeleccionada.horaInicio
                                }}–{{
                  cirugiaSeleccionada.horaFin
                                }}
                            </h2>
                        </div>

                        <button type="button"
                                aria-label="Cerrar detalle"
                                @click="
                cirugiaSeleccionada = null
              ">
                            ×
                        </button>
                    </div>

                    <div class="estado-detalle"
                         :class="
              claseEstado(estadoSegunHorario(cirugiaSeleccionada))
            ">
                        {{ etiquetaEstado(estadoSegunHorario(cirugiaSeleccionada)) }}
                    </div>

                    <dl class="detalle detalle-animado" :key="cirugiaSeleccionada.id">
                        <div>
                            <dt>Paciente</dt>
                            <dd>
                                {{
                  cirugiaSeleccionada.paciente
                                }}
                            </dd>
                        </div>

                        <div>
                            <dt>Edad</dt>
                            <dd>
                                {{ formatearEdad(cirugiaSeleccionada.edadPaciente, cirugiaSeleccionada.unidadEdadPaciente) }}
                            </dd>
                        </div>

                        <div>
                            <dt>Tipo de paciente</dt>
                            <dd>{{ etiquetaTipoPaciente(cirugiaSeleccionada.tipoPaciente) }}</dd>
                        </div>

                        <div>
                            <dt>Diagnóstico</dt>
                            <dd>
                                {{ cirugiaSeleccionada.diagnostico || 'No registrado' }}
                            </dd>
                        </div>

                        <div>
                            <dt>Procedimiento</dt>
                            <dd>
                                {{
                  cirugiaSeleccionada.procedimiento
                                }}
                            </dd>
                        </div>

                        <div>
                            <dt>Tipo de cirugía</dt>
                            <dd>{{ etiquetaTipoCirugia(cirugiaSeleccionada.tipoCirugia) }}</dd>
                        </div>


                        <div>
                            <dt>Cirujano</dt>
                            <dd>
                                {{
                  cirugiaSeleccionada.cirujano
                                }}
                            </dd>
                        </div>

                        <div>
                            <dt>Anestesiólogo</dt>
                            <dd>
                                {{ cirugiaSeleccionada.anestesiologo || 'No corresponde / sin asignar' }}
                            </dd>
                        </div>

                        <div>
                            <dt>Instrumentista</dt>
                            <dd>
                                {{ cirugiaSeleccionada.instrumentista || 'No registrado' }}
                            </dd>
                        </div>

                        <div>
                            <dt>Circulante</dt>
                            <dd>
                                {{ cirugiaSeleccionada.circulante || 'No registrado' }}
                            </dd>
                        </div>

                        <div>
                            <dt>Contenedor instrumental</dt>
                            <dd>
                                {{ cirugiaSeleccionada.contenedorInstrumental || 'No registrado' }}
                            </dd>
                        </div>
                    </dl>

                    <div class="acciones-detalle">
                        <button type="button" @click="editarCirugia">
                            Editar
                        </button>

                        <button type="button" @click="eliminarCirugia">
                            Eliminar
                        </button>
                    </div>
            </aside>
            </Transition>
            </div>
        </div>

        <footer class="leyenda">
            <span>
                <i class="programada"></i>
                Programada
            </span>

            <span>
                <i class="preparacion"></i>
                Preparación
            </span>

            <span>
                <i class="en-cirugia"></i>
                En cirugía
            </span>

            <span>
                <i class="finalizada"></i>
                Finalizada
            </span>

            <span>
                <i class="reprogramada"></i>
                Reprogramada
            </span>

            <span class="nota">
                Colores automáticos según el horario · selecciona una cirugía para ver sus detalles.
            </span>
        </footer>

        <FormularioCirugiaModal ref="formularioCirugia"
                                :visible="mostrarFormulario"
                                :fecha="fechaSeleccionada"
                                :quirofanos="quirofanos"
                                :cirugia="cirugiaEditada"
                                :mensaje-error="errorFormulario"
                                :guardando="guardando"
                                @cerrar="cerrarFormulario"
                                @guardar="guardarCirugia" />
    </main>
</template>

<style scoped src="./PlanificadorQuirofanos.css"></style>
<style scoped src="./PlanificadorQuirofanos.theme.css"></style>
<style scoped src="./PlanificadorQuirofanos.weekly.css"></style>
<style scoped src="./PlanificadorQuirofanos.interactions.css"></style>
