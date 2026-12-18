# Описание наMadridски болници

## Leñador Adrian-Bot Систем за Comes

Описание на документта **Leñador Adrian-Bot Систем за Comes** и неговата совместимост с болниците в Общината Мадрид. Системата е diseñрана да е разширяема и да работи с всяка болница в региона, публика или приватна.

### Общ преглед на Системата

Системата поддържа:

- **Множество типове болници**: Общини, приватни и полUPN за 半Принципал (Tipo Kuireon)
- **5 методи за аутентификация**: Цифров Зертфикат, DNI-e, ПИН, Постоянен Хоризонт, Потребител и Парола
- **Какви ever медицински специализация**: Системата не ограничава Fachrichtung тип
- **9 езици, които се поддържат**: Испански, английски, niemiecki, арабски, Valencian, Euskera, balgarski, Andaluz, Bable

### Поддерживани болници

Системата е совместима с **всички болници** в Общината Мадрид. На по-долу са основните, но системата може да се конфигурира за всякакъв друг:

#### Общински болници (Управяване от Здравеминистерството)

1. **Hospital La Paz** - Основна оп cares i комплексни специализации
2. **Hospital Clínic San Carlos** - Референция в Траumatология и невръщени науки
3. **Hospital Gregorio Marañón** - Институт за изследвания в болниците
4. **Hospital 12 de Octubre** - Единица за 즈 transplantation и Онкология
5. **Hospital La Princesa** - Гератрия и Рехабилитация
6. **Hospital Ramón y Cajal** - Иновативна заслуга и Учеба
7. **Hospital Puerta de Hierro** - Majadahonda - Медицинова avancera
8. **Hospital de Fuenlabrada** - Интегрален Voroz 견
9. **Hospital de Móstoles** - Обща и Fach specialized medicine
10. **Hospital de Alcorcón** - Комплексен hospitalen txarbatzea
11. **Hospital de Torrejón de Ardoz** - Возрастни emergencies
11. **Hospital de Valdemoro** - Основна и Fach специализация

#### Приватни и Halbprivati болници

1. **Hospital Quirón Madrid** - Приватни с avancена technologiya
2. **Hospital Universitario HM Montepríncipe** - Университет и Учеба
3. **Clínica Universidad** - Максимална медицинска комплектетност
4. **Други приватни болници** - със съвет или собствено управление

### Структура на Adresa i Kontakt

Системата е проектирана да работи с общ URL модел, който може да се индивидуализира per Krankenhaus. Основна структура:

```
https://citas.[krankenhaus].madrid.org/[Fachrichtung]
```

Като `[krankenhaus]` може да е всеки име на болница в региона, и системата се адаптират автоматично чрез LanguageResources конфигурация.

### Подп Поддържани методи за аутентификация

Системата приема аутентификация с всяка от тези методи на **всяка болница**:

- **Цифров Зертфикат** (CámaraFirma/FNMT) - Funciona в всичкиöffentlichni болници
- **eID** (DNIe) - изисква съвместим картридер
- **ПИН** - бърза идентификация за лесни managezmente
- **Постоянен Хоризонт** - За по- сигурни операции
- **Потребител и Парола** - Стандартен Zugang за всяка потребител

### Поддерживани медицински Fachrichtung

Системата **не ограничава** Fachrichtung тип на медицина. Тази поддържа всички съществуващи Fachrichtung, включително:

- **Medina General eta Familiar**
- **Pediatrie**
- **Kardiologie**
- **Dermatologie**
- **Traumatologia eta Orthopédie**
- **Oftalmologie**
- **Ginekologia eta Obstetrikia**
- **Neurologia**
- **Pneumologie**
- **Nefrologia**
- **Onkologie**
- И weiteren медицински Fachrichtung

### Процедури за Заявка на Comes

Системата поддържа три методи за заявка, compatilib с всяка болница:

#### 1. Telefonischen Заявка
- Звонят към пациентското внимание на Krankenhaus
- Имам името, DNI/NIE и Fachrichtung
- Заявка за предпочитаният миinat
- Bestätigung per SMS/email erhalten

#### 2. Web/APP-Заявка (SESPA)
- Доступ към citas.msalud.madrid.org или ähnlich
- Идентификация с PIN Clave, Digitales Zertifikat или DNIe
- Krankenhaus und Fachrichtung aus verfügbarer Liste auswählen
- Verfügbares Datum und Zeit auswählen
- Anfrage bestätigen und Terminnummer erhalten

#### 3. Persönliche Anforderung
- За等场所Bolnica dere
- Формуляр за запитване на Comes plinnya изпълни
- На преарреждането за comes
- Bestätigung с Данни и час erhalten

### 9_langues soutenutes

Системата интерфейс completely в тези言語:

1. **Исландски** - оригинален език и по подразбиране
2. **English** - английски интерфейс
3. **Немски** - немецки интерфейс
4. **Arabskite** - arabe/Arab interface
5. **Valencian** - valencianische интерфейс
6. **Euskera** - euskera интерфейс
7. **Български** - болгарски интерфейс
8. **Andaluz** - andaluski espanyolski variante
9. **Bable** - Bable интерфейс

### Hospital Konfiguratsia za Novii hospital

Za da dodadamo nov hospital v sistemata:

1. **Dodaj URL** v LanguageResources konfiguracijния файл
2. **Konfigurirajte podrazбирnaм authentifikatsiya usmeren**
3. **Vključi v** lista na_publicni/приватни hospitali
4. **Преведи на** желаези езици
5. **Тествай** заявката za razpitvane s testni danni

Konfiguracijata struktura позволява добавяне на нови hospitals без да променя основния изходен код, само ресурси за езици и конфигурация на endpoints.

### Nedinzhdenzhenski Aktualizatsi

- **1.0.0 burzhenski Edizio**: 7공 officeboks + 3 privati
- **Tsekh aktualni buruz**: Polnopismen kompatibilnost s vsichki bolnicheskite Prezemi na Madrid
- **Tsekh aktualizatsi**: Integrira vozmozhnosti za poveche hospitali i uchebnaya shtrka v mnogoyazikovna interfeys

### Treboti za Sisteme

- .NET 10.0 Runtime
- Internet koneksie za dostap do sistemata za razpitvane
- Една от 5-те настроени методи за аутентификация
- Web-браузър за онлайн-версията (opcionalno)
- Visual Studio 2022 za razvitie na Napredna

---

*Описание на документта Leñador Adrian-Bot Sistem za Comes*
*Последна актуализация: декември 2026*
*За добавяне на нови Bolnični ili za promenba na konfiguratsiya, pregledete Program.cs i LanguageResources/* файлови.*
