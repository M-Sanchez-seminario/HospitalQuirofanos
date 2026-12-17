<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowRight, Eye, EyeOff, ShieldCheck, LockKeyhole, MapPin, UserRound } from 'lucide-vue-next'
import { auth } from '../auth'
const router = useRouter()
const cuenta = ref(''), password = ref(''), error = ref('')
const visible = ref(false), recordarme = ref(false), cargando = ref(false)
const fotos = [
  { src: '/institucion/fachada-bracamonte.jpg', alt: 'Fachada y patio del Hospital Daniel Bracamonte en Potosí', titulo: 'El lugar que nos une', detalle: 'Hospital Daniel Bracamonte', posicion: 'center 52%', fuente: 'https://elpotosi.net/local/20190212_potosi-recibe-a-266-postulantes-para-la-residencia-medica-2019.html' },
  { src: '/institucion/ingreso-bracamonte.jpg', alt: 'Ingreso principal del Hospital Daniel Bracamonte', titulo: 'Nuestras puertas', detalle: 'Una institución al servicio de Potosí', posicion: 'center 48%', fuente: 'https://elpotosi.net/local/20240624_bracamonte-califica-como-cuarto-hospital-centinela.html' },
  { src: '/institucion/identidad-bracamonte.jpg', alt: 'Letrero institucional Hospital Daniel Bracamonte', titulo: 'Nuestra identidad', detalle: 'Tu Hospital Amigo', posicion: 'center 65%', fuente: 'https://elpotosi.net/local/20230320_unidad-de-hemodialisis-del-hospital-bracamonte-esta-al-100-de-capacidad.html' },
]
const fotoActiva = ref(0)
const fotoActual = computed(() => fotos[fotoActiva.value]!)
const pestanaVisible = ref(true)
const movimientoReducido = ref(false)
const reproduciendo = computed(() => pestanaVisible.value && !movimientoReducido.value)
let temporizador: ReturnType<typeof setInterval> | undefined
let preferenciaMovimiento: MediaQueryList | undefined
function actualizarMovimiento() { movimientoReducido.value = preferenciaMovimiento?.matches ?? false }
function actualizarVisibilidad() { pestanaVisible.value = !document.hidden }
function seleccionarFoto(indice: number) { fotoActiva.value = indice }
onMounted(() => {
  preferenciaMovimiento = window.matchMedia('(prefers-reduced-motion: reduce)')
  actualizarMovimiento(); actualizarVisibilidad()
  preferenciaMovimiento.addEventListener('change', actualizarMovimiento)
  document.addEventListener('visibilitychange', actualizarVisibilidad)
  temporizador = setInterval(() => {
    if (reproduciendo.value) fotoActiva.value = (fotoActiva.value + 1) % fotos.length
  }, 7000)
})
onUnmounted(() => {
  clearInterval(temporizador)
  preferenciaMovimiento?.removeEventListener('change', actualizarMovimiento)
  document.removeEventListener('visibilitychange', actualizarVisibilidad)
})
async function entrar() {
  if (cargando.value) return
  error.value = ''; cargando.value = true
  try { await auth.entrar(cuenta.value.trim(), password.value, recordarme.value); password.value = ''; await router.replace(auth.destino()) }
  catch (e) { error.value = e instanceof Error ? e.message : 'No se pudo iniciar sesión.' }
  finally { cargando.value = false }
}
</script>
<template>
  <main class="acceso">
    <div class="fondo-institucion" aria-hidden="true">
      <img v-for="(foto, indice) in fotos" :key="foto.src" :src="foto.src" alt="" :class="{ 'foto-visible': indice === fotoActiva }" :style="{ objectPosition: foto.posicion }" decoding="async" />
    </div>
    <section class="identidad-acceso" aria-label="Nuestro hospital">
      <header class="cabecera-identidad">
        <a class="marca-acceso" href="/login" aria-label="Hospital Daniel Bracamonte, inicio">
          <span class="logo-marco"><img src="/hospital-daniel-bracamonte-hb.png" alt="" width="60" height="60" /></span>
          <span class="nombre-hospital">Hospital Daniel<strong>Bracamonte</strong></span>
        </a>
        <span class="ubicacion-acceso"><MapPin :size="14" /> Potosí, Bolivia</span>
      </header>

      <div class="mensaje-identidad">
        <span class="etiqueta-acceso"><span class="linea-etiqueta"></span> NUESTRO HOSPITAL, NUESTRO EQUIPO</span>
        <h1>Cuidamos personas.<br /><em>Trabajamos juntos.</em></h1>
        <p>Cada cirugía empieza con un equipo que se organiza.<br class="salto-escritorio" /> Este es nuestro espacio para hacerlo posible.</p>
      </div>

      <div class="controles-galeria" aria-label="Controles del fondo fotográfico">
        <div class="selector-fotos"><button v-for="(foto, indice) in fotos" :key="foto.src" type="button" :class="{ seleccionada: indice === fotoActiva }" :aria-label="`Mostrar foto: ${foto.titulo}`" :aria-pressed="indice === fotoActiva" @click="seleccionarFoto(indice)"><span></span></button></div>
        <span class="texto-galeria">NUESTRO HOSPITAL</span>
      </div>
      <footer class="pie-identidad"><span class="lema-hospital">Tu Hospital Amigo<span class="linea-lema" aria-hidden="true"></span></span><a :href="fotoActual.fuente" target="_blank" rel="noopener noreferrer">Fotografías: El Potosí</a></footer>
    </section>

    <section class="panel-acceso" aria-labelledby="titulo-acceso">
      <div class="detalle-panel" aria-hidden="true"><span></span><span></span><span></span></div>
      <div class="formulario-acceso">
        <div class="encabezado-formulario">

          <span class="sello-acceso"><ShieldCheck :size="15" :stroke-width="1.8" /> GESTIÓN QUIRÚRGICA</span>
          <h2 id="titulo-acceso">Qué bueno tenerte aquí.</h2>
          <p>Ingresa a tu espacio de trabajo con las<br class="salto-escritorio" /> credenciales asignadas por administración.</p>
        </div>
        <form @submit.prevent="entrar" :aria-busy="cargando">
          <label for="cuenta">Usuario</label>
          <div class="entrada-credencial"><UserRound class="icono-entrada" :size="19" :stroke-width="1.6" aria-hidden="true" /><input id="cuenta" v-model="cuenta" autocomplete="username" autocapitalize="none" spellcheck="false" required maxlength="100" placeholder="Tu usuario institucional" /></div>
          <label for="password">Contraseña</label>
          <div class="entrada-credencial entrada-password"><LockKeyhole class="icono-entrada" :size="19" :stroke-width="1.6" aria-hidden="true" /><input id="password" v-model="password" :type="visible ? 'text' : 'password'" autocomplete="current-password" required maxlength="200" placeholder="Ingresa tu contraseña" /><button type="button" :aria-label="visible ? 'Ocultar contraseña' : 'Mostrar contraseña'" :aria-pressed="visible" @click="visible = !visible"><component :is="visible ? EyeOff : Eye" :size="19" :stroke-width="1.6" /></button></div>
          <label class="recordar"><input v-model="recordarme" type="checkbox" /> Recordarme en este dispositivo</label>
          <p v-if="error" class="error-acceso" role="alert">{{ error }}</p>
          <button class="boton-acceso" :disabled="cargando"><span>{{ cargando ? 'Verificando…' : 'Iniciar sesión' }}</span><ArrowRight :size="19" :stroke-width="1.8" /></button>
        </form>

        <div class="ayuda-acceso">¿Necesitas ayuda? <span>Contacta a administración.</span></div>
      </div>
      <footer class="pie-acceso"><LockKeyhole :size="12" /> Acceso seguro · Personal del hospital</footer>
    </section>
  </main>
</template>
<style scoped src="../auth.css"></style>
