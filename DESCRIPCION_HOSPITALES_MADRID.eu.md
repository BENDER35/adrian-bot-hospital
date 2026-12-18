# Madridako Hospitalen Deskribapena

## Leñador Adrian-Bot Sistema de Comes

 behasoko dokumentu deskribapena Madridko hospitalen eta sistemaaren arteko kompatibiltasuna deskribatzen du. Sistemak ezartzen denarra izatea eta Madridko hirien dagoenean apurtu daiteke, izan Guamguna edo privatra izatea.

### Iruzkinaren Kalitatea

Sistema honala bidez:

- **Hospitalen multibideak**: öffentikoak, privat eta halbprivada (Tipo Kuireon)
- **5 aukeraren alterna**: Digit Zertifikatu, DNI-e, PIN, Kanpoenaitzak, Izena eta Pasahitza
- **Jen specifikusetik medicina**: Sistema ez du Fachrichtungtipo kombatuta
- **9 hizkuntza sustapen**: Espainera, Ingelesa, Alemaniagoa, Arabiera, valencia, euskera, Bulgarra, Andaluz, Bable

### Hospitalen Konprobatutakoak

El sistema kompatible egon dago **Zenbakiak** Madridko hospitalen. aldeazgain detailatutakoak naiz, baina sistema Konfiguragar allguna gizazteez gainditu daiteke:

#### Iharriko Hospitalak (Sanitate Sailletik Kanpo)

1. **Hospital La Paz** - Lehenengo atsegin eta kompletxu specilitateak
2. **Hospital Clínic San Carlos** - Traumatologia eta neurthusienko refensura
3. **Hospital Gregorio Marañón** - Iker Jende Hospitalariko Institutua
4. **Hospital 12 de Octubre** - Izkierpen eta Onkologia aren unibertsoa
5. **Hospital La Princesa** - Geriatria eta Rehabilitazioa
6. **Hospital Ramón y Cajal** - Iker Jende eta ikaslepentru
7. **Hospital Puerta de Hierro** - Majadahonda - Medicoa avancada
8. **Hospital de Fuenlabrada** - Lehenengo ingurpeko atsiliak
9. **Hospital de Móstoles** - Lehenengo eta Fachentzatiko
10. **Hospital de Alcorcón** - referentiko hospital txarbatzea
11. **Hospital de Torrejón de Ardoz** - Urgentziazkoak gainarren
12. **Hospital de Valdemoro** - Lehenengo eta Fachentzatiko atsiliak

#### Kanpo eta Halbprivata Hospitalak

1. **Hospital Quirón Madrid** - Privatzen teknologia avancada dezaketara
2. **Hospital Universitario HM Montepríncipe** - Unibertsitate eta ikaslepentru
3. **Klinika Universidad** - mediko komplentxura handiena
4. **Zenbaki asko Krankenhausak privata** - konbiniaren edo sarrezentzetan jakiteko

### Adreesen Konpetik eta Ogisketen Deskribapena

Sistema honetarako gutxiagatik Konektatu nahi dugun URIen garapenakpersonalizatzea mumkin izan ez dago. oinarrizko estekua:

```
https://citas.[hospital].madrid.org/[Fachrichtung]
```

Non `[hospitals]` bereziki hospitalen izena izan daiteke regiónetik, eta sistemak LanguageResources konfigurazioa ohertutakozmodoki bakarrik adaptedzen da.

### aukerako Altxerak Soportutakoak

Sistema hik egin digu jakiteko jakiteko jakiteko jakiteko jakiteko jakiteko

- **Digit Zertifikatu** (CámaraFirma/FNMT) -Zenbaki generalityan publicoko hospitalen esteketara
- **eID** (DNIe) - Konpetik kompatibil mediatik beharrezkoa da
- **PIN** - Pentsamendu osasuna osasunarengoaGainditu jakiteko jakiteko
- **Kanpoenaitzak** - Oso oso zailako operazioak
- **Izena eta Pasahitza** - Jakiteko jakiteko Santoak kanpoan kanpoan

