import { useEffect, useState } from 'react'
import { api, dinero, fecha } from '../api'
import { Cabecera, Vacio } from '../components/Comunes'

export default function Inicio({ notificar, irA }) {
  const [datos, setDatos] = useState(null)

  useEffect(() => {
    Promise.all([api.productos.listar(), api.ventas.listar(), api.clientes.listar(), api.categorias.listar()])
      .then(([productos, ventas, clientes, categorias]) => setDatos({ productos, ventas, clientes, categorias }))
      .catch((e) => notificar('error', e.message))
  }, [notificar])

  if (!datos) return <Vacio texto="Cargando resumen..." />

  const { productos, ventas, clientes, categorias } = datos
  const hoy = new Date().toDateString()
  const ventasHoy = ventas.filter((v) => new Date(v.fecha).toDateString() === hoy)
  const bajoStock = productos.filter((p) => p.stock <= 5).sort((a, b) => a.stock - b.stock)
  const valorInventario = productos.reduce((s, p) => s + p.precio * p.stock, 0)

  const indicadores = [
    { titulo: 'Vendido hoy', valor: dinero(ventasHoy.reduce((s, v) => s + v.total, 0)), pie: `${ventasHoy.length} venta(s)` },
    { titulo: 'Productos', valor: productos.length, pie: `${categorias.length} categorias` },
    { titulo: 'Valor del inventario', valor: dinero(valorInventario), pie: 'a precio de venta' },
    { titulo: 'Clientes', valor: clientes.length, pie: 'registrados' },
  ]

  return (
    <section>
      <Cabecera titulo="Resumen" descripcion="Como va la tienda hoy." />

      <div className="indicadores">
        {indicadores.map((i) => (
          <div className="tarjeta indicador" key={i.titulo}>
            <span>{i.titulo}</span>
            <strong>{i.valor}</strong>
            <small>{i.pie}</small>
          </div>
        ))}
      </div>

      <div className="dos-columnas">
        <div className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Stock bajo</h2>
            <button className="btn-enlace" onClick={() => irA('productos')}>Ver inventario →</button>
          </div>
          {bajoStock.length === 0 ? <Vacio texto="Todo el inventario tiene existencia suficiente." /> : (
            <ul className="lista">
              {bajoStock.map((p) => (
                <li key={p.id}>
                  <span>{p.nombre}<small>{p.marcaNombre}</small></span>
                  <span className={`pastilla ${p.stock === 0 ? 'agotado' : 'bajo'}`}>
                    {p.stock === 0 ? 'Agotado' : `${p.stock} und.`}
                  </span>
                </li>
              ))}
            </ul>
          )}
        </div>

        <div className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Ultimas ventas</h2>
            <button className="btn-enlace" onClick={() => irA('ventas')}>Ver ventas →</button>
          </div>
          {ventas.length === 0 ? <Vacio texto="Aun no hay ventas." /> : (
            <ul className="lista">
              {ventas.slice(0, 5).map((v) => (
                <li key={v.id}>
                  <span>{v.productoNombre}<small>{v.clienteNombre} · {fecha(v.fecha)}</small></span>
                  <strong>{dinero(v.total)}</strong>
                </li>
              ))}
            </ul>
          )}
        </div>
      </div>
    </section>
  )
}
