<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { httpClient } from '../../../shared/services/httpClient'
import type { UsuarioSesion } from '../auth'

interface CuentaUsuario extends UsuarioSesion { activo: boolean }
const usuarios = ref<CuentaUsuario[]>([])
const cargando = ref(false)
const creando = ref(false)
const errorLista = ref('')
const error = ref('')
const mensaje = ref('')
const confirmar = ref('')
const formulario = reactive({ nombre: '', cuenta: '', rol: 'Registro' as UsuarioSesion['rol'], password: '' })

async function cargarUsuarios() {
    cargando.value = true
    errorLista.value = ''
    try { usuarios.value = await httpClient.get<CuentaUsuario[]>('/usuarios') }
    catch (e) { errorLista.value = e instanceof Error ? e.message : 'No se pudieron cargar las cuentas.' }
    finally { cargando.value = false }
}

async function crearUsuario() {
    if (creando.value) return
    error.value = ''; mensaje.value = ''
    if (!formulario.nombre.trim()) { error.value = 'Ingresa el nombre de la persona.'; return }
    if (!formulario.password.trim()) { error.value = 'La contraseña no puede contener solo espacios.'; return }
    if (formulario.password !== confirmar.value) { error.value = 'Las contraseñas no coinciden.'; return }
    creando.value = true
    try {
        const creado = await httpClient.post<CuentaUsuario>('/usuarios', {
            ...formulario, nombre: formulario.nombre.trim(), cuenta: formulario.cuenta.trim(),
        })
        mensaje.value = `Usuario ${creado.cuenta} creado correctamente como ${creado.rol === 'Administrador' ? 'administrador' : 'registrador'}. Ya puede iniciar sesión.`
        formulario.nombre = ''; formulario.cuenta = ''; formulario.rol = 'Registro'; formulario.password = ''; confirmar.value = ''
        await cargarUsuarios()
    } catch (e) { error.value = e instanceof Error ? e.message : 'No se pudo crear el usuario.' }
    finally { creando.value = false }
}

onMounted(cargarUsuarios)
</script>

<template>
    <section class="gestion-usuarios" aria-labelledby="titulo-usuarios">
        <form class="registro-tarjeta cuenta-form" @submit.prevent="crearUsuario">
            <span class="registro-eyebrow">Administración de accesos</span>
            <h2 id="titulo-usuarios">Crear usuario</h2>
            <p class="ayuda-cuenta">Credenciales personales y permisos para el equipo del hospital.</p>
            <fieldset :disabled="creando">
                <label>Nombre completo
                    <input v-model="formulario.nombre" autocomplete="off" required maxlength="160" />
                </label>
                <label>Nombre de usuario
                    <input v-model.trim="formulario.cuenta" autocomplete="off" autocapitalize="none" :spellcheck="false" required minlength="3" maxlength="100" pattern="[a-zA-Z0-9._@\-]+" aria-describedby="ayuda-usuario" />
                    <small id="ayuda-usuario">Mín. 3 caracteres: letras, números o . _ @ -</small>
                </label>
                <label>Tipo de acceso
                    <select v-model="formulario.rol" aria-describedby="ayuda-rol">
                        <option value="Registro">Registrador</option>
                        <option value="Administrador">Administrador</option>
                    </select>
                </label>
                <p id="ayuda-rol" class="descripcion-rol">
                    {{ formulario.rol === 'Administrador'
                        ? 'Acceso completo al sistema y a la gestión de usuarios.'
                        : 'Solo programa cirugías y cambia su propia contraseña.' }}
                </p>
                <label>Contraseña inicial
                    <input v-model="formulario.password" type="password" autocomplete="new-password" required minlength="12" maxlength="200" aria-describedby="ayuda-password" />
                    <small id="ayuda-password">Mínimo 12 caracteres.</small>
                </label>
                <label>Confirmar contraseña
                    <input v-model="confirmar" type="password" autocomplete="new-password" required minlength="12" maxlength="200" />
                </label>
            </fieldset>
            <p v-if="error" class="cuenta-error" role="alert">{{ error }}</p>
            <p v-if="mensaje" class="cuenta-ok" role="status">{{ mensaje }}</p>
            <button class="registro-boton" :disabled="creando">{{ creando ? 'Creando usuario…' : 'Crear usuario' }}</button>
        </form>

        <section class="registro-tarjeta cuentas-existentes" aria-labelledby="titulo-cuentas" :aria-busy="cargando">
            <div class="cabecera-lista"><h2 id="titulo-cuentas">Usuarios del sistema</h2><span v-if="!cargando && !errorLista" class="total-usuarios">{{ usuarios.length }}</span></div>
            <p v-if="cargando" role="status">Cargando usuarios…</p>
            <div v-else-if="errorLista">
                <p class="cuenta-error" role="alert">{{ errorLista }}</p>
                <button type="button" class="registro-boton" @click="cargarUsuarios">Reintentar</button>
            </div>
            <ul v-else-if="usuarios.length" class="lista-usuarios">
                <li v-for="usuario in usuarios" :key="usuario.id">
                    <div class="identidad-usuario"><strong>{{ usuario.nombre }}</strong><span>{{ usuario.cuenta }}</span></div>
                    <div class="acceso-usuario">
                        <span class="etiqueta-rol" :class="{ administrador: usuario.rol === 'Administrador' }">{{ usuario.rol === 'Administrador' ? 'Administrador' : 'Registrador' }}</span>
                        <small v-if="!usuario.activo">Inactivo</small>
                    </div>
                </li>
            </ul>
            <p v-else>No hay usuarios registrados.</p>
        </section>
    </section>
