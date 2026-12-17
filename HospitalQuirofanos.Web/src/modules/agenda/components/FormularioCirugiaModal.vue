<script setup lang="ts">
import { AlertTriangle, CalendarPlus, X } from 'lucide-vue-next'
import SelectorFecha from '../../../shared/components/SelectorFecha.vue'
import SelectorContenedor from './SelectorContenedor.vue'
import SelectorPersonal from './SelectorPersonal.vue'
import {
  useFormularioCirugia,
  type FormularioCirugiaProps,
} from '../composables/useFormularioCirugia'
import type { GuardarCirugiaAgenda } from '../types/agenda'

const props = defineProps<FormularioCirugiaProps>()

const emit = defineEmits<{
  cerrar: []
  guardar: [cirugia: GuardarCirugiaAgenda]
}>()

const {
  errorLocal,
  registrarModalFormulario,
  formulario,
  editando,
  maximoEdadPermitida,
  campoInvalido,
  duraciones,
  etiquetaDuracion,
  horaFinCalculada,
  descartarBorrador,
  confirmarGuardado,
  guardar,
} = useFormularioCirugia(props, emit)

defineExpose({ confirmarGuardado })

function cerrar() {
  if (!props.integrado && !props.guardando) emit('cerrar')
}
</script>


<template>
  <Teleport to="body" :disabled="integrado">
    <div
      v-if="visible"
      class="fondo-modal" :class="{ integrado }"
      @click.self="cerrar"
    >
      <section
        :ref="registrarModalFormulario"
        class="modal"
        :role="integrado ? undefined : 'dialog'"
        :aria-modal="integrado ? undefined : true"
        aria-labelledby="titulo-formulario"
      >
        <header class="cabecera-modal">
          <div class="icono-titulo">
            <CalendarPlus :size="23" />
          </div>

          <div>
            <span>{{ editando ? 'EDITAR PROGRAMACIÓN' : 'NUEVA PROGRAMACIÓN' }}</span>
            <h2 id="titulo-formulario">
              {{ editando ? 'Actualizar cirugía' : 'Programar cirugía' }}
            </h2>
            <p>Fecha: {{ formulario.fecha }}</p>
          </div>

          <button
            v-if="!integrado" class="cerrar"
            type="button"
            aria-label="Cerrar formulario"
            :disabled="guardando"
            @click="cerrar"
          >
            <X :size="21" />
          </button>
        </header>

        <form @submit.prevent="guardar">
          <div class="seccion-formulario">
            <h3>Paciente y procedimiento</h3>

            <div class="campos">
              <label
                class="campo completo"
                :class="{ invalido: campoInvalido('paciente') }"
              >
                <span>Paciente *</span>
                <input
                  v-model="formulario.paciente"
                  type="text"
                  maxlength="240"
                  placeholder="Escribe el nombre completo del paciente"
                  autocomplete="off"
                  :aria-invalid="campoInvalido('paciente')"
                />
              </label>

              <label
                class="campo"
                :class="{ invalido: campoInvalido('edadPaciente') }"
              >
                <span>Edad del paciente *</span>
                <div class="entrada-edad">
                  <input v-model.number="formulario.edadPaciente" type="number" min="0" :max="maximoEdadPermitida" step="1" :placeholder="formulario.unidadEdadPaciente === 'Meses' ? 'Edad en meses' : formulario.unidadEdadPaciente === 'Dias' ? 'Edad en días' : 'Edad en años'" :aria-invalid="campoInvalido('edadPaciente')" aria-label="Cantidad de edad" />
                  <select v-model="formulario.unidadEdadPaciente" aria-label="Unidad de edad">
                    <option value="Anos">Años</option>
                    <option value="Meses">Meses</option>
                    <option value="Dias">Días</option>
                  </select>
                </div>
              </label>

              <fieldset
                class="campo campo-clasificacion"
                :class="{ invalido: campoInvalido('tipoPaciente') }"
              >
                <legend>Tipo de paciente *</legend>
                <div
                  class="selector-opciones"
                  role="radiogroup"
                  aria-label="Tipo de paciente"
                >
                  <label class="opcion-seleccion">
                    <input
                      v-model="formulario.tipoPaciente"
                      type="radio"
                      value="Sus"
                    />
                    <span class="opcion-contenido">
                      <strong>SUS</strong>
                    </span>
                  </label>

                  <label class="opcion-seleccion particular">
                    <input
                      v-model="formulario.tipoPaciente"
                      type="radio"
                      value="Particular"
                    />
                    <span class="opcion-contenido">
                      <strong>Particular</strong>
                    </span>
                  </label>
                </div>
              </fieldset>

              <label
                class="campo completo"
                :class="{ invalido: campoInvalido('diagnostico') }"
              >
                <span>Diagnóstico *</span>
                <textarea
                  v-model="formulario.diagnostico"
                  rows="3"
                  maxlength="500"
                  placeholder="Diagnóstico clínico que motiva la cirugía"
                  :aria-invalid="campoInvalido('diagnostico')"
                ></textarea>
              </label>

              <label
                class="campo completo"
                :class="{ invalido: campoInvalido('procedimiento') }"
              >
                <span>Procedimiento quirúrgico *</span>
                <input
                  v-model="formulario.procedimiento"
                  type="text"
                  placeholder="Ej.: Colecistectomía laparoscópica"
                  autocomplete="off"
                  :aria-invalid="campoInvalido('procedimiento')"
                />
              </label>

              <label
                class="campo"
                :class="{ invalido: campoInvalido('cirujano') }"
              >
                <span>Cirujano responsable *</span>
                <SelectorPersonal :model-value="formulario.cirujano" @update:model-value="formulario.cirujano = $event ?? ''" campo="cirujano" etiqueta="Cirujano responsable" :invalido="campoInvalido('cirujano')" />
              </label>

              <label class="campo">
                <span>Anestesiólogo (si corresponde)</span>
                <SelectorPersonal v-model="formulario.anestesiologo" campo="anestesiologo" etiqueta="Anestesiólogo" />
              </label>

              <label class="campo">
                <span>Instrumentista</span>
                <SelectorPersonal v-model="formulario.instrumentista" campo="instrumentista" etiqueta="Instrumentista" />
              </label>

              <label class="campo">
                <span>Circulante</span>
                <SelectorPersonal v-model="formulario.circulante" campo="circulante" etiqueta="Circulante" />
              </label>

              <label class="campo completo">
                <span>Contenedor de instrumental</span>
                <SelectorContenedor v-model="formulario.contenedorInstrumental" />
              </label>

              <fieldset
                class="campo campo-clasificacion"
                :class="{ invalido: campoInvalido('tipoCirugia') }"
              >
                <legend>Tipo de cirugía *</legend>
                <div
                  class="selector-opciones"
                  role="radiogroup"
                  aria-label="Tipo de cirugía"
                >
                  <label class="opcion-seleccion">
                    <input
                      v-model="formulario.tipoCirugia"
                      type="radio"
                      value="Planificada"
                    />
                    <span class="opcion-contenido">
                      <strong>Planificada</strong>
                    </span>
                  </label>

                  <label class="opcion-seleccion emergencia">
                    <input
                      v-model="formulario.tipoCirugia"
                      type="radio"
                      value="Emergencia"
                    />
                    <span class="opcion-contenido">
                      <strong>Emergencia</strong>
                    </span>
                  </label>
                </div>
              </fieldset>

              <label
                class="campo"
                v-if="!soloRegistro" :class="{ invalido: campoInvalido('estado') }"
              >
                <span>Estado *</span>
                <select
                  v-model="formulario.estado"
                  :aria-invalid="campoInvalido('estado')"
                >
                  <option value="Programada">Programada</option>
                  <option value="Preparacion">Preparación</option>
                  <option value="EnCirugia">En cirugía</option>
                  <option value="Finalizada">Finalizada</option>
                  <option value="Reprogramada">Reprogramada</option>
                  <option value="Cancelada">Cancelada</option>
                </select>
              </label>
            </div>
          </div>

          <div class="seccion-formulario">
            <h3>Sala y horario</h3>

            <div class="campos horario">
              <label
                class="campo completo"
                :class="{ invalido: campoInvalido('fecha') }"
              >
                <span>Fecha *</span>
                <SelectorFecha
                  v-model="formulario.fecha"
                  full-width
                  :en-linea="integrado"
                  :invalid="campoInvalido('fecha')"
                />
              </label>

              <label
                class="campo completo"
                :class="{ invalido: campoInvalido('quirofanoId') }"
              >
                <span>Quirófano *</span>
                <select
                  v-model.number="formulario.quirofanoId"
                  :aria-invalid="campoInvalido('quirofanoId')"
                >
                  <option :value="0">Seleccionar sala disponible</option>

                  <option
                    v-for="quirofano in quirofanos"
                    :key="quirofano.id"
                    :value="quirofano.id"
                    :disabled="!quirofano.habilitado"
                  >
                    {{ quirofano.nombre }} · {{ quirofano.sector }}
                    {{ !quirofano.habilitado ? '— Mantenimiento' : '' }}
                    {{ quirofano.id === 5 ? '— Exclusivo Oftalmología' : '' }}
                  </option>
                </select>

                <small
                  v-if="formulario.quirofanoId === 5"
                  class="aviso-oftalmo"
                >
                  Sala exclusiva para procedimientos de Oftalmología.
                </small>
              </label>

              <div class="tarjeta-horario completo">
                <label
                  class="campo"
                  :class="{ invalido: campoInvalido('horaInicio') }"
                >
                  <span>Hora de inicio *</span>
                  <input
                    v-model="formulario.horaInicio"
                    type="time"
                    min="08:00"
                    max="19:00"
                    step="900"
                    :aria-invalid="campoInvalido('horaInicio')"
                  />
                </label>

                <label
                  class="campo"
                  :class="{ invalido: campoInvalido('duracionMinutos') }"
                >
                  <span>Tiempo estimado *</span>
                  <select
                    v-model.number="formulario.duracionMinutos"
                    :aria-invalid="campoInvalido('duracionMinutos')"
                  >
                    <option
                      v-for="duracion in duraciones"
                      :key="duracion"
                      :value="duracion"
                    >
                      {{ etiquetaDuracion(duracion) }}
                    </option>
                  </select>
                </label>

                <div class="campo resumen-horario">
                  <span>Finalización estimada</span>
                  <output>{{ horaFinCalculada || '—' }}</output>
                </div>
              </div>
            </div>
          </div>

          <div
            v-if="errorLocal || mensajeError"
            class="mensaje-error"
          >
            <AlertTriangle :size="19" />

            <div>
              <strong>No se puede guardar la programación</strong>
              <p>{{ errorLocal || mensajeError }}</p>
            </div>
          </div>

          <p v-if="!integrado" class="aviso-borrador">
            Puedes cerrar este formulario y retomarlo sin perder los datos.
          </p>

          <footer class="acciones">
            <button
              v-if="!integrado" class="cancelar descartar-borrador"
              type="button"
              :disabled="guardando"
              @click="descartarBorrador"
            >
              Descartar borrador
            </button>

            <button
              v-if="!integrado" class="cancelar"
              type="button"
              :disabled="guardando"
              @click="cerrar"
            >
              Cerrar
            </button>

            <button class="confirmar" type="submit" :disabled="guardando">
              {{ guardando ? 'Guardando…' : (editando ? 'Guardar cambios' : 'Comprobar y programar') }}
            </button>
          </footer>
        </form>
      </section>
    </div>
  </Teleport>
