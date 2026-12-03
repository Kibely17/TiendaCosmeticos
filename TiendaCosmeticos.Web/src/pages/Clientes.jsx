import Crud from '../components/Crud'
import { api } from '../api'

export default function Clientes({ notificar }) {
  return (
    <Crud
      titulo="Clientes"
      descripcion="Clientes registrados para facturar las ventas."
      nombreSingular="Cliente"
      servicio={api.clientes}
      notificar={notificar}
      vacio="Todavia no hay clientes registrados."
      columnas={[
        { titulo: 'Nombre', render: (c) => `${c.nombre} ${c.apellido}` },
        { titulo: 'Cedula', campo: 'cedula' },
        { titulo: 'Telefono', campo: 'telefono' },
        { titulo: 'Correo', campo: 'correo' },
      ]}
      campos={[
        { nombre: 'nombre', etiqueta: 'Nombre', requerido: true },
        { nombre: 'apellido', etiqueta: 'Apellido', requerido: true },
        { nombre: 'cedula', etiqueta: 'Cedula', requerido: true, ayuda: '000-0000000-0' },
        { nombre: 'telefono', etiqueta: 'Telefono', ayuda: '809-000-0000' },
        { nombre: 'correo', etiqueta: 'Correo', tipo: 'email' },
      ]}
    />
  )
}
