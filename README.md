# LavaXpress Móvil

Aplicación móvil para gestionar los clientes, pedidos y entregas a domicilio de la lavandería Lava Xpress Limón (Cuenca, Ecuador).

Proyecto final de *Desarrollo de Aplicaciones Móviles* · Universidad Tecnológica Israel (UISRAEL)
Autor: Freddy Patricio Roldán Molina · Docente: Ing. Renato Toasa · Noviembre 2026

## Funciones

- Inicio de sesión y menú principal.
- Clientes: listar, agregar, actualizar y eliminar (con confirmación).
- Nuevo pedido con cálculo automático del total según el servicio (por libra o por unidad).
- Fotos de las prendas con la cámara (varias fotos por pedido).
- Lista de pedidos, detalle y cambio de estado: Recibido, Lavando, Listo, Entregado.
- Entregas a domicilio: ubicación del cliente con GPS y ruta en Google Maps.

## Tecnologías

| Parte | Tecnología |
|---|---|
| App | .NET MAUI (.NET 10), XAML y C# |
| Servicio web | API REST en PHP con PDO (Apache, XAMPP) |
| Base de datos | MySQL (`dblavaxpress`) |
| Sensores | Cámara (MediaPicker) y GPS (Geolocation) |
| Servicio externo | Google Maps (Maps URLs) |
| Librerías | Newtonsoft.Json |

## Estructura del repositorio

```
froldanLavaXpress/      Proyecto .NET MAUI
  Models/               Cliente.cs, Pedido.cs
  Views/                Pantallas (XAML + C#)
  Resources/            Estilos, imágenes y logo
api/                    Servicio web REST
  config.php            Datos de conexión a MySQL
  utils.php             Funciones de conexión y parámetros
  cliente.php           GET, POST, PUT, DELETE de clientes
  pedido.php            GET, POST, PUT, DELETE de pedidos
  dblavaxpress.sql      Script de la base de datos
```

## Cómo ejecutarlo

### 1. Base de datos
1. Instalar XAMPP y encender **Apache** y **MySQL**.
2. Abrir phpMyAdmin (`http://localhost/phpmyadmin`).
3. Importar el archivo `api/dblavaxpress.sql` (crea la base `dblavaxpress` con las tablas `cliente` y `pedido`).

### 2. Servicio web
1. Copiar los archivos de la carpeta `api` a `C:\xampp\htdocs\lavaxpress\`.
2. Revisar usuario y contraseña de MySQL en `config.php`.
3. Probar en el navegador: `http://localhost/lavaxpress/cliente.php` debe devolver la lista de clientes en JSON.

### 3. App
1. Abrir `froldanLavaXpress.slnx` en Visual Studio 2026 con la carga de trabajo .NET MAUI.
2. En las vistas (`Views/*.xaml.cs`) la constante `Url` apunta a `http://192.168.2.108/lavaxpress/...`. Cambiar esa IP por la del equipo donde corre XAMPP (comando `ipconfig`). El celular o la PC deben estar en la misma red.
3. En Windows, activar la ubicación (Configuración → Privacidad y seguridad → Ubicación) para que funcione el GPS.
4. Ejecutar en **Windows Machine** o en un dispositivo Android.

## Servicios web

| Recurso | Método | Uso |
|---|---|---|
| cliente.php | GET | Listar clientes (o uno con `?codigo=`) |
| cliente.php | POST | Agregar cliente |
| cliente.php | PUT | Actualizar datos o guardar latitud y longitud (datos por la URL) |
| cliente.php | DELETE | Eliminar cliente |
| pedido.php | GET | Listar pedidos con datos del cliente (JOIN) |
| pedido.php | POST | Registrar pedido con las rutas de sus fotos |
| pedido.php | PUT | Cambiar estado del pedido |
| pedido.php | DELETE | Eliminar pedido |
