USE NetflixLibrosBD;

-- Añadir columnas para historial de soft-delete si no existen
ALTER TABLE `Libros`
  ADD COLUMN IF NOT EXISTS `EliminadoEn` DATETIME NULL,
  ADD COLUMN IF NOT EXISTS `EliminadoPor` VARCHAR(200) NULL;

-- Verificar
SHOW COLUMNS FROM `Libros`;

-- Opcional: crear índices si se necesita filtrar por Disponible/EliminadoEn
ALTER TABLE `Libros` ADD INDEX IF NOT EXISTS idx_disponible (`Disponible`);
ALTER TABLE `Libros` ADD INDEX IF NOT EXISTS idx_eliminado (`EliminadoEn`);
