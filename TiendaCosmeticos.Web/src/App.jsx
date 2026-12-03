import { useCallback, useEffect, useState } from 'react'
import { Aviso } from './components/Comunes'
import Inicio from './pages/Inicio'
import Productos from './pages/Productos'
import Ventas from './pages/Ventas'
import Clientes from './pages/Clientes'
import Marcas from './pages/Marcas'
import Categorias from './pages/Categorias'

const SECCIONES = [
  { id: 'inicio', titulo: 'Resumen', icono: '◎', Pantalla: Inicio },
  { id: 'ventas', titulo: 'Ventas', icono: '＄', Pantalla: Ventas },
  { id: 'productos', titulo: 'Productos', icono: '▤', Pantalla: Productos },
  { id: 'clientes', titulo: 'Clientes', icono: '☺', Pantalla: Clientes },
  { id: 'marcas', titulo: 'Marcas', icono: '★', Pantalla: Marcas },
  { id: 'categorias', titulo: 'Categorias', icono: '❖', Pantalla: Categorias },
]

// La seccion activa vive en la URL (#ventas, #productos...) para poder recargar sin perderla.
const seccionDeLaUrl = () => {
  const id = window.location.hash.replace('#', '')
  return SECCIONES.some((s) => s.id === id) ? id : 'inicio'
}

export default function App() {
  const [actual, setActual] = useState(seccionDeLaUrl)
  const [aviso, setAviso] = useState(null)

  useEffect(() => {
    const alCambiar = () => setActual(seccionDeLaUrl())
    window.addEventListener('hashchange', alCambiar)
    return () => window.removeEventListener('hashchange', alCambiar)
  }, [])

  const irA = useCallback((id) => { window.location.hash = id }, [])
  const notificar = useCallback((tipo, texto) => setAviso({ tipo, texto, clave: Date.now() }), [])
  const cerrarAviso = useCallback(() => setAviso(null), [])

  const { Pantalla } = SECCIONES.find((s) => s.id === actual)

  return (
    <div className="app">
      <aside className="menu">
        <div className="marca">
          <img src="/logo.svg" alt="" />
          <div>
            <strong>BellaStock</strong>
            <span>Tienda de Cosmeticos</span>
          </div>
        </div>
        <nav>
          {SECCIONES.map((s) => (
            <a key={s.id} href={`#${s.id}`} className={s.id === actual ? 'activo' : ''}>
              <span className="icono" aria-hidden="true">{s.icono}</span>
              {s.titulo}
            </a>
          ))}
        </nav>
        <p className="menu-pie">Programacion II · ITLA</p>
      </aside>

      <main className="contenido">
        <Pantalla key={actual} notificar={notificar} irA={irA} />
      </main>

      <Aviso key={aviso?.clave} aviso={aviso} onCerrar={cerrarAviso} />
    </div>
  )
}
