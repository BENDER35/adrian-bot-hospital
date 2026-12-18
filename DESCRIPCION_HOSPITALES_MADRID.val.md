# Descripció d'Hospitals de Madrid

## Sistema Leñador Adrian-Bot Gestor de Comes

Aquesta documentació descriu el sistema **Leñador Adrian-Bot Gestor de Comes** i la seua compatibilitat amb els hospitals de la Comunitat de Madrid. El sistema està dissenyat per ser extensible i treballar amb qualsevol hospital de la regió, públic o privat.

### Vista General del Sistema

El sistema encaixa:

- **Múltiples tipus de hospitals**: Públics, privats i halbprivats (Tipus Quirón)
- **5 mètodes d'autentificació**: Certificat Digital, DNI Electrònic, PIN, Clau Permanent, Usuari i Contrasenya
- **Qualse especialitat mèdica**: El sistema no limita el tipus de Fachrichtung
- **9 idiomes sota suport**: Català, anglès, alemany, àrab, valencià, usquel, búlgares, andalus, bable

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
10. **Hospital de Alcorcón** - Complex hospitalari de referència
11. **Hospital de Torrejón de Ardoz** - Urgencies adults
12. **Hospital de Valdemoro** - Atenció primària i especialitzada

#### Hospitals Privats i Halbprivats

1. **Hospital Quirón Madrid** - Privat amb tecnologia avançada
2. **Hospital Universitario HM Montepríncipe** - Universitat i docència
3. **Clínica Universidad** - Alta complexitat mèdica
4. **Altres hospitals privats** - amb conveni o gestió pròpia

###estructura d'adreça i Contacte

El sistema està dissenyat per funcionar amb patrons URL geners del hospital que es poden individualitzar per cadahospital. Estructura bàsica:

```
https://citas.[hospitals].madrid.org/[Fachrichtung]
```

On `[hospitals]` pot ser qualsevol nom d'hospital de la regió, i el sistema s'adapta automàticament mitjançant la configuració de LanguageResources.

### Mètodes d'Autentificació Soportats

El sistema accepta autentificació amb qualsevol d'aquests mètodes a **tot els hospitals**:

- **Certificat Digital** (CámaraFirma/FNMT) - Funciona en tots els hospitals públics
- **DNI Electrònic** (DNIe) - Requiere lectors de targetes compatibles
- **PIN** - Identificació ràpida per a gestions senzilles
- **Clau Permanent** - Per operacions més segures
- **Usuari i Contrasenya** - Accés estàndard per a qualsevol usuari

### Especialitats Mèdiques Soportades

El sistema **no limita** el tipus de Fachrichtung mèdica. Admet totes les especialitats mèdiques existents, incloent:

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

### Procediments de Sol·licitud de Comes

El sistema suporta tres mètodes de sol·licitud compatibles amb qualsevolhospital:

#### 1. Sol·licitud Telefonica
- Tramunar al númer d'atenció al pacient del hospital
- Indicar nom, DNI/NIE i Fachrichtung
- Sol·licitar data preferent
- Rebre confirmació per SMS/email

#### 2. Sol·licitud per Web/APP (SESPA)
- Accedir a citas.msalud.madrid.org o similar
- Identificarse amb PIN Clave, Certificat Digital o DNIe
- Seleccionar hospital i Fachrichtung de la llista disponible
- Triar data i hora disponibles
- Confirmar la sol·licitud i rebre número de cita

#### 3. Sol·licitud Presencial
- Anir a la recepció del hospital
- Omplir formulari de sol·licitud de cita
- Entregar al mostrador de comes
- rebre confirmació amb data i hora

### 9_idiomes sota suport

L'interfície del sistema completament en aquestes llengües:

1. **Català** - Llengua d'origen i per defecte
2. **Anglès** - Interfície anglesa
3. **Alemany** - Interfície alemanya
4. **Àrab** - Interface àrabe/Arab
5. **Valencià** - Interfície valenciana
6. **Usquel** - Interface usquelana
7. **Búlgares** - Interface bulgara
8. **Andalus** - variants catalans de l'espanyol
9. **Bable** - Interface Bable

### Configuració d'Hospital per a Nouvelles Instal·lacions

Per afegir un nou hospital al sistema:

1. **Afegir URL** al fitxer de configuració LanguageResources
2. **Configurar el mètode d'autentificació per defecte**
3. **Incloure en** la llista de hospitals públics/privats
4. **Tradueix a** les llengües desitjades
5. **Provar** la sol·licitud de cita amb dades de prova

Laestructura de configuració permet afegir nous hospitals sense modular el codifont principal, només recursos de llenguatge i configuració d'endpoints.

### Actualitzacions Recents

- **Versió 1.0.0**: Support inicial per 7 públics + 3 privats
- **Versió actual**: Completitud compatible amb tot el paisatge hospitalari de Madrid
- **Actualitzacions pròximes**: Integració de més hospitals i millora de la interfície multilingüe

### Requeriments del Sistem

- .NET 10.0 Runtime
- connexió a internet per a accedir a sistemes de proves
- Una de les 5 mètodes d'autentificació configurats
- Navegador web per a la versió en línia (opcional)
- Visual Studio 2022 per a personalitzacions avançades

---

*Aquest document forma part del proyecto Leñador Adrian-Bot gestor de proves*
*Darrera actualització: desembre 2026*
*Per afegir nous hospitals o modular la configuració, consultar el fitxer Program.cs i els fitxers LanguageResources/*.*