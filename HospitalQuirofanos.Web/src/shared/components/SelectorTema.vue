<script setup lang="ts">
import { Moon, Sun } from 'lucide-vue-next'
import { useTema } from '../composables/useTema'
defineProps<{ menu?: boolean }>()
const { oscuro, alternar } = useTema()
</script>

<template>
    <button type="button" class="selector-tema" :class="{ 'tema-menu': menu }"
        :aria-pressed="oscuro" aria-label="Modo oscuro"
        :title="oscuro ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro'" @click="alternar">
        <span class="tema-icono"><Sun v-if="oscuro" :size="19" /><Moon v-else :size="19" /></span>
        <span v-if="!menu" class="tema-texto">{{ oscuro ? 'Modo claro' : 'Modo oscuro' }}</span>
    </button>
</template>

<style scoped>
.selector-tema { display: inline-flex; align-items: center; justify-content: center; gap: 8px; min-height: 40px; padding: 8px 12px; border: 1px solid var(--color-border-strong); border-radius: 10px; background: var(--color-surface); color: var(--color-text); font: inherit; font-size: 12px; cursor: pointer; white-space: nowrap; }
.selector-tema:hover { background: var(--color-brand-50); }
.selector-tema:focus-visible { outline: 2px solid var(--color-gold); outline-offset: 2px; }
.tema-icono { display: grid; place-items: center; flex-shrink: 0; }
.tema-menu { justify-content: center; justify-self: start; gap: 0; width: 44px; height: 40px; min-height: 40px; padding: 0; border-color: rgb(255 255 255 / 12%); background: rgb(255 255 255 / 5%); color: var(--color-on-brand); }
.tema-menu:hover { background: rgb(255 255 255 / 12%); }
.tema-menu .tema-icono { width: 100%; height: 100%; }
</style>
