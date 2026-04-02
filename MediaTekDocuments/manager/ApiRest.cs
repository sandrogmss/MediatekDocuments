using System;
using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace MediaTekDocuments.manager
{
    class ApiRest
    {
        private static ApiRest instance = null;
        private readonly HttpClient httpClient;
        private HttpResponseMessage httpResponse;

        private ApiRest(String uriApi, String authenticationString = "")
        {
            httpClient = new HttpClient() { BaseAddress = new Uri(uriApi) };

            if (!String.IsNullOrEmpty(authenticationString))
            {
                String base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                httpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + base64EncodedAuthenticationString);
            }
        }

        public static ApiRest GetInstance(String uriApi, String authenticationString)
        {
            if (instance == null)
            {
                instance = new ApiRest(uriApi, authenticationString);
            }
            return instance;
        }

        public JObject RecupDistant(string methode, string message, String parametres)
        {
            StringContent content = null;
            if (parametres != null)
            {
                content = new StringContent(parametres, System.Text.Encoding.UTF8, "application/x-www-form-urlencoded");
            }

            switch (methode)
            {
                case "GET":
                    httpResponse = httpClient.GetAsync(message).Result;
                    break;
                case "POST":
                    httpResponse = httpClient.PostAsync(message, content).Result;
                    break;
                case "PUT":
                    httpResponse = httpClient.PutAsync(message, content).Result;
                    break;
                case "DELETE":
                    httpResponse = httpClient.DeleteAsync(message).Result;
                    break;
                default:
                    return new JObject();
            }

            var json = httpResponse.Content.ReadAsStringAsync().Result;

            
            if (json.StartsWith("<"))
            {
                Console.WriteLine("ERREUR API (HTML) : " + json);
                return new JObject(); // évite crash
            }

            return JObject.Parse(json);
        }
    }
}