</template>

<style scoped src="./FormularioCirugiaModal.css"></style>

<style scoped>
.fondo-modal.integrado{position:static;display:block;padding:0;background:none;backdrop-filter:none;z-index:auto}
.integrado .modal{width:100%;max-width:none;max-height:none;overflow:visible;box-shadow:none;border:1px solid var(--color-border);border-radius:22px}
.integrado .cabecera-modal{position:relative;border-radius:22px 22px 0 0}.integrado .acciones{border-radius:0 0 22px 22px;position:static;background:var(--color-surface);padding:16px;z-index:2;border-top:1px solid var(--color-border)}
.integrado .confirmar{width:100%;min-height:52px}.integrado input:not([type=radio]),.integrado select{min-height:48px;font-size:16px}.integrado .campo>span,.integrado .campo-clasificacion legend{font-size:13px}.integrado .opcion-contenido strong{font-size:14px}
@media(max-width:760px){.integrado .campos,.integrado .tarjeta-horario{grid-template-columns:1fr}.integrado .seccion-formulario{padding:20px 16px}.integrado .cabecera-modal{padding:20px 16px}.integrado .modal{border-radius:18px}.integrado .campo{min-width:0}.integrado .completo{grid-column:1}.integrado .acciones{padding-bottom:max(16px,env(safe-area-inset-bottom))}}
.integrado .campos { min-width: 0; }
.integrado .campo input, .integrado .campo select, .integrado .campo textarea { min-width: 0; max-width: 100%; }
</style>

<style scoped>
.entrada-edad{display:grid;grid-template-columns:minmax(0,1fr) 100px;gap:8px}
.entrada-edad input,.entrada-edad select{width:100%;min-width:0}
</style>
