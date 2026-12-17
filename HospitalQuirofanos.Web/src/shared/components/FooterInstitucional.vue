<script setup lang="ts">
defineProps<{ conMenuLateral?: boolean; integrado?: boolean }>()
</script>

<template>
    <footer class="footer-institucional" :class="{ 'con-menu-lateral': conMenuLateral, integrado }">
        <p>© 2026 Hospital de Tercer Nivel "Daniel Bracamonte".</p>
        <p class="unidad-institucional">Sistema de Gestión de Quirófanos · Unidad de Informática y Sistemas.</p>
    </footer>
</template>

<style scoped>
.footer-institucional {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px 24px;
    min-height: 44px;
    padding: 12px 24px;
    border-top: 1px solid rgb(255 255 255 / 8%);
    background: linear-gradient(90deg, var(--color-brand-dark), var(--color-brand-deepest));
    color: var(--color-on-brand);
    font-size: 11px;
    line-height: 1.6;
    overflow-wrap: anywhere;
}

.footer-institucional p { margin: 0; }
.footer-institucional .unidad-institucional {
    color: var(--color-brand-light);
    text-align: right;
    font-weight: 500;
}
.con-menu-lateral { margin-left: 76px; }
.footer-institucional.integrado {
    border-top: 0;
    background: linear-gradient(transparent, rgb(15 39 29 / 28%));
    color: #f2f6f3;
    text-shadow: 0 1px 3px rgb(0 0 0 / 35%);
}
.footer-institucional.integrado .unidad-institucional { color: inherit; }

@media (max-width: 700px) {
    .footer-institucional {
        flex-direction: column;
        align-items: flex-start;
        gap: 4px;
        padding: 12px 16px;
    }
    .footer-institucional .unidad-institucional { text-align: left; }
    .con-menu-lateral { margin-left: 64px; }
}

@media print {
    .con-menu-lateral { margin-left: 0; }
}
</style>
