-- Datos de demostración para preparar una defensa. Las inserciones son
-- repetibles y agregan registros identificados como datos de muestra.
-- Las cuentas demo usan hashes PBKDF2; contraseñas para la defensa en README.md.

INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Apoyo en humanidades',NULL,'Lectura, escritura, comunicación y acompañamiento académico.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Apoyo en humanidades');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Producción agrícola',NULL,'Huertos, cultivo sostenible y producción de alimentos.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Producción agrícola');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Prevención y salud',NULL,'Autocuidado, prevención y hábitos saludables.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Prevención y salud');

INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Lucía Fernanda','Paredes Rojas','lucia.paredes.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$sRHzHLUuvODcBwnSCXR4qA==$MrxdGiq8MPjnZopvWBl28MDKoXG7mLXBdBYBu0RGSZs=','docente'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='lucia.paredes.demo@estrellasenlacalle.org');
INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Diego Marcelo','Rojas Alarcón','diego.rojas.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$FfiaTT7/fYoszvphpObHwQ==$TnrCNqEy5ehZG6ZiIXumPe2K7o6+FYI3jWNCaDcqUFE=','docente'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='diego.rojas.demo@estrellasenlacalle.org');
INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Valeria Natalia','Flores Quispe','valeria.flores.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$SfcoPWLIUyXDTV5b5PJsxA==$UK8HRiOzcH1hZ8lZx8TqlSGRMmP5StvL9fbdx+qT714=','docente'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='valeria.flores.demo@estrellasenlacalle.org');

UPDATE usuario SET contrasena='pbkdf2-sha256$210000$sRHzHLUuvODcBwnSCXR4qA==$MrxdGiq8MPjnZopvWBl28MDKoXG7mLXBdBYBu0RGSZs=' WHERE correo='lucia.paredes.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$FfiaTT7/fYoszvphpObHwQ==$TnrCNqEy5ehZG6ZiIXumPe2K7o6+FYI3jWNCaDcqUFE=' WHERE correo='diego.rojas.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$SfcoPWLIUyXDTV5b5PJsxA==$UK8HRiOzcH1hZ8lZx8TqlSGRMmP5StvL9fbdx+qT714=' WHERE correo='valeria.flores.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$4FyiwWU1YCYpg6OzSCAwEw==$lrg0uGpUL91NxQK3xHlmZVlQj/FhhOIYWN0uX0KaIos=' WHERE correo='oscar.bustamante@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$c+GhOOjSYtFZnSshPVnNCA==$XXNsACtNxr1IEy5wiMD7LKtlqtXprp6iGSC3jcxc4rY=' WHERE correo='jennyborda@gmail.com';

UPDATE curso SET id_docente=(SELECT id_usuario FROM usuario WHERE correo='lucia.paredes.demo@estrellasenlacalle.org') WHERE id_curso IN (1,3,4,10);
UPDATE curso SET id_docente=(SELECT id_usuario FROM usuario WHERE correo='diego.rojas.demo@estrellasenlacalle.org') WHERE id_curso IN (2,5,7,11);
UPDATE curso SET id_docente=(SELECT id_usuario FROM usuario WHERE correo='valeria.flores.demo@estrellasenlacalle.org') WHERE id_curso IN (6,8,9,12);

INSERT INTO actividad (nombre,descripcion,fecha,id_curso)
SELECT 'Preparación de masas y rellenos','Práctica de repostería con registro de higiene y trabajo en equipo.','2026-11-06',c.id_curso FROM curso c WHERE c.nombre='Taller de panadería y repostería' AND NOT EXISTS (SELECT 1 FROM actividad a WHERE a.id_curso=c.id_curso AND a.nombre='Preparación de masas y rellenos');
INSERT INTO actividad (nombre,descripcion,fecha,id_curso)
SELECT 'Ritmo y ensamble grupal','Práctica de coordinación musical y ejecución en grupo.','2026-11-13',c.id_curso FROM curso c WHERE c.nombre='Taller de música: charango y guitarra' AND NOT EXISTS (SELECT 1 FROM actividad a WHERE a.id_curso=c.id_curso AND a.nombre='Ritmo y ensamble grupal');
INSERT INTO actividad (nombre,descripcion,fecha,id_curso)
SELECT 'Huerto demostrativo','Siembra, cuidado de cultivos y observación del crecimiento.','2026-11-20',c.id_curso FROM curso c WHERE c.nombre='Producción agrícola' AND NOT EXISTS (SELECT 1 FROM actividad a WHERE a.id_curso=c.id_curso AND a.nombre='Huerto demostrativo');

-- Registros de asistencia de semanas anteriores para estudiantes ya inscritos.
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-04', IF(MOD(i.id_estudiante+i.id_curso,5)=0,'no asistio','asistio'), i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i JOIN estudiante e ON e.id_estudiante=i.id_estudiante
WHERE e.codigo_estudiante IN ('SOS-00001','SOS-00002','SOS-00005','SOS-00008','SOS-00012','SOS-00022')
AND NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-04');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-11', IF(MOD(i.id_estudiante+i.id_curso,6)=0,'no asistio','asistio'), i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i JOIN estudiante e ON e.id_estudiante=i.id_estudiante
WHERE e.codigo_estudiante IN ('SOS-00001','SOS-00002','SOS-00005','SOS-00008','SOS-00012','SOS-00022')
AND NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-11');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-18', IF(MOD(i.id_estudiante+i.id_curso,7)=0,'no asistio','asistio'), i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i JOIN estudiante e ON e.id_estudiante=i.id_estudiante
WHERE e.codigo_estudiante IN ('SOS-00001','SOS-00002','SOS-00005','SOS-00008','SOS-00012','SOS-00022')
AND NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-18');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-25', 'asistio', i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i JOIN estudiante e ON e.id_estudiante=i.id_estudiante
WHERE e.codigo_estudiante IN ('SOS-00001','SOS-00002','SOS-00005','SOS-00008','SOS-00012','SOS-00022')
AND NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-25');

