                                                                               
                                                             
                                                                                       
START TRANSACTION;

                                                                                      
INSERT IGNORE INTO estudiante
(id_estudiante,codigo_estudiante,nombre,apellido,numero_contacto,direccion) VALUES
(6,'SOS-00006','Ruth Noemí','Challapa Cruz','69874125','Cerro San Pedro, calle S/N'),
(7,'SOS-00007','Kevin Alexander','Aruquipa López','74125698','Villa Sebastián Pagador, calle 8 Nº 56'),
(8,'SOS-00008','Deysi Maribel','Huanca Quispe','76543219','Zona Temporal, calle Los Pinos Nº 21'),
(9,'SOS-00009','Brayan Rodrigo','Céspedes Torrico','70214589','Muyurina, av. Suecia Nº 310'),
(10,'SOS-00010','Lizeth Carolina','Villca Nina','78965412','Zona Molle, calle Uyuni Nº 45'),
(11,'SOS-00011','Jorge Andrés','Rojas Aguilar','73456128','La Tamborada, calle S/N'),
(12,'SOS-00012','Claudia Fernanda','Gutiérrez Apaza','75698123','Valle Hermoso, calle Los Claveles Nº 9'),
(13,'SOS-00013','Samuel Elías','Zurita Cano','71236745','La Chimba, calle Aniceto Arce Nº 178'),
(14,'SOS-00014','Daniela Alejandra','Copa Fernández','74512368','Pampa San Miguel, calle S/N'),
(15,'SOS-00015','Roberto Carlos','Villarroel Paz','72381456','Villa Granado, calle 3 Nº 67'),
(16,'SOS-00016','Aracely Belén','Chipana Soto','76812453','Alto Cochabamba, calle San Martín Nº 240'),
(17,'SOS-00017','Marco Antonio','Cáceres Mendoza','70985632','Quillacollo, av. Blanco Galindo km 6'),
(18,'SOS-00018','Silvia Jhovana','Llusco Quispe','75123984','Sacaba, zona El Abra, calle S/N'),
(19,'SOS-00019','Edwin Marcelo','Yujra Callisaya','73894512','Tiquipaya, calle Cochabamba Nº 33'),
(20,'SOS-00020','Valeria Nicole','Orellana Ríos','76231584','Colcapirhua, calle Sucre Nº 115'),
(21,'SOS-00021','José Luis','Puma Huayta','71567823','Zona San Antonio, calle 2 Nº 8'),
(22,'SOS-00022','Griselda Roxana','Sejas Arce','74985231','Arocagua, calle S/N');

                                                                             
INSERT INTO actividad (nombre,descripcion,fecha,id_curso)
SELECT s.nombre,s.descripcion,s.fecha,c.id_curso
FROM (
 SELECT 'Planificación de emprendimientos' nombre,'Actividad de planificación de pequeños emprendimientos.' descripcion,CAST('2026-10-03' AS DATE) fecha,9 curso_original
 UNION ALL SELECT 'Organización de un negocio','Actividad sobre organización y administración de un negocio.','2026-10-10',9
 UNION ALL SELECT 'Presentación de productos','Presentación de ideas y productos de emprendimiento.','2026-10-17',9
 UNION ALL SELECT 'Cálculo de costos','Ejercicio práctico para calcular costos y precios.','2026-10-24',9
 UNION ALL SELECT 'Trabajo en equipo','Actividad grupal para fortalecer la colaboración.','2026-10-31',9
 UNION ALL SELECT 'Exposición de proyectos','Presentación de proyectos de emprendimiento.','2026-11-07',9
 UNION ALL SELECT 'Comprensión lectora','Ejercicios de lectura y comprensión de textos.','2026-10-05',1
 UNION ALL SELECT 'Escritura y redacción','Prácticas de escritura y formación de oraciones.','2026-10-12',1
 UNION ALL SELECT 'Matemáticas básicas','Ejercicios de operaciones matemáticas.','2026-10-19',1
 UNION ALL SELECT 'Resolución de problemas','Resolución de problemas matemáticos y escolares.','2026-10-26',1
 UNION ALL SELECT 'Entrenamiento deportivo','Ejercicios físicos y coordinación en equipo.','2026-10-10',8
 UNION ALL SELECT 'Partido recreativo','Actividad deportiva de integración.','2026-10-17',8
) s
JOIN curso c ON c.id_curso=CASE s.curso_original WHEN 1 THEN 4 WHEN 2 THEN 5 WHEN 3 THEN 6 WHEN 4 THEN 7 WHEN 5 THEN 8 WHEN 6 THEN 9 WHEN 7 THEN 10 WHEN 8 THEN 11 WHEN 9 THEN 12 END
WHERE NOT EXISTS (SELECT 1 FROM actividad a WHERE a.id_curso=c.id_curso AND a.nombre=s.nombre AND a.fecha=s.fecha);

                                                                          
INSERT INTO inscripciones (fecha_inscripcion,id_estudiante,id_curso)
SELECT s.fecha,s.id_estudiante,c.id_curso
FROM (
 SELECT CAST('2026-02-04' AS DATE) fecha,1 id_estudiante,1 curso_original UNION ALL SELECT '2026-02-05',5,1 UNION ALL SELECT '2026-02-06',14,1
 UNION ALL SELECT '2026-02-25',2,2 UNION ALL SELECT '2026-02-26',4,2 UNION ALL SELECT '2026-02-27',13,2
 UNION ALL SELECT '2026-03-02',7,3 UNION ALL SELECT '2026-03-03',15,3 UNION ALL SELECT '2026-03-04',17,3
 UNION ALL SELECT '2026-03-05',4,4 UNION ALL SELECT '2026-03-06',12,4 UNION ALL SELECT '2026-03-09',16,4
 UNION ALL SELECT '2026-03-30',1,5 UNION ALL SELECT '2026-04-01',10,5 UNION ALL SELECT '2026-04-02',18,5
 UNION ALL SELECT '2026-04-07',3,6 UNION ALL SELECT '2026-04-08',8,6 UNION ALL SELECT '2026-04-09',19,6
 UNION ALL SELECT '2026-04-28',2,7 UNION ALL SELECT '2026-04-29',6,7
 UNION ALL SELECT '2026-05-05',5,8 UNION ALL SELECT '2026-05-06',9,8
 UNION ALL SELECT '2026-07-28',8,9 UNION ALL SELECT '2026-07-29',12,9 UNION ALL SELECT '2026-07-30',22,9
) s
JOIN curso c ON c.id_curso=CASE s.curso_original WHEN 1 THEN 4 WHEN 2 THEN 5 WHEN 3 THEN 6 WHEN 4 THEN 7 WHEN 5 THEN 8 WHEN 6 THEN 9 WHEN 7 THEN 10 WHEN 8 THEN 11 WHEN 9 THEN 12 END
JOIN estudiante e ON e.id_estudiante=s.id_estudiante
WHERE NOT EXISTS (SELECT 1 FROM inscripciones i WHERE i.id_estudiante=s.id_estudiante AND i.id_curso=c.id_curso);

                                                                                          
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT s.fecha,s.estado,s.id_estudiante,c.id_curso,
 (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=c.id_curso AND a.fecha=s.fecha)
