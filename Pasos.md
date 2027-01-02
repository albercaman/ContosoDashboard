# Ejecutar
  + `dotnet restore` → Restaura dependencias
  + `dotnet build` → Compila y construye el proyecto
  + `dotnet run`   → Ejecutar

# Práctica del curso 
- Curso:
> https://learn.microsoft.com/es-es/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/9-exercise-implement-product-feature-github-spec-kit

- Práctica
> https://microsoftlearning.github.io/mslearn-github-copilot-dev/Instructions/Labs/LAB_AK_14_implement-spec-driven-development.html

Se añade `.git-hub/copilot-instruction.md` para que la IA sepa que este fichero `pasos.md` no es una guía, si no una bitacora y no hay que leerlo para seguir instrucciones, si no que es un fichero donde se incluyen las instrucciones a posteriori

**PASOS:**

1. Importa el repositorio ContosoDashboard e inicializa GitHub Spec Kit.
2. Revise el proyecto ContosoDashboard y los archivos del kit de especificaciones de GitHub.
3. Generar una constitución basada en los archivos del repositorio.
4. Cree la especificación de características utilizando los req. de las partes interesadas y los estatutos.
5. Actualizar las especificaciones con los requisitos aclarados.
6. Generar el plan técnico utilizando las especificaciones y la constitución.
7. Generar el archivo de tareas utilizando la especificación, el plan y la constitución.
8. Implementa las tareas necesarias para una aplicación MVP (Producto Mínimo Viable).

## 1. Importa el repositorio ContosoDashboard e inicializa GitHub Spec Kit

1. Import repo

> https://github.com/MicrosoftLearning/ContosoDashboard-SSD.git
Propietario: yo. Público

2. Puedes crear un clon local de tu repositorio ContosoDashboard 

Crear directorio del proyecto (`C:\Desarrollo\Proyectos\Microsoft.Learn\ContosoDashboard`) 
y descargar el contenido con
git clone https://github.com/albercaman/ContosoDashboard.git

  - Repositorio en GitHUb: `ContosoDashboard`

3. Para inicializar GitHub Spec Kit dentro de su proyecto existente, ingrese el siguiente comando:

 `specify init --here --integration copilot --script ps`

El kit configura tu workspace para que reconozca los comandos “/speckit.*”.

El comando utiliza los siguientes componentes:
+ --here- Inicializa GitHub Spec Kit en el directorio actual (tu proyecto ContosoDashboard existente).
+ --integration copilot- Configura el proyecto para GitHub Copilot.
+ --script ps- Utiliza scripts de PowerShell ( --script shpara bash/zsh en macOS/Linux).

## 2. Revise el proyecto ContosoDashboard y los archivos del kit de especificaciones de GitHub

- [2.1] Abrir el proyecto en VS Code con `code .`

 CONTOSODASHBOARD (root)
 ├── .github/
 │   ├── agents/                 (GitHub Spec Kit executable workflows that can be triggered via commands)
 │   └── prompts/                (GitHub Spec Kit prompt files that provide detailed instructions for each of the agent workflows)
 ├── .specify/                   (GitHub Spec Kit configuration)
 │   ├── extensions/             (GitHub Spec Kit stores installed extension packages and their resources - commands, templates, hooks, and config - that add optional capabilities beyond the core Specify workflow.)
 │   ├── integrations/           (GitHub Spec Kit stores the project’s active AI-agent integration state and manifests so Specify can install, switch, upgrade, or uninstall agent-specific command wiring safely.)
 │   ├── memory/                 (GitHub Spec Kit stores the project constitution defining core principles and governance rules that all features must follow)
 │   ├── scripts/powershell/     (GitHub Spec Kit uses automation utilities (scripts) for creating features, setting up plans, and managing the specification workflow)
 │   └── templates/              (GitHub Spec Kit provides standardized markdown formats for specs, plans, tasks, and checklists to ensure consistent documentation across all features)
 ├── ContosoDashboard/           (Main application folder)
 │   ├── Data/                   (ApplicationDbContext.cs)
 │   ├── Models/                 (Announcement, Notification, Project, ProjectMember, TaskComment, TaskItem, User)
 │   ├── Pages/                  (_Host, _Imports, Index, Login, Logout, Notifications, Profile, ProjectDetails, Projects, Tasks, Team)
 │   ├── Properties/             (launchSettings.json)
 │   ├── Services/               (CustomAuthenticationStateProvider, DashboardService, NotificationService, ProjectService, TaskService, UserService)
 │   ├── Shared/                 (_Imports, MainLayout, NavMenu, RedirectToLogin)
 │   ├── wwwroot/                (Static files, CSS)
 │   └── Program.cs              (App configuration)
 ├── StakeholderDocs/            (Business requirements)
 └── README.md                   (Application documentation)

