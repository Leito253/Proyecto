USE NetflixLibrosBD;

-- Añade columnas usadas por el backend (AñoPublicacion, ISBN, Idioma, NumeroPaginas, Disponible)
ALTER TABLE `Libros`
  ADD COLUMN `AñoPublicacion` INT DEFAULT NULL,
  ADD COLUMN `ISBN` VARCHAR(50) DEFAULT '',
  ADD COLUMN `Idioma` VARCHAR(50) DEFAULT '',
  ADD COLUMN `NumeroPaginas` INT DEFAULT NULL,
  ADD COLUMN `Disponible` TINYINT(1) DEFAULT 1;

-- Comprobar columnas
SHOW COLUMNS FROM `Libros`;

-- Opcional: revisar algunas filas
SELECT Id, Titulo, Autor, AñoPublicacion, ISBN, Idioma, NumeroPaginas, Disponible
FROM `Libros`
LIMIT 10;
