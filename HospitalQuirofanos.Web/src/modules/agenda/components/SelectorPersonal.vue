<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { httpClient } from '../../../shared/services/httpClient'
import SelectorContenedor from './SelectorContenedor.vue'
const props = defineProps<{
  modelValue: string | null | undefined
  campo: 'cirujano' | 'anestesiologo' | 'instrumentista' | 'circulante'
  etiqueta: string
  invalido?: boolean
}>()
defineEmits<{ 'update:modelValue': [valor: string | null] }>()
const nombres = ref<string[]>([])
const error = ref('')
let cargando = false
async function cargar() {
  if (cargando) return
  cargando = true
  try {
    const datos = await httpClient.get<{ nombre: string }[]>(`/personal-sugerido?campo=${props.campo}`)
    nombres.value = datos.map(x => x.nombre)
    error.value = ''
  } catch { error.value = 'No se pudieron cargar las sugerencias. Puedes escribir el nombre y guardar normalmente.' }
  finally { cargando = false }
}
onMounted(cargar)
</script>
<template>
  <div @focusin="cargar">
    <SelectorContenedor :model-value="modelValue" :sugerencias="nombres" :etiqueta="etiqueta" :invalido="invalido"
      :maxlength="campo === 'cirujano' || campo === 'anestesiologo' ? 240 : 200"
      :placeholder="`Escribe o busca ${etiqueta.toLowerCase()}…`"
      ayuda="Los nombres usados al menos 5 veces aparecen como sugerencias. Puedes escribir uno nuevo."
      @update:model-value="$emit('update:modelValue', $event)" />
    <small v-if="error" class="error-sugerencias" role="status">{{ error }}</small>
  </div>
</template>
<style scoped>.error-sugerencias { display: block; margin-top: 6px; color: var(--color-text-muted); font-size: 11px; }</style>
