using System;
using BepInEx;
using UnityEngine;

namespace PluginProject
{
    [BepInPlugin("gobma.plugin.guid","GobmaPluginName","1.0.0")]
    public class PluginClass : BaseUnityPlugin
    {
        private void Awake()
        {
            // Load
            // Test 
            Logger.LogInfo("Gobma Plugin Loaded!");
            
        }
    }
}