# Tutorial de EF con Herencia y Encapsulamiento

En este proyecto, tenemos declarados dos modelos ([Estudiante.cs](Models/Estudiante.cs) y [Instructor.cs](Models/Instructor.cs))

Pero...

¿No es tedioso tener que escribir las propiedades `Id`, `Nombre`, y `Correo` en ambas clases? Si mañana necesito agregar `Edad` o `Direccion`, debo hacerlo en **dos** lugares.

Esto es **duplicidad** e introduce **errores** ¿Cómo podemos **reutilizar** ese código?
