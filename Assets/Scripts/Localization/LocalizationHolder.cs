using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LocalizationHolder
{
    public List<LocalizationHolderSettings> settings;

    [Serializable] 
    public class LocalizationHolderSettings
    {
        public LocalizationID localizationID;
        public List<StringWithKey> strings;
    }
    
    [Serializable] 
    public class StringWithKey
    {
        public string strKey;
        public string strValue;
    }
}
