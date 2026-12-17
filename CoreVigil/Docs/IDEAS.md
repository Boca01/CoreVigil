# Ideas de CoreVigil

## Proposito

Este documento conserva propuestas y oportunidades de mejora que todavia no forman parte del alcance aprobado de CoreVigil.

Registrar una idea aqui no promete su implementacion, no modifica el estado funcional del proyecto y no la incorpora automaticamente al roadmap. Cada propuesta debe investigarse y evaluarse frente al principio rector de CoreVigil: ofrecer telemetria esencial de forma ligera, clara y poco intrusiva, sin convertirse en un segundo Administrador de tareas.

## Estados utilizados

- CAPTURADA: idea registrada sin analisis tecnico completo.
- EN INVESTIGACION: se esta verificando viabilidad, coste, compatibilidad o utilidad.
- CANDIDATA: existe evidencia suficiente para considerar su aprobacion futura.
- DESCARTADA: no encaja con el proyecto o sus costes superan el beneficio esperado.
- TRASLADADA AL ROADMAP: fue aprobada y ya se planifico como trabajo futuro.

## 1. Estado y presion de RAM

Estado: CAPTURADA.

Avance: el diagnóstico optativo registra memoria física total/disponible, compromiso/límite reportados por Windows y `Pages Input/sec` cuando el contador PDH está disponible. Aún no se calcula ni muestra un estado de presión RAM; primero se deben analizar sesiones reales y definir criterios verificables.

### Problema u oportunidad

El HUD muestra el porcentaje de RAM, pero ese valor aislado no siempre permite distinguir entre uso normal, presion sostenida de memoria y una situacion realmente critica.

### Propuesta

Agregar un indicador visual especifico para RAM que comunique su estado o presion. Puede emplear niveles Normal, Moderado, Alto y Critico, sin presentar la RAM como una temperatura.

Tambien se puede evaluar que la barra cambie gradualmente de color o incorpore un marcador de estado adicional al porcentaje.

### Condiciones

- No duplicar sin necesidad el LED actual de CPU.
- Evitar alertas provocadas por picos breves.
- Definir los estados con metricas verificables.
- Mantener legibilidad y accesibilidad sin depender solamente del color.

## 2. Informacion avanzada de RAM

Estado: CAPTURADA.

Avance: el HUD Full muestra bajo demanda la memoria física disponible y el compromiso/límite reportados por Windows. La idea permanece abierta para investigar presión sostenida, tendencia y datos de módulos; esos aspectos no están implementados.

### Propuesta

Evaluar una vista bajo demanda con informacion como:

- memoria usada y disponible;
- compromiso actual y limite de compromiso;
- paginacion o presion sostenida;
- tendencia reciente;
- capacidad por modulo;
- ranuras o bancos ocupados;
- fabricante y numero de parte;
- tipo de memoria y factor de forma;
- velocidad nominal y velocidad configurada;
- otros datos disponibles a traves del firmware o de Windows.

### Valor esperado

Ayudar a diagnosticar limitaciones de memoria y consultar datos utiles antes de comprar una ampliacion o un repuesto.

### Condiciones

- Mostrar `No disponible` cuando el hardware o firmware no exponga un dato.
- Mantener estos detalles fuera del HUD permanente.
- No afirmar compatibilidad de repuestos basandose solamente en informacion incompleta.

## 3. Investigacion de recuperacion de memoria

Estado: CAPTURADA.

### Problema u oportunidad

Puede surgir la necesidad de recuperar memoria cuando el sistema presenta presion elevada.

### Propuesta

Investigar si existe una intervencion segura y medible que CoreVigil pueda ofrecer. No presentar esta propuesta como un optimizador o liberador milagroso de RAM.

### Preguntas abiertas

- Que accion seria tecnicamente valida y segura.
- En que condiciones estaria justificada.
- Como medir el beneficio antes y despues.
- Como evitar que Windows tenga que volver a cargar inmediatamente datos necesarios.
- Si es preferible ofrecer diagnostico y recomendaciones en lugar de modificar memoria.

## 4. Energia, bateria y causa probable de descarga

Estado: CAPTURADA.

### Problema u oportunidad

El porcentaje de bateria ya esta disponible en Windows, pero no explica por que el equipo se descarga rapidamente durante compilaciones, cargas intensivas u otras tareas.

### Propuesta

Investigar un resumen energetico compacto que pueda incluir:

