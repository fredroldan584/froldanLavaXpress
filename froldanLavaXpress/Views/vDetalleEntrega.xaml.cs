using System.Globalization;
using System.Net;
using froldanLavaXpress.Models;

namespace froldanLavaXpress.Views;

public partial class vDetalleEntrega : ContentPage
{
    private const string UrlCliente = "http://192.168.2.108/lavaxpress/cliente.php";
    private const string UrlPedido = "http://192.168.2.108/lavaxpress/pedido.php";
    private Pedido pedido;   // pedido que llega desde la lista de entregas

    public vDetalleEntrega(Pedido datos)
    {
        InitializeComponent();
        pedido = datos;

        lblPedido.Text = datos.codigo.ToString();
        lblCliente.Text = datos.cliente;
        lblTelefono.Text = datos.telefono;
        lblDireccion.Text = datos.direccion;
        MostrarUbicacion();
    }

    // Muestra la ubicación guardada o avisa que no tiene
    private void MostrarUbicacion()
    {
        if (pedido.latitud != null && pedido.longitud != null)
            lblUbicacion.Text = pedido.latitud + ", " + pedido.longitud;
        else
            lblUbicacion.Text = "Sin ubicación guardada";
    }

    // Sensor GPS: toma la ubicación actual y la guarda en el cliente (PUT a cliente.php)
    private async void btnUbicacion_Clicked(object sender, EventArgs e)
    {
        try
        {
            lblUbicacion.Text = "Obteniendo ubicación...";
            var solicitud = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            Location? ubicacion = await Geolocation.Default.GetLocationAsync(solicitud);

            if (ubicacion == null)
            {
                await DisplayAlertAsync("GPS", "No se pudo obtener la ubicación.", "OK");
                MostrarUbicacion();
                return;
            }

            // Con punto decimal para la URL (en Ecuador Windows usa coma)
            string lat = ubicacion.Latitude.ToString(CultureInfo.InvariantCulture);
            string lon = ubicacion.Longitude.ToString(CultureInfo.InvariantCulture);

            // PUT: datos por la URL, igual que en clientes
            WebClient cliente = new WebClient();
            var parametros = new System.Collections.Specialized.NameValueCollection();
            string urlPut = UrlCliente + "?codigo=" + pedido.codigo_cliente + "&latitud=" + lat + "&longitud=" + lon;
            cliente.UploadValues(urlPut, "PUT", parametros);

            pedido.latitud = ubicacion.Latitude;
            pedido.longitud = ubicacion.Longitude;
            MostrarUbicacion();
            await DisplayAlertAsync("GPS", "Ubicación guardada para " + pedido.cliente, "OK");
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlertAsync("GPS", "Activa la ubicación del dispositivo.", "OK");
            MostrarUbicacion();
        }
        catch (PermissionException)
        {
            await DisplayAlertAsync("GPS", "La app no tiene permiso para usar la ubicación.", "OK");
            MostrarUbicacion();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Alerta", "Error: " + ex.Message, "OK");
            MostrarUbicacion();
        }
    }

    // API externa: abre Google Maps con la ruta hasta el cliente
    private async void btnMapa_Clicked(object sender, EventArgs e)
    {
        try
        {
            string destino;
            if (pedido.latitud != null && pedido.longitud != null)
                destino = pedido.latitud.Value.ToString(CultureInfo.InvariantCulture) + ","
                        + pedido.longitud.Value.ToString(CultureInfo.InvariantCulture);
            else
                destino = Uri.EscapeDataString(pedido.direccion + ", Cuenca, Ecuador");   // sin GPS: busca por dirección

            string url = "https://www.google.com/maps/dir/?api=1&destination=" + destino;
            await Launcher.Default.OpenAsync(new Uri(url));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Alerta", "No se pudo abrir el mapa: " + ex.Message, "OK");
        }
    }

    // PUT al pedido: cambia el estado a "Entregado" con confirmación
    private async void btnEntregado_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync("Confirmar",
            "¿El pedido N° " + pedido.codigo + " ya fue entregado?", "Sí", "No");
        if (!confirmar) return;

        try
        {
            WebClient cliente = new WebClient();
            var parametros = new System.Collections.Specialized.NameValueCollection();
            string urlPut = UrlPedido + "?codigo=" + pedido.codigo + "&estado=Entregado";
            cliente.UploadValues(urlPut, "PUT", parametros);

            await DisplayAlertAsync("Mensaje", "Pedido N° " + pedido.codigo + " entregado", "OK");
            await Navigation.PopAsync();   // vuelve a la lista (se recarga en OnAppearing)
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Alerta", "Error: " + ex.Message, "OK");
        }
    }
}