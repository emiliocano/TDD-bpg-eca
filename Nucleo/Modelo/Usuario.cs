using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;
using TPMP_bpg_eca.Nucleo.Seguridad;

namespace TPMP_bpg_eca.Nucleo.Modelo
{
    /// <summary>
    /// Representa a un usuario dentro del sistema, gestionando sus datos y 
    /// e incorpora funcionalidad para dar acceso al sistema de forma segura.
    /// </summary>
    public class Usuario
    {
        private int      _id;
        private string   _usuario;
        private string   _nombre = string.Empty;
        private string   _apellido1 = string.Empty;
        private string   _apellido2 = string.Empty;
        private string   _eMail;
        private Rol      _rol;
        private Idioma   _idioma;
        // Los usuarios nuevos se crean con la cuenta activa
        private bool     _activo = true;
        private DateTime _fechaCambioPwd;
        private DateTime _fechaUltimoAcceso;
        private int      _numPaswords;
        private int      _numPwdErroneas;
        private int      _tiempoValidez;

        private string _hashClave = string.Empty;
        private string _salClave = string.Empty;

        // Guarda los fallos y el tiempo de bloqueo de este usuario
        public ControlIntentosAcceso ControlAcceso { get; } =
            new ControlIntentosAcceso();

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Usuario"/> con sus credenciales básicas.
        /// </summary>
        /// <param name="id">Identificador único del usuario.</param>
        /// <param name="cuenta">Nombre de usuario o cuenta de acceso al sistema.</param>
        /// <param name="eMail">Dirección de correo electrónico principal del usuario.</param>
        /// <param name="clave">Contraseña en texto plano que será procesada con sal y hash.</param>
        public Usuario(int id, string cuenta, string eMail, string? clave = null)
        {
            TiempoValidez = 3;

            // Guarda el identificador del usuario
            _id = id;

            // Guarda el nombre de la cuenta
            _usuario = cuenta;

            // Guarda el correo electrónico
            _eMail = eMail;

            // inicializa el contador de claves
            _numPaswords = 0;

            // inicializa el numero de claves erroneas 
            _numPwdErroneas = 0;

            if (clave is not null)
            {
                CrearPassword(clave);
            }
        }

        /// <summary>
        /// Obtiene o establece el identificador único del usuario.
        /// </summary>
        /// <value>El número entero que representa el ID del usuario en el sistema.</value>
        public int IdUsuario { get { return this._id; } set { this._id = value; } }

        /// <summary>
        /// Obtiene o establece el identificador único del usuario.
        /// </summary>
        /// <value>El número entero que representa el ID del usuario en el sistema.</value>
        public string CuentaUsuario { get { return _usuario; } }

        /// <summary>
        /// Obtiene o establece el nombre del usuario.
        /// </summary>
        /// <value>Cadena de texto con el nombre del usuario.</value>
        public string Nombre { get { return this._nombre; } set { this._nombre = value; } }

        /// <summary>
        /// Obtiene o establece el primer apellido del usuario.
        /// </summary>
        /// <value>Cadena de texto con el segundo apellido del usuario.</value>
        public string PrimerApellidoUsuario { get { return this._apellido1; } set { this._apellido1 = value; } }

        /// <summary>
        /// Obtiene o establece el segundo apellido del usuario.
        /// </summary>
        /// <value>Cadena de texto con el segundo apellido del usuario.</value>
        public string SegundoApellidoUsuario { get { return this._apellido2; } set { this._apellido2 = value; } }

        /// <summary>
        /// Obtiene el nombre completo del usuario.
        /// </summary>
        /// <value>Cadena de texto con el nombre completo del usuario.</value>
        public string NombreCompleto { get { return (this._nombre + " " + this._apellido1 + " " + this._apellido2); } }