FROM (
 SELECT CAST('2026-10-03' AS DATE) fecha,'asistio' estado,8 id_estudiante,9 curso_original UNION ALL SELECT '2026-10-03','asistio',12,9 UNION ALL SELECT '2026-10-03','no asistio',22,9
 UNION ALL SELECT '2026-10-10','asistio',8,9 UNION ALL SELECT '2026-10-10','asistio',22,9 UNION ALL SELECT '2026-10-10','no asistio',12,9
 UNION ALL SELECT '2026-10-17','asistio',8,9 UNION ALL SELECT '2026-10-17','asistio',12,9 UNION ALL SELECT '2026-10-17','asistio',22,9
 UNION ALL SELECT '2026-10-24','asistio',8,9 UNION ALL SELECT '2026-10-24','no asistio',12,9
 UNION ALL SELECT '2026-10-31','asistio',12,9 UNION ALL SELECT '2026-10-31','asistio',22,9
 UNION ALL SELECT '2026-11-07','asistio',8,9 UNION ALL SELECT '2026-11-07','asistio',12,9
 UNION ALL SELECT '2026-10-05','asistio',1,1 UNION ALL SELECT '2026-10-05','asistio',5,1 UNION ALL SELECT '2026-10-05','no asistio',14,1
 UNION ALL SELECT '2026-10-12','asistio',1,1 UNION ALL SELECT '2026-10-12','no asistio',5,1 UNION ALL SELECT '2026-10-19','asistio',14,1 UNION ALL SELECT '2026-10-26','asistio',1,1
 UNION ALL SELECT '2026-10-10','asistio',5,8 UNION ALL SELECT '2026-10-10','asistio',9,8 UNION ALL SELECT '2026-10-17','no asistio',5,8
) s
JOIN curso c ON c.id_curso=CASE s.curso_original WHEN 1 THEN 4 WHEN 2 THEN 5 WHEN 3 THEN 6 WHEN 4 THEN 7 WHEN 5 THEN 8 WHEN 6 THEN 9 WHEN 7 THEN 10 WHEN 8 THEN 11 WHEN 9 THEN 12 END
JOIN estudiante e ON e.id_estudiante=s.id_estudiante
WHERE NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=s.id_estudiante AND x.id_curso=c.id_curso AND x.fecha=s.fecha);

                                    
INSERT IGNORE INTO habilidad (nombre,descripcion) VALUES
('Comunicación','Capacidad para expresar ideas y comunicarse con otras personas.'),
('Trabajo en equipo','Capacidad para colaborar y trabajar con otras personas.'),
('Creatividad','Capacidad para crear ideas y soluciones nuevas.'),
('Lectura y escritura','Habilidad para leer, comprender y redactar textos.'),
('Pensamiento matemático','Capacidad para resolver operaciones y problemas matemáticos.'),
('Manejo de herramientas digitales','Uso básico de computadoras y herramientas digitales.'),
('Coordinación motriz','Capacidad para realizar movimientos y actividades físicas.'),
('Emprendimiento','Capacidad para planificar y desarrollar ideas de negocio.');

                                                                               
INSERT INTO observacion (fecha,comentario,id_estudiante,id_usuario,id_curso)
SELECT s.fecha,s.comentario,s.id_estudiante,COALESCE(c.id_docente,(SELECT MIN(id_usuario) FROM usuario WHERE rol='docente')),c.id_curso
FROM (
 SELECT CAST('2026-03-13' AS DATE) fecha,'Se integra con entusiasmo al taller de panadería y muestra buena disposición para el trabajo en grupo.' comentario,2 id_estudiante,2 curso_original UNION ALL
 SELECT '2026-03-20','Presentó dificultades para asistir con regularidad por responsabilidades laborales familiares; se coordinó con la trabajadora social.',7,3 UNION ALL
 SELECT '2026-04-08','Avanzó notablemente en lectura y escritura; se recomienda continuar con el refuerzo de matemáticas.',1,1 UNION ALL
 SELECT '2026-04-15','Participa activamente en el taller de arte y expresa sus emociones con mayor confianza.',4,4 UNION ALL
 SELECT '2026-04-22','La familia requiere apoyo con documentación de identidad para completar su inscripción escolar.',14,1 UNION ALL
 SELECT '2026-05-06','Muestra interés por la música y practica el charango fuera del horario del taller.',10,5 UNION ALL
 SELECT '2026-05-20','Se observa mejora en su autoestima y en la relación con sus compañeros durante las actividades deportivas.',9,8 UNION ALL
 SELECT '2026-06-03','Cumple con las normas de higiene y seguridad del taller de carpintería; buen desempeño manual.',15,3 UNION ALL
 SELECT '2026-06-17','Se conversó con la madre sobre la importancia de la asistencia continua al apoyo escolar.',5,1 UNION ALL
 SELECT '2026-07-08','Finalizó el módulo básico de computación y ya utiliza el correo electrónico para tareas escolares.',3,6 UNION ALL
 SELECT '2026-08-12','Inició el taller de emprendimiento con una idea de venta de repostería; requiere acompañamiento en costos.',8,9 UNION ALL
 SELECT '2026-09-09','Participó en la feria de emprendimientos de la Fundación y presentó su producto con seguridad.',12,9 UNION ALL
 SELECT '2026-09-23','Se encuentra en seguimiento psicológico por duelo familiar; asiste con regularidad y muestra apertura al diálogo.',22,NULL UNION ALL
 SELECT '2026-10-14','Colabora con el orden y la limpieza del espacio del taller; se destaca su compañerismo.',19,7 UNION ALL
 SELECT '2026-11-04','Cerró el año con asistencia constante y mejoras en sus calificaciones escolares; se sugiere continuar en 2027.',1,1
) s
JOIN estudiante e ON e.id_estudiante=s.id_estudiante
LEFT JOIN curso c ON c.id_curso=CASE s.curso_original WHEN 1 THEN 4 WHEN 2 THEN 5 WHEN 3 THEN 6 WHEN 4 THEN 7 WHEN 5 THEN 8 WHEN 6 THEN 9 WHEN 7 THEN 10 WHEN 8 THEN 11 WHEN 9 THEN 12 END
WHERE NOT EXISTS (SELECT 1 FROM observacion o WHERE o.id_estudiante=s.id_estudiante AND o.fecha=s.fecha AND o.comentario=s.comentario);

                                                                                
INSERT INTO evaluacion (id_estudiante,id_curso,id_actividad,id_usuario,fecha,tipo_evaluacion,puntaje,puntaje_maximo,observacion)
SELECT s.id_estudiante,c.id_curso,a.id_actividad,COALESCE(c.id_docente,(SELECT MIN(id_usuario) FROM usuario WHERE rol='docente')),
 s.fecha,s.tipo,s.puntaje,s.maximo,s.observacion
