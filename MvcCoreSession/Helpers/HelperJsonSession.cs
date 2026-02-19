using Newtonsoft.Json;

namespace MvcCoreSession.Helpers
{
    public class HelperJsonSession
    {
        //Vamos a almacenar datos en session mediante el metodo
        //GetString o SetString.
        public static string SerializeObject<T>(T data)
        {
            //convertimos el objeto a string mediante newton
            string json = JsonConvert.SerializeObject(data);
            return json;
        }

        //Recibimos un string y devolvemos cualquier objeto (T)
        public static T DeserializeObject<T>(string data)
        {
            //Mediante newton desealizamos el objeto.
            T objeto = JsonConvert.DeserializeObject<T>(data);
            return objeto;
        }
    }
}
