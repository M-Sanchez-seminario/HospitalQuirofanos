<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, onMounted, ref, useId, watch } from 'vue'
import { ChevronDown, Check } from 'lucide-vue-next'
import { buscarContenedores, contenedoresInstrumental } from '../data/contenedoresInstrumental'

const props = withDefaults(defineProps<{
  modelValue: string | null | undefined
  sugerencias?: string[]
  etiqueta?: string
  placeholder?: string
  ayuda?: string
  maxlength?: number
  invalido?: boolean
}>(), {
  etiqueta: 'Contenedor de instrumental',
  placeholder: 'Buscar contenedor por nombre o número…',
  ayuda: 'Busca y selecciona del catálogo. También puedes conservar un nombre registrado anteriormente.',
  maxlength: 200,
})
const emit = defineEmits<{ 'update:modelValue': [valor: string | null] }>()
const id = useId()
const raiz = ref<HTMLElement | null>(null)
const entrada = ref<HTMLInputElement | null>(null)
const abierto = ref(false)
const consulta = ref('')
const activo = ref(-1)
const desplegarArriba = ref(false)
const altoLista = ref(220)
const catalogo = computed(() => props.sugerencias?.map((nombre, numero) => ({ nombre, numero })) ?? contenedoresInstrumental)
const opciones = computed(() => {
  if (!props.sugerencias) return buscarContenedores(consulta.value)
  const normalizar = (valor: string) => valor.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()
  const palabras = normalizar(consulta.value).trim().split(/\s+/)
  return catalogo.value.filter(x => palabras.every(p => normalizar(x.nombre).includes(p)))
})
const idLista = `${id}-contenedores`
function escribir(evento: Event) {
  const texto = (evento.target as HTMLInputElement).value
  emit('update:modelValue', texto || null)
  consulta.value = texto
  abierto.value = true
}
function abrir() { consulta.value = ''; activo.value = -1; abierto.value = true }
function alternarCatalogo() {
  if (abierto.value) abierto.value = false
  else abrir()
  entrada.value?.focus()
}
function seleccionar(nombre: string) {
  emit('update:modelValue', nombre)
  abierto.value = false
  entrada.value?.focus()
}
async function teclado(evento: KeyboardEvent) {
  if (evento.key === 'Escape' && abierto.value) {
    evento.preventDefault(); evento.stopPropagation(); abierto.value = false; return
  }
  if (evento.key === 'Enter' && abierto.value) {
    evento.preventDefault()
    const opcion = opciones.value[activo.value]
    if (opcion) seleccionar(opcion.nombre)
    else abierto.value = false
    return
  }
  if (!['ArrowDown', 'ArrowUp'].includes(evento.key)) return
  evento.preventDefault()
  if (!abierto.value) abrir()
  activo.value = Math.max(0, Math.min(opciones.value.length - 1, activo.value + (evento.key === 'ArrowDown' ? 1 : -1)))
  await nextTick()
  raiz.value?.querySelector('[data-activo="true"]')?.scrollIntoView({ block: 'nearest' })
}
function cerrarFuera(evento: PointerEvent) {
  if (!raiz.value?.contains(evento.target as Node)) abierto.value = false
}
function salir(evento: FocusEvent) {
  if (!raiz.value?.contains(evento.relatedTarget as Node | null)) abierto.value = false
}

function ajustarCatalogo() {
  if (!abierto.value || !entrada.value) return
  const entradaRect = entrada.value.getBoundingClientRect()
  const modalRect = raiz.value?.closest('.modal')?.getBoundingClientRect()
  const limiteSuperior = Math.max(8, modalRect?.top ?? 0)
  const limiteInferior = Math.min(window.innerHeight - 8, modalRect?.bottom ?? window.innerHeight)
  const abajo = limiteInferior - entradaRect.bottom - 8
  const arriba = entradaRect.top - limiteSuperior - 8
  desplegarArriba.value = abajo < 200 && arriba > abajo
  altoLista.value = Math.max(44, Math.min(220, (desplegarArriba.value ? arriba : abajo) - 38))
}

watch(abierto, async (visible) => {
  if (visible) {
    await nextTick()
    ajustarCatalogo()
  }
})
watch(consulta, () => { activo.value = -1 }, { flush: 'sync' })
onMounted(() => {
  document.addEventListener('pointerdown', cerrarFuera)
  document.addEventListener('scroll', ajustarCatalogo, true)
  window.addEventListener('resize', ajustarCatalogo)
})
onBeforeUnmount(() => {
  document.removeEventListener('pointerdown', cerrarFuera)
  document.removeEventListener('scroll', ajustarCatalogo, true)
  window.removeEventListener('resize', ajustarCatalogo)
})
</script>

