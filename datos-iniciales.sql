-- Datos iniciales de Planea (esquema actual de la BD del equipo).
-- Los estados (Pendiente, En progreso, Completada) y roles (Administrador, Usuario) ya existen en la BD.

-- PRIMER ADMINISTRADOR (una vez, tras registrarse desde la app).
-- El rol se guarda en el propio usuario (USERS.id_role):
-- UPDATE USERS SET id_role = (SELECT id_role FROM ROLES WHERE name_role = 'Administrador')
--     WHERE mail_user = 'correo@ejemplo.com';