FROM (
 SELECT CAST(1 AS SIGNED) id_estudiante,1 curso_original,7 actividad_original,CAST('2026-10-05' AS DATE) fecha,'Comprensión lectora' tipo,80 puntaje,100 maximo,'Buen avance en comprensión de textos.' observacion UNION ALL
 SELECT 1,1,9,'2026-10-19','Matemáticas',70,100,'Necesita continuar practicando operaciones.' UNION ALL
 SELECT 8,9,1,'2026-10-03','Participación',85,100,'Presenta interés en desarrollar su emprendimiento.' UNION ALL
 SELECT 12,9,6,'2026-11-07','Presentación de proyecto',90,100,'Expone sus ideas con seguridad.' UNION ALL
 SELECT 15,3,NULL,'2026-06-03','Trabajo práctico',88,100,'Buen desempeño en el trabajo manual.' UNION ALL
 SELECT 3,6,NULL,'2026-07-08','Computación básica',85,100,'Maneja correctamente las herramientas digitales.' UNION ALL
 SELECT 9,8,11,'2026-10-10','Participación deportiva',90,100,'Participa activamente en las actividades deportivas.'
) s
JOIN estudiante e ON e.id_estudiante=s.id_estudiante
JOIN curso c ON c.id_curso=CASE s.curso_original WHEN 1 THEN 4 WHEN 2 THEN 5 WHEN 3 THEN 6 WHEN 4 THEN 7 WHEN 5 THEN 8 WHEN 6 THEN 9 WHEN 7 THEN 10 WHEN 8 THEN 11 WHEN 9 THEN 12 END
LEFT JOIN actividad a ON a.id_curso=c.id_curso AND a.nombre=CASE s.actividad_original
 WHEN 1 THEN 'Planificación de emprendimientos' WHEN 6 THEN 'Exposición de proyectos'
 WHEN 7 THEN 'Comprensión lectora' WHEN 9 THEN 'Matemáticas básicas' WHEN 11 THEN 'Entrenamiento deportivo' ELSE NULL END
