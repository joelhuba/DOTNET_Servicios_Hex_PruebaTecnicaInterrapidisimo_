# Prueba técnica de logística · API

Servicio de admisión, liquidación, facturación y consulta de envíos en .NET 10, EF Core 10 y MySQL. La API entrega la guía y la factura en JSON para que el frontend pueda presentarlas e imprimirlas. Este repositorio contiene el backend y sus pruebas.

## Configuración antes del primer inicio

Por seguridad, el archivo [PruebaTecnica.Api/.env](PruebaTecnica.Api/.env) se publica en GitHub sin las credenciales de MySQL, la contraseña inicial del operador, la clave de firma JWT ni el token de Dynatrace.

### Credenciales de prueba local

Para evaluar la aplicación con una base nueva, complete `User ID` y `Password` en `ConnectionStrings__Logistica` con sus credenciales de MySQL. Antes de iniciar la API por primera vez, complete también esta línea en `PruebaTecnica.Api/.env`.

```dotenv
DatosIniciales__Contrasena=DemoInter_2026!
```

Al arrancar, la API crea el usuario y guarda el hash de su contraseña. Use las mismas credenciales en Swagger y en [el frontend de Angular](https://github.com/joelhuba/Angular_PruebaTecnica_Interrapidisimo#ejecución-local).

| Usuario | Contraseña de prueba |
| --- | --- |
| `operador` | `DemoInter_2026!` |

Esta contraseña pública es exclusiva de la prueba local. Si `operador` ya existe, use su contraseña actual. La carga inicial conserva las cuentas existentes aunque cambie el valor de `DatosIniciales__Contrasena`.

### Variables de configuración

| Variable en `.env` | Qué debe configurar |
| --- | --- |
| `ConnectionStrings__Logistica` | Complete `User ID` y `Password` con las credenciales de su servidor MySQL. Ajuste `Server` y `Port` si corresponde. |
| `DatosIniciales__Contrasena` | Contraseña inicial del usuario de la aplicación. Para la evaluación local use las [credenciales de prueba](#credenciales-de-prueba-local). |
| `Jwt__Clave` | Puede dejarla vacía en `Development`. La API genera una clave temporal y los tokens dejan de ser válidos al reiniciar. En producción, configure una clave aleatoria de al menos 32 bytes. |
| `Telemetria__Token` | Puede dejarlo vacío con `Telemetria__Activa=false`. Si activa [la exportación a Dynatrace](#variables-locales-y-telemetría), introduzca únicamente el token, sin el prefijo `Bearer`. |

> [!IMPORTANT]
> Git lleva el control de cambios de `.env`. Si va a contribuir al repositorio, defina los valores privados como variables de entorno del proceso con los mismos nombres. Tienen prioridad sobre el archivo. Antes de hacer un commit, compruebe que no incluya credenciales.

## Ejecución local con MySQL

Se requiere el SDK de .NET 10, MySQL Server 8.0 u 8.4 y acceso a NuGet para la primera restauración. La cuenta de MySQL debe tener permisos para crear y modificar la base `logistica`. Al arrancar, la API aplica las migraciones y carga los registros iniciales que falten.

Si ya tiene MySQL instalado, inicie el servicio y use las credenciales de esa instalación. Si prefiere Docker, deje libre el puerto 3306 y ejecute estos comandos desde la raíz del repositorio en PowerShell 7. Cuando se le solicite, escriba la misma contraseña que utilizará para `root` en `ConnectionStrings__Logistica`.

```powershell
$env:MYSQL_ROOT_PASSWORD = Read-Host "Contraseña de MySQL para Docker" -MaskInput
docker compose up -d --wait mysql
```

La contraseña de Docker se establece al inicializar el volumen de MySQL. Si el volumen ya existe, utilice la contraseña con la que se creó.

Con MySQL disponible, inicie la API.

```powershell
dotnet restore .\PruebaTecnica.sln
dotnet build .\PruebaTecnica.sln --no-restore
dotnet run --project .\PruebaTecnica.Api
```

El perfil local inicia la aplicación en `Development`. La API utiliza el proveedor de Oracle `MySql.EntityFrameworkCore`. Una sesión dedicada obtiene un bloqueo de MySQL por catálogo mediante `GET_LOCK` para coordinar los arranques concurrentes. EF Core aplica las migraciones pendientes y la carga inicial inserta únicamente los registros que faltan. Al cerrar la sesión se libera el bloqueo. Los datos de instalaciones anteriores de otro motor se conservan en su origen y requieren una transferencia independiente si se necesitan.

### Primera venta en Swagger

1. Abra [Swagger](http://localhost:5184/swagger/index.html) y ejecute `POST /api/v1/autenticacion/login` con las [credenciales de prueba](#credenciales-de-prueba-local) o la contraseña actual de `operador` si ya existía.
2. Copie el valor de `resultado.token` en **Authorize** sin el prefijo Bearer. La sesión dura 30 minutos por defecto.
3. Ejecute `POST /api/v1/envios/cotizar` con el ejemplo. El importe en `resultado.total` es **$54.085,50 COP** con las tarifas iniciales. Cotizar no consume remesas.
4. Ejecute `POST /api/v1/envios` con el total cotizado en `totalEsperado`. La API responde con HTTP 201 y devuelve la guía en `resultado.numeroRemesa`. La primera venta de una base nueva recibe el número **1000001**.
5. Consulte la guía, la factura y el reporte. Los datos de la factura corresponden al remitente y los importes conservan el cálculo original.

[PruebaTecnica.Api.http](PruebaTecnica.Api/PruebaTecnica.Api.http) incluye las solicitudes encadenadas para Visual Studio. La primera lee `DatosIniciales__Contrasena` del archivo `.env` mediante [`$dotenv`](https://learn.microsoft.com/aspnet/core/test/http-files#env-files). Si definió la contraseña únicamente como variable del proceso, use Swagger. La petición 5 guarda una venta cada vez que se ejecuta.

## Operaciones

Todas las rutas utilizan el prefijo `/api/v1`. Solo el inicio de sesión admite acceso anónimo. Swagger se habilita en desarrollo.

| Método | Ruta | Resultado |
| --- | --- | --- |
| POST | `/autenticacion/login` | Token firmado, expiración y usuario |
| GET | `/ciudades` | Catálogo inicial de las 32 capitales |
| GET | `/parametros` | Tarifas, topes, IVA y rangos vigentes |
| POST | `/envios/cotizar` | Volumen y liquidación del paquete |
| POST | `/envios` | Registro transaccional, HTTP 201 y enlace al envío |
| GET | `/envios/{numeroRemesa}` | Detalle histórico de la venta |
| GET | `/envios/{numeroRemesa}/guia` | Datos para imprimir la guía |
| GET | `/envios/{numeroRemesa}/factura` | Titular e importes de la factura |
| GET | `/reportes/ventas` | Ventas en orden descendente por remesa |
| GET | `/salud` | Disponibilidad del proceso de la API |

## Formato de las respuestas

Todas las operaciones devuelven los cuatro campos de `RespuestaGeneral<T>`. Cuando la operación tiene éxito, `resultado` contiene el objeto o la lista solicitada y `errores` es una lista vacía. El inicio de sesión devuelve HTTP 200 con una respuesta como esta.

```json
{
  "operacionExitosa": true,
  "mensaje": "Inicio de sesión exitoso.",
  "errores": [],
  "resultado": {
    "token": "<JWT>",
    "expiraEn": "2026-12-18T23:30:00+00:00",
    "usuario": "operador"
  }
}
```

Si la operación falla, `resultado` vale `null` y `errores` contiene los mensajes. La API conserva el código HTTP y los campos de `ProblemDetails` en la raíz del JSON con el tipo de contenido `application/problem+json`. Este extracto muestra el rechazo de un envío con $1.500.001 declarados y el límite inicial.

```json
{
  "operacionExitosa": false,
  "mensaje": "El valor declarado supera el máximo permitido de 1500000 COP.",
  "errores": ["El valor declarado supera el máximo permitido de 1500000 COP."],
  "resultado": null,
  "status": 422,
  "title": "Envío rechazado",
  "detail": "El valor declarado supera el máximo permitido de 1500000 COP."
}
```

En un error de validación (400), `errors` agrupa los mensajes en español por ruta del JSON. Para el registro, tanto un peso en texto como un peso de cero se informan en `errors["paquete.peso"]`. Al cotizar, el campo está en la raíz y se usa `errors["peso"]`. La clave `cuerpo` identifica problemas generales, como una solicitud vacía. La lista `errores` de `RespuestaGeneral` reúne los mensajes para mostrarlos en un resumen.

Si cambia la tarifa (409), `totalActual` indica el importe actualizado. Los demás códigos incluyen 401 para credenciales o tokens inválidos, 403 para falta de permisos, 404 para remesas inexistentes y 500 para errores internos.

## Decisiones de arquitectura

- **Dominio** contiene las entidades, los objetos de valor y el servicio de liquidación, sin referencias a EF Core ni ASP.NET Core. La factura se deriva de la venta guardada para conservar una única fuente de importes.
- **Aplicación** organiza comandos y consultas con MediatR en `CasoDeUso`. FluentValidation verifica los DTO antes de ejecutar el manejador. Los puertos definen las necesidades de persistencia y autenticación.
- **Infraestructura** implementa los puertos con EF Core, MySQL y Argon2id. Una transacción serializable de InnoDB abarca la lectura de tarifas, el incremento del contador y el guardado. Si la operación falla se revierte también el consecutivo. Los importes usan columnas decimales y los instantes se almacenan en UTC como `datetime(6)`.
- **API** utiliza controladores versionados en `Controladores/V1`, autorización mediante `[Authorize]`, inyección de dependencias, Swagger y `IExceptionHandler`. Los modelos de respuesta evitan exponer credenciales o identificadores internos de operador.

### Reglas y supuestos

Las dimensiones se expresan en metros y el peso en kilogramos, con hasta tres decimales. El valor declarado admite dos decimales en COP. Para cada participante, `tipoDocumento` requiere una sola cadena escrita exactamente como `CC`, `CE`, `NIT` o `Pasaporte`. Los números de CC, CE y NIT se reciben como cadenas de dígitos. El pasaporte admite también letras. Cada nombre y apellido ocupa un campo independiente.

El exceso de peso se cobra proporcionalmente. Por ejemplo, 5,5 kg producen un bruto inicial de $46.000. El valor declarado selecciona el tramo cuyo límite superior es inclusivo. El recargo se aplica al bruto y el IVA se calcula sobre el subtotal. Se redondean bruto, recargo e IVA a dos decimales con `MidpointRounding.AwayFromZero`. El volumen se compara sin redondear. Se permiten exactamente 1,2 m³ y $1.500.000 con la configuración inicial.

Al confirmar, el servidor calcula de nuevo los importes. Si se incluye el campo opcional `totalEsperado` y el precio cambió, responde 409 con `totalActual` para que el operador confirme de nuevo. Los importes adicionales que intente enviar el cliente se rechazan como campos desconocidos.

## Comprobar la parametrización

En una base de desarrollo nueva, consulte el primer caso antes y después de modificar `TarifaBase` en la tabla `Parametros`. Con una base de $50.000, el paquete de 4 kg con $80.000 declarados pasa de $54.085,50 a $60.095,00. El cambio se ve en la siguiente cotización y permanece tras reiniciar la API. La prueba de integración realiza este ejercicio en una base temporal.

Otra prueba de integración mantiene la base de $45.000 y cambia el primer recargo del 1 % al 2 % en `RangosValorDeclarado`. La nueva cotización da $54.621,00 antes y después del reinicio. La factura anterior conserva los $54.085,50 originales.

```sql
SELECT Codigo, Valor FROM Parametros ORDER BY Codigo;
SELECT IdRango, Hasta, Porcentaje FROM RangosValorDeclarado ORDER BY Hasta;
SELECT Codigo, UltimoNumero FROM Consecutivos;
```

Los parámetros se identifican por código y los tramos por `IdRango`. Los porcentajes se guardan en puntos porcentuales, por ejemplo `1.5` para 1,5 %. La carga inicial solo inserta claves ausentes. Un reinicio conserva valores, rangos, contraseñas y ciudades ya registrados.

Para cambiar el máximo permitido basta con actualizar `ValorDeclaradoMaximo` en `Parametros`. Si se sube a $2.000.000, el último porcentaje inicial (4 %) se aplica hasta ese valor inclusive. Si se baja a $600.000, el tramo del 2,5 % termina en ese valor y la API rechaza importes superiores con HTTP 422. La consulta de parámetros, la cotización y el registro usan los mismos rangos vigentes. El cambio conserva las filas de `RangosValorDeclarado` y los importes de las facturas anteriores.

## Pruebas y migraciones

El proyecto único [PruebaTecnica.Test](PruebaTecnica.Test/PruebaTecnica.Test.csproj) organiza las pruebas por carpeta. Cada espacio de nombres sigue la ruta de su carpeta.

| Carpeta | Qué se comprueba |
| --- | --- |
| `Dominio/Entidades`, `Dominio/ObjetosDeValor` y `Dominio/Servicios` | Paquetes, documentos, tarifas, límites y liquidación |
| `Aplicacion/Validaciones` | Entradas de autenticación y registro de envíos |
| `Api` | Precedencia de configuración, activación y exportación simulada de telemetría |
| `Integracion` | API, JWT, Swagger, persistencia y concurrencia en MySQL |

Desde la raíz de la solución, elija el comando según las pruebas que quiera ejecutar.

```powershell
# Todas las pruebas, incluida la integración con MySQL
dotnet test .\PruebaTecnica.sln -c Release

# Solo pruebas unitarias, sin MySQL
dotnet test .\PruebaTecnica.Test -c Release --filter 'FullyQualifiedName!~PruebaTecnica.Test.Integracion'

# Una capa o grupo por separado
dotnet test .\PruebaTecnica.Test -c Release --filter 'FullyQualifiedName~PruebaTecnica.Test.Dominio'
dotnet test .\PruebaTecnica.Test -c Release --filter 'FullyQualifiedName~PruebaTecnica.Test.Aplicacion'
dotnet test .\PruebaTecnica.Test -c Release --filter 'FullyQualifiedName~PruebaTecnica.Test.Integracion'
```

Las pruebas de integración crean bases temporales con el prefijo `pruebatecnica_integracion_` y las eliminan al terminar. Generan su propia contraseña de operador y se ejecutan con la telemetría desactivada.

Si inició MySQL con Docker, ejecute las pruebas en la misma sesión de PowerShell para usar `MYSQL_ROOT_PASSWORD`. Para otra instancia, defina `PRUEBAS_CONEXION_SQL` con una cadena de conexión de pruebas y una cuenta que pueda crear y eliminar bases. Esta variable tiene prioridad.

| Caso | Peso | Valor declarado | Total inicial |
| --- | ---: | ---: | ---: |
| Estándar | 4 kg | $80.000 | $54.085,50 |
| Intermedio | 8 kg | $600.000 | $62.207,25 |
| Pesado | 15 kg | $1.200.000 | $80.444,00 |

Las migraciones están en `PruebaTecnica.Infraestructura/Persistencia/Migraciones`. El manifiesto local incorpora la herramienta para comprobar la sincronización del modelo o generar un script SQL.

```powershell
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project PruebaTecnica.Infraestructura --startup-project PruebaTecnica.Api -- --environment Development
dotnet ef migrations script --project PruebaTecnica.Infraestructura --startup-project PruebaTecnica.Api --output migraciones.sql -- --environment Development
```

El script SQL es una alternativa para revisar o crear el esquema sobre una base vacía. La ruta habitual usa `MigrateAsync` y el historial de EF Core al arrancar. La carga de datos se ejecuta al iniciar la API.

## Configuración fuera del entorno de desarrollo

Configure las credenciales de cada entorno mediante un gestor de secretos o variables de entorno. Todas las réplicas deben usar la misma clave de firma JWT.

| Variable | Función |
| --- | --- |
| `ConnectionStrings__Logistica` | Conexión a una base MySQL dedicada |
| `Jwt__Clave` | Secreto aleatorio de al menos 32 bytes para firmar tokens |
| `Jwt__Emisor`, `Jwt__Audiencia`, `Jwt__Minutos` | Emisor, audiencia y tiempo de vida |
| `DatosIniciales__Contrasena` | Contraseña requerida al crear el operador inicial |
| `Cors__Origenes__0` | Origen permitido del cliente. En desarrollo se incluye `http://localhost:4200` |

Para construir la imagen de Linux desde la raíz use `docker build -f PruebaTecnica.Api/Dockerfile -t logistica-api .`. Use un servidor MySQL accesible desde el contenedor y configure HTTPS en el entorno de despliegue.

### Amazon RDS para MySQL

Para una instalación nueva se propone MySQL 8.4 e InnoDB. Prepare la base `logistica` con juego de caracteres `utf8mb4`, un usuario propio para la aplicación y reglas de red que permitan llegar al puerto 3306 desde la aplicación. El usuario debe poder leer y escribir, crear las tablas y aplicar las migraciones del catálogo. Las pruebas usan otra instancia. Use el endpoint DNS de RDS en el campo `Server`.

Ejemplo de formato para la variable secreta `CONEXION_LOGISTICA` del grupo de Azure DevOps. Kubernetes la inyecta como `ConnectionStrings__Logistica`.

```text
Server=<endpoint-rds>;Port=3306;Database=logistica;User ID=logistica_api;Password=<contraseña>;SslMode=Required
```

`SslMode=Required` exige cifrado TLS, pero no verifica la identidad del servidor. Omita `SslCa`. La imagen no necesita instalar certificados de RDS. Mantenga las credenciales fuera de Git y de la imagen.

Si `CONEXION_LOGISTICA` todavía termina en `;SslMode=VerifyFull` o `;SslMode=VerifyFull;SslCa=/app/certificados/global-bundle.pem`, el pipeline sustituye ese sufijo por `;SslMode=Required` al crear el secreto de Kubernetes. El valor guardado en Azure DevOps se conserva.

El despliegue requiere una instancia previamente creada. Revise los [precios de RDS para MySQL](https://aws.amazon.com/rds/mysql/pricing/) para estimar capacidad, almacenamiento y copias de seguridad.

## Variables locales y telemetría

En `Development`, la API lee [PruebaTecnica.Api/.env](PruebaTecnica.Api/.env) al arrancar. Los valores no vacíos prevalecen sobre los de `appsettings.Development.json`. Las variables de entorno del proceso y los argumentos de ejecución tienen mayor prioridad. Reinicie la API para aplicar los cambios. Si un valor contiene `$` o `#`, use comillas simples alrededor del valor completo en `.env`.

La exportación viene desactivada con `Telemetria__Activa=false`. En ese caso, puede dejar vacíos el token y las dos URL. Los registros locales siguen disponibles.

Para enviar registros y trazas a [Dynatrace mediante OTLP](https://docs.dynatrace.com/latest/ingest/opentelemetry/otlp-api), sustituya `<id-entorno>` por el identificador de su entorno y configure un token de plataforma con permisos de ingesta.

```dotenv
Telemetria__Activa=true
Telemetria__NombreServicio=logistica-api
Telemetria__Esquema=Bearer
Telemetria__EndpointLogs=https://<id-entorno>.live.dynatrace.com/api/v2/otlp/v1/logs
Telemetria__EndpointTrazas=https://<id-entorno>.live.dynatrace.com/api/v2/otlp/v1/traces
Telemetria__Token=<token-de-plataforma>
```

La API agrega el prefijo de autorización según `Telemetria__Esquema`. Si activa la telemetría y falta el token o alguna URL, la API detiene el arranque e indica qué valor debe revisar.

El archivo `.env` queda fuera de la publicación y de la imagen de Docker. En el despliegue, las variables proceden del grupo de Azure DevOps descrito a continuación.

## Ejecutar el pipeline desde Azure DevOps

1. Importe [azure-pipelines.yml](azure-pipelines.yml) como pipeline YAML existente. Se inicia con **Ejecutar pipeline**. No configure disparadores desde la interfaz ni políticas de rama que lo ejecuten automáticamente. Ambas etapas comprueban que el motivo sea `Manual`.
2. La opción **Publicar en ECR y desplegar en EKS después de las pruebas** viene marcada. Desmárquela para ejecutar solo validación. Se instala .NET 10, se compila y se prueban los cinco proyectos de la solución mediante el proyecto único de pruebas. El agente utiliza MySQL 8.4 temporal en Docker y publica las pruebas y la cobertura. La etapa falla, y no se despliega, si la cobertura de líneas es menor al 90 % definido en `coberturaMinima`. Las migraciones no se cuentan. La validación no necesita la conexión de la base de operación.
3. Para el despliegue, habilite AWS Toolkit for Azure DevOps y autorice la conexión de servicio `aws-logistica` y el grupo de variables `aws-eks-prueba-tecnica` solo para este pipeline y ramas de confianza. Use una identidad con acceso a ECR, descripción del clúster y los permisos Kubernetes necesarios en el namespace. Para un API de EKS privado, seleccione en `poolDespliegue` un pool Linux con conectividad a esa red, Docker, AWS CLI, kubectl y `envsubst`. El valor inicial es `ubuntu-latest`.
4. Prepare un repositorio ECR, clúster EKS y namespace existentes, acceso a MySQL desde los pods, AWS Load Balancer Controller y una distribución de CloudFront. El autoescalado usa las métricas de CPU del clúster. Revise las migraciones pendientes antes de ejecutar el despliegue. La API las aplica al arrancar.

| Variables del grupo | Uso |
| --- | --- |
| `AWS_REGION`, `EKS_CLUSTER`, `K8S_NAMESPACE`, `IMAGE_REPOSITORY` | Región, clúster, namespace y nombre del repositorio ECR sin host ni etiqueta |
| `ORIGEN_CORS` | Dirección HTTPS de CloudFront, sin barra final |
| `CONEXION_LOGISTICA`, `CONTRASENA_INICIAL`, `JWT_CLAVE_SECRETA` | **Secretas**. MySQL remoto, alta inicial del operador y clave JWT compartida por todas las réplicas |
| `TELEMETRIA_ACTIVA` | `true` para exportar a Dynatrace o `false` para desactivar la exportación |
| `OTEL_EXPORTER_OTLP_ENDPOINT_LOGS`, `OTEL_EXPORTER_OTLP_ENDPOINT_TRACES`, `DYNATRACE_TOKEN` | Necesarias al activar la exportación. Marque el token como **secreto** |

El emisor, la audiencia y la duración del JWT, el nombre del servicio y el esquema `Bearer` de Dynatrace no son secretos y están en [configmap.yml](PruebaTecnica.Api/ConfigDevOps/configmap.yml).

La etapa de entrega construye la imagen, comprueba que no falten variables, publica en ECR con el identificador de compilación, crea el Secret desde las variables y aplica los manifiestos de [ConfigDevOps](PruebaTecnica.Api/ConfigDevOps). Espere a que finalice el despliegue y aparezca el nombre del ALB interno. CloudFront recibe HTTPS, entrega el cliente y reenvía `/api/v1` al balanceador privado mediante un origen de VPC. El Ingress solo dirige esa ruta a la aplicación. El pipeline no crea infraestructura de AWS.

Kubernetes consulta `/estado/vivo` para verificar el proceso y `/estado/listo` para verificar también la conexión a MySQL. Son sondas anónimas fuera de las rutas del Ingress. Restrinja la conectividad directa a los pods. `/api/v1/salud` sigue requiriendo JWT. La opción `HttpsEnBalanceador=true` evita la redirección a HTTPS dentro de la API. Resérvela para servicios detrás de CloudFront o de un balanceador que termine TLS.
