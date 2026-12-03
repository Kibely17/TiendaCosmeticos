// Unico punto de contacto con el backend. Las pantallas no usan fetch directo.
const BASE = import.meta.env.VITE_API_URL ?? 'http://localhost:5239/api'

async function pedir(ruta, opciones = {}) {
  let respuesta
  try {
    respuesta = await fetch(`${BASE}${ruta}`, {
      headers: { 'Content-Type': 'application/json' },
      ...opciones,
    })
  } catch {
    throw new Error('No se pudo conectar con el API. Verifique que TiendaCosmeticos.API este corriendo.')
  }

  if (respuesta.status === 204) return null

  const texto = await respuesta.text()
  let datos = texto
  try { datos = texto ? JSON.parse(texto) : null } catch { /* el API respondio texto plano */ }

  if (!respuesta.ok) {
    const mensaje = typeof datos === 'string' ? datos : datos?.title ?? 'Ocurrio un error.'
    throw new Error(mensaje)
  }
  return datos
}

// Crea las cinco operaciones del CRUD para un recurso del API.
function recurso(nombre) {
  return {
    listar: (filtros = {}) => {
      const query = new URLSearchParams(
        Object.entries(filtros).filter(([, v]) => v !== '' && v !== undefined && v !== null)
      ).toString()
      return pedir(`/${nombre}${query ? `?${query}` : ''}`)
    },
    obtener: (id) => pedir(`/${nombre}/${id}`),
    crear: (datos) => pedir(`/${nombre}`, { method: 'POST', body: JSON.stringify(datos) }),
    actualizar: (id, datos) => pedir(`/${nombre}/${id}`, { method: 'PUT', body: JSON.stringify(datos) }),
    eliminar: (id) => pedir(`/${nombre}/${id}`, { method: 'DELETE' }),
  }
}

export const api = {
  marcas: recurso('marcas'),
  categorias: recurso('categorias'),
  productos: recurso('productos'),
  clientes: recurso('clientes'),
  ventas: recurso('ventas'),
}

export const dinero = (valor) =>
  `RD$ ${Number(valor ?? 0).toLocaleString('es-DO', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`

export const fecha = (valor) =>
  new Date(valor).toLocaleString('es-DO', { dateStyle: 'medium', timeStyle: 'short' })
