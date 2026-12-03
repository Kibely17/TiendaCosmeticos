import Crud from '../components/Crud'
import { api } from '../api'

export default function Marcas({ notificar }) {
  return (
    <Crud
      titulo="Marcas"
      descripcion="Marcas de los productos que vende la tienda."
      nombreSingular="Marca"
      servicio={api.marcas}
      notificar={notificar}
      vacio="Todavia no hay marcas registradas."
      columnas={[
        { titulo: 'Nombre', campo: 'nombre' },
        { titulo: 'Pais de origen', campo: 'pais' },
      ]}
      campos={[
        { nombre: 'nombre', etiqueta: 'Nombre', requerido: true },
        { nombre: 'pais', etiqueta: 'Pais de origen', ayuda: 'Ej.: Francia' },
      ]}
    />
  )
}
