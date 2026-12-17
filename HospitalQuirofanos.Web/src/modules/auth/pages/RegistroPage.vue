<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { LogOut, Plus, CheckCircle2, ShieldCheck } from 'lucide-vue-next'
import { auth } from '../auth'
import SelectorTema from '../../../shared/components/SelectorTema.vue'
import { httpClient } from '../../../shared/services/httpClient'
import FormularioCirugiaModal from '../../agenda/components/FormularioCirugiaModal.vue'
import { quirofanosService } from '../../agenda/services/quirofanosService'
import type { GuardarCirugiaAgenda, QuirofanoAgenda } from '../../agenda/types/agenda'
const router = useRouter()
const quirofanos = ref<QuirofanoAgenda[]>([]), error = ref(''), mensaje = ref(''), cargando = ref(true), guardando = ref(false), version = ref(0)
const fecha = ref(new Date().toLocaleDateString('sv-SE'))
async function cargar() {
  cargando.value = true; error.value = ''
  try { quirofanos.value = await quirofanosService.listar() }
  catch (e) { error.value = e instanceof Error ? e.message : 'No se pudo cargar las salas.' }
  finally { cargando.value = false }
}
async function guardar(datos: GuardarCirugiaAgenda) {
  if (guardando.value) return
  guardando.value = true; error.value = ''
  try {
    await httpClient.post('/cirugias', { ...datos, estado: 'Programada' })
    mensaje.value = `Cirugía registrada para el ${datos.fecha} a las ${datos.horaInicio}.`
  } catch (e) { error.value = e instanceof Error ? e.message : 'No se pudo guardar.' }
  finally { guardando.value = false }
}
function nuevo() { mensaje.value = ''; error.value = ''; version.value++ }
async function salir() { try { await auth.salir(); await router.replace('/login') } catch (e) { error.value = e instanceof Error ? e.message : 'No se pudo cerrar sesión.' } }
onMounted(cargar)
</script>
<template>
  <div class="registro-shell">
    <header class="registro-header"><div class="registro-marca"><img src="/hospital-daniel-bracamonte-hb.png" alt="Hospital Daniel Bracamonte" /><div><strong>Bracamonte</strong><small>REGISTRO QUIRÚRGICO</small></div></div><div class="acciones-registro"><SelectorTema /><button class="boton-icono" @click="salir" aria-label="Cerrar sesión"><LogOut :size="20" /></button></div></header>
    <main class="registro-main">
      <div class="registro-bienvenida"><span class="registro-eyebrow"><ShieldCheck :size="16" /> ESPACIO DE REGISTRO</span><h1>Cada cuidado comienza<br />con un buen registro.</h1><p>Hola, {{ auth.usuario.value?.nombre }}. Ingresa los datos del paciente y su programación quirúrgica.</p><RouterLink to="/cuenta">Mi cuenta y contraseña</RouterLink><RouterLink v-if="auth.usuario.value?.rol === 'Administrador'" to="/estadisticas">Volver al panel</RouterLink></div>
      <div v-if="cargando" class="registro-tarjeta" role="status">Preparando formulario…</div>
      <div v-else-if="mensaje" class="registro-tarjeta registro-exito" role="status"><CheckCircle2 :size="48" /><h2>Registro completado</h2><p>{{ mensaje }}</p><p>La programación ya está disponible para administración.</p><button class="registro-boton" @click="nuevo"><Plus :size="19" /> Registrar otra cirugía</button></div>
      <div v-else-if="!quirofanos.length" class="registro-tarjeta"><p role="alert">{{ error || 'No hay salas disponibles.' }}</p><button class="registro-boton" @click="cargar">Volver a intentar</button></div>
      <FormularioCirugiaModal v-else :key="version" integrado solo-registro :visible="true" :fecha="fecha" :quirofanos="quirofanos" :cirugia="null" :mensaje-error="error" :guardando="guardando" @guardar="guardar" @cerrar="nuevo" />
      <footer class="registro-footer">Hospital Daniel Bracamonte · Tu Hospital Amigo</footer>
    </main>
  </div>
</template>
<style scoped src="../registro.css"></style>
