using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace pooEjGit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Datos fabi = new Datos("nose", "nose", "1.24", "Ubuntu", false);
            Datos jupiter = new Datos("nose", "nose", "1.50", "Ubuntu+", true);
            Aplicacion hector = new Aplicacion("Python", "3.14", "/D:/versionesBBDD", "0.14", "Linux", false);
            Aplicacion guille = new Aplicacion("Python", "3.15", "/D:/versionesBBDD", "3.2", "Linux", true);
            Compu[] virtuales = { fabi, jupiter, hector, guille };

            for (int i=0; i<virtuales.Length; i++)
            {
                virtuales[i].cambiarEstado();
                Console.WriteLine("----------------------------");
            }
        }
    }
    class Compu
    {
        public string version;
        public string sisOperativo;
        public bool estado; //Por si no es obvio, true es encendido y false apagado.

        public Compu()
        {

        }
        public Compu(string Version, string SisOperativo, bool Estado)
        {
            this.version = Version;
            this.sisOperativo = SisOperativo;
            this.estado = Estado;
        }
        public virtual void cambiarEstado()
        {
            if (this.estado == false)
            {
                estado = true;
                Console.WriteLine("Ahora estoy encendida."); //no sacar de contexto, porfavor
            } else
            {
                estado = false;
                Console.WriteLine("Ahora estoy apagada.");
            }
        }
    }
    class Datos : Compu
    {
        public string datosOrigen;
        public string datosFin;
        public Datos()
        {

        }
        public Datos(string DatosOrigen, string DatosFin, string Version, string SisOperativo, bool Estado) : base (Version, SisOperativo, Estado)
        {
            this.datosFin = DatosFin;
            this.datosOrigen = DatosOrigen;
            this.version = Version;
            this.sisOperativo = SisOperativo;
            this.estado = Estado;
        }
        public override void cambiarEstado()
        {
            base.cambiarEstado();
            if (this.estado == true)
            {
                Console.WriteLine("Acceso a datos de origen almacenados y a datos de fin almacenados.");
            } else
            {
                Console.WriteLine("Ya no tengo acceso a nada, toy apagada.");
            }
        }
        public static void clonarBBDD()
        {
            //insertar lo que sea q eso signifique acá
        }
        public static void filtrarBBDD()
        {
            //ya tu sae
        }
        public static void almacenarBBDD()
        {
            //ya tu sae
        }
    }
    class Aplicacion : Compu
    {
        public string lenguajeProgr;
        public string versLenguaje;
        public string bbdd;
        public Aplicacion()
        {

        }
        public Aplicacion(string LenguajeProgr, string VersLenguaje, string Bbdd, string Version, string SisOperativo, bool Estado) : base(Version, SisOperativo, Estado)
        {
            this.lenguajeProgr = LenguajeProgr;
            this.versLenguaje = VersLenguaje;
            this.bbdd = Bbdd;
            this.version = Version;
            this.sisOperativo = SisOperativo;
            this.estado = Estado;
        }
        public override void cambiarEstado()
        {
            base.cambiarEstado();
            if (this.estado == true)
            {
                Console.WriteLine("Lenguaje instalado: " + this.lenguajeProgr + " en la version: " + this.versLenguaje);
                Console.WriteLine("BBdd accedida desde (ruta): " + this.bbdd);
            }
            else
            {
                Console.WriteLine("App apagada.");
            }
        }
    }
}
