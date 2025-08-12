using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LocalizationSystem
{
    private List<Localization> localizations = new List<Localization>();
    private Localization currentLocalization;

    public event Action OnLocalizationChanged;
    
    public class Localization
    {
        public LocalizationID localizationID;
        public Dictionary<string, string> localizedStrings;
    }
    
    [Inject] public LocalizationSystem(LocalizationHolder _holder)
    {
        _holder.settings.ForEach(h =>
        {
            Dictionary<string, string> _localizedStrings = new Dictionary<string, string>();
            h.strings.ForEach(s => _localizedStrings.Add(s.strKey, s.strValue));
            localizations.Add(new Localization
            {
                localizationID = h.localizationID,
                localizedStrings = _localizedStrings
            });
        });
        
        currentLocalization = localizations[0];
    }

    public void ChangeLocalization(LocalizationID id)
    {
        Localization localization = localizations.Find(l => l.localizationID == id);
        if (localization != null)
        {
            currentLocalization = localization;
            OnLocalizationChanged?.Invoke();
        }
    }

    public string GetStringByKey(string key)
    {
        currentLocalization.localizedStrings.TryGetValue(key, out string localizedString);
        if (localizedString != null)
        {
            return localizedString;
        }

        return "";
    }
}
