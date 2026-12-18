# Madrid Hospitals Description

## Leñador Adrian-Bot Appointment Manager System

This documentation describes the **Leñador Adrian-Bot appointment manager system** and its compatibility with hospitals in the Community of Madrid. The system is designed to be extensible and work with any hospital in the region, public or private.

### System Overview

The appointment manager supports:

- **Multiple hospital types**: Public, private and semi-private (type Quirón)
- **5 authentication methods**: Digital Certificate, eID, PIN Code, Permanent Key, Username and Password
- **Any medical specialty**: The system does not limit specialty type
- **9 supported languages**: Spanish, English, German, Arabic, Valencian, Basque, Bulgarian, Andaluz, Bable

### Compatible Hospitals

The system is compatible with **all hospitals** in the Community of Madrid. Below are the main ones, but the system can be configured for any other:

#### Public Hospitals (Managed by the Health Ministry)

1. **Hospital La Paz** - Primary care and complex specialties
2. **Hospital Clínico San Carlos** - Reference in traumatology and neurosciences
3. **Hospital Gregorio Marañón** - Hospital Research Institute
4. **Hospital 12 de Octubre** - Transplants and Oncology unit
5. **Hospital La Princesa** - Geriatrics and Rehabilitation
6. **Hospital Ramón y Cajal** - Innovative care and teaching
7. **Hospital Puerta de Hierro** - Majadahonda - Cutting-edge medicine
8. **Hospital de Fuenlabrada** - Integral suburban care
9. **Hospital de Móstoles** - General and specialized medicine
10. **Hospital de Alcorcón** - Reference hospital complex
11. **Hospital de Torrejón de Ardoz** - Adult emergencies
12. **Hospital de Valdemoro** - Primary and specialized care

#### Private and Semi-Private Hospitals

1. **Hospital Quirón Madrid** - Private with advanced technology
2. **Hospital Universitario HM Montepríncipe** - University and teaching
3. **Clínica Universidad** - High medical complexity
4. **Other private hospitals** - With agreement or own management

### Address and Contact Structure

The system is designed to work with generic hospital URL patterns that can be customized per hospital. Basic structure:

```
https://citas.[hospital].madrid.org/[specialty]
```

Where `[hospital]` can be any hospital name in the region, and the system adapts automatically through LanguageResources configuration.

### Supported Authentication Methods

The system accepts authentication with any of these methods at **any hospital**:

- **Digital Certificate** (CámaraFirma/FNMT) - Works in all public hospitals
- **eID** (DNIe) - Requires compatible card reader
- **PIN Code** - Quick identification for simple management
- **Permanent Key** - For more secure operations
- **Username and Password** - Standard access for any user

### Supported Medical Specialties

The system **does not limit** medical specialty type. It supports all existing specialties, including:

- General and Family Medicine
- Pediatrics
- Cardiology
- Dermatology
- Traumatology and Orthopedic Surgery
- Ophthalmology
- Gynecology and Obstetrics
- Neurology
- Pulmonology
- Nephrology
- Oncology
- And all other medical specialties

### Appointment Request Procedures

The system supports three request methods compatible with any hospital:

#### 1. Telephone Request
- Call the hospital's patient attention number
- Indicate name, DNI/NIE and specialty
- Request preferred date
- Receive confirmation via SMS/email

#### 2. Web/App Request (SESPA)
- Access citas.msalud.madrid.org or similar
- Identify with PIN Clave, Digital Certificate or DNIe
- Select hospital and specialty from available list
- Choose available date and time
- Confirm request and receive appointment number

#### 3. In-Person Request
- Go to hospital reception
- Fill out appointment request form
- Submit at appointments counter
- Receive confirmation with date/time

### 9 Supported Languages

The system interface completely in these languages:

1. **Spanish** - Original language and default
2. **English** - English language support
3. **Deutsch** - German language interface
4. **العربية** - Arabic/Arabic interface
5. **Valencian** - Valencian language interface
6. **Euskera** - Basque language interface
7. **Български** - Bulgarian language interface
8. **Andaluz** - Andalusian Spanish variant
9. **Bable** - Bable language variant

### Hospital Configuration for New Facilities

To add a new hospital to the system:

1. **Add URL** in LanguageResources configuration file
2. **Configure default authentication method**
3. **Include in** public/private hospitals list
4. **Translate messages** to desired language(s)
5. **Test** appointment request with test data

The configuration structure allows adding new hospitals without modifying main source code, only language resources and endpoint configuration.

### Recent Updates

- **Version 1.0.0**: Initial support for 7 public + 3 private hospitals
- **Current Version**: Full compatibility with entire Madrid hospital ecosystem
- **Future Updates**: Integration with more hospitals and multilingual interface improvement

### System Requirements

- .NET 10.0 Runtime
- Internet connection for hospital system access
- One of 5 configured authentication methods
- Web browser for online version (optional)
- Visual Studio 2022 for advanced customizations

---

*This document is part of the Leñador Adrian-Bot appointment manager project*
*Last update: December 2026*
*To add new hospitals or modify configuration, consult Program.cs and LanguageResources/* files.*