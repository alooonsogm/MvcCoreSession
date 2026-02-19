using Newtonsoft.Json;

namespace MvcCoreSession.Extensions
{
    public static class SessionExtension
    {
        //Metodo para recuperar cualquier objeto de session
        public static T GetObject<T>(this ISession session, string key)
        {
            //Ahora mismo ya tenemos dentro de la variable session el objeto HttpContext.Session
            //Debemos recuperar el objeto JSON de Session
            string json = session.GetString(key);
            //En session si algo no existe siempre devuelve null.
            if (json == null)
            {
                return default(T);
            }
            else
            {
                //Recuperamos el objeto almacenado y lo convertimos con nuestro helper
                T data = JsonConvert.DeserializeObject<T>(json);
                return data;
            }
        }

        public static void SetObject<T>(this ISession session, string key, T value)
        {
            string data = JsonConvert.SerializeObject(value);
            session.SetString(key, data);
        }
    }
}
