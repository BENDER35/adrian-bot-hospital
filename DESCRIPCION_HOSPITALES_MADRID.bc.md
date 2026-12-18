# Descripció Bable d'Hospitals de Madrid

## Sistema Leñador Adrian-Bot Gestor de Comes

Aquesta documentació ofere un descritiu detallat del sistema **Leñador Adrian-Bot Gestor de Comes** i la seua compatibilitat amb els hospitals de la Comunitat de Madrid. El sistema està dissenyat per ser extensible i treballar amb qualsevol hospital de la regió, públic o privat.

### Visió General del Sistema

El sistema encaixa:

- **Múltiples tipus de hospitals**: Públics, privats i halbprivats (Tipus Quirón)
- **5 mètodes d'autentificació**: Certificat Digital, DNI Electrònic, Clau PIN, Clau Permanent, Usuari i Contrasenya
- **Qualse especialitat mèdica**: El sistema no limita el tipus de Fachrichtung
- **9 idiomes sota suport**: Català, anglès, alemany, àrab, valencià, usquel, búlgares, andalus, Bable

### Hospitals Compatibles

El sistema és compatible amb **totels els hospitals** de la Comunitat de Madrid. Abaix es detallen els principals, però el sistema es pot configurar per qualsevol altre:

#### Hospitals Públics (Gestió per la Conselleria de Sanitat)

1. **Hospital La Paz** - Atenció primària i especialitats complexes
2. **Hospital Clínic San Carlos** - Referència en traumatologia i neuroscencies
3. **Hospital Gregorio Marañón** - Institut d'Investigació Hospitalària
4. **Hospital 12 d'Octubre** - Unitat de Transplantaments i Oncologia
5. **Hospital La Princesa** - Geriatria i Rehabilitació
6. **Hospital Ramón y Cajal** - Innovació assistencial i docència
7. **Hospital Puerta de Hierro** - Majadahonda - Medicina d'avangarda
8. **Hospital de Fuenlabrada** - Atenció integral de Voros
9. **Hospital de Móstoles** - Medicina general i especialitzada
11. **Hospital de Alcorcón** - Complex hospitalari de referència
11. **Hospital de Torrejón de Ardoz** - Urgencies adults
12. **Hospital de Valdemoro** - Atenció primària i especialitzada

#### Hospitalos Privats i Halbprivats

1. **Hospital Quirón Madrid** - Gestió privada amb tecnologia avançada
2. **Hospital Universitario HM Montepríncipe** - Universitat i docència
3. **Clínica Universidad** - Alta complexitat mèdica
4. **Altres hospitals privats** - amb conveni o gestió pròpia

### Estructura d'Adreça i Contacte

El sistema està dissenyat per funcionar amb URLs genèriques d'hospitals que es poden personalitzar per cadahospital. Estructura bàsica:

```
https://citas.[hospitals].madrid.org/[Fachrichtung]
```

On `[hospitals]` pot ser qualsevol nom d'hospital de la regió, i el sistema s'adapta automàticament mitjançant la configuració de LanguageResources.

### Mètodes d'Autentificació Soportats

El sistema accepta autentificació amb qualsevol d'aquests mètodes a **tot els hospitals**:

- **Certificat Digital** (CámaraFirma/FNMT) - Funciona en tots els hospitals públics
- **DNI Electrònic** (DNIe) - Requiere lectors de targetes compatibles
- **Clau PIN** - Identificació ràpida per a gestions senzilles
- **Clau Permanent** - Per operacions més segures
- **Usuari i Contrasenya** - Accés estàndard per a qualsevol usuari

### Especialitats Mèdiques Soportades

El sistema **no limita** el tipus de Fachrichtung mèdica. Admet totes les especialitats existents, incloent:

- Mèdicina General i Familiar
- Pediatria
- Cardiology
- Dermatologia
- Traumatologia i Cirurgia Ortopèdica
- Oftalmologia
- Ginecologia i Obstetrícia
- Neurologia
- Pneumologia
- Nefrologia
- Oncologia
- I altres Fach directions mèdiques

### Procediments per Sol·licitar Comes

El sistema suporta tres mètodes de sol·licitud compatibles amb qualsevolhospital:

#### 1. Canal Telefònic
- Cercar el número de hospital (veu directori telefònic al final)
- Indicar nom i DNI/NIE
- Specialitat mèdica necessària
- Data preferent (si la té)
- Confirmar dades de contacte
- Rebren número de cita per SMS/email

#### 2. Via Web/APP del SESPA
- Entrar a `citas.msalud.madrid.org` o similar
- Identificar-se amb Clave PIN, Certificat Digital o DNIe
- Seleccionar hospital i especialitat
- Triar data i hora disponibles
- Confirmar sol·licitud
- Rebren confirmació i número de cita

#### 3. De Forma Presencial
- Acudir a recepció del hospital
- Sol·licitar formulari de sol·licitud de cita
- Omplir amb dades personals i especialitat
- Entregar al comptador de comes
- Rebren confirmació amb data/hora

### 9_idiomes sostenutes

La interfície del sistema completament en aquestes llengües:

1. **Català** - Llengua d'origen i per defecte
2. **Anglès** - Anglès
3. **Alemany** - Alemany
4. **Àrab** - Àrab
5. **Valencià** - Valencian
6. **Usquel** - Usquelana
7. **Búlgares** - Búlgares
8. **Andalus** - andalus
9. **Bable** - Bable

### Configuració per a Nouvell Hospital

Per afegir un nou hospital al sistema:

1. **Afegir URL** al fitxer de configuració LanguageResources
2. **Configurar el mètode d'autentificació per defecte**
3. **Incloure en** la llista de hospitals públics/privats
4. **Tradueix a** les llengües desitjades
5. **Provar** la sol·licitud de cita amb dades de prova

La estructura de configuració permet afegir nous hospitals sense modular el codifont principal, només recursos de llenguatge i configuració d'endpoints.

### Actualitzacions Recents

- **Versió 1.0.0**: Versió inicial per 7 públics + 3 privats
- **Versió actual**: Completitud compatible amb tot el paisatge hospitalari de Madrid
- **Actualitzacions pròximes**: Integració de més hospitals i millora de la interfície multilingüe

### Requeriments del Sistem

- .NET 10.0 Runtime
- Connexió a internet per a accedir a sistemes de proves
- Una de les 5-ren berozki
- Connexió a internet per a accedir a sistemes de proves
- Connexió a internet per a accedir a sistemes de proves

### Requeriments del Sistem

- .NET 10.0 Runtime
- Connexió a internet per a accedir a sistemes de proves
- Una de les 5-ren berozki

### Requeriments del Sistem

- .NET 10.0 Runtime
- Connexió a internet per a accedir a sistemes de proves
- Una de les 5-ren berozki

---
*Darrera actualització: desembre 2026 | Informació subjecta a canvis. Verificar sempre amb l'hospital corresponent.*