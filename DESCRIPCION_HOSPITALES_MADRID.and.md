# Descripción Andaluz de los Hospitales de Madrid

## Sistema Leñador Adrian-Bot Gestor de Comes

Este documento ofrece una descriición detallada del sistema **Leñador Adrian-Bot Gestor de Comes** y su compatibilidad con los hospitals de la Comunitat de Madrid. El sistema está diseñado para ser extensible y funcionar con cualquier hospital de la región, público o privado.

### Visión General del Sistema

El sistema encaixa:

- **Múltiples tipos de hospitals**: Públicos, privados y semi-privados (tipo Quirón)
- **5 métodos de autenticación**: Certificado Digital, DNI Electrónico, Clave PIN, Clave Permanente, Usuario y Contraseña
- **Cualquier especialidad médica**: El sistema no limita el tipo de Fachrichtung
- **9 idiomas soportados**: Español, English, Deutsch, árabe, valencià, euskera, búlgares, andalus, Bable

### Hospitals Compatibles

El sistema es compatible con **todos los hospitals** de la Comunitat de Madrid. A continuación se detallan los principales, pero el sistema puede configurarse para cualquier otro:

#### Hospitals Públicos (Gestión por la Consejería de Sanidad)

1. **Hospital La Paz** - Atención primaria y especialidades complejas
2. **Hospital Clínic San Carlos** - Referencia en traumatología y neurociencias
3. **Hospital Gregorio Marañón** - Instituto de Investigación Hospitalaria
4. **Hospital 12 d'Octubre** - Unidad de Trasplantes y Oncología
5. **Hospital La Princesa** - Geriatría y Rehabilitación
6. **Hospital Ramón y Cajal** - Innovación asistencial y docencia
7. **Hospital Puerta de Hierro** - Majadahonda - Medicina de vanguardia
8. **Hospital de Fuenlabrada** - Atención integral suburban
9. **Hospital de Móstoles** - Medicina general y especializada
10. **Hospital de Alcorcón** - Complejo hospitalario de referencia
11. **Hospital de Torrejón de Ardoz** - Urgencias y adultos
12. **Hospital de Valdemoro** - Atención primaria y especializada

#### Hospitals Privados y Semi-Privados

1. **Hospital Quirón Madrid** - Gestión privada con tecnología avanzada
2. **Hospital Universitario HM Montepríncipe** - Universidad y docencia
3. **Clínica Universidad** - Alta complejidad médica
4. **Otros hospitals privados** - Con convenio o gestión propia

### Estructura de Direcciones y Contacto

El sistema está diseñado para funcionar con URLs genéricas de hospitales que pueden personalizarse por hospital. Estructura básica:

```
https://citas.[hospital].madrid.org/[especialidad]
```

Donde `[hospital]` puede ser cualquier nombre de hospital de la región, y el sistema se adapta automáticamente mediante la configuración de LanguageResources.

### Métodos de Autenticación Soportados

El sistema acepta autenticación con cualquiera de estos métodos en **cualquier hospital**:

- **Certificado Digital** (CámaraFirma/FNMT) - Funciona en todos los hospitals públicos
- **DNI Electrónico** (DNIe) - Requiere lector de tarjetas compatible
- **Clave PIN** - Identificación rápida para gestiones sencillas
- **Clave Permanente** - Para operaciones más seguras
- **Usuario y Contraseña** - Acceso estándar para cualquier usuario

### Especialidades Médicas Soportadas

El sistema **no limita** el tipo de especialidad médica. Admite todas las especialidades existentes, incluyendo:

- Medicina General y Familiar
- Pediatría
- Cardiology
- Dermatología
- Traumatología y Cirugía Ortopédica
- Oftalmología
- Ginecología y Obstetricia
- Neurología
- Pneumología
- Nefrología
- Oncología
- Y todas las demás especialidades médicas

### Procedimientos de Solicitud de Comes

El sistema soporta tres métodos de solicitud compatibles con cualquier hospital:

#### 1. Solicitud Telefónica
- Llamar al número de atención al paciente del hospital
- Indicar nombre, DNI/NIE y especialidad
- Solicitar fecha preferente
- Recibir confirmación por SMS/email

#### 2. Solicitud por Web/APP (SESPA)
- Acceder a citas.msalud.madrid.org o similar
- Identificarse con Clave PIN, Certificado Digital o DNIe
- Seleccionar hospital y especialidad de la lista disponible
- Elegir fecha y hora de entre las disponibles
- Confirmar la solicitud y recibir número de cita

#### 3. Solicitud Presencial
- Acudir a recepción del hospital
- Rellenar formulario de petición de cita
- Entregar en mostrador de comes
- Recibir confirmación con fecha y hora

### 9_idiomas soutenutes

La interfaz del sistema completamente en estas lenguas:

1. **Español** - Idioma original y predeterminado
2. **English** - Idioma inglés
3. **Deutsch** - Interfaz en alemán
4. **العربية** - Interfaz en árabe/árabe
5. **Valencian** - Interfaz en valenciano
6. **Euskera** - Interfaz en euskera
7. **Български** - Interfaz en búlgaro
8. **Andaluz** - Variante andaluza del español
9. **Bable** - Variante bable

### Configuración para Nuevo Hospital

Para añadir un nuevo hospital al sistema:

1. **Añadir URL** en el archivo de configuración LanguageResources
2. **Configurar método de autenticación** por defecto
3. **Incluir en la lista** de hospitals públicos/privados
4. **Traducir mensajes** al(s) idioma(s) deseados
5. **Probar** la solicitud de cita con datos de prueba

La estructura de configuración permite añadir nuevos hospitals sin modificar el código fuente principal, solo los recursos de lenguaje y la configuración de endpoints.

### Actualizaciones Recientes

- **Versión 1.0.0**: Soporte inicial para 7 públicos + 3 privados
- **Versión actual**: Compatibilidad completa con TODO el ecosistema hospitalario de Madrid
- **Próximas actualizaciones**: Integración con más hospitals y mejora de la interfaz multilingüe

### Requisitos del Sistema

- .NET 10.0 Runtime
- Conexión a internet para acceso a sistemas de citas
- Uno de los 5 métodos de autenticación configurados
- Navegador web para la versión online (opcional)
- Visual Studio 2022 para personalizaciones avanzadas

---

*Este documento forma parte del proyecto Leñador Adrian-Bot gestor de comes de madrid*
*Última actualización: diciembre 2026*
*Para añadir nuevos hospitals o modificar configuración, consultar el archivo Program.cs y los recursos LanguageResources/*.*