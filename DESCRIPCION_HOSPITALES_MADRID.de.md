# Madrid Krankenhäuser Beschreibung

## Leñador Adrian-Bot Terminmanager-System

Diese Dokumentation beschreibt das **Leñador Adrian-Bot Terminmanager-System** und seine Kompatibilität mit Krankenhäusern der Comunidad von Madrid. Das System ist so konzipiert, dass es erweiterbar ist und mit jedem Krankenhaus der Region funktioniert, öffentlich oder privat.

### System Übersicht

Das Terminmanager unterstützt:

- **Mehrere Krankenhaustypen**: Öffentlich, privat und halbprivat (Typ Quirón)
- **5 Authentifizierungsmethoden**: Digitale Signatur, eID, PIN, Dauerhafter Schlüssel, Benutzername und Passwort
- **Jede medizinische Fachrichtung**: Das System beschränkt den Fachrichtungstyp nicht
- **9 unterstützte Sprachen**: Spanisch, Englisch, Deutsch, Arabisch, Valencianisch, Baskisch, Bulgarisch, Andalusisch, Babel

### Kompatible Krankenhäuser

Das System ist kompatibel mit **allen Krankenhäusern** der Comunidad von Madrid. Im Folgenden werden die Haupt angegeben, aber das System kann für jedes andere konfiguriert werden:

#### Öffentliche Krankenhäuser (von der Gesundheitsministerium verwaltet)

1. **Hospital La Paz** - Grundversorgung und komplexe Fachgebiete
2. **Hospital Clínico San Carlos** - Referenz in Traumatologie und Neurowissenschaften
3. **Hospital Gregorio Marañón** - Institut für Krankenhausforschung
4. **Hospital 12 de Octubre** - Transplantations- und Onkologieeinheit
5. **Hospital La Princesa** - Geriatrie und Rehabilitation
6. **Hospital Ramón y Cajal** - Innovative Versorgung und Lehre
7. **Hospital Puerta de Hierro** - Majadahoda - Spitzentechnologie
8. **Hospital de Fuenlabrada** - Integrale Vorort-Versorgung
9. **Hospital de Móstoles** - Allgemeine und Fachmedizin
10. **Hospital de Alcorcón** - Referenzkrankenhauskomplex
11. **Hospital de Torrejón de Ardoz** - Erwachsenen-Notfälle
12. **Hospital de Valdemoro** - Grund- und Fachversorgung

#### Private und Halbprivate Krankenhäuser

1. **Hospital Quirón Madrid** - Privates mit fortschrittlicher Technologie
2. **Hospital Universitario HM Montepríncipe** - Universität und Lehre
3. **Klinik Universidad** - Hohe medizinische Komplexität
4. **Weitere private Krankenhäuser** - Mit Abkommen oder eigener Verwaltung

### Adress- und Kontaktstruktur

Das System so konzipiert, mit generischen Krankenhaus-URL-Mustern zu funktionieren, die pro Krankenhaus individualisiert werden können. Grundstruktur:

```
https://citas.[krankenhaus].madrid.org/[fachrichtung]
```

Wo `[krankenhaus]` jeden Namen eines Krankenhauses in der Region sein kann, und das System automatisch durch LanguageResources-Konfiguration angepasst wird.

### Unterstützte Authentifizierungsmethoden

Das System akzeptiert Authentifizierung mit einer dieser Methoden an **jedes Krankenhaus**:

- **Digitale Signatur** (CámaraFirma/FNMT) - Funktioniert in allen öffentlichen Krankenhäusern
- **eID** (DNIe) - Erfordert kompatiblen Kartenleser
- **PIN** - Schnelle Identifizierung für einfache Verwaltung
- **Dauerhafter Schlüssel** - Für sicherere Operationen
- **Benutzername und Passwort** - Standardzugang für jeden Nutzer

### Unterstützte medizinische Fachrichtungen

