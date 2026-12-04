                                                      
  
                                        
                                                         
                 	     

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
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                     
  

LOCK TABLES `actividad` WRITE;
/*!40000 ALTER TABLE `actividad` DISABLE KEYS */;
INSERT INTO `actividad` VALUES (1,'Huerto demostrativo','Siembra, cuidado de cultivos y observación del crecimiento.','2026-11-20',2),(2,'Clase demo: Apoyo en humanidades','Actividad de demostración para mostrar el historial del curso.','2026-11-04',1),(3,'Clase demo: Producción agrícola','Actividad de demostración para mostrar el historial del curso.','2026-11-04',2),(4,'Clase demo: Prevención y salud','Actividad de demostración para mostrar el historial del curso.','2026-11-04',3),(5,'Clase demo: Apoyo escolar y nivelación primaria','Actividad de demostración para mostrar el historial del curso.','2026-11-04',4),(6,'Clase demo: Taller de panadería y repostería','Actividad de demostración para mostrar el historial del curso.','2026-11-04',5),(7,'Clase demo: Taller de carpintería básica','Actividad de demostración para mostrar el historial del curso.','2026-11-04',6),(8,'Clase demo: Taller de arte, pintura y muralismo','Actividad de demostración para mostrar el historial del curso.','2026-11-04',7),(9,'Clase demo: Taller de música: charango y guitarra','Actividad de demostración para mostrar el historial del curso.','2026-11-04',8),(10,'Clase demo: Alfabetización digital y computación básica','Actividad de demostración para mostrar el historial del curso.','2026-11-04',9),(11,'Clase demo: Taller de tejido y manualidades','Actividad de demostración para mostrar el historial del curso.','2026-11-04',10),(12,'Clase demo: Fútbol y deporte recreativo','Actividad de demostración para mostrar el historial del curso.','2026-11-04',11),(13,'Clase demo: Taller de emprendimiento y habilidades para la vida','Actividad de demostración para mostrar el historial del curso.','2026-11-04',12);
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
) ENGINE=InnoDB AUTO_INCREMENT=261 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                      
  

