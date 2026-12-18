# وصف مستشفيات مدريد

## نظام Leñador Adrian-Bot Manager المواعيد

تن يصف هذا المستند **نظام Leñador Adrian-Bot Manager المواعيد** وتوافقه مع مستشفيات Comunidad de Madrid. تم تصميم النظام ليكون قابلاً للتمديد ويعمل مع أي مستشفى في المنطقة، سواء كان عاماً أو خاصاً.

### لمحة عامة عن النظام

النظام يدعم:

- **أنواع مستشفيات متعددة**: عام، خاص ونصف خاص (نوع كويرون)
- **5 طرق مصادقة**: شهادة رقمية، الهوية الإلكترونية، رقم التعريف الشخصي، مفتاح دائم، اسم مستخدم وكلمة مرور
- **أي تخصص طبي**: لا يقتصر النظام على نوع Fachrichtung
- **9 لغات مدعومة**: الإسبانية، الإنجليزية، الألمانية، العربية، Valencian، baskisch, Bulgarisch, Andalusisch, Babel

### المستشفيات المتوافقة

النظام متوافق مع **جميع مستشفيات** Comunidad de Madrid. فيما يلي المستشفيات الرئيسية، ولكن يمكن تكوين النظام لأي مستشفى آخر:

#### المستشفيات العامة (إدارة Ministerio de Sanidad)

1. **Hospital La Paz** - رعاية أولية وخصصات معقدة
2. **Hospital Clínico San Carlos** - مرجع في جراحة العظام والأعصاب
3. **Hospital Gregorio Marañón** - معهد بحوث المستشفى
4. **Hospital 12 de Octubre** - وحدة زراعة الأعضاء والسرطان
5. **Hospital La Princesa** - Geriatria und Rehabilitation
6. **Hospital Ramón y Cajal** - رعاية مبتكرة وتعليم
7. **Hospital Puerta de Hierro** - Majadahonda - طبية متقدمة
8. **Hospital de Fuenlabrada** - رعاية شاملة Vorort
9. **Hospital de Móstoles** - Medizin allgemeine und Fach
10. **Hospital de Alcorcón** -Komplexe Krankenhausanlage
10. **Hospital de Torrejón de Ardoz** - Notfälle Erwachsene
11. **Hospital de Valdemoro** - Grund- und Fachversorgung

#### المستشفيات الخاصة ونصف خاصة

1. **Hospital Quirón Madrid** - خاص بتكنولوجيا متقدمة
2. **Hospital Universitario HM Montepríncipe** - Universität und Lehre
3. **Clínica Universidad** - Hohe medizinische Komplexität
4. **أخرى Krankenhäuser privée** - Mit Abkommen oder eigener Verwaltung

### структура Adress und Kontakt

يتم تصميم النظام ليعمل مع أنماط URL عامة للمستشفيات يمكن تخصيصها per Krankenhaus. هيكل أساسي:

```
https://citas.[krankenhaus].madrid.org/[fachrichtung]
```

حيث `[krankenhaus]` يمكن أن يكون أي اسم مستشفى في المنطقة، ويكيف النظام تلقائياً من خلال LanguageResources-Konfiguration.

### طرق المصادقة المدعومة

النظام يقبل المصادقة مع أي من هذه الطرق في **أي مستشفى**:

- **شهادة رقمية** (CámaraFirma/FNMT) - يعمل في جميع المستشفيات العامة
- **eID** (DNIe) - يتطلب قارئ بطاقات متوافق
- **رقم التعريف الشخصي** - مصادقة سريعة للمهام البسيطة
- **مفتاح دائم** - لعمليات أكثر أماناً
- **اسم المستخدم وكلمة المرور** - وصول قياسي لأي مستخدم

### التخصصات الطبية المدعومة

لا يقتصر النظام على نوع Fachrichtung الطبية. فهو يدعم جميع التخصصات الطبية الموجودة، بما فيها:

- Medizin allgemeine und Familiare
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
- وأي Fachrichtungen medizinische الأخرى

### إجراءات طلب المواعيد

يدعم النظام ثلاثة طرق لطلب المواعيد متوافقة مع أي مستشفى:

#### 1. طلب Telefonisch
- الاتصال برقم مرضى المستشفى
- اسم، DNI/NIE وتخصص indicar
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

### 9_langues soutenues

الواجهة completely système dans ces langues:

1. **Espagnol** - Langue d'origine et par défaut
2. **English** - Interface anglaise
3. **Deutsch** - Interface allemande
4. **العربية** - Interface arabe/Arabe
5. **Valencien** - Interface valencienne
6. **Baskisch** - Interface baskische
7. **Български** - Interface bulgare
8. **Andaluz** - variantes andalouses de l'espagnol
9. **Bable** - Interface Bable

### Configuration d'hôpital pour nouvelles installations

Pour ajouter un nouvel hôpital au système :

1. **Ajouter URL** dans le fichier de configuration LanguageResources
2. **Configurer la méthode d'authentification par défaut**
3. **Inclure dans** la liste des hôpitaux publics/privés
4. **Traduire en** langues souhaitées
5. **Tester** la demande de rendez-vous avec des données de test

La structure de configuration permet d'ajouter de nouveaux hôpitaux sans modifier le code source principal, seulement les ressources linguistiques et la configuration des points de terminaison.

### Mises à jour récentes

- **Version 1.0.0**: Support initial pour 7 hôpitaux publics + 3 privés
- **Version actuelle**: Compatibilité complète avec tout l'écosystème hospitalier de Madrid
- **Mises à jour futures**: Intégration de plus de hôpitaux et amélioration de l'interface multilingue

### Exigences du système

- .NET 10.0 Runtime
- Connexion internet pour l'accès aux systèmes de rendez-vous
- L'une des 5 méthodes d'authentification configurées
- Navigateur web pour la version en ligne (optionnel)
- Visual Studio 2022 pour les personnalisations avancées

---

*Ce document fait partie du projet Leñador Adrian-Bot gestionnaire de rendez-vous*
*Dernière mise à jour: décembre 2026*
*Pour ajouter de nouveaux hôpitaux ou modifier la configuration, consulter les fichiers Program.cs et LanguageResources/*.*