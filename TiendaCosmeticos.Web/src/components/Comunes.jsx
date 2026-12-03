import { useEffect } from 'react'

export function Modal({ titulo, onCerrar, children }) {
  useEffect(() => {
    const tecla = (e) => e.key === 'Escape' && onCerrar()
    window.addEventListener('keydown', tecla)
    return () => window.removeEventListener('keydown', tecla)
  }, [onCerrar])

  return (
    <div className="modal-fondo" onMouseDown={onCerrar}>
      <div className="modal" role="dialog" aria-label={titulo} onMouseDown={(e) => e.stopPropagation()}>
        <div className="modal-cabecera">
          <h2>{titulo}</h2>
          <button className="btn-icono" onClick={onCerrar} aria-label="Cerrar">×</button>
        </div>
        {children}
      </div>
    </div>
  )
}

export function Aviso({ aviso, onCerrar }) {
  useEffect(() => {
    if (!aviso) return
    const t = setTimeout(onCerrar, 4000)
    return () => clearTimeout(t)
  }, [aviso, onCerrar])

  if (!aviso) return null
  return (
    <div className={`aviso aviso-${aviso.tipo}`} role="status">
      {aviso.texto}
    </div>
  )
}

export function Campo({ etiqueta, children }) {
  return (
    <label className="campo">
      <span>{etiqueta}</span>
      {children}
    </label>
  )
}

export function Cabecera({ titulo, descripcion, children }) {
  return (
    <header className="cabecera">
      <div>
        <h1>{titulo}</h1>
        {descripcion && <p>{descripcion}</p>}
      </div>
      <div className="cabecera-acciones">{children}</div>
    </header>
  )
}

export function Vacio({ texto }) {
  return <p className="vacio">{texto}</p>
}
