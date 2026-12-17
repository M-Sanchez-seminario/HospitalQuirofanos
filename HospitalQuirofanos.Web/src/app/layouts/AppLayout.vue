<script setup lang="ts">
    import { auth } from '../../modules/auth/auth'
    import SelectorTema from '../../shared/components/SelectorTema.vue'
    import { useRouter } from 'vue-router'
    import { computed, ref, watch } from 'vue'
    import type { Component } from 'vue'
    import {
        RouterLink,
        RouterView,
        useRoute,
    } from 'vue-router'
    import {
        CalendarDays,
        KeyRound,
        LogOut,
        FileBarChart,
        LayoutDashboard,
        Monitor,
    } from 'lucide-vue-next'

    interface OpcionMenu {
        nombre: string
        icono: Component
        ruta: string
    }

    const opciones: OpcionMenu[] = [
        {
            nombre: 'Estadísticas',
            icono: LayoutDashboard,
            ruta: '/estadisticas',
        },
        {
            nombre: 'Programaciones',
            icono: CalendarDays,
            ruta: '/programaciones',
        },
        {
            nombre: 'Pizarra quirúrgica',
            icono: Monitor,
            ruta: '/pizarra',
        },
        {
            nombre: 'Reportes',
            icono: FileBarChart,
            ruta: '/reportes',
        },
    ]
    const router = useRouter()
    const errorSesion = ref('')
    async function cerrarSesion() {
        try { await auth.salir(); await router.replace('/login') }
        catch (e) { errorSesion.value = e instanceof Error ? e.message : 'No se pudo cerrar sesión.' }
    }
    const rutaActual = useRoute()
    const indiceActivo = computed(() =>
        opciones.findIndex(opcion => opcion.ruta === rutaActual.path),
    )
    const nombreSeccion = computed(() =>
        opciones[indiceActivo.value]?.nombre ?? 'Hospital Daniel Bracamonte',
    )
    const direccionPagina = ref(1)
    const alturaTransicion = ref<number | null>(null)

    watch(() => rutaActual.path, (destino, origen) => {
        const anterior = opciones.findIndex(opcion => opcion.ruta === origen)
        const siguiente = opciones.findIndex(opcion => opcion.ruta === destino)
        direccionPagina.value = siguiente < anterior ? -1 : 1
    })

    function prepararSalida(elemento: Element) {
        alturaTransicion.value = elemento.getBoundingClientRect().height
        if (elemento instanceof HTMLElement) elemento.inert = true
    }

    function finalizarTransicion() {
        alturaTransicion.value = null
    }
</script>

<template>
    <div class="estructura">
        <aside class="menu-lateral">
            <div class="marca">
                <div class="marca-icono">
                    <img src="/hospital-daniel-bracamonte-hb.png"
                         alt="Hospital Daniel Bracamonte"
                         class="logo-hospital"
                         draggable="false" />
                </div>

                <div class="marca-texto">
                    <strong>Hospital Daniel</strong>
                    <span>Bracamonte</span>
                </div>
            </div>

            <div class="separador"></div>

            <nav class="navegacion" aria-label="Secciones del sistema">
                <span
                    v-if="indiceActivo >= 0"
                    class="indicador-seccion"
                    :style="{ transform: `translateY(${indiceActivo * 50}px)` }"
                    aria-hidden="true"
                ></span>
                <RouterLink v-for="opcion in opciones"
                            :key="opcion.nombre"
                            :to="opcion.ruta"
                            :aria-label="opcion.nombre"
                            class="opcion-menu">
                    <span class="contenedor-icono">
                        <component :is="opcion.icono"
                                   :size="20"
                                   :stroke-width="1.8" />
                    </span>

                    <span class="nombre-opcion">
                        {{ opcion.nombre }}
                    </span>
                </RouterLink>
            </nav>

            <div class="pie-menu">
                <nav class="acciones-cuenta" aria-label="Acciones de mi cuenta">
                    <SelectorTema menu />
                    <RouterLink to="/cuenta" class="accion-cuenta" aria-label="Mi cuenta y contraseña" title="Mi cuenta y contraseña">
                        <span class="icono-accion"><KeyRound :size="20" :stroke-width="1.8" /></span>
                        <span class="texto-accion">Mi cuenta y contraseña</span>
                    </RouterLink>
                    <button class="accion-cuenta salir-sesion" type="button" aria-label="Cerrar sesión" title="Cerrar sesión" @click="cerrarSesion">
                        <span class="icono-accion"><LogOut :size="20" :stroke-width="1.8" /></span>
                        <span class="texto-accion">Cerrar sesión</span>
                    </button>
                </nav>
                <p v-if="errorSesion" class="error-sesion" role="alert">{{ errorSesion }}</p>
                <div class="usuario">
                    <div class="avatar">{{ auth.usuario.value?.nombre.slice(0, 2).toUpperCase() }}</div>

                    <div class="datos-usuario">
                        <strong>
                            {{ auth.usuario.value?.nombre }}
                        </strong>

                        <span>
                            ADMINISTRADOR
                        </span>
                    </div>
                </div>
            </div>
        </aside>

        <section
            class="contenido-principal"
            :style="{
                '--direccion-pagina': direccionPagina,
                minHeight: alturaTransicion === null ? undefined : `${alturaTransicion}px`,
            }"
        >
            <div :key="rutaActual.path" class="destello-navegacion" aria-hidden="true"></div>
            <span class="anuncio-seccion" role="status">{{ nombreSeccion }}</span>
            <RouterView v-slot="{ Component, route }">
                <Transition
                    name="pagina"
                    mode="out-in"
                    @before-leave="prepararSalida"
                    @after-enter="finalizarTransicion"
                    @enter-cancelled="finalizarTransicion"
                >
                    <div :key="route.path" class="pagina-seccion">
                        <component :is="Component" />
                    </div>
                </Transition>
            </RouterView>
        </section>
    </div>
</template>

<style scoped src="./AppLayout.css"></style>