<template>
  <div ref="raiz" class="selector-contenedor" :class="{ abierto }" @focusout="salir">
    <div class="entrada-contenedor">
      <input ref="entrada" :value="modelValue ?? ''" type="text" role="combobox"
        :aria-label="etiqueta" aria-autocomplete="list" :aria-expanded="abierto" :aria-controls="idLista" :aria-invalid="invalido"
        :aria-activedescendant="abierto && activo >= 0 ? `${idLista}-${activo}` : undefined"
        :aria-describedby="`${id}-ayuda`" :maxlength="maxlength" autocomplete="off"
        :placeholder="placeholder" @input="escribir" @click="!abierto && abrir()" @keydown="teclado" />
      <button type="button" class="abrir-contenedores" :aria-label="`Ver opciones: ${etiqueta}`" :aria-expanded="abierto" :aria-controls="idLista" @click="alternarCatalogo"><ChevronDown :size="18" /></button>
      <div v-if="abierto" class="catalogo-contenedores" :class="{ 'hacia-arriba': desplegarArriba }" :style="{ '--alto-lista': `${altoLista}px` }">
        <p class="cantidad-contenedores">{{ opciones.length }} de {{ catalogo.length }} {{ sugerencias ? 'nombres frecuentes' : 'contenedores' }}</p>
        <div :id="idLista" role="listbox" :aria-label="etiqueta" class="lista-contenedores">
          <button v-for="(opcion, indice) in opciones" :id="`${idLista}-${indice}`" :key="opcion.numero" type="button" role="option" tabindex="-1"
            :aria-selected="modelValue === opcion.nombre" :data-activo="activo === indice" @pointerdown.prevent @click="seleccionar(opcion.nombre)">
            <span>{{ opcion.nombre }}</span><Check v-if="modelValue === opcion.nombre" :size="16" />
          </button>
        </div>
        <p v-if="!opciones.length" class="sin-contenedores">Sin coincidencias. Puedes conservar el texto escrito.</p>
      </div>
    </div>
    <small :id="`${id}-ayuda`">{{ ayuda }}</small>
  </div>
</template>

<style scoped>
.selector-contenedor { position: relative; min-width: 0; }
.selector-contenedor.abierto { z-index: 20; }
.entrada-contenedor { position: relative; }
.entrada-contenedor input { width: 100%; min-height: 42px; padding: 9px 44px 9px 11px; border: 1px solid var(--color-border); border-radius: 9px; background: var(--color-surface); color: var(--color-text); font: inherit; font-size: 13px; }
.entrada-contenedor input:focus { outline: 2px solid var(--color-text-brand); outline-offset: 1px; }
.abrir-contenedores { position: absolute; inset: 2px 2px 2px auto; display: grid; place-items: center; width: 38px; padding: 0; border: 0; border-radius: 7px; background: var(--color-surface); color: var(--color-text-brand); cursor: pointer; }
.abrir-contenedores:hover { background: var(--color-brand-50); }
.catalogo-contenedores { position: absolute; z-index: 20; top: calc(100% + 6px); right: 0; left: 0; border: 1px solid var(--color-border-strong); border-radius: 10px; overflow: hidden; background: var(--color-surface); box-shadow: var(--shadow-elevated); }
.catalogo-contenedores.hacia-arriba { top: auto; bottom: calc(100% + 6px); }
.cantidad-contenedores, .sin-contenedores { margin: 0; padding: 9px 12px; color: var(--color-text-muted); font-size: 11px; }
.cantidad-contenedores { border-bottom: 1px solid var(--color-border); }
.lista-contenedores { max-height: var(--alto-lista, 220px); overflow-y: auto; overscroll-behavior: contain; }
.lista-contenedores button { display: flex; align-items: center; justify-content: space-between; gap: 10px; width: 100%; padding: 11px 12px; border: 0; background: transparent; color: var(--color-text); font: inherit; font-size: 13px; text-align: left; cursor: pointer; }
.lista-contenedores button:hover, .lista-contenedores button[data-activo='true'], .lista-contenedores button[aria-selected='true'] { background: var(--color-brand-50); color: var(--color-text-brand); }
.lista-contenedores svg { flex-shrink: 0; }
small { display: block; margin-top: 6px; color: var(--color-text-muted); font-size: 10px; line-height: 1.5; }
@media (max-width: 760px) { .entrada-contenedor input { min-height: 48px; font-size: 16px; }.lista-contenedores button { min-height: 44px; font-size: 14px; } }
</style>
