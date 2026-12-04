-- Actualiza contraseñas de las cinco cuentas presentes en la base SOS_star.
-- Cada valor es un hash PBKDF2-SHA256; las claves de acceso están en README.md.
START TRANSACTION;

UPDATE usuario SET contrasena='pbkdf2-sha256$210000$sRHzHLUuvODcBwnSCXR4qA==$MrxdGiq8MPjnZopvWBl28MDKoXG7mLXBdBYBu0RGSZs='
WHERE correo='lucia.paredes.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$FfiaTT7/fYoszvphpObHwQ==$TnrCNqEy5ehZG6ZiIXumPe2K7o6+FYI3jWNCaDcqUFE='
WHERE correo='diego.rojas.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$SfcoPWLIUyXDTV5b5PJsxA==$UK8HRiOzcH1hZ8lZx8TqlSGRMmP5StvL9fbdx+qT714='
WHERE correo='valeria.flores.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$4FyiwWU1YCYpg6OzSCAwEw==$lrg0uGpUL91NxQK3xHlmZVlQj/FhhOIYWN0uX0KaIos='
WHERE correo='oscar.bustamante@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$c+GhOOjSYtFZnSshPVnNCA==$XXNsACtNxr1IEy5wiMD7LKtlqtXprp6iGSC3jcxc4rY='
WHERE correo='jennyborda@gmail.com';

COMMIT;
