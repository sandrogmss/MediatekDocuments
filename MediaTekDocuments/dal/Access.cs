using System;
using System.Collections.Generic;
using System.IO;
using MediaTekDocuments.model;
using MediaTekDocuments.manager;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace MediaTekDocuments.dal
{
    public class Access
    {
        private static readonly string uriApi = "http://localhost/rest_mediatekdocuments/";
        private static Access instance = null;
        private readonly ApiRest api;
        private const string GET = "GET";

        private Access()
        {
            try
            {
                string authenticationString = "admin:adminpwd";
                api = ApiRest.GetInstance(uriApi, authenticationString);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                EcrireLog("ERREUR INIT : " + e.Message);
                Environment.Exit(0);
            }
        }

        public static Access GetInstance()
        {
            if (instance == null)
            {
                instance = new Access();
            }
            return instance;
        }

        // 🔥 FONCTION LOG
        private void EcrireLog(string message)
        {
            File.AppendAllText("log.txt", DateTime.Now + " : " + message + Environment.NewLine);
        }

        public List<Categorie> GetAllGenres()
        {
            return new List<Categorie>(TraitementRecup<Genre>(GET, "genre", null));
        }

        public List<Categorie> GetAllRayons()
        {
            return new List<Categorie>(TraitementRecup<Rayon>(GET, "rayon", null));
        }

        public List<Categorie> GetAllPublics()
        {
            return new List<Categorie>(TraitementRecup<Public>(GET, "public", null));
        }

        public List<Livre> GetAllLivres()
        {
            return TraitementRecup<Livre>(GET, "livre", null);
        }

        public List<Dvd> GetAllDvd()
        {
            return TraitementRecup<Dvd>(GET, "dvd", null);
        }

        public List<Revue> GetAllRevues()
        {
            return TraitementRecup<Revue>(GET, "revue", null);
        }

        public List<Exemplaire> GetExemplairesRevue(string idDocument)
        {
            string jsonIdDocument = convertToJson("id", idDocument);
            return TraitementRecup<Exemplaire>(GET, "exemplaire/" + jsonIdDocument, null);
        }

        public bool CreerLivre(Livre livre)
        {
            return EnvoyerPost("livre", livre);
        }

        public bool ModifierLivre(Livre livre)
        {
            return EnvoyerPost("livre", livre);
        }

        public bool SupprimerLivre(string id)
        {
            try
            {
                api.RecupDistant("DELETE", "livre", "id=" + id);
                EcrireLog("SUPPRESSION LIVRE OK id=" + id);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                EcrireLog("ERREUR SUPPRESSION LIVRE : " + ex.Message);
            }
            return false;
        }

        public bool CreerDvd(Dvd dvd)
        {
            return EnvoyerPost("dvd", dvd);
        }

        public bool ModifierDvd(Dvd dvd)
        {
            return EnvoyerPost("dvd", dvd);
        }

        public bool SupprimerDvd(string id)
        {
            try
            {
                api.RecupDistant("DELETE", "dvd", "id=" + id);
                EcrireLog("SUPPRESSION DVD OK id=" + id);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                EcrireLog("ERREUR SUPPRESSION DVD : " + ex.Message);
            }
            return false;
        }

        public bool CreerExemplaire(Exemplaire exemplaire)
        {
            string json = JsonConvert.SerializeObject(exemplaire, new CustomDateTimeConverter());
            return EnvoyerPostBrut("exemplaire", json);
        }

        private bool EnvoyerPost(string route, object obj)
        {
            string json = JsonConvert.SerializeObject(obj);
            return EnvoyerPostBrut(route, json);
        }

        private bool EnvoyerPostBrut(string route, string json)
        {
            try
            {
                Console.WriteLine("JSON ENVOYÉ : " + json);
                EcrireLog("JSON ENVOYE : " + json);

                JObject retour = api.RecupDistant("POST", route, "champs=" + json);

                string code = (string)retour["code"];
                string message = (string)retour["message"];

                Console.WriteLine("CODE: " + code);
                Console.WriteLine("MESSAGE: " + message);

                EcrireLog("CODE: " + code);
                EcrireLog("MESSAGE: " + message);

                return code.Equals("200");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERREUR API: " + ex.Message);
                EcrireLog("ERREUR API: " + ex.Message);
            }
            return false;
        }

        private List<T> TraitementRecup<T>(string methode, string message, string parametres)
        {
            List<T> liste = new List<T>();
            try
            {
                JObject retour = api.RecupDistant(methode, message, parametres);
                string code = (string)retour["code"];

                if (code.Equals("200") && methode.Equals(GET))
                {
                    string resultString = JsonConvert.SerializeObject(retour["result"]);
                    liste = JsonConvert.DeserializeObject<List<T>>(resultString, new CustomBooleanJsonConverter());
                }
                else
                {
                    Console.WriteLine("Erreur API : " + retour["message"]);
                    EcrireLog("ERREUR API : " + retour["message"]);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Erreur API : " + e.Message);
                EcrireLog("ERREUR API : " + e.Message);
            }
            return liste;
        }

        private string convertToJson(object nom, object valeur)
        {
            var dictionary = new Dictionary<object, object>();
            dictionary.Add(nom, valeur);
            return JsonConvert.SerializeObject(dictionary);
        }

        private sealed class CustomDateTimeConverter : IsoDateTimeConverter
        {
            public CustomDateTimeConverter()
            {
                DateTimeFormat = "yyyy-MM-dd";
            }
        }

        private sealed class CustomBooleanJsonConverter : JsonConverter<bool>
        {
            public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                return Convert.ToBoolean(reader.ValueType == typeof(string) ? Convert.ToByte(reader.Value) : reader.Value);
            }

            public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer)
            {
                serializer.Serialize(writer, value);
            }
        }
    }
}