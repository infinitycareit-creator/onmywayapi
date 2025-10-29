using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Web.Http.Cors;
namespace onmywayapi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {  // Enable CORS globally (allow all origins, headers, methods)
            var cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            // Enable attribute routing
            config.MapHttpAttributeRoutes();

            // Default conventional route
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // ---- JSON Formatter Settings ----
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore; // Prevent circular reference issues
            json.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver(); // camelCase JSON
            json.SerializerSettings.Formatting = Formatting.Indented; // Pretty JSON

            // Remove XML Formatter (optional)
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}