WHERE NOT EXISTS (SELECT 1 FROM evaluacion v WHERE v.id_estudiante=s.id_estudiante AND v.id_curso=c.id_curso AND v.fecha=s.fecha AND v.tipo_evaluacion=s.tipo);

                                                                                       
INSERT INTO estudiante_habilidad (id_estudiante,id_habilidad,id_actividad,nivel,fecha_registro,observacion)
SELECT s.id_estudiante,h.id_habilidad,a.id_actividad,s.nivel,s.fecha,s.observacion
FROM (
 SELECT 1 id_estudiante,'Lectura y escritura' habilidad,'Comprensión lectora' actividad,'intermedio' nivel,CAST('2026-10-05' AS DATE) fecha,'Presenta avances en lectura y escritura.' observacion,4 curso_actual UNION ALL
 SELECT 1,'Pensamiento matemático','Matemáticas básicas','basico','2026-10-19','Continúa practicando operaciones matemáticas.',4 UNION ALL
 SELECT 2,'Trabajo en equipo',NULL,'intermedio','2026-03-13','Muestra disposición para trabajar en grupo.',5 UNION ALL
 SELECT 3,'Manejo de herramientas digitales',NULL,'intermedio','2026-07-08','Utiliza herramientas digitales y correo electrónico.',9 UNION ALL
 SELECT 4,'Creatividad',NULL,'intermedio','2026-04-15','Expresa sus ideas mediante actividades artísticas.',7 UNION ALL
 SELECT 5,'Lectura y escritura','Escritura y redacción','basico','2026-10-12','Continúa fortaleciendo la escritura.',4 UNION ALL
 SELECT 8,'Emprendimiento','Planificación de emprendimientos','basico','2026-08-12','Tiene una idea inicial de emprendimiento.',12 UNION ALL
 SELECT 9,'Coordinación motriz','Entrenamiento deportivo','intermedio','2026-10-10','Participa en actividades deportivas.',11 UNION ALL
 SELECT 10,'Creatividad',NULL,'intermedio','2026-05-06','Demuestra interés por la música.',8 UNION ALL
 SELECT 12,'Comunicación','Exposición de proyectos','intermedio','2026-11-07','Presenta sus ideas con mayor seguridad.',12 UNION ALL
 SELECT 15,'Coordinación motriz',NULL,'intermedio','2026-06-03','Demuestra habilidad en actividades manuales.',6 UNION ALL
 SELECT 19,'Trabajo en equipo',NULL,'intermedio','2026-10-14','Colabora con sus compañeros.',10 UNION ALL
 SELECT 22,'Emprendimiento','Presentación de productos','basico','2026-10-17','Participa en actividades de emprendimiento.',12
) s
JOIN estudiante e ON e.id_estudiante=s.id_estudiante
JOIN habilidad h ON h.nombre=s.habilidad
LEFT JOIN actividad a ON a.id_curso=s.curso_actual AND a.nombre=s.actividad
WHERE NOT EXISTS (SELECT 1 FROM estudiante_habilidad eh WHERE eh.id_estudiante=s.id_estudiante AND eh.id_habilidad=h.id_habilidad AND eh.id_actividad <=> a.id_actividad);

COMMIT;
