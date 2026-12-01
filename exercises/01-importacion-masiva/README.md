# Importar un millón de cuentas de usuario

Tu servicio recibe un CSV UTF-8 con hasta un millón de cuentas. Una vez recibido el archivo, el cliente obtiene un identificador y puede consultar el avance mientras el servidor procesa y guarda las cuentas. Usa datos sintéticos en todas las pruebas.

## Contrato compartido

| Operación | Entrada | Resultado |
| --- | --- | --- |
| `POST /imports` | `multipart/form-data` con el campo `file` | `202 Accepted` con `{"importId":"..."}` cuando el archivo quedó disponible para procesarse |
| `GET /imports/{importId}` | Identificador devuelto al cargar el archivo | `200 OK` con estado y contadores, o `404 Not Found` para un identificador desconocido |

La respuesta de estado incluye `importId`, `status`, `processed`, `imported`, `rejected` y `duplicates`. Los estados son `queued`, `processing`, `completed` y `failed`. Cada fila procesada cuenta una vez en uno de los tres resultados finales. Por tanto, `processed = imported + rejected + duplicates`. La cabecera del CSV queda fuera del conteo.

El CSV contiene las columnas `externalId,email,fullName`. Los tres campos son obligatorios, el correo debe tener un formato válido y `externalId` identifica de forma única a la cuenta. Si un ID válido ya existe, conserva la cuenta guardada y cuenta la fila como duplicada. Una fila con datos inválidos se registra como rechazada y el procesamiento continúa.

## Iteraciones

1. **Prueba el flujo con C#.** Implementa los dos endpoints y usa [cuentas-ejemplo.csv](fixtures/cuentas-ejemplo.csv) con una base de datos vacía. Al completar, espera cuatro filas procesadas, dos importadas, una rechazada y una duplicada.
2. **Escala la importación.** Genera 10.000 cuentas sintéticas y después un millón. Procesa y persiste por lotes, con memoria acotada también durante la recepción del archivo. Registra duración, filas por segundo y pico de memoria del proceso o de los procesos que reciben y procesan el archivo.
3. **Prueba la recuperación.** Detén el proceso a mitad de la importación y reinícialo. Verifica que la importación pueda completar con el mismo identificador y que los contadores finales y las cuentas guardadas coincidan con una ejecución sin interrupciones. Al volver a cargar el mismo archivo como una importación nueva, el total de cuentas guardadas debe mantenerse.
4. **Repite en Node.js y conecta Angular.** Usa los mismos archivos y el mismo contrato en Node.js. En Angular, permite cargar el archivo y ver el estado, los contadores y el resultado final. Repite el flujo con ambas APIs usando la misma interfaz.

Usa el [PostgreSQL local del repositorio](../../README.md#postgresql-local) para ambas APIs. Diseña cómo persistir las cuentas y el avance de cada importación. Documenta esas decisiones junto con los resultados obtenidos.