-- Evaluaciones de ejemplo enlazadas a actividades existentes.
INSERT INTO evaluacion (id_estudiante,id_curso,id_actividad,id_usuario,fecha,tipo_evaluacion,puntaje,puntaje_maximo,observacion)
SELECT 1,1,7,COALESCE((SELECT id_docente FROM curso WHERE id_curso=1),1),'2026-11-05','Comprensión lectora - muestra',86,100,'Registro de demostración.'
WHERE NOT EXISTS (SELECT 1 FROM evaluacion WHERE id_estudiante=1 AND id_curso=1 AND fecha='2026-11-05' AND tipo_evaluacion='Comprensión lectora - muestra');
INSERT INTO evaluacion (id_estudiante,id_curso,id_actividad,id_usuario,fecha,tipo_evaluacion,puntaje,puntaje_maximo,observacion)
SELECT 1,5,NULL,COALESCE((SELECT id_docente FROM curso WHERE id_curso=5),1),'2026-11-12','Participación musical - muestra',90,100,'Registro de demostración.'
WHERE NOT EXISTS (SELECT 1 FROM evaluacion WHERE id_estudiante=1 AND id_curso=5 AND fecha='2026-11-12' AND tipo_evaluacion='Participación musical - muestra');

INSERT INTO observacion (fecha,comentario,id_estudiante,id_usuario,id_curso)
SELECT '2026-11-05','Registro de demostración: buen avance en lectura y escritura; se recomienda continuar con actividades de refuerzo.',1,1,1
WHERE NOT EXISTS (SELECT 1 FROM observacion WHERE id_estudiante=1 AND comentario LIKE 'Registro de demostración: buen avance en lectura%');
INSERT INTO observacion (fecha,comentario,id_estudiante,id_usuario,id_curso)
SELECT '2026-11-12','Registro de demostración: participa con interés en las actividades musicales y mantiene una actitud colaborativa.',1,1,5
WHERE NOT EXISTS (SELECT 1 FROM observacion WHERE id_estudiante=1 AND comentario LIKE 'Registro de demostración: participa con interés en las actividades musicales%');

-- Historial distribuido por todos los estudiantes inscritos, no solo por
-- los alumnos usados en ejemplos puntuales. Cada fecha representa una clase.
INSERT INTO inscripciones (fecha_inscripcion,id_estudiante,id_curso)
SELECT '2026-10-01',e.id_estudiante,c.id_curso FROM estudiante e JOIN curso c ON c.nombre='Apoyo escolar y nivelación primaria'
WHERE e.codigo_estudiante IN ('SOS-00011','SOS-00020','SOS-00021')
AND NOT EXISTS (SELECT 1 FROM inscripciones i WHERE i.id_estudiante=e.id_estudiante AND i.id_curso=c.id_curso);
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-10-28',IF(MOD(i.id_estudiante+i.id_curso,6)=0,'no asistio','asistio'),i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i WHERE NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-10-28');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-04',IF(MOD(i.id_estudiante+i.id_curso,5)=0,'no asistio','asistio'),i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i WHERE NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-04');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-11',IF(MOD(i.id_estudiante+i.id_curso,7)=0,'no asistio','asistio'),i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i WHERE NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-11');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-18',IF(MOD(i.id_estudiante+i.id_curso,8)=0,'no asistio','asistio'),i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i WHERE NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-18');
INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT '2026-11-25','asistio',i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i WHERE NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha='2026-11-25');

-- Una evaluación y una observación de muestra por cada inscripción.
INSERT INTO evaluacion (id_estudiante,id_curso,id_actividad,id_usuario,fecha,tipo_evaluacion,puntaje,puntaje_maximo,observacion)
SELECT i.id_estudiante,i.id_curso,(SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso),
       COALESCE(c.id_docente,1),DATE_ADD('2026-10-20',INTERVAL MOD(i.id_estudiante+i.id_curso,8) DAY),
       'Seguimiento formativo - muestra',70+MOD(i.id_estudiante*3+i.id_curso,31),100,'Registro de demostración para la defensa.'
FROM inscripciones i JOIN curso c ON c.id_curso=i.id_curso
WHERE NOT EXISTS (SELECT 1 FROM evaluacion e WHERE e.id_estudiante=i.id_estudiante AND e.id_curso=i.id_curso AND e.tipo_evaluacion='Seguimiento formativo - muestra');
INSERT INTO observacion (fecha,comentario,id_estudiante,id_usuario,id_curso)
SELECT '2026-11-10','Seguimiento de demostración: participación y avances registrados en esta materia.',i.id_estudiante,COALESCE(c.id_docente,1),i.id_curso
FROM inscripciones i JOIN curso c ON c.id_curso=i.id_curso
WHERE NOT EXISTS (SELECT 1 FROM observacion o WHERE o.id_estudiante=i.id_estudiante AND o.id_curso=i.id_curso AND o.comentario LIKE 'Seguimiento de demostración:%');
