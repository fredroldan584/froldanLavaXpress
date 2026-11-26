-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 26-11-2026 a las 05:13:20
-- Versión del servidor: 10.11.16-MariaDB
-- Versión de PHP: 8.5.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `dblavaxpress`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `cliente`
--

CREATE TABLE `cliente` (
  `codigo` int(11) NOT NULL,
  `nombre` varchar(50) NOT NULL,
  `apellido` varchar(50) NOT NULL,
  `telefono` varchar(10) NOT NULL,
  `direccion` varchar(100) NOT NULL,
  `latitud` decimal(10,7) DEFAULT NULL,
  `longitud` decimal(10,7) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `cliente`
--

INSERT INTO `cliente` (`codigo`, `nombre`, `apellido`, `telefono`, `direccion`, `latitud`, `longitud`) VALUES
(3, 'Freddy Patricio', 'Roldan Moina', '0997012453', 'Hurtado de Mendoza y Carihuairazo', -2.8973890, -79.0044800),
(4, 'Miryam', 'Sarmiento', '0987418783', 'Hurtado de Mendoza y Carihuairazo', -2.8879342, -78.9797472),
(6, 'Juan Marcelo', 'Perez', '0987456254', 'Cuenca', NULL, NULL),
(7, 'Pedro Javier', 'Perez Perez', '0987418783', 'Coronel Talbot y Mariscal Sucre', -2.8973890, -79.0044800);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `pedido`
--

CREATE TABLE `pedido` (
  `codigo` int(11) NOT NULL,
  `codigo_cliente` int(11) NOT NULL,
  `fecha` date NOT NULL,
  `servicio` varchar(30) NOT NULL,
  `cantidad` decimal(5,2) NOT NULL,
  `total` decimal(7,2) NOT NULL,
  `estado` varchar(15) NOT NULL DEFAULT 'Recibido',
  `foto` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `pedido`
--

INSERT INTO `pedido` (`codigo`, `codigo_cliente`, `fecha`, `servicio`, `cantidad`, `total`, `estado`, `foto`) VALUES
(1, 3, '2026-11-16', 'Lavado y secado', 10.00, 5.00, 'Listo', NULL),
(2, 4, '2026-11-17', 'Lavado y secado', 40.00, 20.00, 'Listo', NULL),
(3, 4, '2026-11-24', 'Lavado y secado', 10.00, 5.00, 'Lavando', 'C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261124_223648.jpg'),
(4, 3, '2026-11-24', 'Cobija mediana', 2.00, 5.00, 'Recibido', 'C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261124_225018_1.jpg;C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261124_225025_2.jpg;C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261124_225031_3.jpg'),
(5, 7, '2026-11-25', 'Zapatos blancos', 3.00, 4.50, 'Entregado', 'C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261125_230203_1.jpg;C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261125_230213_2.jpg;C:\\Users\\frero\\AppData\\Local\\User Name\\com.companyname.froldanlavaxpress\\Data\\pedido_20261125_230220_3.jpg');

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `cliente`
--
ALTER TABLE `cliente`
  ADD PRIMARY KEY (`codigo`);

--
-- Indices de la tabla `pedido`
--
ALTER TABLE `pedido`
  ADD PRIMARY KEY (`codigo`),
  ADD KEY `codigo_cliente` (`codigo_cliente`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `cliente`
--
ALTER TABLE `cliente`
  MODIFY `codigo` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT de la tabla `pedido`
--
ALTER TABLE `pedido`
  MODIFY `codigo` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `pedido`
--
ALTER TABLE `pedido`
  ADD CONSTRAINT `pedido_ibfk_1` FOREIGN KEY (`codigo_cliente`) REFERENCES `cliente` (`codigo`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