LOCK TABLES `asistencia` WRITE;
/*!40000 ALTER TABLE `asistencia` DISABLE KEYS */;
INSERT INTO `asistencia` VALUES (1,'2026-10-28','asistio',5,8,9),(2,'2026-10-28','asistio',5,5,6),(3,'2026-10-28','asistio',5,4,5),(4,'2026-10-28','asistio',5,3,4),(5,'2026-10-28','no asistio',5,2,1),(6,'2026-10-28','asistio',5,1,2),(7,'2026-10-28','no asistio',4,8,9),(8,'2026-10-28','asistio',4,5,6),(9,'2026-10-28','asistio',4,4,5),(10,'2026-10-28','no asistio',4,3,4),(11,'2026-10-28','asistio',4,2,1),(12,'2026-10-28','asistio',4,1,2),(13,'2026-10-28','asistio',3,8,9),(14,'2026-10-28','asistio',3,5,6),(15,'2026-10-28','no asistio',3,4,5),(16,'2026-10-28','asistio',3,3,4),(17,'2026-10-28','asistio',3,2,1),(18,'2026-10-28','asistio',3,1,2),(19,'2026-10-28','asistio',2,8,9),(20,'2026-10-28','no asistio',2,5,6),(21,'2026-10-28','asistio',2,4,5),(22,'2026-10-28','asistio',2,3,4),(23,'2026-10-28','asistio',2,2,1),(24,'2026-10-28','asistio',2,1,2),(25,'2026-10-28','asistio',1,8,9),(26,'2026-10-28','asistio',1,5,6),(27,'2026-10-28','asistio',1,4,5),(28,'2026-10-28','asistio',1,3,4),(29,'2026-10-28','asistio',1,2,1),(30,'2026-10-28','no asistio',1,1,2),(31,'2026-11-04','asistio',5,8,9),(32,'2026-11-04','asistio',5,5,6),(33,'2026-11-04','asistio',5,4,5),(34,'2026-11-04','asistio',5,3,4),(35,'2026-11-04','asistio',5,2,1),(36,'2026-11-04','no asistio',5,1,2),(37,'2026-11-04','asistio',4,8,9),(38,'2026-11-04','asistio',4,5,6),(39,'2026-11-04','asistio',4,4,5),(40,'2026-11-04','asistio',4,3,4),(41,'2026-11-04','no asistio',4,2,1),(42,'2026-11-04','asistio',4,1,2),(43,'2026-11-04','no asistio',3,8,9),(44,'2026-11-04','asistio',3,5,6),(45,'2026-11-04','asistio',3,4,5),(46,'2026-11-04','no asistio',3,3,4),(47,'2026-11-04','asistio',3,2,1),(48,'2026-11-04','asistio',3,1,2),(49,'2026-11-04','asistio',2,8,9),(50,'2026-11-04','asistio',2,5,6),(51,'2026-11-04','no asistio',2,4,5),(52,'2026-11-04','asistio',2,3,4),(53,'2026-11-04','asistio',2,2,1),(54,'2026-11-04','asistio',2,1,2),(55,'2026-11-04','asistio',1,8,9),(56,'2026-11-04','no asistio',1,5,6),(57,'2026-11-04','asistio',1,4,5),(58,'2026-11-04','asistio',1,3,4),(59,'2026-11-04','asistio',1,2,1),(60,'2026-11-04','asistio',1,1,2),(61,'2026-11-11','asistio',5,8,9),(62,'2026-11-11','asistio',5,5,6),(63,'2026-11-11','no asistio',5,4,5),(64,'2026-11-11','asistio',5,3,4),(65,'2026-11-11','asistio',5,2,1),(66,'2026-11-11','asistio',5,1,2),(67,'2026-11-11','asistio',4,8,9),(68,'2026-11-11','no asistio',4,5,6),(69,'2026-11-11','asistio',4,4,5),(70,'2026-11-11','asistio',4,3,4),(71,'2026-11-11','asistio',4,2,1),(72,'2026-11-11','asistio',4,1,2),(73,'2026-11-11','asistio',3,8,9),(74,'2026-11-11','asistio',3,5,6),(75,'2026-11-11','asistio',3,4,5),(76,'2026-11-11','asistio',3,3,4),(77,'2026-11-11','asistio',3,2,1),(78,'2026-11-11','no asistio',3,1,2),(79,'2026-11-11','asistio',2,8,9),(80,'2026-11-11','asistio',2,5,6),(81,'2026-11-11','asistio',2,4,5),(82,'2026-11-11','asistio',2,3,4),(83,'2026-11-11','no asistio',2,2,1),(84,'2026-11-11','asistio',2,1,2),(85,'2026-11-11','no asistio',1,8,9),(86,'2026-11-11','asistio',1,5,6),(87,'2026-11-11','asistio',1,4,5),(88,'2026-11-11','no asistio',1,3,4),(89,'2026-11-11','asistio',1,2,1),(90,'2026-11-11','asistio',1,1,2),(91,'2026-11-18','asistio',5,8,9),(92,'2026-11-18','asistio',5,5,6),(93,'2026-11-18','asistio',5,4,5),(94,'2026-11-18','asistio',5,3,4),(95,'2026-11-18','no asistio',5,2,1),(96,'2026-11-18','asistio',5,1,2),(97,'2026-11-18','no asistio',4,8,9),(98,'2026-11-18','asistio',4,5,6),(99,'2026-11-18','asistio',4,4,5),(100,'2026-11-18','no asistio',4,3,4),(101,'2026-11-18','asistio',4,2,1),(102,'2026-11-18','asistio',4,1,2),(103,'2026-11-18','asistio',3,8,9),(104,'2026-11-18','asistio',3,5,6),(105,'2026-11-18','no asistio',3,4,5),(106,'2026-11-18','asistio',3,3,4),(107,'2026-11-18','asistio',3,2,1),(108,'2026-11-18','asistio',3,1,2),(109,'2026-11-18','asistio',2,8,9),(110,'2026-11-18','no asistio',2,5,6),(111,'2026-11-18','asistio',2,4,5),(112,'2026-11-18','asistio',2,3,4),(113,'2026-11-18','asistio',2,2,1),(114,'2026-11-18','asistio',2,1,2),(115,'2026-11-18','asistio',1,8,9),(116,'2026-11-18','asistio',1,5,6),(117,'2026-11-18','asistio',1,4,5),(118,'2026-11-18','asistio',1,3,4),(119,'2026-11-18','asistio',1,2,1),(120,'2026-11-18','no asistio',1,1,2),(121,'2026-11-25','asistio',5,8,9),(122,'2026-11-25','no asistio',5,5,6),(123,'2026-11-25','asistio',5,4,5),(124,'2026-11-25','asistio',5,3,4),(125,'2026-11-25','asistio',5,2,1),(126,'2026-11-25','asistio',5,1,2),(127,'2026-11-25','asistio',4,8,9),(128,'2026-11-25','asistio',4,5,6),(129,'2026-11-25','asistio',4,4,5),(130,'2026-11-25','asistio',4,3,4),(131,'2026-11-25','asistio',4,2,1),(132,'2026-11-25','no asistio',4,1,2),(133,'2026-11-25','asistio',3,8,9),(134,'2026-11-25','asistio',3,5,6),(135,'2026-11-25','asistio',3,4,5),(136,'2026-11-25','asistio',3,3,4),(137,'2026-11-25','no asistio',3,2,1),(138,'2026-11-25','asistio',3,1,2),(139,'2026-11-25','no asistio',2,8,9),(140,'2026-11-25','asistio',2,5,6),(141,'2026-11-25','asistio',2,4,5),(142,'2026-11-25','no asistio',2,3,4),(143,'2026-11-25','asistio',2,2,1),(144,'2026-11-25','asistio',2,1,2),(145,'2026-11-25','asistio',1,8,9),(146,'2026-11-25','asistio',1,5,6),(147,'2026-11-25','no asistio',1,4,5),(148,'2026-11-25','asistio',1,3,4),(149,'2026-11-25','asistio',1,2,1),(150,'2026-11-25','asistio',1,1,2),(256,'2026-11-27','asistio',2,1,NULL),(257,'2026-11-27','asistio',5,1,NULL),(258,'2026-11-27','asistio',3,1,NULL),(259,'2026-11-27','asistio',1,1,NULL),(260,'2026-11-27','no asistio',4,1,NULL);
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
  KEY `idx_curso_docente` (`id_docente`),
  CONSTRAINT `curso_ibfk_docente` FOREIGN KEY (`id_docente`) REFERENCES `usuario` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                 
  