</template>

<style scoped src="../registro.css"></style>
<style scoped>
.gestion-usuarios { display: grid; grid-template-columns: minmax(0, 1.2fr) minmax(0, 1fr); gap: 18px; align-items: start; min-width: 0; }
h2 { margin-top: 0; font-size: 21px; }
.registro-eyebrow + h2 { margin-top: 12px; }
p, small { color: var(--color-text-muted); line-height: 1.6; }
fieldset { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 12px; min-width: 0; margin: 0; padding: 0; border: 0; }
.cuenta-form fieldset label { min-width: 0; margin-top: 0; }
small { display: block; margin-top: 6px; font-size: 11px; }
select {
    display: block; width: 100%; min-height: 50px; margin-top: 8px; padding: 12px;
    border: 1px solid var(--color-border); border-radius: 10px;
    color: var(--color-text-strong); background: var(--color-surface); font: inherit;
}
.descripcion-rol { align-self: end; margin: 0; padding: 10px 12px; border-radius: 8px; background: var(--color-brand-50); font-size: 12px; }
.cabecera-lista { display: flex; align-items: center; justify-content: space-between; gap: 10px; margin-bottom: 10px; }
.cabecera-lista h2 { margin: 0; font-size: 18px; }
.total-usuarios { padding: 4px 9px; border-radius: 8px; background: var(--color-brand-50); color: var(--color-text-brand); font-size: 12px; font-weight: 700; }
.lista-usuarios { padding: 0; margin: 0; list-style: none; }
.lista-usuarios li { display: flex; justify-content: space-between; align-items: center; gap: 10px; padding: 12px 0; border-bottom: 1px solid var(--color-border); }
.lista-usuarios li:last-child { border-bottom: 0; padding-bottom: 0; }
.identidad-usuario { min-width: 0; overflow-wrap: anywhere; }
.identidad-usuario strong, .identidad-usuario span { display: block; }
.identidad-usuario strong { font-size: 13px; }
.identidad-usuario span { margin-top: 4px; color: var(--color-text-muted); font-size: 13px; }
.acceso-usuario { text-align: right; flex-shrink: 0; }
.etiqueta-rol { display: inline-block; padding: 4px 7px; border-radius: 6px; font-size: 11px; background: var(--color-brand-50); color: var(--color-text-brand); }
.etiqueta-rol.administrador { background: var(--color-gold-soft); color: var(--color-gold-dark); }
.cuenta-error { color: var(--color-danger); }
.cuenta-ok { color: var(--color-text-brand); }
@media (min-width: 1101px) { .lista-usuarios { max-height: max(240px, calc(100dvh - 270px)); overflow-y: auto; scrollbar-width: thin; padding-right: 4px; } }
@media (max-width: 1100px) { .gestion-usuarios { grid-template-columns: minmax(0, 1fr); } }
@media (max-width: 420px) { fieldset { grid-template-columns: minmax(0, 1fr); }.lista-usuarios li { align-items: flex-start; flex-direction: column; gap: 8px; }.acceso-usuario { text-align: left; } }
</style>
<style scoped src="../cuenta.css"></style>
