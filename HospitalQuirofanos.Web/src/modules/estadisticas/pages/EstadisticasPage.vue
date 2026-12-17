<script setup lang="ts">
import { ref } from 'vue'
import { formatearEdad } from '../../../shared/domain/edadPaciente'
import { RouterLink } from 'vue-router'
import { Activity, RefreshCw, UsersRound, Ellipsis } from 'lucide-vue-next'
import SelectorFecha from '../../../shared/components/SelectorFecha.vue'
import { useEstadisticas } from '../composables/useEstadisticas'

const {
  fechaSeleccionada,
  quirofanos,
  cargando,
  errorCarga,
  cirugiasDelDia,
  quirofanosActivos,
  pacientesSus,
  pacientesParticulares,
  fechaLegible,
  tarjetas,
  resumenEstados,
  ocupacionQuirofanos,
  irHoy,
  claseEstado,
  estadoSegunHorario,
  etiquetaEstado,
} = useEstadisticas()
const mostrarDetalle = ref(false)
</script>

<template>
  <main class="pagina-estadisticas">
    <header class="cabecera">
      <div>
        <span class="sobrelinea">
          CENTRO QUIRÚRGICO · CONTROL OPERATIVO
        </span>

        <h1>Estadísticas generales</h1>

        <p>
          Resumen de la actividad y ocupación de
          quirófanos.
        </p>
      </div>

      <div class="acciones-cabecera">
        <SelectorFecha v-model="fechaSeleccionada" />

        <button
          class="boton-hoy"
          type="button"
          :disabled="cargando"
          @click="irHoy"
        >
          <RefreshCw
            :size="15"
            :class="{ girando: cargando }"
          />
          Hoy
        </button>

        <RouterLink
          class="boton-programaciones"
          to="/programaciones"
        >
          Ver programaciones
        </RouterLink>
      </div>
    </header>

    <section class="fecha-resumen">
      <Activity :size="17" />

      <span>
        Resumen correspondiente a
        <strong>{{ fechaLegible }}</strong>
      </span>
    </section>

    <p v-if="errorCarga" class="mensaje-error">
      {{ errorCarga }}
    </p>

    <section class="tarjetas-indicadores">
      <article
        v-for="tarjeta in tarjetas"
        :key="tarjeta.titulo"
        class="tarjeta-indicador"
        :class="tarjeta.clase"
      >
        <div class="icono-indicador">
          <component
            :is="tarjeta.icono"
            :size="22"
            :stroke-width="1.8"
          />
        </div>

        <div>
          <span>{{ tarjeta.titulo }}</span>
          <strong>{{ tarjeta.valor }}</strong>
          <small>{{ tarjeta.detalle }}</small>
        </div>
      </article>

      <article class="tarjeta-indicador tarjeta-pacientes">
        <div class="titulo-pacientes">
          <UsersRound :size="15" :stroke-width="2" />
          <span>Modalidad de atención</span>
        </div>
        <div class="fila-tipo-paciente">
          <div>
            <span class="nombre-tipo-paciente sus">SUS</span>
          </div>
          <strong>{{ pacientesSus }}</strong>
        </div>

        <div class="fila-tipo-paciente">
          <div>
            <span class="nombre-tipo-paciente particular">Particular</span>
          </div>
          <strong>{{ pacientesParticulares }}</strong>
        </div>
      </article>
    </section>

    <section class="cuadricula-principal">
      <article class="panel">
        <header class="titulo-panel">
          <div>
            <span>ESTADO OPERATIVO</span>
            <h2>Cirugías por estado</h2>
          </div>

          <b>{{ cirugiasDelDia.length }}</b>
        </header>

        <div
          v-if="cirugiasDelDia.length > 0"
          class="lista-estados"
        >
          <div
            v-for="item in resumenEstados"
            :key="item.estado"
            class="fila-estadistica"
          >
            <div class="nombre-estadistica">
              <i :class="item.clase"></i>
              <span>{{ item.etiqueta }}</span>
              <strong>{{ item.cantidad }}</strong>
            </div>

            <div class="barra">
              <div
                :class="item.clase"
                :style="{
                  width: `${item.porcentaje}%`,
                }"
              ></div>
            </div>

            <small>{{ item.porcentaje }}%</small>
          </div>
        </div>

        <div v-else class="sin-datos">
          No existen cirugías registradas para esta
          fecha.
        </div>
      </article>

      <article class="panel">
        <header class="titulo-panel">
          <div>
            <span>DISPONIBILIDAD DE SALAS</span>
            <h2>Ocupación de quirófanos</h2>
          </div>

          <b>
            {{ quirofanosActivos }}/{{ quirofanos.length }}
          </b>
        </header>

        <div class="lista-ocupacion">
          <div
            v-for="sala in ocupacionQuirofanos"
            :key="sala.nombre"
            class="fila-ocupacion"
            :class="{
              mantenimiento: !sala.habilitado,
            }"
          >
            <div class="informacion-sala">
              <strong>{{ sala.nombre }}</strong>
              <span>{{ sala.detalle }}</span>
            </div>

            <div class="barra-ocupacion">
              <div
                :style="{
                  width: `${sala.porcentaje}%`,
                }"
              ></div>
            </div>

            <b>
              {{
                sala.habilitado
                  ? `${sala.porcentaje}%`
                  : '—'
              }}
            </b>
          </div>
        </div>
      </article>
    </section>

    <section class="panel tabla-panel tabla-actividad">
      <header class="titulo-panel">
        <div>
          <span>ACTIVIDAD PROGRAMADA</span>
          <h2>Cirugías del día</h2>
        </div>

        <div class="acciones-actividad"><RouterLink to="/programaciones">
          Abrir planificador →
        </RouterLink><button class="alternar-actividad" type="button" aria-label="Mostrar información detallada de las cirugías del día" :aria-pressed="mostrarDetalle" aria-controls="tabla-actividad" :title="mostrarDetalle ? 'Reducir a resumen' : 'Ver información detallada'" @click="mostrarDetalle = !mostrarDetalle"><Ellipsis :size="21" /></button></div>
      </header>

      <div id="tabla-actividad" class="contenedor-tabla">
        <table v-if="cirugiasDelDia.length > 0">
          <thead>
            <tr>
              <th>Horario</th>
              <th>Paciente</th>
              <th>Edad</th>
              <th>Procedimiento</th>
              <th>Cirujano</th>
              <th>Quirófano</th>
              <th>Estado</th>
            </tr>
          </thead>

          <tbody>
            <template v-for="cirugia in cirugiasDelDia" :key="cirugia.id">
            <tr>
              <td>
                <strong>
                  {{ cirugia.horaInicio }}–{{
                    cirugia.horaFin
                  }}
                </strong>
              </td>

              <td>{{ cirugia.paciente }}</td>
              <td>
                {{ formatearEdad(cirugia.edadPaciente, cirugia.unidadEdadPaciente) }}
              </td>
              <td>{{ cirugia.procedimiento }}</td>
              <td>{{ cirugia.cirujano }}</td>
              <td>{{ cirugia.quirofano }}</td>

              <td>
                <span
                  class="estado"
                  :class="
                    claseEstado(estadoSegunHorario(cirugia))
                  "
                >
                  {{ etiquetaEstado(estadoSegunHorario(cirugia)) }}
                </span>
              </td>
            </tr>
            <tr v-if="mostrarDetalle" class="detalle-actividad"><td colspan="7"><dl>
              <div><dt>Diagnóstico</dt><dd>{{ cirugia.diagnostico || 'No registrado' }}</dd></div>
              <div><dt>Instrumentista</dt><dd>{{ cirugia.instrumentista || 'No registrado' }}</dd></div>
              <div><dt>Anestesiólogo</dt><dd>{{ cirugia.anestesiologo || 'No registrado' }}</dd></div>
              <div><dt>Circulante</dt><dd>{{ cirugia.circulante || 'No registrado' }}</dd></div>
              <div><dt>Contenedor instrumental</dt><dd>{{ cirugia.contenedorInstrumental || 'No registrado' }}</dd></div>
            </dl></td></tr>
            </template>
          </tbody>
        </table>

        <div v-else class="sin-datos">
          No existen programaciones para la fecha
          seleccionada.
        </div>
      </div>
    </section>
  </main>