LOCK TABLES `curso` WRITE;
/*!40000 ALTER TABLE `curso` DISABLE KEYS */;
INSERT INTO `curso` VALUES (1,'Apoyo en humanidades',NULL,'Lectura, escritura, comunicación y acompañamiento académico.',1),(2,'Producción agrícola',NULL,'Huertos, cultivo sostenible y producción de alimentos.',2),(3,'Prevención y salud',NULL,'Autocuidado, prevención y hábitos saludables.',3),(4,'Apoyo escolar y nivelación primaria',NULL,'Refuerzo en lectura, escritura y matemáticas.',1),(5,'Taller de panadería y repostería',NULL,'Preparación de alimentos, pastelería e higiene.',2),(6,'Taller de carpintería básica',NULL,'Herramientas, seguridad y proyectos manuales.',1),(7,'Taller de arte, pintura y muralismo',NULL,'Expresión artística y trabajo colaborativo.',1),(8,'Taller de música: charango y guitarra',NULL,'Ritmo, práctica instrumental y ensamble.',2),(9,'Alfabetización digital y computación básica',NULL,'Uso seguro de herramientas digitales.',3),(10,'Taller de tejido y manualidades',NULL,'Técnicas textiles y creatividad.',2),(11,'Fútbol y deporte recreativo',NULL,'Actividad física, convivencia y juego limpio.',3),(12,'Taller de emprendimiento y habilidades para la vida',NULL,'Planificación, costos y habilidades de emprendimiento.',3);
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
  PRIMARY KEY (`id_estudiante`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                      
  

LOCK TABLES `estudiante` WRITE;
/*!40000 ALTER TABLE `estudiante` DISABLE KEYS */;
INSERT INTO `estudiante` VALUES (1,'SOS-00001','Luis Fernando','Quispe Mamani','70010001','Zona Central'),(2,'SOS-00002','María Elena','Choquehuanca Flores','70010002','Villa Esperanza'),(3,'SOS-00003','José Miguel','Condori Huanca','70010003','Barrio Norte'),(4,'SOS-00004','Nayra Alejandra','Ticona Vargas','70010004','Villa Fátima'),(5,'SOS-00005','Juan Carlos','Colque Ramos','70010005','Plan 3000');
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                                
  

LOCK TABLES `estudiante_habilidad` WRITE;
/*!40000 ALTER TABLE `estudiante_habilidad` DISABLE KEYS */;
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
) ENGINE=InnoDB AUTO_INCREMENT=33 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                      
  

