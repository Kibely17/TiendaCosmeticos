import { useCallback, useEffect, useState } from 'react'
import { Cabecera, Modal, Vacio } from './Comunes'

// Pantalla generica de mantenimiento: tabla + formulario en ventana.
// Marcas, Categorias, Clientes y Productos la reutilizan con su propia configuracion.
export default function Crud({
  titulo, descripcion, servicio, columnas, campos, vacio, notificar,
  filtros, renderFiltros, nombreSingular,
}) {
  const [filas, setFilas] = useState([])
  const [cargando, setCargando] = useState(true)
  const [editando, setEditando] = useState(null) // null = cerrado, {} = nuevo, {id..} = editar
  const [form, setForm] = useState({})
  const [guardando, setGuardando] = useState(false)

  const cargar = useCallback(async () => {
    setCargando(true)
    try {
      setFilas(await servicio.listar(filtros))
    } catch (e) {
      notificar('error', e.message)
    } finally {
      setCargando(false)
    }
  }, [servicio, filtros, notificar])

  useEffect(() => { cargar() }, [cargar])

  const abrir = (fila) => {
    const inicial = {}
    campos.forEach((c) => { inicial[c.nombre] = fila?.[c.nombre] ?? c.porDefecto ?? '' })
    setForm(inicial)
    setEditando(fila ?? {})
  }

  const guardar = async (e) => {
    e.preventDefault()
    setGuardando(true)
    const datos = {}
    campos.forEach((c) => {
      const v = form[c.nombre]
      datos[c.nombre] = c.tipo === 'number' || c.tipo === 'select' ? Number(v) : v === '' ? null : v
    })
    try {
      if (editando.id) {
        await servicio.actualizar(editando.id, datos)
        notificar('ok', `${nombreSingular} actualizado(a) correctamente.`)
      } else {
        await servicio.crear(datos)
        notificar('ok', `${nombreSingular} registrado(a) correctamente.`)
      }
      setEditando(null)
      cargar()
    } catch (err) {
      notificar('error', err.message)
    } finally {
      setGuardando(false)
    }
  }

  const eliminar = async (fila) => {
    if (!window.confirm(`¿Eliminar "${fila.nombre ?? fila.id}"? Esta accion no se puede deshacer.`)) return
    try {
      await servicio.eliminar(fila.id)
      notificar('ok', `${nombreSingular} eliminado(a).`)
      cargar()
    } catch (err) {
      notificar('error', err.message)
    }
  }

  return (
    <section>
      <Cabecera titulo={titulo} descripcion={descripcion}>
        <button className="btn btn-primario" onClick={() => abrir(null)}>+ Nuevo</button>
      </Cabecera>

      {renderFiltros && <div className="filtros">{renderFiltros()}</div>}

      <div className="tarjeta tabla-contenedor">
        {cargando ? (
          <Vacio texto="Cargando..." />
        ) : filas.length === 0 ? (
          <Vacio texto={vacio} />
        ) : (
          <table>
            <thead>
              <tr>
                {columnas.map((c) => <th key={c.titulo} className={c.clase}>{c.titulo}</th>)}
                <th className="acciones">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {filas.map((fila) => (
                <tr key={fila.id}>
                  {columnas.map((c) => (
                    <td key={c.titulo} className={c.clase} data-titulo={c.titulo}>
                      {c.render ? c.render(fila) : fila[c.campo] ?? '—'}
                    </td>
                  ))}
                  <td className="acciones">
                    <button className="btn btn-suave" onClick={() => abrir(fila)}>Editar</button>
                    <button className="btn btn-peligro" onClick={() => eliminar(fila)}>Eliminar</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {editando && (
        <Modal titulo={editando.id ? `Editar ${nombreSingular.toLowerCase()}` : `Nuevo(a) ${nombreSingular.toLowerCase()}`} onCerrar={() => setEditando(null)}>
          <form onSubmit={guardar} className="formulario">
            {campos.map((c) => (
              <label className="campo" key={c.nombre}>
                <span>{c.etiqueta}{c.requerido && ' *'}</span>
                {c.tipo === 'select' ? (
                  <select
                    value={form[c.nombre]}
                    required={c.requerido}
                    onChange={(e) => setForm({ ...form, [c.nombre]: e.target.value })}
                  >
                    <option value="">Seleccione...</option>
                    {c.opciones.map((o) => <option key={o.id} value={o.id}>{o.nombre}</option>)}
                  </select>
                ) : (
                  <input
                    type={c.tipo ?? 'text'}
                    value={form[c.nombre]}
                    required={c.requerido}
                    min={c.min}
                    step={c.step}
                    placeholder={c.ayuda}
                    onChange={(e) => setForm({ ...form, [c.nombre]: e.target.value })}
                  />
                )}
              </label>
            ))}
            <div className="formulario-botones">
              <button type="button" className="btn btn-suave" onClick={() => setEditando(null)}>Cancelar</button>
              <button type="submit" className="btn btn-primario" disabled={guardando}>
                {guardando ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </form>
        </Modal>
      )}
    </section>
  )
}
