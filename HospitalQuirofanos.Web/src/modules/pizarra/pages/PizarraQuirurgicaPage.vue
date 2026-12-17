<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { formatearEdad } from '../../../shared/domain/edadPaciente'
import {
    Activity,
    Maximize2,
    Minimize2,
    Monitor,
} from 'lucide-vue-next'
import { usePizarraQuirurgica } from '../composables/usePizarraQuirurgica'

const {
    registrarElementoPizarra,
    pantallaCompleta,
    errorCarga,
    cirugias,
    ultimaActualizacion,
    bloquesHorario,
    fechaActual,
    horaActual,
    cantidadEnCirugia,
    alternarPantallaCompleta,
    registrarCuerpoTabla,
    abreviarQuirofano,
    claseEstado,
    estadoSegunHorario,
    etiquetaEstado,
} = usePizarraQuirurgica()
const router = useRouter()
const errorNavegacion = ref('')
let abriendoProgramacion = false
async function abrirProgramacion(cirugia: { id: number; fecha: string }) {
    if (abriendoProgramacion) return
    abriendoProgramacion = true
    errorNavegacion.value = ''
    try {
        if (document.fullscreenElement) await document.exitFullscreen().catch(() => {})
        await router.push({ name: 'programaciones', query: { fecha: cirugia.fecha, cirugia: String(cirugia.id) } })
    } catch {
        errorNavegacion.value = 'No se pudo abrir la programación. Inténtalo de nuevo.'
    } finally { abriendoProgramacion = false }
}
</script>

<template>
    <main :ref="registrarElementoPizarra"
          class="pagina-pizarra">
        <header class="cabecera-pizarra">
            <div class="identidad">
                <div class="icono-principal">
                    <Monitor :size="23" />
                </div>

                <div>
                    <span class="sobrelinea">
                        CENTRO QUIRÚRGICO · INFORMACIÓN EN VIVO
                    </span>

                    <h1>Pizarra quirúrgica</h1>

                    <p>
                        Programación de cirugías del día
                    </p>
                </div>
            </div>

            <div class="cabecera-derecha">
                <div class="fecha-hora">
                    <span>{{ fechaActual }}</span>
                    <strong>{{ horaActual }}</strong>
                </div>

                <button class="boton-pantalla"
                        type="button"
                        @click="alternarPantallaCompleta">
                    <Minimize2 v-if="pantallaCompleta"
                               :size="16" />

                    <Maximize2 v-else
                               :size="16" />

                    {{
            pantallaCompleta
              ? 'Salir de pantalla completa'
              : 'Pantalla completa'
                    }}
                </button>
            </div>
        </header>

        <section class="estado-general">
            <div class="conexion"
                 :class="{ error: errorCarga }">
                <i></i>

                <span>
                    {{
            errorCarga
              ? 'Sin conexión con la API'
              : 'Pizarra activa · Actualización automática cada 15 s'
                    }}
                </span>
            </div>

            <div class="resumen">
                <span>
                    <strong>{{ cirugias.length }}</strong>
                    cirugías programadas
                </span>

                <span>
                    <Activity :size="14" />

                    <strong>
                        {{ cantidadEnCirugia }}
                    </strong>

                    en cirugía
                </span>
            </div>
        </section>

        <p v-if="errorCarga"
           class="mensaje-error">
            {{ errorCarga }}
        </p>

        <p v-else-if="ultimaActualizacion"
           class="ultima-actualizacion">
            Última actualización:
            {{ ultimaActualizacion.toLocaleTimeString('es-BO') }}
        </p>

        <section
            class="contenedor-programacion"
        >
            <article
                v-for="(cirugiasBloque, indice) in bloquesHorario"
                :key="indice"
                class="panel-programacion"
                :data-bloque="indice === 0 ? 'manana' : 'tarde'"
            >
                <div class="tabla-turno" role="table">
                    <div class="fila-encabezado" role="row">
                        <span>Sala</span>
                        <span>Hora</span>
                        <span>Nombre del paciente</span>
                        <span>Edad</span>
                        <span>Diagnóstico</span>
                        <span>Procedimiento</span>
                        <span>Cirujano</span>
                        <span>Anestesiólogo</span>
                        <span>Estado</span>
                    </div>

                    <div
                        :ref="(elemento) => registrarCuerpoTabla(elemento, indice)"
                        class="cuerpo-tabla"
                    >
                        <article
                            v-for="cirugia in cirugiasBloque"
                            :key="cirugia.id"
                            class="fila-cirugia"
                            :class="claseEstado(estadoSegunHorario(cirugia))"
                            role="row"
                            tabindex="0"
                            title="Doble clic para abrir esta cirugía en Programaciones"
                            @dblclick="abrirProgramacion(cirugia)"
                            @keydown.enter.prevent="abrirProgramacion(cirugia)"
                            @keydown.space.prevent="abrirProgramacion(cirugia)"
                        >
                            <div class="celda sala notranslate"
                                 data-label="Sala"
                                 translate="no">
                                <strong>{{ abreviarQuirofano(cirugia.quirofanoId) }}</strong>
                            </div>

                            <div class="celda horario" data-label="Hora">
                                <strong>{{ cirugia.horaInicio }}</strong>
                            </div>

                            <div class="celda paciente" data-label="Paciente">
                                <strong>{{ cirugia.paciente }}</strong>
                            </div>

                            <div class="celda edad" data-label="Edad">
                                <strong>
                                    {{ formatearEdad(cirugia.edadPaciente, cirugia.unidadEdadPaciente) }}
                                </strong>
                            </div>

                            <div class="celda texto-largo" data-label="Diagnóstico">
                                {{ cirugia.diagnostico || 'No registrado' }}
                            </div>

                            <div class="celda texto-largo" data-label="Procedimiento">
                                <strong>{{ cirugia.procedimiento }}</strong>
                                <span v-if="cirugia.especialidad && !/^no especificad[ao]$/i.test(cirugia.especialidad.trim())" class="dato-secundario">{{ cirugia.especialidad }}</span>
                            </div>

                            <div class="celda personal" data-label="Cirujano">
                                <strong>{{ cirugia.cirujano }}</strong>
                            </div>

                            <div class="celda personal" data-label="Anestesiólogo">
                                <strong>{{ cirugia.anestesiologo || 'No corresponde' }}</strong>
                            </div>

                            <div class="celda estado" data-label="Estado">
                                <span
                                    class="estado-cirugia"
                                    :class="claseEstado(estadoSegunHorario(cirugia))"
                                >
                                    {{ etiquetaEstado(estadoSegunHorario(cirugia)) }}
                                </span>
                            </div>
                        </article>

                        <div
                            v-if="cirugiasBloque.length === 0"
                            class="sin-cirugias"
                        >
                            No existen cirugías programadas para esta fecha.
                        </div>
                    </div>
                </div>
            </article>
        </section>

        <p v-if="errorNavegacion" class="mensaje-error" role="alert">{{ errorNavegacion }}</p>
        <footer class="pie-pizarra">
            <div class="leyenda">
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

            </div>

            <p>
                Información orientativa para familiares · Programación en vivo.
            </p>
        </footer>
    </main>
</template>

<style scoped src="./PizarraQuirurgicaPage.css"></style>
<style scoped src="./PizarraQuirurgicaPage.responsive.css"></style>
