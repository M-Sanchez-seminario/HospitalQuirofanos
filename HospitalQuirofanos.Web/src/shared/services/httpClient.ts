import { apiConfig } from '../config/apiConfig'

interface OpcionesPeticion
    extends Omit<RequestInit, 'body'> {
    datos?: unknown
}

export class ApiError extends Error {
    readonly status: number
    readonly datos: unknown

    constructor(
        mensaje: string,
        status: number,
        datos?: unknown,
    ) {
        super(mensaje)

        this.name = 'ApiError'
        this.status = status
        this.datos = datos
    }
}

function construirDireccion(
    ruta: string,
) {
    const rutaNormalizada =
        ruta.startsWith('/')
            ? ruta
            : `/${ruta}`

    return `${apiConfig.baseUrl}${rutaNormalizada}`
}

async function leerRespuesta(
    respuesta: Response,
) {
    if (respuesta.status === 204) {
        return undefined
    }

    const tipoContenido =
        respuesta.headers.get(
            'content-type',
        ) ?? ''

    if (
        tipoContenido.includes(
            'application/json',
        )
    ) {
        return respuesta.json()
    }

    return respuesta.text()
}

async function peticion<T>(
    ruta: string,
    opciones: OpcionesPeticion = {},
): Promise<T> {
    const controlador =
        new AbortController()

    const temporizador = window.setTimeout(
        () => controlador.abort(),
        apiConfig.timeoutMs,
    )

    const encabezados = new Headers(
        opciones.headers,
    )

    encabezados.set('X-Hospital-Request', '1')

    let cuerpo: BodyInit | undefined

    if (opciones.datos instanceof FormData) {
        cuerpo = opciones.datos
    } else if (
        opciones.datos !== undefined
    ) {
        encabezados.set(
            'Content-Type',
            'application/json',
        )

        cuerpo = JSON.stringify(
            opciones.datos,
        )
    }

    encabezados.set(
        'Accept',
        'application/json',
    )

    try {
        const respuesta = await fetch(
            construirDireccion(ruta),
            {
                ...opciones,
                headers: encabezados,
                body: cuerpo,
                signal: opciones.signal
                    ? AbortSignal.any([controlador.signal, opciones.signal])
                    : controlador.signal,

                credentials: 'include',
            },
        )

        const datos = await leerRespuesta(
            respuesta,
        )

        if (respuesta.status === 401 && !ruta.startsWith('/auth/')) {
            window.dispatchEvent(new Event('sesion-expirada'))
        }
        if (!respuesta.ok) {
            let mensaje =
                `La solicitud falló con estado ` +
                `${respuesta.status}.`

            if (
                datos &&
                typeof datos === 'object' &&
                'mensaje' in datos &&
                typeof datos.mensaje === 'string'
            ) {
                mensaje = datos.mensaje
            }

            throw new ApiError(
                mensaje,
                respuesta.status,
                datos,
            )
        }

        return datos as T
    } catch (error) {
        if (
            error instanceof DOMException &&
            error.name === 'AbortError'
        ) {
            if (opciones.signal?.aborted) throw error
            throw new ApiError(
                'La API tardó demasiado en responder.',
                408,
            )
        }

        if (error instanceof ApiError) {
            throw error
        }

        throw new ApiError(
            'No se pudo establecer conexión con la API.',
            0,
            error,
        )
    } finally {
        window.clearTimeout(temporizador)
    }
}

export const httpClient = {
    get<T>(ruta: string, opciones: Pick<RequestInit, 'signal'> = {}) {
        return peticion<T>(ruta, {
            ...opciones,
            method: 'GET',
        })
    },

    post<T>(
        ruta: string,
        datos?: unknown,
    ) {
        return peticion<T>(ruta, {
            method: 'POST',
            datos,
        })
    },

    put<T>(
        ruta: string,
        datos?: unknown,
    ) {
        return peticion<T>(ruta, {
            method: 'PUT',
            datos,
        })
    },

    patch<T>(
        ruta: string,
        datos?: unknown,
    ) {
        return peticion<T>(ruta, {
            method: 'PATCH',
            datos,
        })
    },

    delete<T>(ruta: string) {
        return peticion<T>(ruta, {
            method: 'DELETE',
        })
    },
}
