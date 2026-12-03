import { useCallback, useEffect, useMemo, useState } from 'react'
import { api, dinero, fecha } from '../api'
import { Cabecera, Campo, Modal, Vacio } from '../components/Comunes'

export default function Ventas({ notificar }) {
  const [ventas, setVentas] = useState([])
  const [clientes, setClientes] = useState([])
  const [productos, setProductos] = useState([])
  const [cargando, setCargando] = useState(true)
  const [nueva, setNueva] = useState(null)
  const [editando, setEditando] = useState(null)

  const cargar = useCallback(async () => {
    setCargando(true)
    try {
      const [v, c, p] = await Promise.all([api.ventas.listar(), api.clientes.listar(), api.productos.listar()])
      setVentas(v); setClientes(c); setProductos(p)
    } catch (e) {
      notificar('error', e.message)
    } finally {
      setCargando(false)
    }
  }, [notificar])

  useEffect(() => { cargar() }, [cargar])

  const productoElegido = useMemo(
    () => productos.find((p) => p.id === Number(nueva?.productoId)),
    [productos, nueva?.productoId]
  )
  const totalPrevio = productoElegido ? productoElegido.precio * Number(nueva?.cantidad || 0) : 0

  const registrar = async (e) => {
    e.preventDefault()
    try {
      await api.ventas.crear({
        clienteId: Number(nueva.clienteId),
        productoId: Number(nueva.productoId),
        cantidad: Number(nueva.cantidad),
      })
      notificar('ok', 'Venta registrada. El inventario se actualizo.')
      setNueva(null)
      cargar()
    } catch (err) {
      notificar('error', err.message)
    }
  }

  const cambiarCantidad = async (e) => {
    e.preventDefault()
    try {
      await api.ventas.actualizar(editando.id, { cantidad: Number(editando.cantidad) })
      notificar('ok', 'Venta actualizada.')
      setEditando(null)
      cargar()
    } catch (err) {
      notificar('error', err.message)
    }
  }

  const anular = async (v) => {
    if (!window.confirm(`¿Anular la venta #${v.id}? Las ${v.cantidad} unidad(es) vuelven al inventario.`)) return
    try {
      await api.ventas.eliminar(v.id)
      notificar('ok', 'Venta anulada. Las unidades volvieron al inventario.')
      cargar()
    } catch (err) {
      notificar('error', err.message)
    }
  }

  const totalVendido = ventas.reduce((s, v) => s + v.total, 0)

  return (
    <section>
      <Cabecera titulo="Ventas" descripcion="Cada venta descuenta del inventario; si se anula, las unidades regresan.">
        <button className="btn btn-primario" onClick={() => setNueva({ clienteId: '', productoId: '', cantidad: 1 })}>
          + Registrar venta
        </button>
      </Cabecera>

      <div className="tarjeta tabla-contenedor">
        {cargando ? <Vacio texto="Cargando..." /> : ventas.length === 0 ? (
          <Vacio texto="Todavia no se han registrado ventas." />
        ) : (
          <table>
            <thead>
              <tr>
                <th>#</th><th>Fecha</th><th>Cliente</th><th>Producto</th>
                <th className="num">Cant.</th><th className="num">Precio</th><th className="num">Total</th>
                <th className="acciones">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {ventas.map((v) => (
                <tr key={v.id}>
                  <td data-titulo="#">{v.id}</td>
                  <td data-titulo="Fecha">{fecha(v.fecha)}</td>
                  <td data-titulo="Cliente">{v.clienteNombre}</td>
                  <td data-titulo="Producto">{v.productoNombre}</td>
                  <td data-titulo="Cant." className="num">{v.cantidad}</td>
                  <td data-titulo="Precio" className="num">{dinero(v.precioUnitario)}</td>
                  <td data-titulo="Total" className="num fuerte">{dinero(v.total)}</td>
                  <td className="acciones">
                    <button className="btn btn-suave" onClick={() => setEditando({ id: v.id, cantidad: v.cantidad })}>Editar</button>
                    <button className="btn btn-peligro" onClick={() => anular(v)}>Anular</button>
                  </td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <td colSpan={6} className="num">Total vendido</td>
                <td className="num fuerte">{dinero(totalVendido)}</td>
                <td />
              </tr>
            </tfoot>
          </table>
        )}
      </div>

      {nueva && (
        <Modal titulo="Registrar venta" onCerrar={() => setNueva(null)}>
          <form onSubmit={registrar} className="formulario">
            <Campo etiqueta="Cliente *">
              <select required value={nueva.clienteId} onChange={(e) => setNueva({ ...nueva, clienteId: e.target.value })}>
                <option value="">Seleccione...</option>
                {clientes.map((c) => <option key={c.id} value={c.id}>{c.nombre} {c.apellido} — {c.cedula}</option>)}
              </select>
            </Campo>
            <Campo etiqueta="Producto *">
              <select required value={nueva.productoId} onChange={(e) => setNueva({ ...nueva, productoId: e.target.value })}>
                <option value="">Seleccione...</option>
                {productos.map((p) => (
                  <option key={p.id} value={p.id} disabled={p.stock === 0}>
                    {p.nombre} — {dinero(p.precio)} {p.stock === 0 ? '(agotado)' : `(${p.stock} disp.)`}
                  </option>
                ))}
              </select>
            </Campo>
            <Campo etiqueta="Cantidad *">
              <input type="number" min={1} step={1} required value={nueva.cantidad}
                onChange={(e) => setNueva({ ...nueva, cantidad: e.target.value })} />
            </Campo>
            <div className="resumen-venta">
              <span>Total a cobrar</span>
              <strong>{dinero(totalPrevio)}</strong>
            </div>
            <div className="formulario-botones">
              <button type="button" className="btn btn-suave" onClick={() => setNueva(null)}>Cancelar</button>
              <button type="submit" className="btn btn-primario">Registrar</button>
            </div>
          </form>
        </Modal>
      )}

      {editando && (
        <Modal titulo={`Editar venta #${editando.id}`} onCerrar={() => setEditando(null)}>
          <form onSubmit={cambiarCantidad} className="formulario">
            <Campo etiqueta="Cantidad *">
              <input type="number" min={1} step={1} required value={editando.cantidad}
                onChange={(e) => setEditando({ ...editando, cantidad: e.target.value })} />
            </Campo>
            <p className="nota">El inventario se ajusta con la diferencia.</p>
            <div className="formulario-botones">
              <button type="button" className="btn btn-suave" onClick={() => setEditando(null)}>Cancelar</button>
              <button type="submit" className="btn btn-primario">Guardar</button>
            </div>
          </form>
        </Modal>
      )}
    </section>
  )
}
