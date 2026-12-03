import { useEffect, useMemo, useState } from 'react'
import Crud from '../components/Crud'
import { api, dinero } from '../api'

export default function Productos({ notificar }) {
  const [marcas, setMarcas] = useState([])
  const [categorias, setCategorias] = useState([])
  const [buscar, setBuscar] = useState('')
  const [texto, setTexto] = useState('')
  const [categoriaId, setCategoriaId] = useState('')

  useEffect(() => {
    Promise.all([api.marcas.listar(), api.categorias.listar()])
      .then(([m, c]) => { setMarcas(m); setCategorias(c) })
      .catch((e) => notificar('error', e.message))
  }, [notificar])

  // Espera a que la persona deje de escribir antes de consultar al API.
  useEffect(() => {
    const t = setTimeout(() => setBuscar(texto), 350)
    return () => clearTimeout(t)
  }, [texto])

  const filtros = useMemo(
    () => (categoriaId ? { categoriaId } : { buscar }),
    [buscar, categoriaId]
  )

  return (
    <Crud
      titulo="Productos"
      descripcion="Inventario con precio y existencia de cada articulo."
      nombreSingular="Producto"
      servicio={api.productos}
      filtros={filtros}
      notificar={notificar}
      vacio="No hay productos que coincidan."
      renderFiltros={() => (
        <>
          <input
            className="buscador"
            type="search"
            placeholder="Buscar por producto o marca..."
            value={texto}
            disabled={!!categoriaId}
            onChange={(e) => setTexto(e.target.value)}
          />
          <select value={categoriaId} onChange={(e) => setCategoriaId(e.target.value)}>
            <option value="">Todas las categorias</option>
            {categorias.map((c) => <option key={c.id} value={c.id}>{c.nombre}</option>)}
          </select>
        </>
      )}
      columnas={[
        { titulo: 'Producto', campo: 'nombre' },
        { titulo: 'Marca', campo: 'marcaNombre' },
        { titulo: 'Categoria', campo: 'categoriaNombre' },
        { titulo: 'Precio', clase: 'num', render: (p) => dinero(p.precio) },
        {
          titulo: 'Stock', clase: 'num',
          render: (p) => <span className={`pastilla ${p.stock === 0 ? 'agotado' : p.stock <= 5 ? 'bajo' : 'ok'}`}>{p.stock}</span>,
        },
      ]}
      campos={[
        { nombre: 'nombre', etiqueta: 'Nombre', requerido: true },
        { nombre: 'marcaId', etiqueta: 'Marca', tipo: 'select', opciones: marcas, requerido: true },
        { nombre: 'categoriaId', etiqueta: 'Categoria', tipo: 'select', opciones: categorias, requerido: true },
        { nombre: 'precio', etiqueta: 'Precio (RD$)', tipo: 'number', min: 0.01, step: 0.01, requerido: true },
        { nombre: 'stock', etiqueta: 'Stock', tipo: 'number', min: 0, step: 1, requerido: true, porDefecto: 0 },
      ]}
    />
  )
}
