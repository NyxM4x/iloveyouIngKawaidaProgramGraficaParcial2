# Simulacro de incendio en la FICCT

proyecto 2 program grafica

## Ejecutable y video

No están dentro del código: se descargan desde [Releases](https://github.com/NyxM4x/iloveyouIngKawaidaProgramGraficaParcial2/releases/latest).

| Archivo | Qué es |
|---|---|
| [SimulacroFICCT_Windows.zip](https://github.com/NyxM4x/iloveyouIngKawaidaProgramGraficaParcial2/releases/latest/download/SimulacroFICCT_Windows.zip) | Ejecutable de Windows. Extraer todo y abrir `SimulacroFICCT.exe`, no necesita Unity |
| [Video_Gameplay.mp4](https://github.com/NyxM4x/iloveyouIngKawaidaProgramGraficaParcial2/releases/latest/download/Video_Gameplay.mp4) | Video de una partida completa |

## Controles

| Tecla | Acción |
|---|---|
| W A S D o flechas | Moverse |
| Ratón | Mirar |
| Shift izquierdo | Correr |
| C (mantener) | Agacharse |
| E | Interactuar |
| Clic izquierdo (mantener) | Rociar con el extintor |
| R | Reiniciar al terminar la partida |

## Misiones

| Misión | Cómo |
|---|---|
| Rescatar a las 3 atrapadas | Personas en rojo en los pisos 2, 3 y 4. Con **E** siguen al jugador hasta el patio. Hay 4 minutos desde que suena la alarma |
| Pulsar la alarma | En el aula izquierda de planta baja, con **E**. Si nadie la pulsa, suena sola a los 45 s |
| Cerrar la puerta del aula con fuego | Puerta roja del aula del medio de planta baja, con **E** y sin nadie dentro |

Se pierde si la vida llega a 0 (fuego o humo) o si se acaba el tiempo. Al terminar aparecen los resultados.

## Dónde está cada función

Los scripts están en `Assets/Scripts/` y `Assets/Scripts/Emergencia/`. Los objetos citados están en la escena `Escenario`.

| Requisito | Qué hace | Dónde está |
|---|---|---|
| R1.1 Edificio | 4 pisos, aulas, laboratorio en el piso 2, 2 escaleras, techo y patio | Objetos `Edificio` (`Piso_2/Laboratorio`), `Patio` y `PuntoEncuentro`; prefabs en `Assets/Prefabs/` |
| R1.2 Salidas | Salida principal y salida de emergencia, rotuladas | Fachada de `Edificio/Piso_1`, marcadores `Marcador_Salida` y objeto `Senales` |
| R1.3 Colisiones | No se atraviesan paredes ni se sale del escenario | Colliders del edificio y del patio; `LimiteEscenario.cs` en `Jugador` |
| R2.1 Personas | 24 personas con NavMesh repartidas en los 4 pisos | Objetos `Personas` y `Navegacion`; `PersonaEvacuando.cs` |
| R2.2 Rutina y evacuación | Pasean antes de la alarma y después van al patio | `PersonaEvacuando.cs`: `Pasear()` y `Evacuar()` |
| R2.3 Variedad | Velocidad y sitio de llegada al azar; una desorientada espera guía | `PersonaEvacuando.cs`: `Awake()`, `IrAlEncuentro()` y `EsperarGuia()` |
| R3.1 Atrapadas | Con E siguen al jugador hasta el patio | `PersonaEvacuando.cs`: `EsperarGuia()` |
| R3.2 Misiones | Pulsar la alarma y cerrar la puerta | `GestorMisiones.cs`: `Interactuar()`; objeto `Puerta_Aula2` |
| R3.3 Resultados | Tiempo, salvadas, misiones, éxito o fracaso y reinicio | `GestorMisiones.cs`: `Terminar()` |
| R4.1 Extintor | Se recoge y apaga fuegos pequeños con raycast y partículas | `Extintor.cs`; `Fuego.cs`: `Rociar()`; objeto `Extintor` |
| R4.2 Fuego y humo | El fuego crece y aparece en zonas nuevas; agachado el humo daña menos | `Fuego.cs`, `HumoAmbiente.cs`, `SaludJugador.cs`, `ControladorPrimeraPersona.cs`: `Agacharse()` |
| R4.3 Ruta bloqueada | Escombros con `NavMeshObstacle` que obligan a recalcular la ruta | `GestorEmergencia.cs`: `BloquearRuta()`; objeto `Escombros` |
| R4.4 Señales y luces | Señales en estado normal, emergencia y bloqueado; apagón de luces | `Assets/Shaders/SG_SenalSalida.shadergraph`, materiales `Mat_Senal*`, `LucesAlarma.cs`, objetos `Senales` y `LucesNormales` |

La emergencia la arranca `GestorEmergencia.cs`, que avisa al resto mediante los eventos `alIniciarEmergencia` y `alBloquearRuta` conectados en el Inspector.
