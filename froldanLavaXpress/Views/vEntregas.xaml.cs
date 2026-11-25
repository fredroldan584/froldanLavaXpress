using System.Collections.ObjectModel;
using Newtonsoft.Json;
using froldanLavaXpress.Models;

namespace froldanLavaXpress.Views;

public partial class vEntregas : ContentPage
{
    private const string Url = "http://192.168.2.108/lavaxpress/pedido.php";
    private readonly HttpClient _cliente = new HttpClient();
    private ObservableCollection<Pedido> _entregas = new();

    public vEntregas()
    {
        InitializeComponent();
    }

    // Recarga la lista cada vez que se muestra
    protected override void OnAppearing()
    {
        base.OnAppearing();
        MostrarEntregas();
    }

    // GET: trae todos los pedidos y deja solo los que están "Listo"
    public async void MostrarEntregas()
    {
        try
        {
            var content = await _cliente.GetStringAsync(Url);
            List<Pedido> _mostrar = JsonConvert.DeserializeObject<List<Pedido>>(content) ?? new();
            List<Pedido> listos = _mostrar.Where(p => p.estado == "Listo").ToList();
            _entregas = new ObservableCollection<Pedido>(listos);
            listaEntregas.ItemsSource = _entregas;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error al listar", ex.Message, "OK");
        }
    }

    // Al tocar un pedido abrirá la pantalla de entrega (GPS y mapa, mañana)
    private async void listaEntregas_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null) return;
        var objPedido = (Pedido)e.SelectedItem;
        listaEntregas.SelectedItem = null;
        await DisplayAlertAsync("Entrega", "Pedido N° " + objPedido.codigo + " de " + objPedido.cliente, "OK");
    }
}