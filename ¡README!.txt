Primero que todo para iniciar la base de datos hay que darle doble click en "PRUEBA4.mdf" que esta en la carpeta "App_Data" si no funciona aquí están las soluciones para el problema

1 ERROR string sql
si el programa ejecuta perfectamente pero si la tabla esta vacia y sale un mensaje de error abajo del botón guardar entonces se tiene que cambiar el string sql, para hacer esto se debe ir a la carpeta de "Configuración" dentro del visual studio darle doble click al archivo llamado "conexión.cs" ahi hay que cambiar lo que esta dentro de las comillas en "string cadena" por lo que tiene en la base de datos, para saber su cadena de conexion en el exploradod de servidores que va a aparecer cuando le de doble click en "PRUEBA4.mdf", hay que darle click derecho en prueba y le van a aparecer opciones tiene que entrar donde dice propiedades despues abajo del explorador de soluciones le va a aparecer cadena de conexion ahi tiene que copiar todo y pegarlo en donde esta el texto en comillas y con eso se resuevle el problema de la cadena de conexion.


2 ERROR en la base de datos con la versión del sql u otro error por versiones en el visual studio:

Si el proyecto tiene este tipo de error primero se debe eliminar la base de datos que esta en la carpeta "App_Data" dentro del proyecto y darle click derecho al la misma carpeta y darle click en la opción que dice AGREGAR después de que se abra un panel con varias opciones hay que poner la opción de NUEVO ELEMENTO. Se va a abrir una ventana ahí tiene que darle click a la opción que dice "Base de datos de SQL Server" y ponerle de nombre PRUEBA4. Ahora que la base de datos esta creada hay que darle click derecho a tablas y poner la opcion agregar nueva tabla, Le abrira una pestaña partida en dos arriba unas tablas y abajo un texto abajo tiene que borrar lo que este ahi y copiar lo que esta en "script base de datos" y pegarlo en donde borro el texto anterior despues de hacerlo tiene que darle a la opcion de actualizar se va a abrir una ventana en la parte de abajo hay que darle a "actualizar base de datos" y ahora esta listo para poder ejecutar el proyecto perfectamente.  