        /// <summary>
        /// Obtiene o establece los apellidos del usuario.
        /// </summary>
        /// <value>Cadena de texto con los apellidos del usuario.</value>
        public string Apellidos { 
            get { return this._apellido1 + " " + this._apellido2; } 
            set
            {
                string[] apellidos = value.Split((char[]?)null, 2,
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                PrimerApellidoUsuario = apellidos.Length > 0 ? apellidos[0] : string.Empty;
                SegundoApellidoUsuario = apellidos.Length > 1 ? apellidos[1] : string.Empty;
            } 
        }

        /// <summary>
        /// Obtiene o establece el e-mail único del usuario.
        /// </summary>
        /// <value>El número entero que representa el e-mail del usuario en el sistema.</value>
        public string EMail { get { return this._eMail; } set { this._eMail = value; } }

        /// <summary>
        /// Genera una sal criptográfica aleatoria.
        /// </summary>
        /// <returns>Una cadena de texto (string) que contiene la sal generada.</returns>
        public string generadorSalClave()
        {
            
            return Convert.ToBase64String(ServicioHash.CrearSal());
        }

        /// <summary>
        /// Aplica una función hash criptográfica a la clave combinada con su sal correspondiente.
        /// </summary>
        /// <param name="clave">La contraseña en texto plano introducida por el usuario.</param>
        /// <param name="sal">La sal única asociada a este usuario para esta clave.</param>
        /// <returns>La contraseña cifrada en formato de cadena hash.</returns>
        public string generadorHashClave(string clave, string sal)
        {
            
            byte[] bytesSal = Convert.FromBase64String(sal);
            byte[] hash = ServicioHash.Calcular(clave, bytesSal);
            return Convert.ToBase64String(hash);
        }


        public bool CompruebaPassword(string Contraseña)
        {
            // Verifica la contraseña usando el hash y la sal guardados
            return ServicioHash.Verificar(Contraseña, _hashClave, _salClave);
        }

        public bool CambiaPassword(string PasswordActual, string PasswordNueva)
        {//La primera asignación se hace con la contraseña actual vacía y deja el contador en 0
         //A partir de ahí, cada cambio requiere la contraseña actual correcta
            if (string.IsNullOrWhiteSpace(PasswordNueva))
            {
                return false;
            }

            bool teniaCredenciales = TieneCredencialesConfiguradas;
            bool claveActualValida = teniaCredenciales
                ? CompruebaPassword(PasswordActual)
                : string.IsNullOrEmpty(PasswordActual);

            if (!claveActualValida)
            {
                return false;
            }

            CrearPassword(PasswordNueva);

            if (teniaCredenciales)
            {
                ListaPasswordsCount++;
            }

            return true;
        }

        private bool CrearPassword(string clave)
        {
            // Genera el hash y su sal a partir de la contraseña
            ResultadoHash resultado = ServicioHash.Generar(clave);

            // Guarda la sal utilizada para generar este hash
            _salClave = resultado.Sal;

            // Guarda el hash para comprobar la contraseña más adelante
            _hashClave = resultado.Hash;

            // Guarda cuándo se ha establecido la contraseña.
            UltimoCambioPassword = DateTime.Now;

            return true;
        }



        public bool TieneCredencialesConfiguradas
        {
            get
            {
                // La contraseña se representa mediante su hash y su sal
                return !string.IsNullOrWhiteSpace(_hashClave)
                    && !string.IsNullOrWhiteSpace(_salClave);
            }
        }

        public bool Activa
        {
            get { return _activo; }
            set { _activo = value; }
        }

        //los incrementos no los lanza Usuario porque los fallos se podrian producir en el front end 
        public int IntentosErroneos { get { return _numPwdErroneas; } set { _numPwdErroneas = value; } }

        public int ListaPasswordsCount { get { return _numPaswords; } set { _numPaswords = value; } }

        public DateTime FechaUltimoAcceso { get { return _fechaUltimoAcceso; } set { _fechaUltimoAcceso = value; } }

        public DateTime UltimoCambioPassword { get { return _fechaCambioPwd; } set { _fechaCambioPwd = value; } }

        public DateTime BloquearAccesoHasta
        {
            get
            {
                lock (ControlAcceso)
                {
                    // Comprueba si el bloqueo continúa vigente
                    if (!ControlAcceso.EstaBloqueado(DateTimeOffset.UtcNow))
                    {
                        return default;
                    }

                    // Devuelve la fecha del bloqueo en la hora local del servidor
                    return ControlAcceso.BloqueadoHasta?.LocalDateTime
                        ?? default;
                }
            }
        }
        public DateTime CaducidadCuenta => UltimoCambioPassword == default
            ? default
            : UltimoCambioPassword.AddMonths(TiempoValidez);
        public int TiempoValidez { get { return _tiempoValidez; } set { _tiempoValidez = value; } }


    }

    /// <summary>
    /// Representa las preferencias de idioma para un usuario específico.
    /// </summary>
    public class Idioma
    {
        private string _nombreIdioma;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Idioma"/> definiendo el nombre del idioma.
        /// </summary>
        /// <param name="idioma">El nombre del idioma.</param>
        public Idioma(string idioma)
        {
            _nombreIdioma = idioma;
        }

        /// <summary>
        /// Obtiene o establece el nombre del idioma configurado.
        /// </summary>
        /// <value>Cadena de texto con el nombre del idioma.</value>
        public string NombreIdioma { get { return this._nombreIdioma; } set { this._nombreIdioma = value; } }
    }

}
