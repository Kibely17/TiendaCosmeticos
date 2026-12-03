import Crud from '../components/Crud'
import { api } from '../api'

export default function Categorias({ notificar }) {
  return (
    <Crud
      titulo="Categorias"
      descripcion="Agrupan el inventario: maquillaje, cuidado de la piel, fragancias..."
      nombreSingular="Categoria"
      servicio={api.categorias}
      notificar={notificar}
      vacio="Todavia no hay categorias registradas."
      columnas={[
        { titulo: 'Nombre', campo: 'nombre' },
        { titulo: 'Detalle', campo: 'detalle' },
        { titulo: 'Productos', campo: 'cantidadProductos', clase: 'num' },
      ]}
      campos={[
        { nombre: 'nombre', etiqueta: 'Nombre', requerido: true },
        { nombre: 'detalle', etiqueta: 'Detalle', ayuda: 'Que tipo de productos incluye' },
      ]}
    />
  )
}
