using System;

using System.Collections.Generic;
using System.IO;
using static Program;


namespace DOS
{


    public static class Utils
    {
  
        public static Dictionary<string, string> LoadConfig(string filePath)
        {
            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(filePath))
            {
                File.Create(filePath);
                pConsole.ExecuteString($"pConsole->ExecuteString: config file '{filePath}' not found, creation of new.");
                return config;
            }

            try
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    string trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                        continue;

                    int eqIndex = trimmed.IndexOf('=');
                    if (eqIndex <= 0)
                        continue;

                    string key = trimmed.Substring(0, eqIndex).Trim();
                    string value = trimmed.Substring(eqIndex + 1).Trim();
                    if (!string.IsNullOrEmpty(key))
                        config[key] = value;
                }
            }
            catch (Exception ex)
            {
                pConsole.ExecuteString($"pConsole->ExecuteString: error reading config: {ex.Message}");
            }
            return config;
        }
    }
}