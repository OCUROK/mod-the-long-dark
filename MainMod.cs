using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace YourModName
{
    public class MainMod : MelonMod
    {
        public static MainMod Instance { get; private set; }
        
        public override void OnInitializeMelon()
        {
            Instance = this;
            
            LoggerInstance.Msg("=====================================");
            LoggerInstance.Msg("Мод успешно загружен!");
            LoggerInstance.Msg("Версия: 1.0.0");
            LoggerInstance.Msg("Для TLD v2.51");
            LoggerInstance.Msg("=====================================");
            
            // Применяем Harmony патчи
            HarmonyInstance.PatchAll();
        }
        
        public override void OnUpdate()
        {
            // Код, выполняемый каждый кадр
            // Пример: обработка горячих клавиш
            if (Input.GetKeyDown(KeyCode.F10))
            {
                LoggerInstance.Msg("F10 нажата! Мод работает.");
            }
        }
        
        public override void OnApplicationQuit()
        {
            LoggerInstance.Msg("Мод выгружается...");
        }
    }
}