- [2.2]	En la vista de chat, para verificar que los comandos de GitHub Spec Kit estén disponibles, escriba 
`/speckit` y se muestran las opciones:

![alt text](docs/assets/flujo-speckit.png)

- [2.3] Preguntar a GHC por este flujo
`Revisa este código base. Explica las features de la aplicación ContosoDashboard y el proposito de los ficheros de GitHub Spec Kit colocados en los directorios .github\ y .specify\ directories.`

RESPUESTA: Ver `docs\Respuesta 2.3.docx`

- [2.4] Adaptar a .NET 9
Tengo la versión .NET 9.0.302, actualiza el fichero .csproj file para esta versión y asegurate que se construye (build) correctamente

- [2.5] (en la ruta `\ContosoDashboard\ContosoDashboard`)
  + `dotnet restore` → Restaura dependencias
  + `dotnet build` → Compila y construye el proyecto
  + `dotnet run`   → Ejecutar

- [2.6] Ir a http://localhost:5000 (no funciona con https)
![alt text](docs/assets/web-main.png)

- [2.7] Chat (GitHub Copilot): “Añadir archivos de GitHub Spec Kit al proyecto ContosoDashboard”. → Se añaden

- [2.8] Sincronizar cambios en GitHub - Ctrl + Shift + G
![Control de código fuente (GIT)](docs/assets/source-control.png)
   + Confirmar los cambios:
   [1] Hay que dar a + en cada archivo o a + en la sección "Changes" para que sean todos → Stage Changes
   [2] Escribir un mensaje en Message o Ctrl+Enter 
   [3] Si GIT no está configurado en VS Code
   ```git
   git config --global user.name "Manuel"
   git config --global user.email ".es"

   git config --local user.name "Manuel G."
   git config --local user.email "76261555+albercaman@users.noreply.github.com"
    ```
   [3] Pulsar Commit
   + Seleccione Sincronizar cambios para enviar la confirmación a GitHub. `Stage → Commit → Push → Pull Request (si procede)`

   ![Sincronizar (GIT)](docs/assets/git-sincronizar.png)
     - Sincronizar → Pull + Push
     - Checkin → Commit + Push
     - Actualizar espacio de trabajo → Pull
     - Subir cambios al servidor → Push
     - Sincronizar con el servidor → Sync Changes


## 3. Generar una constitución basada en los archivos del repositorio.

- Ejecutar (en chat): `/speckit.constitution`
- Se genera `ContosoDashboard\.specify\memory\constitution.md`

## 4. Cree la especificación de características utilizando los req. de las partes interesadas y los estatutos

- Ejecutar (en chat): `/speckit.specify --file StakeholderDocs/document-upload-and-management-feature.md`
> Basado en `.github\agents\speckit.specify.agent.md` y  `\StakeholderDocs\document-upload-and-management-feature.md`

- Crea:
   + **spec.md** (specs\001-document-upload-management\spec.md)
   + **requirements.md** (specs\001-document-upload-management\checklists\requirements.md)
   + También se actualizó .specify/feature.json para incluir esta feature.

## 5. Actualizar las especificaciones con los requisitos aclarados

- Ejecutar en chat `/speckit.clarify`

> Copilot analiza spec.md y evalúa si es necesario formular preguntas aclaratorias

- No se encuentran ambigüedades

## 6. Generar el plan técnico utilizando las especificaciones y la constitución

- Ejecutar en chat `/speckit.plan`
- Se generan plan.md, research.md (investigación), quickstart.md (guía rápida), data-model.md (modelo de datos) y contracts\http-delivery-contract.md (entrega HTTP) → se exponen endpoints de document-ID autenticados en vez de URLs de ficheros estáticos.


## 7. Generar el archivo de tareas utilizando la especificación, el plan y la constitución

- Ejecutar en chat `/speckit.tasks`
- Al ser tan complejo, se cambian los ficheros de specs, etc. a español
- Se cambia la versión de EF Core (8) a la compatible con .NET 11
   + Microsoft.EntityFrameworkCore.SqlServer
   + Microsoft.EntityFrameworkCore.Tools

## 8. Implementa las tareas necesarias para una aplicación MVP (Producto Mínimo Viable)

- Ejecutar en chat `/speckit.implement Tasks: T001 - T018`
- El comando original del curso era `/speckit.implement Implement the MVP first strategy (Tasks: T001 - T045)`, pero se ha cambiado por el anterior porque el fichero `task.md` se simplificó bastante al traducirlo a español
