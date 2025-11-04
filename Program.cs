using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_Eventos_y_delegados_II
{

    //Ejercicio 1: Sistema de Gestión de Proceso de Producción

    //    public class ProduccionEventArgs : EventArgs
    //    {

    //        public string Nombre { get; set; }
    //        public TimeSpan Tiempo { get; set; }

    //        public ProduccionEventArgs(string nombre, TimeSpan tiempo)
    //        {
    //            Nombre = nombre;
    //            Tiempo = tiempo;
    //        }
    //    }

    //    public class ProcesoProduccion
    //    {
    //        public event EventHandler<ProduccionEventArgs> ProduccionCompletada;

    //        public void ProcesarProduccion(string nombre, TimeSpan tiempo)
    //        {
    //            Console.WriteLine(nombre + " " + tiempo);
    //            OnProduccionCompletada(new ProduccionEventArgs(nombre, tiempo));
    //        }

    //        protected virtual void OnProduccionCompletada(ProduccionEventArgs e)
    //        {
    //            ProduccionCompletada?.Invoke(this, e);
    //        }
    //    }

    //    public class ServicioNotificacion
    //    {
    //        public void EnviarNotificacion(object sender, ProduccionEventArgs e)
    //        {
    //            Console.WriteLine("Notificación enviada: " + e.Nombre + "-" + e.Tiempo);
    //        }

    //    }

    //    public class ServicioRegistroProduccion
    //    {
    //        public void RegistrarProceso(object sender, ProduccionEventArgs e)
    //        {
    //            Console.WriteLine("Proceso completado: " + e.Nombre + "-" + e.Tiempo);
    //        }
    //    }
    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            var procesoProduccion = new ProcesoProduccion();
    //            var servicioRegistroProduccion = new ServicioRegistroProduccion();
    //            var servicioNotificacion = new ServicioNotificacion();

    //            procesoProduccion.ProduccionCompletada += servicioNotificacion.EnviarNotificacion;
    //            procesoProduccion.ProduccionCompletada += servicioRegistroProduccion.RegistrarProceso;

    //            procesoProduccion.ProcesarProduccion("Mesa", TimeSpan.FromSeconds(5));
    //            procesoProduccion.ProcesarProduccion("Silla", TimeSpan.FromSeconds(3));
    //            Console.ReadLine();
    //        }
    //    }
    //}
    //Ejercicio 2: Sistema de Gestión de Eventos para una Plataforma de Videos en Streaming

    //    public class TransmisionEventArgs : EventArgs
    //    {

    //        public string Titulo { get; set; }
    //        public TimeSpan Duracion { get; set; }

    //        public TransmisionEventArgs(string titulo, TimeSpan duracion)
    //        {
    //            Titulo = titulo;
    //            Duracion = duracion;
    //        }
    //    }

    //    public class ControlTransmision
    //    {
    //        public event EventHandler<TransmisionEventArgs> TransmisionFinalizada;

    //        public void ProcesarTransmision(string titulo, TimeSpan duracion)
    //        {
    //            Console.WriteLine($"Fin de la transmisión: {titulo}");
    //            OnTransmisionFinalizada(new TransmisionEventArgs(titulo, duracion));
    //        }

    //        protected virtual void OnTransmisionFinalizada(TransmisionEventArgs e)
    //        {
    //            TransmisionFinalizada?.Invoke(this, e);
    //        }
    //    }

    //    public class ServicioNotificacionUsuario
    //    {
    //        public void EnviarNotificacion(object sender, TransmisionEventArgs e)
    //        {
    //            Console.WriteLine($"La transmisión '{e.Titulo}' ha finalizado. Duración: {e.Duracion}");
    //        }
    //    }

    //    public class ServicioRegistroEventos
    //    {
    //        public void RegistrarEvento(object sender, TransmisionEventArgs e)
    //        {
    //            Console.WriteLine($"Transmisión '{e.Titulo}' completada.Duración total: { e.Duracion}");
    //        }
    //    }
    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            var ControlTransmision = new ControlTransmision();
    //            var ServicioNotificacionUsuario = new ServicioNotificacionUsuario();
    //            var ServicioRegistroEventos = new ServicioRegistroEventos();

    //            ControlTransmision.TransmisionFinalizada += ServicioNotificacionUsuario.EnviarNotificacion;
    //            ControlTransmision.TransmisionFinalizada += ServicioRegistroEventos.RegistrarEvento;

    //            ControlTransmision.ProcesarTransmision("Concierto", TimeSpan.FromMinutes(89));
    //            ControlTransmision.ProcesarTransmision("Comida", TimeSpan.FromMinutes(95));
    //            Console.ReadLine();
    //        }
    //    }
    //}

    //Ejercicio 3: Sistema de Gestión de Pedidos y Confirmaciones en un Restaurante

    //    public class PedidoEventArgs : EventArgs
    //    {
    //        public string NombreCliente { get; set; }
    //        public string DetallesArticulo { get; set; }

    //        public PedidoEventArgs(string nombreCliente, string detallesArticulo)
    //        {
    //            NombreCliente = nombreCliente;
    //            DetallesArticulo = detallesArticulo;
    //        }
    //    }

    //    public class GestorPedidos
    //    {
    //        public event EventHandler<PedidoEventArgs> PedidoConfirmado;

    //        public void ConfirmarPedido(string nombreCliente, string detallesArticulo)
    //        {
    //            Console.WriteLine($"Pedido confirmado para el cliente: {nombreCliente}");
    //            OnPedidoConfirmado(new PedidoEventArgs(nombreCliente, detallesArticulo));
    //        }

    //        protected virtual void OnPedidoConfirmado(PedidoEventArgs e)
    //        {
    //            PedidoConfirmado?.Invoke(this, e);
    //        }
    //    }

    //    public class ServicioCocina
    //    {
    //        public void PrepararPedido(object sender, PedidoEventArgs e)
    //        {
    //            Console.WriteLine($"La cocina ha recibido el pedido de {e.NombreCliente}. Detalles: {e.DetallesArticulo}");
    //        }
    //    }

    //    public class ServicioNotificacionCliente
    //    {
    //        public void NotificarCliente(object sender, PedidoEventArgs e)
    //        {
    //            Console.WriteLine($"{e.NombreCliente}, su pedido ha sido confirmado: {e.DetallesArticulo}");
    //        }
    //    }

    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            var gestorPedidos = new GestorPedidos();
    //            var servicioCocina = new ServicioCocina();
    //            var servicioNotificacionCliente = new ServicioNotificacionCliente();

    //            gestorPedidos.PedidoConfirmado += servicioCocina.PrepararPedido;
    //            gestorPedidos.PedidoConfirmado += servicioNotificacionCliente.NotificarCliente;

    //            gestorPedidos.ConfirmarPedido("Laura", "Pizza");
    //            gestorPedidos.ConfirmarPedido("Carlos", "Hamburguesa");

    //            Console.ReadLine();
    //        }
    //    }
    //}

    //Ejercicio 4: Sistema de Monitoreo de Stock en un Almacén

    //    public class StockEventArgs : EventArgs
    //    {
    //        public string NombreProducto { get; set; }
    //        public int NivelActual { get; set; }

    //        public StockEventArgs(string nombreProducto, int nivelActual)
    //        {
    //            NombreProducto = nombreProducto;
    //            NivelActual = nivelActual;
    //        }
    //    }

    //    public class ControlStock
    //    {
    //        public event EventHandler<StockEventArgs> StockBajo;

    //        public void VerificarStock(string nombreProducto, int nivelActual, int nivelMinimo)
    //        {
    //            Console.WriteLine($"Stock del producto: {nombreProducto} ,nivel actual: {nivelActual}");

    //            if (nivelActual < nivelMinimo)
    //            {
    //                Console.WriteLine($"Nivel bajo para {nombreProducto}");
    //                OnStockBajo(new StockEventArgs(nombreProducto, nivelActual));
    //            }
    //            else
    //            {
    //                Console.WriteLine($"Stock suficiente para {nombreProducto}");
    //            }
    //        }

    //        protected virtual void OnStockBajo(StockEventArgs e)
    //        {
    //            StockBajo?.Invoke(this, e);
    //        }
    //    }

    //    public class ServicioPedidoReposicion
    //    {
    //        public void GenerarPedido(object sender, StockEventArgs e)
    //        {
    //            Console.WriteLine($"Pedido generado para '{e.NombreProducto}'. Nivel actual: {e.NivelActual}");
    //        }
    //    }

    //    public class ServicioAlertaStock
    //    {
    //        public void EnviarAlerta(object sender, StockEventArgs e)
    //        {
    //            Console.WriteLine($"Alerta: '{e.NombreProducto}' , tiene nivel {e.NivelActual}");
    //        }
    //    }

    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            var controlStock = new ControlStock();
    //            var servicioPedidoReposicion = new ServicioPedidoReposicion();
    //            var servicioAlertaStock = new ServicioAlertaStock();

    //            controlStock.StockBajo += servicioPedidoReposicion.GenerarPedido;
    //            controlStock.StockBajo += servicioAlertaStock.EnviarAlerta;

    //            controlStock.VerificarStock("Harina", 12, 10);
    //            controlStock.VerificarStock("Leche", 3, 5);

    //            Console.ReadLine();
    //        }
    //    }
    //}

    //Ejercicio 5: Sistema de Reserva de Habitaciones y Notificación

    //    public class ReservaEventArgs : EventArgs
    //    {
    //        public string NombreCliente { get; set; }
    //        public string TipoHabitacion { get; set; }
    //        public DateTime FechaInicio { get; set; }
    //        public DateTime FechaFin { get; set; }

    //        public ReservaEventArgs(string nombreCliente, string tipoHabitacion, DateTime fechaInicio, DateTime fechaFin)
    //        {
    //            NombreCliente = nombreCliente;
    //            TipoHabitacion = tipoHabitacion;
    //            FechaInicio = fechaInicio;
    //            FechaFin = fechaFin;
    //        }
    //    }

    //    public class GestorReservas
    //    {
    //        public event EventHandler<ReservaEventArgs> ReservaConfirmada;

    //        public void ConfirmarReserva(string nombreCliente, string tipoHabitacion, DateTime fechaInicio, DateTime fechaFin)
    //        {
    //            Console.WriteLine($"Procesando reserva para {nombreCliente}, {tipoHabitacion} del {fechaInicio} al {fechaFin}");

    //            OnReservaConfirmada(new ReservaEventArgs(nombreCliente, tipoHabitacion, fechaInicio, fechaFin));
    //        }

    //        protected virtual void OnReservaConfirmada(ReservaEventArgs e)
    //        {
    //            ReservaConfirmada?.Invoke(this, e);
    //        }
    //    }

    //    public class ServicioLimpieza
    //    {
    //        public void ProgramarLimpieza(object sender, ReservaEventArgs e)
    //        {
    //            Console.WriteLine($" Programada limpieza para {e.TipoHabitacion} antes del {e.FechaInicio}, Cliente: {e.NombreCliente}");
    //        }
    //    }

    //    public class ServicioNotificacionCliente
    //    {
    //        public void EnviarConfirmacion(object sender, ReservaEventArgs e)
    //        {
    //            Console.WriteLine($"{e.NombreCliente}: Su reserva para habitación {e.TipoHabitacion} del {e.FechaInicio} al {e.FechaFin} ha sido confirmada");
    //        }
    //    }

    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            var gestorReservas = new GestorReservas();
    //            var servicioLimpieza = new ServicioLimpieza();
    //            var servicioNotificacion = new ServicioNotificacionCliente();

    //            gestorReservas.ReservaConfirmada += servicioLimpieza.ProgramarLimpieza;
    //            gestorReservas.ReservaConfirmada += servicioNotificacion.EnviarConfirmacion;

    //            gestorReservas.ConfirmarReserva("Laura", "Suite", new DateTime(2025, 11, 5), new DateTime(2025, 11, 10));
    //            gestorReservas.ConfirmarReserva("Carlos", "Individual", new DateTime(2025, 12, 1), new DateTime(2025, 12, 4));

    //            Console.ReadLine();
    //        }
    //    }
    //}

    //Ejercicio 6: Sistema de Gestión de Incidencias en un Servicio de Atención al Cliente

    public class IncidenciaEventArgs : EventArgs
    {
        public int IdIncidencia { get; set; }
        public string Cliente { get; set; }
        public string Descripcion { get; set; }

        public IncidenciaEventArgs(int idIncidencia, string cliente, string descripcion)
        {
            IdIncidencia = idIncidencia;
            Cliente = cliente;
            Descripcion = descripcion;
        }
    }

    public class GestorIncidencias
    {
        public event EventHandler<IncidenciaEventArgs> IncidenciaReportada;

        public void ReportarIncidencia(int id, string cliente, string descripcion)
        {
            Console.WriteLine($"{cliente} ha reportado una incidencia: {descripcion}");
            OnIncidenciaReportada(new IncidenciaEventArgs(id, cliente, descripcion));
        }

        protected virtual void OnIncidenciaReportada(IncidenciaEventArgs e)
        {
            IncidenciaReportada?.Invoke(this, e);
        }
    }

    public class ServicioTecnico
    {
        private string[] tecnicos = { "Laura", "Carlos", "Marta" };
        private Random random = new Random();

        public void AsignarTecnico(object sender, IncidenciaEventArgs e)
        {
            string tecnicoAsignado = tecnicos[random.Next(tecnicos.Length)];
            Console.WriteLine($"La incidencia {e.IdIncidencia} de {e.Cliente} ha sido asignada a {tecnicoAsignado}");
        }
    }

    public class ServicioNotificacionCliente
    {
        public void NotificarCliente(object sender, IncidenciaEventArgs e)
        {
            Console.WriteLine($"Notificación enviada a {e.Cliente}: Su incidencia #{e.IdIncidencia} ha sido registrada correctamente");
        }
    }

    public class ServicioRegistroIncidencias
    {
        public void RegistrarIncidencia(object sender, IncidenciaEventArgs e)
        {
            Console.WriteLine($"Incidencia {e.IdIncidencia} guardada en la base de datos");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var gestorIncidencias = new GestorIncidencias();
            var servicioTecnico = new ServicioTecnico();
            var servicioNotificacion = new ServicioNotificacionCliente();
            var servicioRegistro = new ServicioRegistroIncidencias();

            gestorIncidencias.IncidenciaReportada += servicioTecnico.AsignarTecnico;
            gestorIncidencias.IncidenciaReportada += servicioNotificacion.NotificarCliente;
            gestorIncidencias.IncidenciaReportada += servicioRegistro.RegistrarIncidencia;

            gestorIncidencias.ReportarIncidencia(1, "Juan", "Mala conexión");
            gestorIncidencias.ReportarIncidencia(2, "María", "Mala limpieza");

            Console.ReadLine();
        }
    }
}