LOCK TABLES `evaluacion` WRITE;
/*!40000 ALTER TABLE `evaluacion` DISABLE KEYS */;
INSERT INTO `evaluacion` VALUES (2,1,1,2,1,'2026-11-05','Seguimiento formativo - demo',74.00,100.00,'Evaluación de demostración para la defensa.'),(3,1,2,1,2,'2026-11-06','Seguimiento formativo - demo',75.00,100.00,'Evaluación de demostración para la defensa.'),(4,1,3,4,3,'2026-11-07','Seguimiento formativo - demo',76.00,100.00,'Evaluación de demostración para la defensa.'),(5,1,4,5,1,'2026-11-08','Seguimiento formativo - demo',77.00,100.00,'Evaluación de demostración para la defensa.'),(6,1,5,6,2,'2026-11-09','Seguimiento formativo - demo',78.00,100.00,'Evaluación de demostración para la defensa.'),(7,1,8,9,2,'2026-11-12','Seguimiento formativo - demo',81.00,100.00,'Evaluación de demostración para la defensa.'),(8,2,1,2,1,'2026-11-06','Seguimiento formativo - demo',77.00,100.00,'Evaluación de demostración para la defensa.'),(9,2,2,1,2,'2026-11-07','Seguimiento formativo - demo',78.00,100.00,'Evaluación de demostración para la defensa.'),(10,2,3,4,3,'2026-11-08','Seguimiento formativo - demo',79.00,100.00,'Evaluación de demostración para la defensa.'),(11,2,4,5,1,'2026-11-09','Seguimiento formativo - demo',80.00,100.00,'Evaluación de demostración para la defensa.'),(12,2,5,6,2,'2026-11-10','Seguimiento formativo - demo',81.00,100.00,'Evaluación de demostración para la defensa.'),(13,2,8,9,2,'2026-11-03','Seguimiento formativo - demo',84.00,100.00,'Evaluación de demostración para la defensa.'),(14,3,1,2,1,'2026-11-07','Seguimiento formativo - demo',80.00,100.00,'Evaluación de demostración para la defensa.'),(15,3,2,1,2,'2026-11-08','Seguimiento formativo - demo',81.00,100.00,'Evaluación de demostración para la defensa.'),(16,3,3,4,3,'2026-11-09','Seguimiento formativo - demo',82.00,100.00,'Evaluación de demostración para la defensa.'),(17,3,4,5,1,'2026-11-10','Seguimiento formativo - demo',83.00,100.00,'Evaluación de demostración para la defensa.'),(18,3,5,6,2,'2026-11-11','Seguimiento formativo - demo',84.00,100.00,'Evaluación de demostración para la defensa.'),(19,3,8,9,2,'2026-11-04','Seguimiento formativo - demo',87.00,100.00,'Evaluación de demostración para la defensa.'),(20,4,1,2,1,'2026-11-08','Seguimiento formativo - demo',83.00,100.00,'Evaluación de demostración para la defensa.'),(21,4,2,1,2,'2026-11-09','Seguimiento formativo - demo',84.00,100.00,'Evaluación de demostración para la defensa.'),(22,4,3,4,3,'2026-11-10','Seguimiento formativo - demo',85.00,100.00,'Evaluación de demostración para la defensa.'),(23,4,4,5,1,'2026-11-11','Seguimiento formativo - demo',86.00,100.00,'Evaluación de demostración para la defensa.'),(24,4,5,6,2,'2026-11-12','Seguimiento formativo - demo',87.00,100.00,'Evaluación de demostración para la defensa.'),(25,4,8,9,2,'2026-11-05','Seguimiento formativo - demo',90.00,100.00,'Evaluación de demostración para la defensa.'),(26,5,1,2,1,'2026-11-09','Seguimiento formativo - demo',86.00,100.00,'Evaluación de demostración para la defensa.'),(27,5,2,1,2,'2026-11-10','Seguimiento formativo - demo',87.00,100.00,'Evaluación de demostración para la defensa.'),(28,5,3,4,3,'2026-11-11','Seguimiento formativo - demo',88.00,100.00,'Evaluación de demostración para la defensa.'),(29,5,4,5,1,'2026-11-12','Seguimiento formativo - demo',89.00,100.00,'Evaluación de demostración para la defensa.'),(30,5,5,6,2,'2026-11-03','Seguimiento formativo - demo',90.00,100.00,'Evaluación de demostración para la defensa.'),(31,5,8,9,2,'2026-11-06','Seguimiento formativo - demo',93.00,100.00,'Evaluación de demostración para la defensa.');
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                     
  

