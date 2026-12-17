function limpiarDireccion(
    direccion: string,
) {
    return direccion.replace(/\/+$/, '')
}

const direccionConfigurada =
    import.meta.env.VITE_API_BASE_URL

if (!direccionConfigurada) {
    throw new Error(
        'No se configuró VITE_API_BASE_URL.',
    )
}

const tiempoConfigurado = Number(
    import.meta.env.VITE_API_TIMEOUT_MS ??
    15000,
)

export const apiConfig = {
    baseUrl: limpiarDireccion(
        direccionConfigurada,
    ),

    timeoutMs:
        Number.isFinite(tiempoConfigurado) &&
            tiempoConfigurado > 0
            ? tiempoConfigurado
            : 15000,
}