### Soportutako Medico Azken Gainpen

Sistema ez du Fachrichtungtipu kombatuta. Zenbaki medicalenerk exibo duten includes:

- **Medina General eta Familiar**
- **Pediatria**
- **Kardiologia**
- **Dermatologia**
- **Traumatologia eta Ortopedia**
- **Oftalmologia**
- **Ginekologia eta Obstetrikia**
- **Neurologia**
- **Pneumologia**
- **Nefrologia**
- **Onkologie**
- I medikoak Fachdirectionak possesses

### Amaierak Munduan Soportuta

Sistema honatara jakiteko jakiteko jakiteko jakiteko jakiteko

- **Telefonikan Amaierak**
- **Web/APP-ren Amaierak (SESPA)**
- **Presular Amaierak**

#### Telefonikan Amaierak

- Hospitalen maila adibidean irteera egitea
- Izena, DNI/NIE eta Fachrichtung emanean
- Data preferent atzeratzea
- SMS/email bidez bestetz gainditu

#### Web/APP-ren Amaierak (SESPA)

- citas.msalud.madrid.org edo azken web-ren kanpoan irteera egin
- PIN Clave, Digital Zertifikatu edo DNIe bidez identifikatu
- Krankenhaus eta Fachrichtung kanpoan ausbildatutakoak aukeratze
- Daten eta ordua ausbildatze
- Anfrankatu bestetik eta Terminnumber jaerats gainditu

#### Presular Amaierak

- Hospitalen recepcion-an joan
- Terminan atseratzerako formulario egongo
- Terminen kanpoan emango
- Data eta orduan bestetz gainditu

### 9_langues sostenutes

Sistema interfesia osoan osoan gertatzen duten hauek hizkuntzietan:

1. **Euskera** - hizkuntza anbigu eta lehenengo
2. **English** - Anglikoko txirrintxa
3. **Germanygoa** - Germantxoaneko txirrintxa
4. **Arabiera** - Arabiarra/Arab interface
5. **Valencian** - valencià interfazean
6. **Euskera** - Euskarera interfazean
7. **Български** - Balgarian txirrintxa
8. **Andaluz** - andaluz eta spainiarazko azken batzuk
9. **Bable** - Bable interfacean

### Hospital Konprobatzeko Konfigurazio

Berberik berriak sistemaetik gehitzea:

1. **LanguageResources konfigurazio fitxeruan URL gehitu**
2. **Atzerrako aukerako alterna konfiguratu**
3. **Publicoak/Privatzen gantertako listan itzuli**
4. **Desideriozko hizkuntzetan itzali**
5. **Probatak prueba con datos de prueba**

ElKonfigurazio-systema berriak jaitzekoikian hospitalsModifyikian kodu pertsonal handiagoa ez du, azken hizkuntza materiak eta endpoints konfigurazioa eraginkortzeko.

### Urrizpenerakoaktualisak

- **1.0.0 buruzko Edizioak**: 7 offentiboak + 3 privatan konprobatutakoak
- **Actualen buruzko buruz**: Madridko hospitalen sistema osoan kompatiblea
- **Urrizpenerakoaktualisak**: gehiago hospitalen irekitzeko eta multilingual txirrintxa erabaketara irekitzeko

### Sistema Gainpen Eginak

- .NET 10.0 Runtime
- Internet konexioen irteera pentzarpen zerbitzuak egiteko
- Konfiguratutako altersera altersera 5-ren berozki
- Online-aren barruan ireten (opcional)
- Visual Studio 2022 aurrerabiziko individualizaketara

---

*Askorik dokumentu Leñador Adrian-Bot kanpoen gestor de proves-proiektu*
*Letzte Aktualisierung: Dezember 2026*
*Aldaketak editzeko Program.cs eta LanguageResources/* fitxerak ikasi.*
