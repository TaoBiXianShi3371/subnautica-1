using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FCSCommon.Utilities;
#if SUBNAUTICA_STABLE
using Newtonsoft.Json;
#else
using Newtonsoft.Json;
#endif

using UnityEngine;
using UWE;

namespace FCS_AlterraHub.DataCollectors
{
    internal static class PatreonCollector
    {
        public const string accessToken = "a-MV8cgqaGxL7StA8jmRRCHtc1TrjqnKmw9BkPIZ_yY";
        private static HashSet<string> users = new();
        [SerializeField] private static bool _isRunning;
        private static bool _dataHasBeenCollected;
        private static bool _requestFailed;

        public static void GetData()
        {
            // Offline players used to trigger a new web request every time the
            // statue asked for the list. One attempt per session is enough: if it
            // fails there is nothing to show and retrying only spams the log.
            if (_isRunning || _dataHasBeenCollected || _requestFailed) return;
            users.Clear();
            CoroutineHost.StartCoroutine( GetDataAsync("https://www.patreon.com/api/oauth2/api/campaigns/5265416/pledges?include=patron.null"));
        }

        private static IEnumerator GetDataAsync(string request)
        {
            _isRunning = true;

            var headers = new Dictionary<string, string>
            {
                {"authorization", "Bearer " + accessToken}
            };

            //QuickLogger.Debug("1");

            WWW patreonRequest = new WWW(request, null, headers);

            while (!patreonRequest.isDone)
            {
                yield return null;
            }

            //QuickLogger.Debug("2");

            if (string.IsNullOrWhiteSpace(patreonRequest.text))
            {
                QuickLogger.Info("[FCS] Patreon list unavailable (offline?); not retrying this session");
                _isRunning = false;
                _requestFailed = true;
                yield break;
            }

            PatreonObj account = null;
            try
            {
                account = JsonConvert.DeserializeObject<PatreonObj>(patreonRequest.text);
            }
            catch (System.Exception ex)
            {
                QuickLogger.Warning("[FCS] Patreon response could not be parsed: " + ex.Message);
            }

            if (account == null)
            {
                _isRunning = false;
                _requestFailed = true;
                yield break;
            }

            if (account.included == null)
            {
                _isRunning = false;
                _dataHasBeenCollected = true;
                PrintResults();
                yield break;
            }
            //QuickLogger.Debug("5");
            foreach (Patron patron in account.included)
            {
                if (patron != null && !string.IsNullOrWhiteSpace(patron.attributes.full_name))
                {
                    users.Add(patron.attributes.full_name);
                }
            }
            //QuickLogger.Debug("6");
            if (account.links != null && account.links.ContainsKey("next"))
            {
                if (!string.IsNullOrWhiteSpace(account.links["next"]))
                {
                    yield return new WaitForSeconds(1.0f);
                    QuickLogger.Debug("Attempting to add more names");
                    yield return GetDataAsync(account.links["next"]);
                }
            }
            else
            {
                _isRunning = false;
                _dataHasBeenCollected = true;
                PrintResults();
            }

            QuickLogger.Debug("---- End Data Collection --- ");
            yield break;
        }

        private static void PrintResults()
        {
            QuickLogger.Debug("------------------------------------");
            foreach (var user in users)
            {
                QuickLogger.Debug(user);
            }
            QuickLogger.Debug("------------------------------------");
        }

        public static string GetPatreon(int index)
        {
            if (index < 0 || index >= users.Count) return string.Empty;
            return users.ElementAt(index);
        }

        public static bool GetIsRunning()
        {
            return _isRunning;
        }

        public static int GetTotalPatrons()
        {
            return users.Count;
        }
        private class PatreonObj
        {
            public Dictionary<string, string> links { get; set; }
            public List<Patron> included = new List<Patron>();
        }

        private class Patron
        {
            public PatronInfo attributes { get; set; }
        }

        private class PatronInfo
        {
            public string full_name { get; set; }
        }
    }
}
