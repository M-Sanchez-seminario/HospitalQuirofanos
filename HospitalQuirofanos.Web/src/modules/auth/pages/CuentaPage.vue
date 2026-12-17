<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import { auth } from '../auth'
import { httpClient } from '../../../shared/services/httpClient'
import GestionUsuarios from '../components/GestionUsuarios.vue'
import SelectorTema from '../../../shared/components/SelectorTema.vue'
const actual = ref(''), nueva = ref(''), confirmar = ref(''), error = ref(''), mensaje = ref(''), guardando = ref(false)
async function cambiar() {
  error.value = ''; mensaje.value = ''
  if (nueva.value !== confirmar.value) { error.value = 'Las contraseñas nuevas no coinciden.'; return }
  guardando.value = true
  try { await httpClient.post('/auth/password', { actual: actual.value, nueva: nueva.value }); actual.value = ''; nueva.value = ''; confirmar.value = ''; mensaje.value = 'Contraseña actualizada. Se cerraron las otras sesiones de tu cuenta.' }
  catch(e) { error.value = e instanceof Error ? e.message : 'No se pudo actualizar.' }
  finally { guardando.value = false }
}
</script>
<template>
  <div class="registro-shell cuenta-shell">
    <main class="cuenta-main">
      <header class="cuenta-cabecera">
        <div>
          <span class="registro-eyebrow">Configuración y accesos</span>
          <h1>Mi cuenta y contraseña</h1>
          <p>{{ auth.usuario.value?.nombre }} · {{ auth.usuario.value?.cuenta }} · {{ auth.usuario.value?.rol === 'Administrador' ? 'Administrador' : 'Registrador' }}</p>
        </div>
        <div class="acciones-cuenta-cabecera">
          <SelectorTema />
          <RouterLink class="volver-cuenta" :to="auth.destino()">← Volver a mi espacio</RouterLink>
        </div>
      </header>

      <div class="cuenta-grid" :class="{ 'solo-cuenta': auth.usuario.value?.rol !== 'Administrador' }">
        <form class="registro-tarjeta cuenta-form" @submit.prevent="cambiar">
          <span class="registro-eyebrow">Seguridad personal</span>
          <h2>Cambiar contraseña</h2>
          <p class="ayuda-cuenta">Usa al menos 12 caracteres.</p>
          <label>Contraseña actual<input v-model="actual" type="password" autocomplete="current-password" required maxlength="200" /></label>
          <label>Nueva contraseña<input v-model="nueva" type="password" autocomplete="new-password" required minlength="12" maxlength="200" /></label>
          <label>Confirmar nueva contraseña<input v-model="confirmar" type="password" autocomplete="new-password" required minlength="12" maxlength="200" /></label>
          <p v-if="error" class="cuenta-error" role="alert">{{ error }}</p>
          <p v-if="mensaje" class="cuenta-ok" role="status">{{ mensaje }}</p>
          <button class="registro-boton" :disabled="guardando">{{ guardando ? 'Guardando…' : 'Actualizar contraseña' }}</button>
        </form>
        <GestionUsuarios v-if="auth.usuario.value?.rol === 'Administrador'" />
      </div>
    </main>
  </div>
</template>
<style scoped src="../registro.css"></style>
<style scoped src="../cuenta.css"></style>
