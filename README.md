# 🎬 Video Tienda La Huesera

Sistema de control de préstamo de películas para la video tienda **La Huesera**.
Proyecto final de Programación de Software — ITM.

Incluye una **aplicación de escritorio** (WinForms con formulario MDI), una **aplicación web** (Blazor WebAssembly), una **API** publicada en **Azure** y una **base de datos** en **Azure SQL**.

---

## 📁 Estructura de la solución

| Proyecto | Tecnología | Qué hace |
|---|---|---|
| `LaHueseraBack` | ASP.NET Core Web API (.NET 10) | API con el control de acceso (login y roles) y los datos que consume la web. **Publicada en Azure** |
| `LaHueseraFront` | Blazor WebAssembly (.NET 10) | Aplicación web: consulta, maestro-detalle y vista. Pide todos los datos a la API |
| `LaHueseraEscritorio` | Windows Forms (.NET Framework 4.7.2) | Aplicación de escritorio con formulario principal MDI. Login por la API y **conexión manual** directa a la base de datos |
| `LaHueseraControlador` | Biblioteca de clases (.NET 10) | Entidades compartidas (`Pelicula`, `Cliente`, `Prestamo`, `Usuario`, etc.) |
| `Script_LaHuesera.sql` | SQL Server | Script que crea las tablas, la vista y los datos de prueba |

---

## ☁️ Servicios en Azure

| Servicio | Dirección |
|---|---|
| **API (Swagger)** | https://lahuesera-api-itm-atgudrdvdsbhgzct.brazilsouth-01.azurewebsites.net/swagger |
| **Base de datos** | Servidor `servidor-lahuesera-itm.database.windows.net` · Base `LaHuesera` |

> ⏱️ **Plan gratuito:** la API y la base de datos **se duermen** cuando nadie las usa. La primera petición después de un rato puede tardar o fallar. Si pasa, espera unos segundos e intenta de nuevo.
>
> **Antes de una presentación**, abre la URL de Swagger unos minutos antes para despertarlas.

---

## 🛠️ Requisitos

- **Visual Studio** actualizado (la solución usa el formato `.slnx`, que solo abren las versiones recientes).
- En el **Visual Studio Installer**, estas cargas de trabajo:
  - **Desarrollo de escritorio de .NET** (para el proyecto de escritorio, .NET Framework 4.7.2)
  - **ASP.NET y desarrollo web** (para la API y la web, .NET 10)

**No necesitas SQL Server en tu PC**: la base de datos está en Azure.

---

## ▶️ Cómo ejecutar

La **API ya está corriendo en Azure**, así que **no hay que ejecutar `LaHueseraBack`**.

### Aplicación web
1. Clic derecho en `LaHueseraFront` → **Establecer como proyecto de inicio**.
2. **F5**. Se abre en el navegador (`https://localhost:...`). La web corre en tu PC, pero los datos vienen de la API en Azure.

### Aplicación de escritorio
1. ⚠️ Primero, **tu IP debe estar autorizada** en el firewall de Azure (ver la siguiente sección).
2. Clic derecho en `LaHueseraEscritorio` → **Establecer como proyecto de inicio**.
3. **F5**.

---

## 🔥 Firewall de Azure (solo para el escritorio)

La aplicación de escritorio se conecta **directo** a la base de datos, y Azure **bloquea** todas las conexiones que no estén autorizadas.

| Aplicativo | ¿Necesita la IP autorizada? |
|---|---|
| Web | ❌ No (todo pasa por la API) |
| Login del escritorio | ❌ No (pasa por la API) |
| Datos del escritorio (consultas, actualizaciones, préstamos) | ✅ **Sí** |

**Para autorizar tu IP:**
1. Entra a https://cualmiip.com y copia tu IP.
2. Envíasela a quien administra Azure (**Freiman**) para que la agregue en:
   *Portal de Azure → `servidor-lahuesera-itm` → Seguridad → Redes → Reglas de firewall*.

> La IP **cambia** según la red (casa, universidad, datos del celular) y a veces el proveedor de internet la cambia sola. Si el escritorio dice **"Fallo la conexión"**, lo más probable es que tu IP cambió.
>
> 📌 **Día de la sustentación:** autorizar la IP del PC y la red donde se va a presentar.

---

## 👤 Usuarios de prueba

Los crea el `Script_LaHuesera.sql` en la tabla `Usuarios`.

| Usuario | Contraseña | Rol | Nombre |
|---|---|---|---|
| `GABRIEL` | `1234` | Administrador | Gabriel Taborda (Admin) |
| `ADMIN` | `1234` | Administrador | Administrador La Huesera |
| `SAMUEL` | `5678` | Empleado | Samuel Cajero (Empleado) |
| `EMPLEADO` | `5678` | Empleado | Empleado Mostrador |
| `CLIENTE` | `1111` | Cliente | Cliente Invitado |

## 🗃️ Datos de prueba

El script también carga:

- **5 clientes** (documentos `1010` a `5050`).
- **7 películas** (códigos `101` a `107`), con **un solo ejemplar** cada una.
- **4 préstamos**: las películas **101 (LA HUESERA)** y **103 (EL RESPLANDOR)** están **prestadas**; las demás están disponibles.

---

## 🗄️ Base de datos local (opcional)

Solo si quieres trabajar sin conexión a Azure:

1. Ejecuta `Script_LaHuesera.sql` en tu SQL Server Express local (crea la base `LAHUESERA`).
2. La **API** usa la base local automáticamente cuando la ejecutas desde Visual Studio (cadena `LocalConnection` en `appsettings.json`). En Azure, esa cadena se reemplaza por la de Azure desde la configuración del App Service.
3. El **escritorio** está configurado para Azure en `LaHueseraEscritorio/Modelo/DB.cs`. **No subas cambios de ese archivo** apuntando a tu base local.

> ⚠️ No ejecutes este script completo en la base de Azure: las líneas `CREATE DATABASE` y `USE` no funcionan allá.

---

## 🌿 Flujo de trabajo con Git

**Nadie sube cambios directo a `main`.** `main` es siempre la versión que funciona.

1. Antes de empezar: `git pull` en `main` para bajar lo último.
2. Crea una rama para tu tarea: `git switch -c nombre-de-la-tarea`.
3. Guarda tus cambios: `git add .` y `git commit -m "descripción de lo que hiciste"`.
4. Sube tu rama: `git push -u origin nombre-de-la-tarea`.
5. En GitHub, crea un **Pull Request** hacia `main`.
6. Otro compañero lo revisa y prueba. Si funciona, se hace **merge**.

---

## 🔒 Seguridad

Este repositorio es **privado** porque contiene la cadena de conexión de Azure. **No lo hagas público** ni compartas el archivo `DB.cs` fuera del equipo.