LOCK TABLES `habilidad` WRITE;
/*!40000 ALTER TABLE `habilidad` DISABLE KEYS */;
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
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                         
  

LOCK TABLES `inscripciones` WRITE;
/*!40000 ALTER TABLE `inscripciones` DISABLE KEYS */;
INSERT INTO `inscripciones` VALUES (1,'2026-10-01',5,1),(2,'2026-10-01',4,1),(3,'2026-10-01',3,1),(4,'2026-10-01',2,1),(5,'2026-10-01',1,1),(6,'2026-10-01',5,2),(7,'2026-10-01',4,2),(8,'2026-10-01',3,2),(9,'2026-10-01',2,2),(10,'2026-10-01',1,2),(11,'2026-10-01',5,3),(12,'2026-10-01',4,3),(13,'2026-10-01',3,3),(14,'2026-10-01',2,3),(15,'2026-10-01',1,3),(16,'2026-10-01',5,4),(17,'2026-10-01',4,4),(18,'2026-10-01',3,4),(19,'2026-10-01',2,4),(20,'2026-10-01',1,4),(21,'2026-10-01',5,5),(22,'2026-10-01',4,5),(23,'2026-10-01',3,5),(24,'2026-10-01',2,5),(25,'2026-10-01',1,5),(26,'2026-10-01',5,8),(27,'2026-10-01',4,8),(28,'2026-10-01',3,8),(29,'2026-10-01',2,8),(30,'2026-10-01',1,8);
/*!40000 ALTER TABLE `inscripciones` ENABLE KEYS */;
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
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                       
  

LOCK TABLES `observacion` WRITE;
/*!40000 ALTER TABLE `observacion` DISABLE KEYS */;
INSERT INTO `observacion` VALUES (1,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',1,1,1),(2,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',1,2,2),(3,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',1,3,3),(4,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',1,1,4),(5,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',1,2,5),(6,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',1,2,8),(7,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',2,1,1),(8,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',2,2,2),(9,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',2,3,3),(10,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',2,1,4),(11,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',2,2,5),(12,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',2,2,8),(13,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',3,1,1),(14,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',3,2,2),(15,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',3,3,3),(16,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',3,1,4),(17,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',3,2,5),(18,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',3,2,8),(19,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',4,1,1),(20,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',4,2,2),(21,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',4,3,3),(22,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',4,1,4),(23,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',4,2,5),(24,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',4,2,8),(25,'2026-11-10','Observación demo: seguimiento de participación en Apoyo en humanidades.',5,1,1),(26,'2026-11-10','Observación demo: seguimiento de participación en Producción agrícola.',5,2,2),(27,'2026-11-10','Observación demo: seguimiento de participación en Prevención y salud.',5,3,3),(28,'2026-11-10','Observación demo: seguimiento de participación en Apoyo escolar y nivelación primaria.',5,1,4),(29,'2026-11-10','Observación demo: seguimiento de participación en Taller de panadería y repostería.',5,2,5),(30,'2026-11-10','Observación demo: seguimiento de participación en Taller de música: charango y guitarra.',5,2,8);
/*!40000 ALTER TABLE `observacion` ENABLE KEYS */;
UNLOCK TABLES;

  
                                      
  

DROP TABLE IF EXISTS `usuario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuario` (
  `id_usuario` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `apellido` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `correo` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `contrasena` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `rol` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'docente',
  PRIMARY KEY (`id_usuario`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

  
                                   
  

LOCK TABLES `usuario` WRITE;
/*!40000 ALTER TABLE `usuario` DISABLE KEYS */;
INSERT INTO `usuario` VALUES (1,'Lucía Fernanda','Paredes Rojas','lucia.paredes.demo@estrellasenlacalle.org','Demo2026!','docente'),(2,'Diego Marcelo','Rojas Alarcón','diego.rojas.demo@estrellasenlacalle.org','Demo2026!','docente'),(3,'Valeria Natalia','Flores Quispe','valeria.flores.demo@estrellasenlacalle.org','Demo2026!','docente'),(4,'Oscar','Bustamante Zurita','oscar.bustamante@estrellasenlacalle.org','12345678','admin'),(5,'jenny','borda','jennyborda@gmail.com','123456','docente');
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

                                        
