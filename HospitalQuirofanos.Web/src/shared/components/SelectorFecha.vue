<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { CalendarDays, ChevronLeft, ChevronRight } from 'lucide-vue-next'

const props = defineProps<{
  modelValue: string
  compact?: boolean
  fullWidth?: boolean
  invalid?: boolean
  dark?: boolean
  enLinea?: boolean
}>()
const emit = defineEmits<{ 'update:modelValue': [value: string] }>()

interface DiaCalendario {
  clave: string
  numero: number
  perteneceAlMes: boolean
  esHoy: boolean
  seleccionado: boolean
}

const raiz = ref<HTMLElement | null>(null)
const abierto = ref(false)
const hoy = claveFecha(new Date())
const mesVisible = ref(inicioDeMes(leerFecha(props.modelValue)))

const fechaPresentada = computed(() =>
  leerFecha(props.modelValue).toLocaleDateString('es-BO', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  }),
)

const tituloMes = computed(() => {
  const texto = mesVisible.value.toLocaleDateString('es-BO', {
    month: 'long',
    year: 'numeric',
  })
  return texto.charAt(0).toUpperCase() + texto.slice(1)
})

const dias = computed<DiaCalendario[]>(() => {
  const anio = mesVisible.value.getFullYear()
  const mes = mesVisible.value.getMonth()
  const primero = new Date(anio, mes, 1, 12)
  const desplazamiento = (primero.getDay() + 6) % 7
  const cantidadMes = new Date(anio, mes + 1, 0, 12).getDate()
  const cantidadCeldas = desplazamiento + cantidadMes <= 35 ? 35 : 42
  const inicio = new Date(anio, mes, 1 - desplazamiento, 12)

  return Array.from({ length: cantidadCeldas }, (_, indice) => {
    const fecha = new Date(inicio)
    fecha.setDate(inicio.getDate() + indice)
    const clave = claveFecha(fecha)

    return {
      clave,
      numero: fecha.getDate(),
      perteneceAlMes: fecha.getMonth() === mes,
      esHoy: clave === hoy,
      seleccionado: clave === props.modelValue,
    }
  })
})

watch(() => props.modelValue, (value) => {
  mesVisible.value = inicioDeMes(leerFecha(value))
})

function leerFecha(value: string) {
  const [anio, mes, dia] = value.split('-').map(Number)
  return anio && mes && dia ? new Date(anio, mes - 1, dia, 12) : new Date()
}

function inicioDeMes(fecha: Date) {
  return new Date(fecha.getFullYear(), fecha.getMonth(), 1, 12)
}

function claveFecha(fecha: Date) {
  const anio = fecha.getFullYear()
  const mes = String(fecha.getMonth() + 1).padStart(2, '0')
  const dia = String(fecha.getDate()).padStart(2, '0')
  return `${anio}-${mes}-${dia}`
}

function cambiarMes(cantidad: number) {
  mesVisible.value = new Date(
    mesVisible.value.getFullYear(),
    mesVisible.value.getMonth() + cantidad,
    1,
    12,
  )
}

function seleccionarFecha(fecha: string) {
  emit('update:modelValue', fecha)
  abierto.value = false
}

function seleccionarHoy() {
  seleccionarFecha(hoy)
}

function alternarCalendario() {
  abierto.value = !abierto.value
  if (abierto.value) {
    mesVisible.value = inicioDeMes(leerFecha(props.modelValue))
  }
}

function cerrarAlHacerClic(event: MouseEvent) {
  if (!raiz.value?.contains(event.target as Node)) abierto.value = false
}

function cerrarConEscape(event: KeyboardEvent) {
  if (event.key === 'Escape') abierto.value = false
}

onMounted(() => {
  document.addEventListener('click', cerrarAlHacerClic)
  document.addEventListener('keydown', cerrarConEscape)
})

onBeforeUnmount(() => {
  document.removeEventListener('click', cerrarAlHacerClic)
  document.removeEventListener('keydown', cerrarConEscape)
})
</script>

<template>
  <div ref="raiz" class="selector-fecha-personalizado" :class="{ abierto, compacto: props.compact, anchoCompleto: props.fullWidth, oscuro: props.dark, invalido: props.invalid, 'en-linea': props.enLinea }">
    <button
      class="activador-fecha"
      type="button"
      :aria-expanded="abierto"
      aria-haspopup="dialog"
      :aria-invalid="props.invalid"
      @click="alternarCalendario"
    >
      <span class="icono-fecha"><CalendarDays :size="16" /></span>
      <span>{{ fechaPresentada }}</span>
      <span class="acento-fecha" aria-hidden="true"></span>
    </button>

    <Transition name="calendario">
      <section
        v-if="abierto"
        class="calendario-emergente"
        role="dialog"
        aria-label="Elegir fecha"
      >
        <header class="cabecera-calendario">
          <button type="button" aria-label="Mes anterior" @click="cambiarMes(-1)">
            <ChevronLeft :size="18" />
          </button>
          <strong>{{ tituloMes }}</strong>
          <button type="button" aria-label="Mes siguiente" @click="cambiarMes(1)">
            <ChevronRight :size="18" />
          </button>
        </header>

        <div class="dias-semana" aria-hidden="true">
          <span v-for="nombre in ['L', 'M', 'X', 'J', 'V', 'S', 'D']" :key="nombre">
            {{ nombre }}
          </span>
        </div>

        <div class="cuadricula-dias">
          <button
            v-for="dia in dias"
            :key="dia.clave"
            type="button"
            :class="{
              otroMes: !dia.perteneceAlMes,
              hoy: dia.esHoy,
              seleccionado: dia.seleccionado,
            }"
            :aria-label="dia.clave"
            :aria-current="dia.esHoy ? 'date' : undefined"
            @click="seleccionarFecha(dia.clave)"
          >
            {{ dia.numero }}
          </button>
        </div>

        <footer class="pie-calendario">
          <span><i></i> Día actual</span>
          <button type="button" @click="seleccionarHoy">Ir a hoy</button>
        </footer>
      </section>
    </Transition>
  </div>
</template>

<style scoped src="./SelectorFecha.css"></style>