- estado de alimentacion;
- velocidad o tendencia aproximada de descarga;
- cambios sostenidos de consumo;
- relacion temporal con carga de CPU, GPU u otros recursos;
- posibles contribuyentes presentados como indicios, no como mediciones electricas exactas;
- consumo propio de CoreVigil cuando pueda medirse de manera fiable.

### Condiciones

- No duplicar el indicador normal de bateria de Windows.
- No atribuir consumo exacto a un proceso si la fuente no lo demuestra.
- Mantener el muestreo ligero.
- Diferenciar medicion directa, estimacion e inferencia.

## 5. Temperaturas y salud termica

Estado: CAPTURADA.

### Antecedente

La medicion de temperatura de CPU y GPU ya fue considerada anteriormente, pero las fuentes disponibles no ofrecieron datos fiables en todos los equipos.

### Propuesta

Reabrir la investigacion de temperaturas de CPU, GPU y otros sensores mediante proveedores opcionales y desacoplados.

### Condiciones

- Identificar la fuente y el nombre del sensor.
- No inventar ni estimar temperaturas ausentes.
- Mostrar claramente cuando un sensor no sea compatible.
- Evaluar licencias, dependencias, permisos, rendimiento y mantenimiento.
- No bloquear el inicio ni el resto de la telemetria si un proveedor falla.

## 6. Indicadores visuales de carga o calor

Estado: CAPTURADA.

### Propuesta

Mejorar las barras de estado para que, ademas del relleno azul actual, comuniquen visualmente el nivel de carga o severidad mediante una escala coherente.

### Condiciones

- No confundir carga de recurso con temperatura fisica.
- Conservar contraste y legibilidad.
- Proporcionar una alternativa adicional al color.
- Mantener coherencia entre Full, Mini e icono de bandeja.

## 7. Modos menos intrusivos

Estado: CAPTURADA.

### Problema u oportunidad

Aunque el HUD dispone de opacidad y se puede mover, en determinadas tareas sigue ocupando espacio visual y obliga a recolocarlo u ocultarlo.

### Candidatos para investigar

- Modo Banda horizontal o vertical.
- Modo Esquina con indicadores esenciales.
- Autoocultado con aparicion controlada.
- Modo Solo alerta con bandeja y avisos significativos.
- Presentacion contextual que permanezca discreta y se amplie ante un estado relevante.
- Mayor coordinacion de posicion con el area de trabajo y la barra de tareas.

### Condiciones

- No romper Full, Mini, bandeja, Topmost ni persistencia.
- Evitar animaciones o temporizadores innecesarios.
- Mantener acceso claro a la aplicacion.
- Validar comportamiento con diferentes escalas y configuraciones de pantalla.

## 8. Temas y adaptacion visual a Windows

Estado: CAPTURADA.

### Propuesta

Evaluar:

- tema claro;
- tema oscuro;
- seguir automaticamente el modo de Windows;
- colores configurables;
- atenuacion automatica;
- integracion visual con el area de la barra de tareas;
- estados accesibles que no dependan exclusivamente de rojo y verde.

### Condiciones

- Mantener la identidad visual de CoreVigil.
- Evitar complejidad desproporcionada en la persistencia.
- Comprobar contraste en todos los temas.
- No prometer integracion nativa con la barra de tareas sin investigacion previa.

## 9. Auditoria integral del repositorio

Estado: CANDIDATA.

### Objetivo

Auditar todo el repositorio para localizar inconsistencias, documentacion desalineada, regresiones, deuda tecnica y reparaciones necesarias.

### Alcance propuesto

- arquitectura y separacion de responsabilidades;
- adquisicion de CPU, frecuencia, RAM y procesos;
- Full, Mini, bandeja, Topmost, Alt+Tab y opacidad;
- persistencia y restauracion;
- geometria, resolucion, DPI y multimonitor;
- diagnostico interno y retencion de logs;
- pruebas automatizadas y manuales;
- documentacion publica;
- dependencias, licencias y seguridad;
- rendimiento y consumo propio.

### Regla de trabajo

La auditoria debe observar y clasificar antes de modificar. Un hallazgo no implica automaticamente una refactorizacion o reconstruccion.

## Flujo de promocion

Una propuesta solo sale de este documento cuando:

1. su problema y beneficio estan definidos;
2. se ha investigado la viabilidad;
3. se conocen riesgos y limites;
4. encaja con el principio rector;
5. se aprueba expresamente;
6. se traslada al roadmap con alcance y criterios de validacion.
