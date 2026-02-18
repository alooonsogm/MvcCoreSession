using Microsoft.AspNetCore.Mvc;
using MvcCoreSession.Helpers;
using MvcCoreSession.Models;

namespace MvcCoreSession.Controllers
{
    public class EjemploSessionController : Controller
    {
        public IActionResult Index()
        {
            Byte[] dataMacota = HttpContext.Session.Get("MASCOTA");
            if (dataMacota != null)
            {
                Mascota mascota = (Mascota)HelperBinarySession.ByteToObject(dataMacota);
                ViewData["MASCOTA"] = mascota;
            }
            return View();
        }

        public IActionResult SessionSimple(string accion)
        {
            if(accion != null)
            {
                if(accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    HttpContext.Session.SetString("nombre", "Programeitor");
                    HttpContext.Session.SetString("hora", DateTime.Now.ToLongTimeString());
                    ViewData["MENSAJE"] = "Datos almacenados en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //RECUEPRAMOS LOS DATOS DE SESSION
                    ViewData["NOMBRE"] = HttpContext.Session.GetString("nombre");
                    ViewData["HORA"] = HttpContext.Session.GetString("hora");
                }
            }
            return View();
        }

        public IActionResult SessionMascotaBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Wall-E";
                    mascota.Raza = "Cleaner";
                    mascota.Edad = 18;
                    //Para almacenar la mascota en Session, debemos convertirlo a Byte[]
                    Byte[] data = HelperBinarySession.ObjectToByte(mascota);
                    //Almacenamos el objeto en session
                    HttpContext.Session.Set("MASCOTA", data);
                    ViewData["MENSAJE"] = "Mascota almacenada en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //Recuperamos los datos de mascota
                    //En Bytes[] que tenemos en session
                    Byte[] dataMacota = HttpContext.Session.Get("MASCOTA");
                    //Convertimos Bytes en Object
                    Mascota mascota = (Mascota)HelperBinarySession.ByteToObject(dataMacota);
                    //Para representarlo de forma visual, lo enviamos a ViewData
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }

        public IActionResult SessionMascotaCollectionBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    List<Mascota> mascotas = new List<Mascota>
                    {
                        new Mascota{Nombre="Nala", Raza="Leona", Edad=21},
                        new Mascota{Nombre="Sebastian", Raza="Cangrejo", Edad=24},
                        new Mascota{Nombre="Rafiki", Raza="Brujo", Edad=23},
                        new Mascota{Nombre="Olaf", Raza="Muñeco", Edad=14},
                    };
                    Byte[] data = HelperBinarySession.ObjectToByte(mascotas);
                    HttpContext.Session.Set("MASCOTAS", data);
                    ViewData["MENSAJE"] = "Mascotas almacenada en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    Byte[] dataMascotas = HttpContext.Session.Get("MASCOTAS");
                    List<Mascota> mascotas = (List<Mascota>)HelperBinarySession.ByteToObject(dataMascotas);
                    return View(mascotas);
                }
            }
            return View();
        }
    }
}
