<script setup lang="ts">
    import { computed, onMounted, onBeforeUnmount, ref } from 'vue'
    import { RouterView, useRoute } from 'vue-router'
    import FooterInstitucional from './shared/components/FooterInstitucional.vue'

    const route = useRoute()
    const tieneMenuLateral = computed(() => route.matched.some(record => record.path === '/'))
    const esPizarra = computed(() => route.name === 'pizarra')
    const contenedorFooter = ref<HTMLElement | null>(null)
    const alturaFooter = ref(44)
    let observadorFooter: ResizeObserver | undefined

    onMounted(() => {
        observadorFooter = new ResizeObserver(([entrada]) => {
            if (entrada) alturaFooter.value = entrada.contentRect.height
        })
        if (contenedorFooter.value) observadorFooter.observe(contenedorFooter.value)
    })
    onBeforeUnmount(() => observadorFooter?.disconnect())
</script>

<template>
    <div class="aplicacion" :class="{ 'inicio-institucional': route.path === '/login' }" :style="{ '--altura-footer': esPizarra ? '0px' : `${alturaFooter}px` }">
        <RouterView />
        <div v-show="!esPizarra" ref="contenedorFooter" class="contenedor-footer">
            <FooterInstitucional :con-menu-lateral="tieneMenuLateral" :integrado="route.path === '/login'" />
        </div>
    </div>
</template>

<style>
.aplicacion {
    --altura-contenido: calc(100dvh - var(--altura-footer, 44px));
    min-height: 100dvh;
}

.aplicacion .estructura,
.aplicacion .contenido-principal,
.aplicacion .pagina-estadisticas,
.aplicacion .pagina-reportes,
.aplicacion .planificador,
.aplicacion .registro-shell,
.aplicacion .acceso {
    min-height: var(--altura-contenido);
}

.aplicacion .pagina-pizarra:not(:fullscreen) {
    height: var(--altura-contenido);
    min-height: var(--altura-contenido);
}

.aplicacion.inicio-institucional { position: relative; }
.inicio-institucional .contenedor-footer {
    position: absolute;
    inset: auto 0 0;
    z-index: 1;
}
.aplicacion.inicio-institucional .acceso {
    min-height: 100dvh;
    padding-bottom: var(--altura-footer);
}

@media (min-width: 761px) {
    .aplicacion .acceso { height: var(--altura-contenido); min-height: 560px; }
    .aplicacion.inicio-institucional .acceso {
        height: 100dvh;
        min-height: calc(560px + var(--altura-footer));
    }
    .aplicacion .planificador.vista-dia-activa {
        height: var(--altura-contenido);
        min-height: 0;
    }
}
</style>
