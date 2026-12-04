                                                      
  
                                        
                                                         
                 	     

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

  
                               
  

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `sos_star` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `sos_star`;

  
                                        
  

DROP TABLE IF EXISTS `actividad`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `actividad` (
  `id_actividad` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `descripcion` text COLLATE utf8mb4_unicode_ci,
  `fecha` date NOT NULL,
  `id_curso` int NOT NULL,
  PRIMARY KEY (`id_actividad`),
  KEY `id_curso` (`id_curso`),
  CONSTRAINT `actividad_ibfk_1` FOREIGN KEY (`id_curso`) REFERENCES `curso` (`id_curso`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=29 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                     
  

LOCK TABLES `actividad` WRITE;
/*!40000 ALTER TABLE `actividad` DISABLE KEYS */;
INSERT INTO `actividad` VALUES (1,'Huerto demostrativo','Siembra, cuidado de cultivos y observación del crecimiento.','2026-11-20',2),(2,'Clase demo: Apoyo en humanidades','Actividad de demostración para mostrar el historial del curso.','2026-11-04',1),(3,'Clase demo: Producción agrícola','Actividad de demostración para mostrar el historial del curso.','2026-11-04',2),(4,'Clase demo: Prevención y salud','Actividad de demostración para mostrar el historial del curso.','2026-11-04',3),(5,'Clase demo: Apoyo escolar y nivelación primaria','Actividad de demostración para mostrar el historial del curso.','2026-11-04',4),(6,'Clase demo: Taller de panadería y repostería','Actividad de demostración para mostrar el historial del curso.','2026-11-04',5),(7,'Clase demo: Taller de carpintería básica','Actividad de demostración para mostrar el historial del curso.','2026-11-04',6),(8,'Clase demo: Taller de arte, pintura y muralismo','Actividad de demostración para mostrar el historial del curso.','2026-11-04',7),(9,'Clase demo: Taller de música: charango y guitarra','Actividad de demostración para mostrar el historial del curso.','2026-11-04',8),(10,'Clase demo: Alfabetización digital y computación básica','Actividad de demostración para mostrar el historial del curso.','2026-11-04',9),(11,'Clase demo: Taller de tejido y manualidades','Actividad de demostración para mostrar el historial del curso.','2026-11-04',10),(12,'Clase demo: Fútbol y deporte recreativo','Actividad de demostración para mostrar el historial del curso.','2026-11-04',11),(13,'Clase demo: Taller de emprendimiento y habilidades para la vida','Actividad de demostración para mostrar el historial del curso.','2026-11-04',12),(17,'Planificación de emprendimientos','Actividad de planificación de pequeños emprendimientos.','2026-10-03',12),(18,'Organización de un negocio','Actividad sobre organización y administración de un negocio.','2026-10-10',12),(19,'Presentación de productos','Presentación de ideas y productos de emprendimiento.','2026-10-17',12),(20,'Cálculo de costos','Ejercicio práctico para calcular costos y precios.','2026-10-24',12),(21,'Trabajo en equipo','Actividad grupal para fortalecer la colaboración.','2026-10-31',12),(22,'Exposición de proyectos','Presentación de proyectos de emprendimiento.','2026-11-07',12),(23,'Comprensión lectora','Ejercicios de lectura y comprensión de textos.','2026-10-05',4),(24,'Escritura y redacción','Prácticas de escritura y formación de oraciones.','2026-10-12',4),(25,'Matemáticas básicas','Ejercicios de operaciones matemáticas.','2026-10-19',4),(26,'Resolución de problemas','Resolución de problemas matemáticos y escolares.','2026-10-26',4),(27,'Entrenamiento deportivo','Ejercicios físicos y coordinación en equipo.','2026-10-10',11),(28,'Partido recreativo','Actividad deportiva de integración.','2026-10-17',11);
/*!40000 ALTER TABLE `actividad` ENABLE KEYS */;
UNLOCK TABLES;

  
                                         
  

DROP TABLE IF EXISTS `asistencia`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `asistencia` (
  `id_asistencia` int NOT NULL AUTO_INCREMENT,
  `fecha` date NOT NULL,
  `estado` enum('asistio','no asistio') COLLATE utf8mb4_unicode_ci NOT NULL,
  `id_estudiante` int NOT NULL,
  `id_curso` int NOT NULL,
  `id_actividad` int DEFAULT NULL,
  PRIMARY KEY (`id_asistencia`),
  KEY `id_curso` (`id_curso`),
  KEY `id_actividad` (`id_actividad`),
  KEY `idx_asistencia_estudiante_curso` (`id_estudiante`,`id_curso`),
  KEY `idx_asistencia_estado` (`estado`),
  CONSTRAINT `asistencia_ibfk_1` FOREIGN KEY (`id_estudiante`) REFERENCES `estudiante` (`id_estudiante`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `asistencia_ibfk_2` FOREIGN KEY (`id_curso`) REFERENCES `curso` (`id_curso`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `asistencia_ibfk_3` FOREIGN KEY (`id_actividad`) REFERENCES `actividad` (`id_actividad`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=286 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                      
  

LOCK TABLES `asistencia` WRITE;
/*!40000 ALTER TABLE `asistencia` DISABLE KEYS */;
INSERT INTO `asistencia` VALUES (1,'2026-10-28','asistio',5,8,9),(2,'2026-10-28','asistio',5,5,6),(3,'2026-10-28','asistio',5,4,5),(4,'2026-10-28','asistio',5,3,4),(5,'2026-10-28','no asistio',5,2,1),(6,'2026-10-28','asistio',5,1,2),(7,'2026-10-28','no asistio',4,8,9),(8,'2026-10-28','asistio',4,5,6),(9,'2026-10-28','asistio',4,4,5),(10,'2026-10-28','no asistio',4,3,4),(11,'2026-10-28','asistio',4,2,1),(12,'2026-10-28','asistio',4,1,2),(13,'2026-10-28','asistio',3,8,9),(14,'2026-10-28','asistio',3,5,6),(15,'2026-10-28','no asistio',3,4,5),(16,'2026-10-28','asistio',3,3,4),(17,'2026-10-28','asistio',3,2,1),(18,'2026-10-28','asistio',3,1,2),(19,'2026-10-28','asistio',2,8,9),(20,'2026-10-28','no asistio',2,5,6),(21,'2026-10-28','asistio',2,4,5),(22,'2026-10-28','asistio',2,3,4),(23,'2026-10-28','asistio',2,2,1),(24,'2026-10-28','asistio',2,1,2),(25,'2026-10-28','asistio',1,8,9),(26,'2026-10-28','asistio',1,5,6),(27,'2026-10-28','asistio',1,4,5),(28,'2026-10-28','asistio',1,3,4),(29,'2026-10-28','asistio',1,2,1),(30,'2026-10-28','no asistio',1,1,2),(31,'2026-11-04','asistio',5,8,9),(32,'2026-11-04','asistio',5,5,6),(33,'2026-11-04','asistio',5,4,5),(34,'2026-11-04','asistio',5,3,4),(35,'2026-11-04','asistio',5,2,1),(36,'2026-11-04','no asistio',5,1,2),(37,'2026-11-04','asistio',4,8,9),(38,'2026-11-04','asistio',4,5,6),(39,'2026-11-04','asistio',4,4,5),(40,'2026-11-04','asistio',4,3,4),(41,'2026-11-04','no asistio',4,2,1),(42,'2026-11-04','asistio',4,1,2),(43,'2026-11-04','no asistio',3,8,9),(44,'2026-11-04','asistio',3,5,6),(45,'2026-11-04','asistio',3,4,5),(46,'2026-11-04','no asistio',3,3,4),(47,'2026-11-04','asistio',3,2,1),(48,'2026-11-04','asistio',3,1,2),(49,'2026-11-04','asistio',2,8,9),(50,'2026-11-04','asistio',2,5,6),(51,'2026-11-04','no asistio',2,4,5),(52,'2026-11-04','asistio',2,3,4),(53,'2026-11-04','asistio',2,2,1),(54,'2026-11-04','asistio',2,1,2),(55,'2026-11-04','asistio',1,8,9),(56,'2026-11-04','no asistio',1,5,6),(57,'2026-11-04','asistio',1,4,5),(58,'2026-11-04','asistio',1,3,4),(59,'2026-11-04','asistio',1,2,1),(60,'2026-11-04','asistio',1,1,2),(61,'2026-11-11','asistio',5,8,9),(62,'2026-11-11','asistio',5,5,6),(63,'2026-11-11','no asistio',5,4,5),(64,'2026-11-11','asistio',5,3,4),(65,'2026-11-11','asistio',5,2,1),(66,'2026-11-11','asistio',5,1,2),(67,'2026-11-11','asistio',4,8,9),(68,'2026-11-11','no asistio',4,5,6),(69,'2026-11-11','asistio',4,4,5),(70,'2026-11-11','asistio',4,3,4),(71,'2026-11-11','asistio',4,2,1),(72,'2026-11-11','asistio',4,1,2),(73,'2026-11-11','asistio',3,8,9),(74,'2026-11-11','asistio',3,5,6),(75,'2026-11-11','asistio',3,4,5),(76,'2026-11-11','asistio',3,3,4),(77,'2026-11-11','asistio',3,2,1),(78,'2026-11-11','no asistio',3,1,2),(79,'2026-11-11','asistio',2,8,9),(80,'2026-11-11','asistio',2,5,6),(81,'2026-11-11','asistio',2,4,5),(82,'2026-11-11','asistio',2,3,4),(83,'2026-11-11','no asistio',2,2,1),(84,'2026-11-11','asistio',2,1,2),(85,'2026-11-11','no asistio',1,8,9),(86,'2026-11-11','asistio',1,5,6),(87,'2026-11-11','asistio',1,4,5),(88,'2026-11-11','no asistio',1,3,4),(89,'2026-11-11','asistio',1,2,1),(90,'2026-11-11','asistio',1,1,2),(91,'2026-11-18','asistio',5,8,9),(92,'2026-11-18','asistio',5,5,6),(93,'2026-11-18','asistio',5,4,5),(94,'2026-11-18','asistio',5,3,4),(95,'2026-11-18','no asistio',5,2,1),(96,'2026-11-18','asistio',5,1,2),(97,'2026-11-18','no asistio',4,8,9),(98,'2026-11-18','asistio',4,5,6),(99,'2026-11-18','asistio',4,4,5),(100,'2026-11-18','no asistio',4,3,4),(101,'2026-11-18','asistio',4,2,1),(102,'2026-11-18','asistio',4,1,2),(103,'2026-11-18','asistio',3,8,9),(104,'2026-11-18','asistio',3,5,6),(105,'2026-11-18','no asistio',3,4,5),(106,'2026-11-18','asistio',3,3,4),(107,'2026-11-18','asistio',3,2,1),(108,'2026-11-18','asistio',3,1,2),(109,'2026-11-18','asistio',2,8,9),(110,'2026-11-18','no asistio',2,5,6),(111,'2026-11-18','asistio',2,4,5),(112,'2026-11-18','asistio',2,3,4),(113,'2026-11-18','asistio',2,2,1),(114,'2026-11-18','asistio',2,1,2),(115,'2026-11-18','asistio',1,8,9),(116,'2026-11-18','asistio',1,5,6),(117,'2026-11-18','asistio',1,4,5),(118,'2026-11-18','asistio',1,3,4),(119,'2026-11-18','asistio',1,2,1),(120,'2026-11-18','no asistio',1,1,2),(121,'2026-11-25','asistio',5,8,9),(122,'2026-11-25','no asistio',5,5,6),(123,'2026-11-25','asistio',5,4,5),(124,'2026-11-25','asistio',5,3,4),(125,'2026-11-25','asistio',5,2,1),(126,'2026-11-25','asistio',5,1,2),(127,'2026-11-25','asistio',4,8,9),(128,'2026-11-25','asistio',4,5,6),(129,'2026-11-25','asistio',4,4,5),(130,'2026-11-25','asistio',4,3,4),(131,'2026-11-25','asistio',4,2,1),(132,'2026-11-25','no asistio',4,1,2),(133,'2026-11-25','asistio',3,8,9),(134,'2026-11-25','asistio',3,5,6),(135,'2026-11-25','asistio',3,4,5),(136,'2026-11-25','asistio',3,3,4),(137,'2026-11-25','no asistio',3,2,1),(138,'2026-11-25','asistio',3,1,2),(139,'2026-11-25','no asistio',2,8,9),(140,'2026-11-25','asistio',2,5,6),(141,'2026-11-25','asistio',2,4,5),(142,'2026-11-25','no asistio',2,3,4),(143,'2026-11-25','asistio',2,2,1),(144,'2026-11-25','asistio',2,1,2),(145,'2026-11-25','asistio',1,8,9),(146,'2026-11-25','asistio',1,5,6),(147,'2026-11-25','no asistio',1,4,5),(148,'2026-11-25','asistio',1,3,4),(149,'2026-11-25','asistio',1,2,1),(150,'2026-11-25','asistio',1,1,2),(256,'2026-11-27','asistio',2,1,NULL),(257,'2026-11-27','asistio',5,1,NULL),(258,'2026-11-27','asistio',3,1,NULL),(259,'2026-11-27','asistio',1,1,NULL),(260,'2026-11-27','no asistio',4,1,NULL),(261,'2026-10-03','asistio',8,12,17),(262,'2026-10-03','asistio',12,12,17),(263,'2026-10-03','no asistio',22,12,17),(264,'2026-10-10','asistio',8,12,18),(265,'2026-10-10','asistio',22,12,18),(266,'2026-10-10','no asistio',12,12,18),(267,'2026-10-17','asistio',8,12,19),(268,'2026-10-17','asistio',12,12,19),(269,'2026-10-17','asistio',22,12,19),(270,'2026-10-24','asistio',8,12,20),(271,'2026-10-24','no asistio',12,12,20),(272,'2026-10-31','asistio',12,12,21),(273,'2026-10-31','asistio',22,12,21),(274,'2026-11-07','asistio',8,12,22),(275,'2026-11-07','asistio',12,12,22),(276,'2026-10-05','asistio',1,4,23),(277,'2026-10-05','asistio',5,4,23),(278,'2026-10-05','no asistio',14,4,23),(279,'2026-10-12','asistio',1,4,24),(280,'2026-10-12','no asistio',5,4,24),(281,'2026-10-19','asistio',14,4,25),(282,'2026-10-26','asistio',1,4,26),(283,'2026-10-10','asistio',5,11,27),(284,'2026-10-10','asistio',9,11,27),(285,'2026-10-17','no asistio',5,11,28);
/*!40000 ALTER TABLE `asistencia` ENABLE KEYS */;
UNLOCK TABLES;

  
                                    
  

DROP TABLE IF EXISTS `curso`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `curso` (
  `id_curso` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `fecha` date DEFAULT NULL,
  `descripcion` text COLLATE utf8mb4_unicode_ci,
  `id_docente` int DEFAULT NULL,
  PRIMARY KEY (`id_curso`),
  UNIQUE KEY `uq_curso_nombre` (`nombre`),
  KEY `idx_curso_docente` (`id_docente`),
  CONSTRAINT `curso_ibfk_docente` FOREIGN KEY (`id_docente`) REFERENCES `usuario` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                 
  

LOCK TABLES `curso` WRITE;
/*!40000 ALTER TABLE `curso` DISABLE KEYS */;
INSERT INTO `curso` VALUES (1,'Apoyo en humanidades',NULL,'Lectura, escritura, comunicación y acompañamiento académico.',1),(2,'Producción agrícola',NULL,'Huertos, cultivo sostenible y producción de alimentos.',2),(3,'Prevención y salud',NULL,'Autocuidado, prevención y hábitos saludables.',3),(4,'Apoyo escolar y nivelación primaria',NULL,'Refuerzo en lectura, escritura y matemáticas.',1),(5,'Taller de panadería y repostería',NULL,'Preparación de alimentos, pastelería e higiene.',2),(6,'Taller de carpintería básica',NULL,'Herramientas, seguridad y proyectos manuales.',1),(7,'Taller de arte, pintura y muralismo',NULL,'Expresión artística y trabajo colaborativo.',1),(8,'Taller de música: charango y guitarra',NULL,'Ritmo, práctica instrumental y ensamble.',2),(9,'Alfabetización digital y computación básica',NULL,'Uso seguro de herramientas digitales.',5),(10,'Taller de tejido y manualidades',NULL,'Técnicas textiles y creatividad.',2),(11,'Fútbol y deporte recreativo',NULL,'Actividad física, convivencia y juego limpio.',3),(12,'Taller de emprendimiento y habilidades para la vida',NULL,'Planificación, costos y habilidades de emprendimiento.',3);
/*!40000 ALTER TABLE `curso` ENABLE KEYS */;
UNLOCK TABLES;

  
                                         
  

DROP TABLE IF EXISTS `estudiante`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `estudiante` (
  `id_estudiante` int NOT NULL AUTO_INCREMENT,
  `codigo_estudiante` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nombre` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `apellido` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `numero_contacto` varchar(30) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `direccion` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id_estudiante`),
  UNIQUE KEY `uq_estudiante_codigo` (`codigo_estudiante`)
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                      
  

LOCK TABLES `estudiante` WRITE;
/*!40000 ALTER TABLE `estudiante` DISABLE KEYS */;
INSERT INTO `estudiante` VALUES (1,'SOS-00001','Luis Fernando','Quispe Mamani','70010001','Zona Central'),(2,'SOS-00002','María Elena','Choquehuanca Flores','70010002','Villa Esperanza'),(3,'SOS-00003','José Miguel','Condori Huanca','70010003','Barrio Norte'),(4,'SOS-00004','Nayra Alejandra','Ticona Vargas','70010004','Villa Fátima'),(5,'SOS-00005','Juan Carlos','Colque Ramos','70010005','Plan 3000'),(6,'SOS-00006','Ruth Noemí','Challapa Cruz','69874125','Cerro San Pedro, calle S/N'),(7,'SOS-00007','Kevin Alexander','Aruquipa López','74125698','Villa Sebastián Pagador, calle 8 Nº 56'),(8,'SOS-00008','Deysi Maribel','Huanca Quispe','76543219','Zona Temporal, calle Los Pinos Nº 21'),(9,'SOS-00009','Brayan Rodrigo','Céspedes Torrico','70214589','Muyurina, av. Suecia Nº 310'),(10,'SOS-00010','Lizeth Carolina','Villca Nina','78965412','Zona Molle, calle Uyuni Nº 45'),(11,'SOS-00011','Jorge Andrés','Rojas Aguilar','73456128','La Tamborada, calle S/N'),(12,'SOS-00012','Claudia Fernanda','Gutiérrez Apaza','75698123','Valle Hermoso, calle Los Claveles Nº 9'),(13,'SOS-00013','Samuel Elías','Zurita Cano','71236745','La Chimba, calle Aniceto Arce Nº 178'),(14,'SOS-00014','Daniela Alejandra','Copa Fernández','74512368','Pampa San Miguel, calle S/N'),(15,'SOS-00015','Roberto Carlos','Villarroel Paz','72381456','Villa Granado, calle 3 Nº 67'),(16,'SOS-00016','Aracely Belén','Chipana Soto','76812453','Alto Cochabamba, calle San Martín Nº 240'),(17,'SOS-00017','Marco Antonio','Cáceres Mendoza','70985632','Quillacollo, av. Blanco Galindo km 6'),(18,'SOS-00018','Silvia Jhovana','Llusco Quispe','75123984','Sacaba, zona El Abra, calle S/N'),(19,'SOS-00019','Edwin Marcelo','Yujra Callisaya','73894512','Tiquipaya, calle Cochabamba Nº 33'),(20,'SOS-00020','Valeria Nicole','Orellana Ríos','76231584','Colcapirhua, calle Sucre Nº 115'),(21,'SOS-00021','José Luis','Puma Huayta','71567823','Zona San Antonio, calle 2 Nº 8'),(22,'SOS-00022','Griselda Roxana','Sejas Arce','74985231','Arocagua, calle S/N');
/*!40000 ALTER TABLE `estudiante` ENABLE KEYS */;
UNLOCK TABLES;

  
                                                   
  

DROP TABLE IF EXISTS `estudiante_habilidad`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `estudiante_habilidad` (
  `id_estudiante_habilidad` int NOT NULL AUTO_INCREMENT,
  `id_estudiante` int NOT NULL,
  `id_habilidad` int NOT NULL,
  `id_actividad` int DEFAULT NULL,
  `nivel` enum('basico','intermedio','avanzado') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'basico',
  `fecha_registro` date NOT NULL DEFAULT (curdate()),
  `observacion` text COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`id_estudiante_habilidad`),
  UNIQUE KEY `id_estudiante` (`id_estudiante`,`id_habilidad`,`id_actividad`),
  KEY `id_habilidad` (`id_habilidad`),
  KEY `id_actividad` (`id_actividad`),
  CONSTRAINT `estudiante_habilidad_ibfk_1` FOREIGN KEY (`id_estudiante`) REFERENCES `estudiante` (`id_estudiante`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `estudiante_habilidad_ibfk_2` FOREIGN KEY (`id_habilidad`) REFERENCES `habilidad` (`id_habilidad`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `estudiante_habilidad_ibfk_3` FOREIGN KEY (`id_actividad`) REFERENCES `actividad` (`id_actividad`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                                
  

LOCK TABLES `estudiante_habilidad` WRITE;
/*!40000 ALTER TABLE `estudiante_habilidad` DISABLE KEYS */;
INSERT INTO `estudiante_habilidad` VALUES (1,1,4,23,'intermedio','2026-10-05','Presenta avances en lectura y escritura.'),(2,1,5,25,'basico','2026-10-19','Continúa practicando operaciones matemáticas.'),(3,2,2,NULL,'intermedio','2026-03-13','Muestra disposición para trabajar en grupo.'),(4,3,6,NULL,'intermedio','2026-07-08','Utiliza herramientas digitales y correo electrónico.'),(5,4,3,NULL,'intermedio','2026-04-15','Expresa sus ideas mediante actividades artísticas.'),(6,5,4,24,'basico','2026-10-12','Continúa fortaleciendo la escritura.'),(7,8,8,17,'basico','2026-08-12','Tiene una idea inicial de emprendimiento.'),(8,9,7,27,'intermedio','2026-10-10','Participa en actividades deportivas.'),(9,10,3,NULL,'intermedio','2026-05-06','Demuestra interés por la música.'),(10,12,1,22,'intermedio','2026-11-07','Presenta sus ideas con mayor seguridad.'),(11,15,7,NULL,'intermedio','2026-06-03','Demuestra habilidad en actividades manuales.'),(12,19,2,NULL,'intermedio','2026-10-14','Colabora con sus compañeros.'),(13,22,8,19,'basico','2026-10-17','Participa en actividades de emprendimiento.');
/*!40000 ALTER TABLE `estudiante_habilidad` ENABLE KEYS */;
UNLOCK TABLES;

  
                                         
  

DROP TABLE IF EXISTS `evaluacion`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `evaluacion` (
  `id_evaluacion` int NOT NULL AUTO_INCREMENT,
  `id_estudiante` int NOT NULL,
  `id_curso` int NOT NULL,
  `id_actividad` int DEFAULT NULL,
  `id_usuario` int NOT NULL,
  `fecha` date NOT NULL,
  `tipo_evaluacion` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `puntaje` decimal(8,2) NOT NULL,
  `puntaje_maximo` decimal(8,2) NOT NULL,
  `observacion` text COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`id_evaluacion`),
  KEY `id_curso` (`id_curso`),
  KEY `id_actividad` (`id_actividad`),
  KEY `id_usuario` (`id_usuario`),
  KEY `idx_evaluacion_estudiante_curso` (`id_estudiante`,`id_curso`,`fecha`),
  CONSTRAINT `evaluacion_ibfk_1` FOREIGN KEY (`id_estudiante`) REFERENCES `estudiante` (`id_estudiante`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `evaluacion_ibfk_2` FOREIGN KEY (`id_curso`) REFERENCES `curso` (`id_curso`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `evaluacion_ibfk_3` FOREIGN KEY (`id_actividad`) REFERENCES `actividad` (`id_actividad`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `evaluacion_ibfk_4` FOREIGN KEY (`id_usuario`) REFERENCES `usuario` (`id_usuario`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `evaluacion_chk_1` CHECK ((`puntaje` >= 0)),
  CONSTRAINT `evaluacion_chk_2` CHECK ((`puntaje_maximo` > 0)),
  CONSTRAINT `evaluacion_chk_3` CHECK ((`puntaje` <= `puntaje_maximo`))
) ENGINE=InnoDB AUTO_INCREMENT=40 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                      
  

LOCK TABLES `evaluacion` WRITE;
/*!40000 ALTER TABLE `evaluacion` DISABLE KEYS */;
INSERT INTO `evaluacion` VALUES (2,1,1,2,1,'2026-11-05','Seguimiento formativo - demo',74.00,100.00,'Evaluación de demostración para la defensa.'),(3,1,2,1,2,'2026-11-06','Seguimiento formativo - demo',75.00,100.00,'Evaluación de demostración para la defensa.'),(4,1,3,4,3,'2026-11-07','Seguimiento formativo - demo',76.00,100.00,'Evaluación de demostración para la defensa.'),(5,1,4,5,1,'2026-11-08','Seguimiento formativo - demo',77.00,100.00,'Evaluación de demostración para la defensa.'),(6,1,5,6,2,'2026-11-09','Seguimiento formativo - demo',78.00,100.00,'Evaluación de demostración para la defensa.'),(7,1,8,9,2,'2026-11-12','Seguimiento formativo - demo',81.00,100.00,'Evaluación de demostración para la defensa.'),(8,2,1,2,1,'2026-11-06','Seguimiento formativo - demo',77.00,100.00,'Evaluación de demostración para la defensa.'),(9,2,2,1,2,'2026-11-07','Seguimiento formativo - demo',78.00,100.00,'Evaluación de demostración para la defensa.'),(10,2,3,4,3,'2026-11-08','Seguimiento formativo - demo',79.00,100.00,'Evaluación de demostración para la defensa.'),(11,2,4,5,1,'2026-11-09','Seguimiento formativo - demo',80.00,100.00,'Evaluación de demostración para la defensa.'),(12,2,5,6,2,'2026-11-10','Seguimiento formativo - demo',81.00,100.00,'Evaluación de demostración para la defensa.'),(13,2,8,9,2,'2026-11-03','Seguimiento formativo - demo',84.00,100.00,'Evaluación de demostración para la defensa.'),(14,3,1,2,1,'2026-11-07','Seguimiento formativo - demo',80.00,100.00,'Evaluación de demostración para la defensa.'),(15,3,2,1,2,'2026-11-08','Seguimiento formativo - demo',81.00,100.00,'Evaluación de demostración para la defensa.'),(16,3,3,4,3,'2026-11-09','Seguimiento formativo - demo',82.00,100.00,'Evaluación de demostración para la defensa.'),(17,3,4,5,1,'2026-11-10','Seguimiento formativo - demo',83.00,100.00,'Evaluación de demostración para la defensa.'),(18,3,5,6,2,'2026-11-11','Seguimiento formativo - demo',84.00,100.00,'Evaluación de demostración para la defensa.'),(19,3,8,9,2,'2026-11-04','Seguimiento formativo - demo',87.00,100.00,'Evaluación de demostración para la defensa.'),(20,4,1,2,1,'2026-11-08','Seguimiento formativo - demo',83.00,100.00,'Evaluación de demostración para la defensa.'),(21,4,2,1,2,'2026-11-09','Seguimiento formativo - demo',84.00,100.00,'Evaluación de demostración para la defensa.'),(22,4,3,4,3,'2026-11-10','Seguimiento formativo - demo',85.00,100.00,'Evaluación de demostración para la defensa.'),(23,4,4,5,1,'2026-11-11','Seguimiento formativo - demo',86.00,100.00,'Evaluación de demostración para la defensa.'),(24,4,5,6,2,'2026-11-12','Seguimiento formativo - demo',87.00,100.00,'Evaluación de demostración para la defensa.'),(25,4,8,9,2,'2026-11-05','Seguimiento formativo - demo',90.00,100.00,'Evaluación de demostración para la defensa.'),(26,5,1,2,1,'2026-11-09','Seguimiento formativo - demo',86.00,100.00,'Evaluación de demostración para la defensa.'),(27,5,2,1,2,'2026-11-10','Seguimiento formativo - demo',87.00,100.00,'Evaluación de demostración para la defensa.'),(28,5,3,4,3,'2026-11-11','Seguimiento formativo - demo',88.00,100.00,'Evaluación de demostración para la defensa.'),(29,5,4,5,1,'2026-11-12','Seguimiento formativo - demo',89.00,100.00,'Evaluación de demostración para la defensa.'),(30,5,5,6,2,'2026-11-03','Seguimiento formativo - demo',90.00,100.00,'Evaluación de demostración para la defensa.'),(31,5,8,9,2,'2026-11-06','Seguimiento formativo - demo',93.00,100.00,'Evaluación de demostración para la defensa.'),(33,1,4,23,1,'2026-10-05','Comprensión lectora',80.00,100.00,'Buen avance en comprensión de textos.'),(34,1,4,25,1,'2026-10-19','Matemáticas',70.00,100.00,'Necesita continuar practicando operaciones.'),(35,8,12,17,3,'2026-10-03','Participación',85.00,100.00,'Presenta interés en desarrollar su emprendimiento.'),(36,12,12,22,3,'2026-11-07','Presentación de proyecto',90.00,100.00,'Expone sus ideas con seguridad.'),(37,15,6,NULL,1,'2026-06-03','Trabajo práctico',88.00,100.00,'Buen desempeño en el trabajo manual.'),(38,3,9,NULL,3,'2026-07-08','Computación básica',85.00,100.00,'Maneja correctamente las herramientas digitales.'),(39,9,11,27,3,'2026-10-10','Participación deportiva',90.00,100.00,'Participa activamente en las actividades deportivas.');
/*!40000 ALTER TABLE `evaluacion` ENABLE KEYS */;
UNLOCK TABLES;

  
                                        
  

DROP TABLE IF EXISTS `habilidad`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `habilidad` (
  `id_habilidad` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `descripcion` text COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`id_habilidad`),
  UNIQUE KEY `nombre` (`nombre`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                     
  

LOCK TABLES `habilidad` WRITE;
/*!40000 ALTER TABLE `habilidad` DISABLE KEYS */;
INSERT INTO `habilidad` VALUES (1,'Comunicación','Capacidad para expresar ideas y comunicarse con otras personas.'),(2,'Trabajo en equipo','Capacidad para colaborar y trabajar con otras personas.'),(3,'Creatividad','Capacidad para crear ideas y soluciones nuevas.'),(4,'Lectura y escritura','Habilidad para leer, comprender y redactar textos.'),(5,'Pensamiento matemático','Capacidad para resolver operaciones y problemas matemáticos.'),(6,'Manejo de herramientas digitales','Uso básico de computadoras y herramientas digitales.'),(7,'Coordinación motriz','Capacidad para realizar movimientos y actividades físicas.'),(8,'Emprendimiento','Capacidad para planificar y desarrollar ideas de negocio.');
/*!40000 ALTER TABLE `habilidad` ENABLE KEYS */;
UNLOCK TABLES;

  
                                            
  

DROP TABLE IF EXISTS `inscripciones`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inscripciones` (
  `id_inscripcion` int NOT NULL AUTO_INCREMENT,
  `fecha_inscripcion` date NOT NULL,
  `id_estudiante` int NOT NULL,
  `id_curso` int NOT NULL,
  PRIMARY KEY (`id_inscripcion`),
  UNIQUE KEY `id_estudiante` (`id_estudiante`,`id_curso`),
  KEY `id_curso` (`id_curso`),
  CONSTRAINT `inscripciones_ibfk_1` FOREIGN KEY (`id_estudiante`) REFERENCES `estudiante` (`id_estudiante`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `inscripciones_ibfk_2` FOREIGN KEY (`id_curso`) REFERENCES `curso` (`id_curso`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=53 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                         
  

LOCK TABLES `inscripciones` WRITE;
/*!40000 ALTER TABLE `inscripciones` DISABLE KEYS */;
INSERT INTO `inscripciones` VALUES (1,'2026-10-01',5,1),(2,'2026-10-01',4,1),(3,'2026-10-01',3,1),(4,'2026-10-01',2,1),(5,'2026-10-01',1,1),(6,'2026-10-01',5,2),(7,'2026-10-01',4,2),(8,'2026-10-01',3,2),(9,'2026-10-01',2,2),(10,'2026-10-01',1,2),(11,'2026-10-01',5,3),(12,'2026-10-01',4,3),(13,'2026-10-01',3,3),(14,'2026-10-01',2,3),(15,'2026-10-01',1,3),(16,'2026-10-01',5,4),(17,'2026-10-01',4,4),(18,'2026-10-01',3,4),(19,'2026-10-01',2,4),(20,'2026-10-01',1,4),(21,'2026-10-01',5,5),(22,'2026-10-01',4,5),(23,'2026-10-01',3,5),(24,'2026-10-01',2,5),(25,'2026-10-01',1,5),(26,'2026-10-01',5,8),(27,'2026-10-01',4,8),(28,'2026-10-01',3,8),(29,'2026-10-01',2,8),(30,'2026-10-01',1,8),(32,'2026-02-06',14,4),(33,'2026-02-27',13,5),(34,'2026-03-02',7,6),(35,'2026-03-03',15,6),(36,'2026-03-04',17,6),(37,'2026-03-05',4,7),(38,'2026-03-06',12,7),(39,'2026-03-09',16,7),(40,'2026-04-01',10,8),(41,'2026-04-02',18,8),(42,'2026-04-07',3,9),(43,'2026-04-08',8,9),(44,'2026-04-09',19,9),(45,'2026-04-28',2,10),(46,'2026-04-29',6,10),(47,'2026-05-05',5,11),(48,'2026-05-06',9,11),(49,'2026-07-28',8,12),(50,'2026-07-29',12,12),(51,'2026-07-30',22,12);
/*!40000 ALTER TABLE `inscripciones` ENABLE KEYS */;
UNLOCK TABLES;

  
                                           
  

DROP TABLE IF EXISTS `notificacion`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `notificacion` (
  `id_notificacion` int NOT NULL AUTO_INCREMENT,
  `uuid_evento` char(36) COLLATE utf8mb4_unicode_ci NOT NULL,
  `id_usuario_destino` int NOT NULL,
  `tipo` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL,
  `titulo` varchar(120) COLLATE utf8mb4_unicode_ci NOT NULL,
  `mensaje` varchar(500) COLLATE utf8mb4_unicode_ci NOT NULL,
  `fecha` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `leida` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id_notificacion`),
  UNIQUE KEY `uq_notificacion_destino_evento` (`id_usuario_destino`,`uuid_evento`),
  KEY `idx_notificacion_usuario_estado_fecha` (`id_usuario_destino`,`leida`,`fecha`),
  CONSTRAINT `fk_notificacion_usuario` FOREIGN KEY (`id_usuario_destino`) REFERENCES `usuario` (`id_usuario`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                        
  

LOCK TABLES `notificacion` WRITE;
/*!40000 ALTER TABLE `notificacion` DISABLE KEYS */;
/*!40000 ALTER TABLE `notificacion` ENABLE KEYS */;
UNLOCK TABLES;

  
                                          
  

DROP TABLE IF EXISTS `observacion`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `observacion` (
  `id_observacion` int NOT NULL AUTO_INCREMENT,
  `fecha` date NOT NULL,
  `comentario` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `id_estudiante` int NOT NULL,
  `id_usuario` int NOT NULL,
  `id_curso` int DEFAULT NULL,
  PRIMARY KEY (`id_observacion`),
  KEY `id_estudiante` (`id_estudiante`),
  KEY `id_usuario` (`id_usuario`),
  KEY `idx_observacion_curso` (`id_curso`),
  CONSTRAINT `observacion_ibfk_1` FOREIGN KEY (`id_estudiante`) REFERENCES `estudiante` (`id_estudiante`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `observacion_ibfk_2` FOREIGN KEY (`id_usuario`) REFERENCES `usuario` (`id_usuario`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `observacion_ibfk_3` FOREIGN KEY (`id_curso`) REFERENCES `curso` (`id_curso`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                       
  

LOCK TABLES `observacion` WRITE;
/*!40000 ALTER TABLE `observacion` DISABLE KEYS */;
INSERT INTO `observacion` VALUES (1,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',1,1,1),(2,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',1,2,2),(3,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',1,3,3),(4,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',1,1,4),(5,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',1,2,5),(6,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',1,2,8),(7,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',2,1,1),(8,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',2,2,2),(9,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',2,3,3),(10,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',2,1,4),(11,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',2,2,5),(12,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',2,2,8),(13,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',3,1,1),(14,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',3,2,2),(15,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',3,3,3),(16,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',3,1,4),(17,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',3,2,5),(18,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',3,2,8),(19,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',4,1,1),(20,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',4,2,2),(21,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',4,3,3),(22,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',4,1,4),(23,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',4,2,5),(24,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',4,2,8),(25,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',5,1,1),(26,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',5,2,2),(27,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',5,3,3),(28,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',5,1,4),(29,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',5,2,5),(30,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',5,2,8),(32,'2026-03-13','Se integra con entusiasmo al taller de panadería y muestra buena disposición para el trabajo en grupo.',2,2,5),(33,'2026-03-20','Presentó dificultades para asistir con regularidad por responsabilidades laborales familiares; se coordinó con la trabajadora social.',7,1,6),(34,'2026-04-08','Avanzó notablemente en lectura y escritura; se recomienda continuar con el refuerzo de matemáticas.',1,1,4),(35,'2026-04-15','Participa activamente en el taller de arte y expresa sus emociones con mayor confianza.',4,1,7),(36,'2026-04-22','La familia requiere apoyo con documentación de identidad para completar su inscripción escolar.',14,1,4),(37,'2026-05-06','Muestra interés por la música y practica el charango fuera del horario del taller.',10,2,8),(38,'2026-05-20','Se observa mejora en su autoestima y en la relación con sus compañeros durante las actividades deportivas.',9,3,11),(39,'2026-06-03','Cumple con las normas de higiene y seguridad del taller de carpintería; buen desempeño manual.',15,1,6),(40,'2026-06-17','Se conversó con la madre sobre la importancia de la asistencia continua al apoyo escolar.',5,1,4),(41,'2026-07-08','Finalizó el módulo básico de computación y ya utiliza el correo electrónico para tareas escolares.',3,3,9),(42,'2026-08-12','Inició el taller de emprendimiento con una idea de venta de repostería; requiere acompañamiento en costos.',8,3,12),(43,'2026-09-09','Participó en la feria de emprendimientos de la Fundación y presentó su producto con seguridad.',12,3,12),(44,'2026-09-23','Se encuentra en seguimiento psicológico por duelo familiar; asiste con regularidad y muestra apertura al diálogo.',22,1,NULL),(45,'2026-10-14','Colabora con el orden y la limpieza del espacio del taller; se destaca su compañerismo.',19,2,10),(46,'2026-11-04','Cerró el año con asistencia constante y mejoras en sus calificaciones escolares; se sugiere continuar en 2027.',1,1,4),(47,'2026-11-26','hoy salio de clase sin permiso',6,4,10),(48,'2026-11-27','no asistio a clases',17,4,6),(49,'2026-11-23','no vino a la clase',4,4,3),(50,'2026-11-30','No vino prescensialmente por paro de transporte',17,4,6);
/*!40000 ALTER TABLE `observacion` ENABLE KEYS */;
UNLOCK TABLES;

  
                                      
  

DROP TABLE IF EXISTS `usuario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuario` (
  `id_usuario` int NOT NULL AUTO_INCREMENT,
  `uuid_usuario` char(36) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nombre` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `apellido` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `correo` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `contrasena` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `rol` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'docente',
  PRIMARY KEY (`id_usuario`),
  UNIQUE KEY `uq_usuario_uuid` (`uuid_usuario`),
  UNIQUE KEY `uq_usuario_correo` (`correo`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                   
  

LOCK TABLES `usuario` WRITE;
/*!40000 ALTER TABLE `usuario` DISABLE KEYS */;
INSERT INTO `usuario` VALUES (1,'7df21f83-ee9c-11f1-918a-00155dc38bec','Lucía Fernanda','Paredes Rojas','lucia.paredes.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$sRHzHLUuvODcBwnSCXR4qA==$MrxdGiq8MPjnZopvWBl28MDKoXG7mLXBdBYBu0RGSZs=','docente'),(2,'7df2776d-ee9c-11f1-918a-00155dc38bec','Diego Marcelo','Rojas Alarcón','diego.rojas.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$FfiaTT7/fYoszvphpObHwQ==$TnrCNqEy5ehZG6ZiIXumPe2K7o6+FYI3jWNCaDcqUFE=','docente'),(3,'7df27b9a-ee9c-11f1-918a-00155dc38bec','Valeria Natalia','Flores Quispe','valeria.flores.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$SfcoPWLIUyXDTV5b5PJsxA==$UK8HRiOzcH1hZ8lZx8TqlSGRMmP5StvL9fbdx+qT714=','docente'),(4,'7df27d83-ee9c-11f1-918a-00155dc38bec','Oscar','Bustamante Zurita','oscar.bustamante@estrellasenlacalle.org','pbkdf2-sha256$210000$4FyiwWU1YCYpg6OzSCAwEw==$lrg0uGpUL91NxQK3xHlmZVlQj/FhhOIYWN0uX0KaIos=','admin'),(5,'7df284c7-ee9c-11f1-918a-00155dc38bec','jenny','borda','jennyborda@gmail.com','pbkdf2-sha256$210000$c+GhOOjSYtFZnSshPVnNCA==$XXNsACtNxr1IEy5wiMD7LKtlqtXprp6iGSC3jcxc4rY=','docente'),(6,'d03ae6d3-3e9f-4da5-b519-39fbfe2e7d75','Isaias','Adrian','Isaias@gmail.com','pbkdf2-sha256$210000$SxTAPuR4mSmCbexkdJBvCA==$jyjlDv/d39jQPOOcEfBgrFG6waGWUn7kI19ZSNS1KtQ=','docente');
/*!40000 ALTER TABLE `usuario` ENABLE KEYS */;
UNLOCK TABLES;

  
                                                              
  

DROP TABLE IF EXISTS `vw_alertas_inasistencia`;
/*!50001 DROP VIEW IF EXISTS `vw_alertas_inasistencia`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_alertas_inasistencia` AS SELECT 
 1 AS `id_estudiante`,
 1 AS `codigo_estudiante`,
 1 AS `nombre`,
 1 AS `apellido`,
 1 AS `id_curso`,
 1 AS `curso`,
 1 AS `cantidad_inasistencias`,
 1 AS `estado_alerta`*/;
SET character_set_client = @saved_cs_client;

  
                                                       
  

DROP TABLE IF EXISTS `vw_inasistencias`;
/*!50001 DROP VIEW IF EXISTS `vw_inasistencias`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_inasistencias` AS SELECT 
 1 AS `id_estudiante`,
 1 AS `codigo_estudiante`,
 1 AS `nombre`,
 1 AS `apellido`,
 1 AS `id_curso`,
 1 AS `curso`,
 1 AS `cantidad_inasistencias`*/;
SET character_set_client = @saved_cs_client;

  
                                                               
  

DROP TABLE IF EXISTS `vw_porcentaje_asistencia`;
/*!50001 DROP VIEW IF EXISTS `vw_porcentaje_asistencia`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_porcentaje_asistencia` AS SELECT 
 1 AS `id_estudiante`,
 1 AS `codigo_estudiante`,
 1 AS `nombre`,
 1 AS `apellido`,
 1 AS `id_curso`,
 1 AS `curso`,
 1 AS `total_registros`,
 1 AS `asistencias`,
 1 AS `inasistencias`,
 1 AS `porcentaje_asistencia`*/;
SET character_set_client = @saved_cs_client;

  
                                                            
  

DROP TABLE IF EXISTS `vw_progreso_educativo`;
/*!50001 DROP VIEW IF EXISTS `vw_progreso_educativo`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_progreso_educativo` AS SELECT 
 1 AS `id_estudiante`,
 1 AS `codigo_estudiante`,
 1 AS `nombre`,
 1 AS `apellido`,
 1 AS `id_curso`,
 1 AS `curso`,
 1 AS `fecha_inicial`,
 1 AS `calificacion_inicial`,
 1 AS `fecha_actual`,
 1 AS `calificacion_actual`,
 1 AS `progreso`*/;
SET character_set_client = @saved_cs_client;

  
                                         
  

  
                                           
  

  
                               
  

USE `sos_star`;

  
                                                          
  

/*!50001 DROP VIEW IF EXISTS `vw_alertas_inasistencia`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_alertas_inasistencia` AS select `i`.`id_estudiante` AS `id_estudiante`,`i`.`codigo_estudiante` AS `codigo_estudiante`,`i`.`nombre` AS `nombre`,`i`.`apellido` AS `apellido`,`i`.`id_curso` AS `id_curso`,`i`.`curso` AS `curso`,`i`.`cantidad_inasistencias` AS `cantidad_inasistencias`,(case when (`i`.`cantidad_inasistencias` >= 3) then 'ALERTA' else 'SIN ALERTA' end) AS `estado_alerta` from `vw_inasistencias` `i` where (`i`.`cantidad_inasistencias` >= 3) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

  
                                                   
  

/*!50001 DROP VIEW IF EXISTS `vw_inasistencias`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_inasistencias` AS select `e`.`id_estudiante` AS `id_estudiante`,`e`.`codigo_estudiante` AS `codigo_estudiante`,`e`.`nombre` AS `nombre`,`e`.`apellido` AS `apellido`,`c`.`id_curso` AS `id_curso`,`c`.`nombre` AS `curso`,count(`a`.`id_asistencia`) AS `cantidad_inasistencias` from ((`estudiante` `e` join `asistencia` `a` on((`e`.`id_estudiante` = `a`.`id_estudiante`))) join `curso` `c` on((`a`.`id_curso` = `c`.`id_curso`))) where (`a`.`estado` = 'no asistio') group by `e`.`id_estudiante`,`e`.`codigo_estudiante`,`e`.`nombre`,`e`.`apellido`,`c`.`id_curso`,`c`.`nombre` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

  
                                                           
  

/*!50001 DROP VIEW IF EXISTS `vw_porcentaje_asistencia`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_porcentaje_asistencia` AS select `e`.`id_estudiante` AS `id_estudiante`,`e`.`codigo_estudiante` AS `codigo_estudiante`,`e`.`nombre` AS `nombre`,`e`.`apellido` AS `apellido`,`c`.`id_curso` AS `id_curso`,`c`.`nombre` AS `curso`,count(`a`.`id_asistencia`) AS `total_registros`,sum((case when (`a`.`estado` = 'asistio') then 1 else 0 end)) AS `asistencias`,sum((case when (`a`.`estado` = 'no asistio') then 1 else 0 end)) AS `inasistencias`,round(((sum((case when (`a`.`estado` = 'asistio') then 1 else 0 end)) * 100.0) / nullif(count(`a`.`id_asistencia`),0)),2) AS `porcentaje_asistencia` from ((`estudiante` `e` join `asistencia` `a` on((`e`.`id_estudiante` = `a`.`id_estudiante`))) join `curso` `c` on((`a`.`id_curso` = `c`.`id_curso`))) group by `e`.`id_estudiante`,`e`.`codigo_estudiante`,`e`.`nombre`,`e`.`apellido`,`c`.`id_curso`,`c`.`nombre` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

  
                                                        
  

/*!50001 DROP VIEW IF EXISTS `vw_progreso_educativo`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_progreso_educativo` AS select `e`.`id_estudiante` AS `id_estudiante`,`e`.`codigo_estudiante` AS `codigo_estudiante`,`e`.`nombre` AS `nombre`,`e`.`apellido` AS `apellido`,`c`.`id_curso` AS `id_curso`,`c`.`nombre` AS `curso`,`inicial`.`fecha` AS `fecha_inicial`,`inicial`.`puntaje` AS `calificacion_inicial`,`actual`.`fecha` AS `fecha_actual`,`actual`.`puntaje` AS `calificacion_actual`,round((`actual`.`puntaje` - `inicial`.`puntaje`),2) AS `progreso` from (((`estudiante` `e` join `curso` `c` on(exists(select 1 from `evaluacion` `ev` where ((`ev`.`id_estudiante` = `e`.`id_estudiante`) and (`ev`.`id_curso` = `c`.`id_curso`))))) join `evaluacion` `inicial` on(((`inicial`.`id_estudiante` = `e`.`id_estudiante`) and (`inicial`.`id_curso` = `c`.`id_curso`)))) join `evaluacion` `actual` on(((`actual`.`id_estudiante` = `e`.`id_estudiante`) and (`actual`.`id_curso` = `c`.`id_curso`)))) where (exists(select 1 from `evaluacion` `anterior` where ((`anterior`.`id_estudiante` = `inicial`.`id_estudiante`) and (`anterior`.`id_curso` = `inicial`.`id_curso`) and ((`anterior`.`fecha` < `inicial`.`fecha`) or ((`anterior`.`fecha` = `inicial`.`fecha`) and (`anterior`.`id_evaluacion` < `inicial`.`id_evaluacion`))))) is false and exists(select 1 from `evaluacion` `posterior` where ((`posterior`.`id_estudiante` = `actual`.`id_estudiante`) and (`posterior`.`id_curso` = `actual`.`id_curso`) and ((`posterior`.`fecha` > `actual`.`fecha`) or ((`posterior`.`fecha` = `actual`.`fecha`) and (`posterior`.`id_evaluacion` > `actual`.`id_evaluacion`))))) is false) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

                                        
