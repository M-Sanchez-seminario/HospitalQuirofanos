<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { Check, ChevronDown } from 'lucide-vue-next'

interface Opcion {
  value: string
  label: string
  tone?: string
}

const props = defineProps<{
  modelValue: string
  options: Opcion[]
  etiquetaAccesible: string
}>()

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()

const raiz = ref<HTMLElement | null>(null)
const abierto = ref(false)
const opcionActual = computed(() =>
  props.options.find((opcion) => opcion.value === props.modelValue)
  ?? props.options[0],
)

function seleccionar(value: string) {
  emit('update:modelValue', value)
  abierto.value = false
}

function cerrarFuera(event: MouseEvent) {
  if (!raiz.value?.contains(event.target as Node)) abierto.value = false
}

function cerrarEscape(event: KeyboardEvent) {
  if (event.key === 'Escape') abierto.value = false
}

onMounted(() => {
  document.addEventListener('click', cerrarFuera)
  document.addEventListener('keydown', cerrarEscape)
})

onBeforeUnmount(() => {
  document.removeEventListener('click', cerrarFuera)
  document.removeEventListener('keydown', cerrarEscape)
})
</script>

<template>
  <div ref="raiz" class="selector-opciones" :class="{ abierto }">
    <button
      class="activador"
      type="button"
      :aria-label="etiquetaAccesible"
      :aria-expanded="abierto"
      aria-haspopup="listbox"
      @click="abierto = !abierto"
    >
      <span class="opcion-resumen">
        <i :class="opcionActual?.tone || 'neutro'"></i>
        <span>{{ opcionActual?.label }}</span>
      </span>
      <ChevronDown class="flecha" :size="17" />
    </button>

    <Transition name="lista">
      <div
        v-if="abierto"
        class="lista-opciones"
        role="listbox"
        :aria-label="etiquetaAccesible"
      >
        <button
          v-for="opcion in options"
          :key="opcion.value"
          type="button"
          role="option"
          :aria-selected="opcion.value === modelValue"
          :class="{ seleccionada: opcion.value === modelValue }"
          @click="seleccionar(opcion.value)"
        >
          <span class="opcion-resumen">
            <i :class="opcion.tone || 'neutro'"></i>
            <span>{{ opcion.label }}</span>
          </span>
          <Check v-if="opcion.value === modelValue" :size="15" />
        </button>
      </div>
    </Transition>
  </div>
</template>

<style scoped src="./SelectorOpciones.css"></style>
