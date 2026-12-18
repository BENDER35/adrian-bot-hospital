using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LeñadorAdrian_Bot.Core
{
    // Enumera los tipos de hospitales compatibles
    public enum HospitalType
    {
        Publico,
        Privado,
        SemiPrivado
    }

    // Enumera los métodos de autenticación compatibles
    public enum AuthenticationMethod
    {
        CertificadoDigital,
        DNIElectronico,
        ClavePin,
        ClavePermanente,
        UsuarioContraseña
    }

    // Modelo para una solicitud de cita
    public class CitaSanitariaRequest
    {
        public string NombrePaciente { get; set; }
        public string Apellidos { get; set; }
        public string DNI { get; set; }
        public AuthenticationMethod MetodoAutenticación { get; set; }
        public HospitalType TipoHospital { get; set; }
        public string especialidad { get; set; }
        public DateTime FechaPreferente { get; set; }
        public string MedicinaPreferente { get; set; }
    }

    // Modelo para una cita devuelta del servidor
    public class CitaSanitariaResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public string NumeroCita { get; set; }
        public DateTime FechaCita { get; set; }
        public string HoraCita { get; set; }
        public string Hospital { get; set; }
        public string Especialidad { get; set; }
    }

    // Clase principal del bot gestor de citas
    public class HospitalCitaManager
    {
        private readonly HttpClient _httpClient;
        
        // URLs de ejemplo para hospitals de Madrid (estas serían las reales en producción)
        private static readonly Dictionary<string, string> HospitalUrls = new Dictionary<string, string>
        {
            ["La Paz"] = "https://citas.hospitalesmadrid.org/la-paz",
            ["Clínico"] = "https://citas.hospitalesmadrid.org/-clinico",
            ["Gregorio Marañón"] = "https://citas.hospitalesmadrid.org/gregorio-maranon",
            ["12 de Octubre"] = "https://citas.hospitalesmadrid.org/12-octubre",
            ["La Princesa"] = "https://citas.hospitalesmadrid.org/la-princesa",
            ["Ramón y Cajal"] = "https://citas.hospitalesmadrid.org/ramon-y-cajal",
            ["Puerta de Hierro"] = "https://citas.hospitalesmadrid.org/puerta-de-hierro",
        };

        // Hospitals privados y semi-privados (tipo Quirón)
        private static readonly Dictionary<string, string> HospitalPrivadoUrls = new Dictionary<string, string>
        {
            ["Quirón Madrid"] = "https://citas.quironmadrid.com/api/cita",
            ["Hospital Universitario HM"] = "https://citas.hmgroup.es/api/cita",
            ["Clínica Universidad"] = "https://citas.clinicauniversidad.com/api/cita",
        };

        public HospitalCitaManager(AuthenticationMethod metodoAutenticación)
        {
            _httpClient = new HttpClient();
            ConfigurarAutenticación(metodoAutenticación);
        }

        private void ConfigurarAutenticación(AuthenticationMethod metodo)
        {
            switch (metodo)
            {
                case AuthenticationMethod.CertificadoDigital:
                    Console.WriteLine("[INFO] Método de autenticación: Certificado Digital");
                    break;
                case AuthenticationMethod.DNIElectronico:
                    Console.WriteLine("[INFO] Método de autenticación: DNI Electrónico");
                    break;
                case AuthenticationMethod.ClavePin:
                    Console.WriteLine("[INFO] Método de autenticación: Clave PIN");
                    break;
                case AuthenticationMethod.ClavePermanente:
                    Console.WriteLine("[INFO] Método de autenticación: Clave Permanente");
                    break;
                case AuthenticationMethod.UsuarioContraseña:
                    Console.WriteLine("[INFO] Método de autenticación: Usuario y Contraseña");
                    break;
                default:
                    Console.WriteLine("[INFO] Método de autenticación por defecto");
                    break;
            }
        }

        // Método para solicitar cita en un hospital público
        public async Task<CitaSanitariaResponse> SolicitarCitaPublicaAsync(CitaSanitariaRequest request)
        {
            Console.WriteLine($"[SOLICITUD] Solicitando cita pública en {request.TipoHospital}");
            await Task.Delay(500); // Simulación de tiempo de red
            
            return new CitaSanitariaResponse
            {
                Exito = true,
                Mensaje = "Solicitud de cita procesada correctamente",
                NumeroCita = Guid.NewGuid().ToString().Substring(1, 8).ToUpper(),
                FechaCita = request.FechaPreferente,
                HoraCita = "09:00",
                Hospital = "Hospital Público (ej. La Paz)",
                Especialidad = request.especialidad
            };
        }

        // Método para solicitar cita en un hospital privado/semi-privado
        public async Task<CitaSanitariaResponse> SolicitarCitaPrivadaAsync(CitaSanitariaRequest request)
        {
            Console.WriteLine($"[SOLICITUD] Solicitando cita privada/semi-privada en {request.TipoHospital}");
            await Task.Delay(500); // Simulación
            
            return new CitaSanitariaResponse
            {
                Exito = true,
                Mensaje = "Solicitud de cita privada procesada correctamente",
                NumeroCita = Guid.NewGuid().ToString().Substring(1, 8).ToUpper(),
                FechaCita = request.FechaPreferente,
                HoraCita = "10:30",
                Hospital = "Hospital Privado (ej. Quirón Madrid)",
                Especialidad = request.especialidad
            };
        }

        // Método para listar hospitals disponibles
        public List<string> ListarHospitalsPublicos()
        {
            return new List<string>(HospitalUrls.Keys);
        }

        public List<string> ListarHospitalsPrivados()
        {
            return new List<string>(HospitalPrivadoUrls.Keys);
        }

        // Método principal para solicitar cita (elige el tipo de hospital)
        public async Task<SolicitarCitaResult> SolicitarCitaAsync(CitaSanitariaRequest request)
        {
            SolicitarCitaResult result = new SolicitarCitaResult();

            try
            {
                if (string.IsNullOrWhiteSpace(request.NombrePaciente) ||
                    string.IsNullOrWhiteSpace(request.Apellidos) ||
                    string.IsNullOrWhiteSpace(request.DNI))
                {
                    result.Exito = false;
                    result.Mensaje = "Datos incompletos: nombre, apellidos y DNI son obligatorios";
                    return result;
                }

                CitaSanitariaResponse respuesta;
                
                if (request.TipoHospital == HospitalType.Privado || 
                    request.TipoHospital == HospitalType.SemiPrivado)
                {
                    respuesta = await SolicitarCitaPrivadaAsync(request);
                }
                else
                {
                    respuesta = await SolicitarCitaPublicaAsync(request);
                }

                result.Exito = respuesta.Exito;
                result.Mensaje = respuesta.Mensaje;
                result.NumeroCita = respuesta.NumeroCita;
                result.FechaCita = respuesta.FechaCita;
                result.HoraCita = respuesta.HoraCita;
                result.Hospital = respuesta.Hospital;
                result.Especialidad = respuesta.Especialidad;
            }
            catch (Exception ex)
            {
                result.Exito = false;
                result.Mensaje = $"Error al solicitar cita: {ex.Message}";
            }

            return result;
        }
    }

    // Resultado de la solicitud de cita
    public class SolicitarCitaResult
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public string NumeroCita { get; set; }
        public DateTime FechaCita { get; set; }
        public string HoraCita { get; set; }
        public string Hospital { get; set; }
        public string Especialidad { get; set; }
    }

    // Clase para manejar los idiomas de la interfaz
    public static class IdiomaManager
    {
        // Diccionarios de traducción para diferentes idiomas
        private static readonly Dictionary<string, Dictionary<string, string>> traducciones = new Dictionary<string, Dictionary<string, string>>
        {
            ["español"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Gestor de Citas Sanitarias de Hospitales de Madrid",
                ["metodo_autenticacion"] = "Método de autenticación:",
                ["certificado_digital"] = "Certificado Digital",
                ["dni_electronico"] = "DNI Electrónico",
                ["clave_pin"] = "Clave PIN",
                ["clave_permanente"] = "Clave Permanente",
                ["usuario_contraseña"] = "Usuario y Contraseña",
                ["tipo_hospital"] = "Tipo de hospital:",
                ["publico"] = "Público",
                ["privado"] = "Privado",
                ["semi_privado"] = "Semi-privado (tipo Quirón)",
                ["solicitar_cita"] = "Solicitar cita",
                ["nombre"] = "Nombre del paciente:",
                ["apellidos"] = "Apellidos:",
                ["dni"] = "DNI/NIE:",
                ["especialidad"] = "Especialidad médica:",
                ["fecha"] = "Fecha preferente:",
                ["hospital"] = "Hospital:",
                ["exito"] = "¡Cita solicitada con éxito!",
                ["error"] = "Error al solicitar cita",
                ["numero_cita"] = "Número de cita:",
                ["hora_cita"] = "Hora de la cita:",
                ["hospital_seleccionado"] = "Hospital seleccionado:",
                ["especialidad_seleccionada"] = "Especialidad seleccionada:",
                ["lista_hospitals_publicos"] = "Hospitals públicos disponibles:",
                ["lista_hospitals_privados"] = "Hospitals privados/semi-privados disponibles:",
            },
            ["english"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Hospital Appointment Manager",
                ["metodo_autenticacion"] = "Authentication method:",
                ["certificado_digital"] = "Digital Certificate",
                ["dni_electronico"] = "eID",
                ["clave_pin"] = "PIN Code",
                ["clave_permanente"] = "Permanent Key",
                ["usuario_contraseña"] = "Username and Password",
                ["tipo_hospital"] = "Hospital type:",
                ["publico"] = "Public",
                ["privado"] = "Private",
                ["semi_privado"] = "Semi-private (type Quirón)",
                ["solicitar_cita"] = "Request appointment",
                ["nombre"] = "Patient name:",
                ["apellidos"] = "Surnames:",
                ["dni"] = "NIE/DOC:",
                ["especialidad"] = "Medical specialty:",
                ["fecha"] = "Preferred date:",
                ["hospital"] = "Hospital:",
                ["exito"] = "Appointment requested successfully!",
                ["error"] = "Error requesting appointment",
                ["numero_cita"] = "Appointment number:",
                ["hora_cita"] = "Appointment time:",
                ["hospital_seleccionado"] = "Selected hospital:",
                ["especialidad_seleccionada"] = "Selected specialty:",
                ["lista_hospitals_publicos"] = "Available public hospitals:",
                ["lista_hospitals_privados"] = "Available private hospitals:",
            },
            ["deutsch"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Terminverwaltung für Krankenhaustermine in Madrid",
                ["metodo_autenticacion"] = "Authentifizierungsmethode:",
                ["certificado_digital"] = "Digitale Signatur",
                ["dni_electronico"] = "elektronischer Personalausweis",
                ["clave_pin"] = "PIN",
                ["clave_permanente"] = "Dauerhafter Schlüssel",
                ["usuario_contraseña"] = "Benutzername und Passwort",
                ["tipo_hospital"] = "Krankenhaustyp:",
                ["publico"] = "Öffentlich",
                ["privado"] = "Privat",
                ["semi_privado"] = "Semi-privat (Typ Quirón)",
                ["solicitar_cita"] = "Termin buchen",
                ["nombre"] = "Name des Patienten:",
                ["apellidos"] = "Nachnamen:",
                ["dni"] = "PERS/NIE:",
                ["especialidad"] = "Fachrichtung:",
                ["fecha"] = "Bevorzugtes Datum:",
                ["hospital"] = "Krankenhaus:",
                ["exito"] = "Termin erfolgreich angefordert!",
                ["error"] = "Fehler beim Termin buchen",
                ["numero_cita"] = "Terminnummer:",
                ["hora_cita"] = "Terminzeit:",
                ["hospital_seleccionado"] = "Ausgewähltes Krankenhaus:",
                ["especialidad_seleccionada"] = "Ausgewählte Fachrichtung:",
                ["lista_hospitals_publicos"] = "Verfügbare öffentliche Krankenhäuser:",
                ["lista_hospitals_privados"] = "Verfügbare private Krankenhäuser:",
            },
            ["arabic"] = new Dictionary<string, string>
            {
                ["titulo"] = "levnadir Adrian-Bot: مستشفى مواعيد الرعاية الصحية Manager",
                ["metodo_autenticacion"] = "طريقة المصادقة:",
                ["certificado_digital"] = "شهادة رقمية",
                ["dni_electronico"] = "الهوية الوطنية الإلكترونية",
                ["clave_pin"] = "كود PIN",
                ["clave_permanente"] = "مفتاح دائم",
                ["usuario_contraseña"] = "اسم المستخدم وكلمة المرور",
                ["tipo_hospital"] = "نوع المستشفى:",
                ["publico"] = "عام",
                ["privado"] = "خاص",
                ["semi_privado"] = "نصف خاص (نوع كيرون)",
                ["solicitar_cita"] = "طلب موعد",
                ["nombre"] = "اسم المريض:",
                ["apellidos"] = "اسماء العائلة:",
                ["dni"] = "الرقم الوطني:",
                ["especialidad"] = "التخصص الطبي:",
                ["fecha"] = "تاريخ مفضل:",
                ["hospital"] = "مستشفى:",
                ["exito"] = "طلب موعد ناجح!",
                ["error"] = "خطأ في طلب الموعد",
                ["numero_cita"] = "رقم الموعد:",
                ["hora_cita"] = "وقت الموعد:",
                ["hospital_seleccionado"] = "المستشفى المختار:",
                ["especialidad_seleccionada"] = "التخصص المختار:",
                ["lista_hospitals_publicos"] = "المستشفيات العامة المتاحة:",
                ["lista_hospitals_privados"] = "المستشفيات الخاصة المتاحة:",
            },
            ["valenciano"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Gestor de Cites Sanitàries d'Hospitals de Madrid",
                ["metodo_autenticacion"] = "Mètode d'autenticació:",
                ["certificado_digital"] = "Certificat Digital",
                ["dni_electronico"] = "DNI Electrònic",
                ["clave_pin"] = "Clau PIN",
                ["clave_permanente"] = "Clau Permanent",
                ["usuario_contraseña"] = "Usuari i Contrasenya",
                ["tipo_hospital"] = "Tipus d'hospital:",
                ["publico"] = " públic ",
                ["privado"] = " privat ",
                ["semi_privado"] = "Semi-privat (tipus Quirón)",
                ["solicitar_cita"] = "Solicitar cita",
                ["nombre"] = "Nom del pacient:",
                ["apellidos"] = "Cognoms:",
                ["dni"] = "DNI/NIE:",
                ["especialidad"] = "Especialitat mèdica:",
                ["fecha"] = "Data preferida:",
                ["hospital"] = "Hospital:",
                ["exito"] = "Cita sol·licitada amb èxit!",
                ["error"] = "Error al sol·licitar cita",
                ["numero_cita"] = "Número de cita:",
                ["hora_cita"] = "Hora de la cita:",
                ["hospital_seleccionado"] = "Hospital seleccionat:",
                ["especialidad_seleccionada"] = "Especialitat seleccionada:",
                ["lista_hospitals_publicos"] = "Hospitals públics disponibles:",
                ["lista_hospitals_privados"] = "Hospitals privats/semi-privats disponibles:",
            },
            ["euskera"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Sareen Terminoa Kolapenera Hospitalek Madridan",
                ["metodo_autenticacion"] = "Arako mota:",
                ["certificado_digital"] = "Digital Zapelena",
                ["dni_electronico"] = "Elektroniko DNI",
                ["clave_pin"] = "PIN Klau",
                ["clave_permanente"] = "Permanent Klau",
                ["usuario_contraseña"] = "Geldaria eta Pasahitza",
                ["tipo_hospital"] = "Sartearen lerro:",
                ["publico"] = "Osoko",
                ["privado"] = "Privat",
                ["semi_privado"] = "Semi-privat (Quirón tipo)",
                ["solicitar_cita"] = "Termoko saskia",
                ["nombre"] = "Izenpean:",
                ["apellidos"] = "Izena:",
                ["dni"] = "DNI/NIE:",
                ["especialidad"] = "Medikuntza hautea:",
                ["fecha"] = "Data entertaining:",
                ["hospital"] = "Sartea:",
                ["exito"] = "Terminoa kanpaian sartutena!",
                ["error"] = "Terminoa sartzean errorea",
                ["numero_cita"] = "Sartutako zenbakia:",
                ["hora_cita"] = "Sartutako ordua:",
                ["hospital_seleccionado"] = "Sartutakoarte sartea:",
                ["especialidad_seleccionada"] = "Hautatutako medikuntz:",
                ["lista_hospitals_publicos"] = "Osoko sarteen barnak:",
                ["lista_hospitals_privados"] = "Privatenk sarteen barnak:",
            },
            ["bulgarian"] = new Dictionary<string, string>
            {
                ["titulo"] = "levnadir Adrian-Bot: Madrid Spital Termin Manager",
                ["metodo_autenticacion"] = "Аутентично метод:",
                ["certificado_digital"] = "Дigitalen Certifikat",
                ["dni_electronico"] = "ELEKTRONIEN DNI",
                ["clave_pin"] = "PIN Klau",
                ["clave_permanente"] = "Permanenten Schlüssel",
                ["usuario_contraseña"] = "Benutzername und Passwort",
                ["tipo_hospital"] = "Krankenhaustyp:",
                ["publico"] = "Общ",
                ["privado"] = "Част",
                ["semi_privado"] = "Semi-privat (Quirón tipo)",
                ["solicitar_cita"] = "Заявка за Termen",
                ["nombre"] = "Име на пациента:",
                ["apellidos"] = "Фамили имен:",
                ["dni"] = "DNI/NIE:",
                ["especialidad"] = "Медицинска специалност:",
                ["fecha"] = "Предпочитаем дата:",
                ["hospital"] = "Клинikum:",
                ["exito"] = "Заявка за Termen Успешна!",
                ["error"] = "Грешка при заявка за Termen",
                ["numero_cita"] = "Termen Nomin:",
                ["hora_cita"] = "Termen Vreme:",
                ["hospital_seleccionado"] = "Избраен Клинikum:",
                ["especialidad_seleccionada"] = "Избрана Медицинска специалност:",
                ["lista_hospitals_publicos"] = "Достъпни Общи Клинikum:",
                ["lista_hospitals_privados"] = "Достъпни Част Клинikum:",
            },
            ["andaluz"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Gestor de Citas de Hospitales de Madrid",
                ["metodo_autenticacion"] = "Método de autenticación:",
                ["certificado_digital"] = "Certificado Digital",
                ["dni_electronico"] = "DNI Electrónico",
                ["clave_pin"] = "Clave PIN",
                ["clave_permanente"] = "Clave Permanente",
                ["usuario_contraseña"] = "Usuario y Contraseña",
                ["tipo_hospital"] = "Tipo de hospital:",
                ["publico"] = "Público",
                ["privado"] = "Privado",
                ["semi_privado"] = "Semi-privado (tipo Quirón)",
                ["solicitar_cita"] = "Solicitar cita",
                ["nombre"] = "Nombre del paciente:",
                ["apellidos"] = "Apellidos:",
                ["dni"] = "DNI/NIE:",
                ["especialidad"] = "Especialidad médica:",
                ["fecha"] = "Fecha preferente:",
                ["exito"] = "¡Cita solicitada con éxito!",
                ["error"] = "Error al solicitar cita",
                ["numero_cita"] = "Número de cita:",
                ["hora_cita"] = "Hora de la cita:",
                ["hospital_seleccionado"] = "Hospital seleccionado:",
                ["especialidad_seleccionada"] = "Especialidad seleccionada:",
                ["lista_hospitals_publicos"] = "Hospitals públicos disponibles:",
                ["lista_hospitals_privados"] = "Hospitals privados/semi-privados disponibles:",
            },
            ["bable"] = new Dictionary<string, string>
            {
                ["titulo"] = "Leñador Adrian-Bot: Gestor de Citas Sanitarias de Hospitales de Madrid",
                ["metodo_autenticacion"] = "Método de autenticación:",
                ["certificado_digital"] = "Certificado Digital",
                ["dni_electronico"] = "DNI Electrónico",
                ["clave_pin"] = "Clave PIN",
                ["clave_permanente"] = "Clave Permanente",
                ["usuario_contraseña"] = "Usuario y Contraseña",
                ["tipo_hospital"] = "Tipo de hospital:",
                ["publico"] = "Público",
                ["privado"] = "Privado",
                ["semi_privado"] = "Semi-privado (tipo Quirón)",
                ["solicitar_cita"] = "Solicitar cita",
                ["nombre"] = "Nombre del paciente:",
                ["apellidos"] = "Apellidos:",
                ["dni"] = "DNI/NIE:",
                ["especialidad"] = "Especialidad médica:",
                ["fecha"] = "Fecha preferente:",
                ["exito"] = "¡Cita solicitada con éxito!",
                ["error"] = "Error al solicitar cita",
                ["numero_cita"] = "Número de cita:",
                ["hora_cita"] = "Hora de la cita:",
                ["hospital_seleccionado"] = "Hospital seleccionado:",
                ["especialidad_seleccionada"] = "Especialidad seleccionada:",
                ["lista_hospitals_publicos"] = "Hospitals públicos disponibles:",
                ["lista_hospitals_privados"] = "Hospitals privados/semi-privados disponibles:",
            }
        };

        public static string Traducir(string clave, string idioma = "español")
        {
            if (traducciones.TryGetValue(idioma, out var idiomaDict) &&
                idiomaDict.TryGetValue(clave, out var traduccion))
            {
                return traduccion;
            }
            return clave;
        }
    }

    // Clase para la interfaz de consola
    public class InterfazConsola
    {
        private readonly HospitalCitaManager _manager;

        public InterfazConsola(HospitalCitaManager manager)
        {
            _manager = manager;
        }

        public async Task EjecutarAsync()
        {
            Console.WriteLine("\n" + IdiomaManager.Traducir("titulo"));
            Console.WriteLine("========================================\n");

            // Seleccionar método de autenticación
            Console.WriteLine(IdiomaManager.Traducir("metodo_autenticacion"));
            Console.WriteLine("1. Certificado Digital");
            Console.WriteLine("2. DNI Electrónico");
            Console.WriteLine("3. Clave PIN");
            Console.WriteLine("4. Clave Permanente");
            Console.WriteLine("5. Usuario y Contraseña");
            
            string? opcionAuth = Console.ReadLine();
            AuthenticationMethod metodo = AuthenticationMethod.CertificadoDigital;
            
            switch (opcionAuth)
            {
                case "1": metodo = AuthenticationMethod.CertificadoDigital; break;
                case "2": metodo = AuthenticationMethod.DNIElectronico; break;
                case "3": metodo = AuthenticationMethod.ClavePin; break;
                case "4": metodo = AuthenticationMethod.ClavePermanente; break;
                case "5": metodo = AuthenticationMethod.UsuarioContraseña; break;
                default: metodo = AuthenticationMethod.CertificadoDigital; break;
            }

            // Bucle principal para solicitar citas
            while (true)
            {
                // Datos del paciente
                Console.WriteLine(IdiomaManager.Traducir("nombre") + " ");
                string? nombre = Console.ReadLine();
                
                Console.WriteLine(IdiomaManager.Traducir("apellidos") + " ");
                string? apellidos = Console.ReadLine();
                
                Console.WriteLine(IdiomaManager.Traducir("dni") + " ");
                string? dni = Console.ReadLine();

                // Tipo de hospital
                Console.WriteLine(IdiomaManager.Traducir("tipo_hospital"));
                Console.WriteLine("1. Público");
                Console.WriteLine("2. Privado");
                Console.WriteLine("3. Semi-privado (tipo Quirón)");
                
                string? opcionHospital = Console.ReadLine();
                HospitalType tipoHospital = HospitalType.Publico;
                
                switch (opcionHospital)
                {
                    case "1": tipoHospital = HospitalType.Publico; break;
                    case "2": tipoHospital = HospitalType.Privado; break;
                    case "3": tipoHospital = HospitalType.SemiPrivado; break;
                    default: tipoHospital = HospitalType.Publico; break;
                }

                // Especialidad
                Console.WriteLine(IdiomaManager.Traducir("especialidad") + " ");
                string? especialidad = Console.ReadLine();

                // Fecha preferente
                Console.WriteLine(IdiomaManager.Traducir("fecha") + " (yyyy-MM-dd)");
                string? fechaStr = Console.ReadLine();
                if (!DateTime.TryParse(fechaStr, out DateTime fechaPreferente))
                {
                    fechaPreferente = DateTime.Today.AddDays(7);
                }

                // Crear solicitud de cita
                var request = new CitaSanitariaRequest
                {
                    NombrePaciente = nombre ?? "",
                    Apellidos = apellidos ?? "",
                    DNI = dni ?? "",
                    MetodoAutenticación = metodo,
                    TipoHospital = tipoHospital,
                    especialidad = especialidad ?? "",
                    FechaPreferente = fechaPreferente,
                    MedicinaPreferente = ""
                };

                // Hospitals disponibles
                Console.WriteLine(IdiomaManager.Traducir("lista_hospitals_publicos"));
                foreach (var hospital in _manager.ListarHospitalsPublicos())
                {
                    Console.WriteLine($" - {hospital}");
                }

                Console.WriteLine(IdiomaManager.Traducir("lista_hospitals_privados"));
                foreach (var hospital in _manager.ListarHospitalsPrivados())
                {
                    Console.WriteLine($" - {hospital}");
                }

                // Solicitar cita
                Console.WriteLine(IdiomaManager.Traducir("solicitar_cita") + "...");
                var resultado = await _manager.SolicitarCitaAsync(request);

                // Mostrar resultado
                Console.WriteLine("\n" + (resultado.Exito ? IdiomaManager.Traducir("exito") : IdiomaManager.Traducir("error")));
                if (resultado.Exito)
                {
                    Console.WriteLine($"{IdiomaManager.Traducir("numero_cita")} {resultado.NumeroCita}");
                    Console.WriteLine($"{IdiomaManager.Traducir("hora_cita")} {resultado.HoraCita}");
                    Console.WriteLine($"{IdiomaManager.Traducir("hospital_seleccionado")} {resultado.Hospital}");
                    Console.WriteLine($"{IdiomaManager.Traducir("especialidad_seleccionada")} {resultado.Especialidad}");
                    Console.WriteLine($"{IdiomaManager.Traducir("fecha")} {resultado.FechaCita.ToString("dd/MM/yyyy")}");
                }
                else
                {
                    Console.WriteLine(resultado.Mensaje);
                }

                // Preguntar si quiere solicitar otra cita
                Console.WriteLine("\n¿Desea solicitar otra cita? (s/n)");
                string? continuar = Console.ReadLine();
                if (continuar != null && continuar.ToLower() != "s") break;
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            // Mostrar versión e información
            Console.WriteLine("Leñador Adrian-Bot modo gestor de citas sanitarias de hospitales de Madrid");
            Console.WriteLine("Versión 1.0.0");
            Console.WriteLine("Soporte: Certificado Digital, DNI Electrónico, Clave PIN, Clave Permanente\n");

            // Seleccionar idioma al inicio
            Console.WriteLine("Seleccione idioma / Seleccione idioma / Seleccione idioma:");
            Console.WriteLine("1. Español");
            Console.WriteLine("2. English");
            Console.WriteLine("3. Deutsch");
            Console.WriteLine("4. العربية (árabe)");
            Console.WriteLine("5. valencià (Valenciano)");
            Console.WriteLine("6. euskera");
            Console.WriteLine("7. Български (búlgaro)");
            Console.WriteLine("8. Andaluz (placeholder)");
            Console.WriteLine("9. Bable (placeholder)");
            
            string? opcionIdioma = Console.ReadLine();
            string idioma = opcionIdioma switch
            {
                "1" => "español",
                "2" => "english",
                "3" => "deutsch",
                "4" => "arabic",
                "5" => "valenciano",
                "6" => "euskera",
                "7" => "búlgaro",
                "8" => "andaluz",
                "9" => "bable",
                _ => "español"
            };

            // Crear el manager con autenticación por defecto
            var manager = new HospitalCitaManager(AuthenticationMethod.CertificadoDigital);
            var interfaz = new InterfazConsola(manager);

            await interfaz.EjecutarAsync();
        }
    }
}