Das System **beschränkt nicht** den Fachrichtungstyp der Medizin. Es unterstützt alle vorhandenen Fachrichtungen, einschließlich:

- Allgemeine und Familiäre Medizin
- Pediatrie
- Kardiologie
- Dermatologie
- Traumatologie und Orthopädie
- Oftalmologie
- Gynäkologie und Geburtshilfe
- Neurologie
- Pneumologie
- Nefrologie
- Onkologie
- Und alle anderen medizinischen Fachrichtungen

### Terminanforderungsverfahren

Das System unterstützt drei Anforderungsmethoden, die mit jedem Krankenhaus kompatibel sind:

#### 1. Telefonische Anforderung
- Anruf der Patientenbetreuungsnummer des Krankenhauses
- Namen, DNI/NIE und Fachrichtung angeben
- Bevorzugtes Datum anfordern
- Bestätigung per SMS/email erhalten

#### 2. Web/APP-Anforderung (SESPA)
- Zugriff auf citas.msalud.madrid.org oder ähnlich
- Identifizierung mit PIN Clave, Digitales Zertifikat oder DNIe
- Krankenhaus und Fachrichtung aus verfügbarer Liste auswählen
- Verfügbares Datum und Zeit auswählen
- Anfrage bestätigen und Terminnummer erhalten

#### 3. Persönliche Anforderung
- Zur Rezeption des Krankenhauses gehen
- Formular zur Terminanforderung ausfüllen
- Am Schalter für Termine abgeben
- Bestätigung mit Datum und Uhrzeit erhalten

### 9 Unterstützte Sprachen

Die Systemoberfläche komplett in diesen Sprachen:

1. **Spanisch** - Originalsprache und Standard
2. **English** - Englischsprachige Schnittstelle
3. **Deutsch** - Germanische Sprachschnittstelle
4. **العربية** - Arabische/Arabisch-Schnittstelle
5. **Valencian** - Valencianischsprachige Schnittstelle
6. **Euskera** - Basken-Sprachschnittstelle
7. **Български** - Bulgarische Sprachschnittstelle
8. **Andaluz** - andalusische spanische Variante
9. **Bable** - Babelsprachliche Schnittstelle

### Krankenhauskonfiguration für neue Einrichtungen

Um ein neues Krankenhaus dem System hinzuzufügen:

1. **URL im LanguageResources-Konfigurationsdatei hinzufügen**
2. **Standard-Authentifizierungsmethode konfigurieren**
3. **Öffentliche/private Krankenhäuserliste einbeziehen**
4. **Nach gewünschter Sprache(n) übersetzen**
5. **Mit Testdaten testen**

Die Konfigurationsstruktur ermöglicht das Hinzufügen neuer Krankenhäuser ohne Veränderung des Haupt-Quellcodes, nur Sprachressourcen und Endpoint-Konfiguration.

### Kürzliche Aktualisierungen

- **Version 1.0.0**: Initiale Unterstützung für 7 öffentliche + 3 private Krankenhäuser
- **Aktuelle Version**: Vollständige Kompatibilität mit gesamter Madrid-Krankenhauslandschaft
- **Zukünftige Aktualisierungen**: Integration weiterer Krankenhäuser und Verbesserung der mehrsprachigen Schnittstelle

### Systemanforderungen

- .NET 10.0 Runtime
- Internetverbindung für Krankenhaus-System-Zugriff
- Eine der 5 konfigurierten Authentifizierungsmethoden
- Webbrowser für die Online-Version (optional)
- Visual Studio 2022 für erweiterte Individualisierungen

---

*Dieses Dokument ist Teil des Projekts Leñador Adrian-Bot Terminmanager*
*Letzte Aktualisierung: Dezember 2026*
*Zum Hinzufügen neuer Krankenhäuser oder zur Modifikation der Konfiguration, Program.cs und die LanguageResources/* Dateien konsultieren.*