</template>

<style scoped src="./EstadisticasPage.css"></style>
<style scoped src="./EstadisticasPage.theme.css"></style>
<style scoped>
.acciones-actividad { display: flex; align-items: center; gap: 14px; }
.alternar-actividad { display: grid; place-items: center; width: 36px; height: 36px; flex-shrink: 0; border: 1px solid var(--color-border); border-radius: 9px; background: var(--color-surface); color: var(--color-text-brand); cursor: pointer; }
.alternar-actividad:hover, .alternar-actividad[aria-pressed='true'] { background: var(--color-brand-50); border-color: var(--color-border-strong); }
.tabla-actividad table { table-layout: fixed; }
.tabla-actividad th, .tabla-actividad td { white-space: normal; overflow-wrap: anywhere; line-height: 1.5; }
.tabla-actividad .detalle-actividad td { background: var(--color-surface-soft); padding: 16px; }
.detalle-actividad dl { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 16px 24px; margin: 0; }
.detalle-actividad dt { color: var(--color-text-brand); font-size: 11px; font-weight: 700; margin-bottom: 4px; }
.detalle-actividad dd { margin: 0; color: var(--color-text); font-size: 12px; }
@media (max-width: 760px) { .acciones-actividad { flex-wrap: wrap; justify-content: flex-end; }.detalle-actividad dl { grid-template-columns: repeat(2, minmax(0, 1fr)); } }
@media (max-width: 420px) { .detalle-actividad dl { grid-template-columns: minmax(0, 1fr); } }
</style>
