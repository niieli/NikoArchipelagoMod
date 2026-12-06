using System;
using System.Collections.Generic;
using System.Reflection;
using Archipelago.MultiClient.Net.Enums;
using HarmonyLib;
using KinematicCharacterController.Core;
using Newtonsoft.Json.Linq;
using NikoArchipelago.Archipelago;
using UnityEngine;

namespace NikoArchipelago.Patches;

public class SecretMove
{
    private static JToken hintInfo;
    private static bool isOldApworld, basketRandom;
    public static readonly Dictionary<string, string> SenseiConversation = new();
    [HarmonyPatch(typeof(scrObtainSecretMove), "Start")]
    public static class PatchSecretMove
    {
        [HarmonyPrefix]
        static bool Prefix(scrObtainSecretMove __instance)
        {
            SenseiConversation.Clear();
            SenseiConversation
                .Add("masterNoBasket", $"##nameMaster;I see you are carrying 250 apples. ##newbox;Give them to me. ##fx1; ##newbox;. . . ##newbox;My secret technique is quite simple. ##newbox;FIRST: make sure you have 10 apples. ##newbox;SECOND: Press jump and make sure to hold it. \\nDon't let go of 'jump' until you are thoroughly squished. ##newbox;Then, release and . . . ##newbox;##fx0; HYA!  ##newbox;Do you think you can do that?");
            SenseiConversation
                .Add("masterWhereBasket", $"##nameMaster;Is that a rookie I see? ##newbox;You want to learn my super secret technique, right? ##newbox;I'm not giving away my secret to just anyone, you know. ##newbox;Come back with 250 apples and I will teach you. ##newbox;Patience, young bumblebee. ##newbox;##fx0; HYA!");

            var appleCost = 250;
            var saveManager = scrGameSaveManager.instance;
            if (saveManager.gameData.generalGameData.appleAmount >= appleCost &&
                !saveManager.gameData.generalGameData.generalFlags.Contains("SecretMove Obtained"))
            {
                if (!saveManager.gameData.generalGameData.generalFlags.Contains("SecretMove Obtained"))
                {
                    saveManager.gameData.generalGameData.appleAmount -= appleCost;
                    saveManager.gameData.generalGameData.generalFlags.Add("SecretMove Obtained");
                }
            }
            saveManager.SaveGame();
            return false;
        }
    }
    [HarmonyPatch(typeof(scrAppleSwitch), "Update")]
    public static class PatchSecretMove2
    {
        private static bool _answerFix, _answerFix2, _answerFix3, _answerFix4, _answerFix5;
        private static MethodInfo _checkApplesMethod;
        private const int ScoutID = 166;
        private const int AppleAmount = 249;

        private static bool Prefix(scrAppleSwitch __instance)
        {
            if (!isOldApworld && hintInfo == null)
            {
                if (ArchipelagoData.slotData["hint_basket"] is JArray hint && hint.Count > 0)
                {
                    hintInfo = hint[0];
                    isOldApworld = false;
                }
                else
                {
                    isOldApworld = true;
                }
            }
            __instance.minAppleAmount = AppleAmount;
            if (_checkApplesMethod == null)
            {
                _checkApplesMethod = AccessTools.Method(typeof(scrAppleSwitch), "CheckApples");
            }
            var secretMoveSetField = AccessTools.Field(typeof(scrAppleSwitch), "secretMoveSet");
            var _secretMoveSet = (bool)secretMoveSetField.GetValue(__instance);
            var timerField = AccessTools.Field(typeof(scrAppleSwitch), "timer");
            var _timer = (float)timerField.GetValue(__instance);
            if (scrGameSaveManager.instance.gameData.generalGameData.generalFlags.Contains("SecretMove Obtained"))
            {
                if (!_secretMoveSet)
                {
                    _secretMoveSet = true;
                    __instance.secretMovePost.SetActive(true);
                    for (int i = 0; i < __instance.objectsToTurnOn.Count; i++)
                    {
                        __instance.objectsToTurnOn[i].SetActive(false);
                    }

                    for (int i = 0; i < __instance.objectsToTurnOff.Count; i++)
                    {
                        __instance.objectsToTurnOff[i].SetActive(false);
                    }
                }
            }
            else
            {
                __instance.secretMovePost.SetActive(false);
                if (__instance.constantCheck)
                {
                    _timer += Time.deltaTime;
                    if ((double) _timer <= (double)__instance.checkInterval)
                    {
                        _checkApplesMethod.Invoke(__instance, []);
                        _timer = 0.0f;
                    }
                }
                var currentBoxField = AccessTools.Field(typeof(scrTextbox), "currentBox");
                int currentBox = (int)currentBoxField.GetValue(scrTextbox.instance);
                if (scrTextbox.instance.isOn && scrTextbox.instance.conversation == "masterNotEnough")
                {
                    if (currentBox == 1 && !_answerFix)
                    {
                        var item = ArchipelagoClient.ScoutLocation(ScoutID);
                        var itemName = Assets.GetItemName(item);
                        var playerName = item.Player.Name;
                        scrTextbox.instance.conversationLocalized[1] =
                            $"You want my super secret '{itemName}' for {playerName}, right?\nI mean it's {Assets.GetClassification(item)}";
                        _answerFix = true;
                    }

                    if (currentBox == 2 && !_answerFix2)
                    {
                        if (!ArchipelagoClient.AppleBasketAcquired && ArchipelagoData.Options.AppleBasket)
                        {
                            if (!isOldApworld)
                            {
                                var player = (int)hintInfo["player"];
                                var location = (long)hintInfo["location"];
                                Plugin.BepinLogger.LogInfo($"Player: {player}, Location: {location}");
                                if (ArchipelagoClient._session.RoomState.Version >= Version.Parse("0.6.3") && SavedData.Instance.Hint)
                                    ArchipelagoClient._session.Hints.CreateHints(player, HintStatus.Priority, location);
                                
                                var playerName = ArchipelagoClient._session.Players.GetPlayerInfo(player).Name;
                                var playerGame = ArchipelagoClient._session.Players.GetPlayerInfo(player).Game;

                                var locationName = ArchipelagoClient._session.Locations.GetLocationNameFromId(location, playerGame);
                                scrTextbox.instance.conversationLocalized[2] =
                                    $"To get it you need help from <b><color=#f4ff2b>{playerName}</color></b> at <u><color=#91b7ff>{locationName}</color></u>! ";
                            }
                            else
                            {
                                scrTextbox.instance.conversationLocalized[2] =
                                    $"(This APWorld is pre 0.8.8 so there is no Apple Basket hint here) ";
                            }
                            _answerFix2 = true;
                        }
                        _answerFix2 = true;
                    }

                    if (currentBox == 3 && !_answerFix3)
                    {
                        scrTextbox.instance.conversationLocalized[3] =
                            $"Come back with {AppleAmount+1} apples and it's yours my friend. ";
                        _answerFix3 = true;
                    }
                } else if (scrTextbox.instance.isOn && scrTextbox.instance.conversation == "masterBuy")
                {
                    if (currentBox == 0 && !_answerFix2)
                    {
                        if (!ArchipelagoClient.AppleBasketAcquired && ArchipelagoData.Options.AppleBasket)
                        {
                            if (!isOldApworld)
                            {
                                var player = (int)hintInfo["player"];
                                var location = (long)hintInfo["location"];
                                Plugin.BepinLogger.LogInfo($"Player: {player}, Location: {location}");
                                if (ArchipelagoClient._session.RoomState.Version >= Version.Parse("0.6.3") && SavedData.Instance.Hint)
                                    ArchipelagoClient._session.Hints.CreateHints(player, HintStatus.Priority, location);
                                
                                var playerName = ArchipelagoClient._session.Players.GetPlayerInfo(player).Name;
                                var playerGame = ArchipelagoClient._session.Players.GetPlayerInfo(player).Game;

                                var locationName = ArchipelagoClient._session.Locations.GetLocationNameFromId(location, playerGame);
                                scrTextbox.instance.conversationLocalized[0] =
                                    $"I see you are carrying 250 Apples without the help from <b><color=#f4ff2b>{playerName}</color></b> at <u><color=#91b7ff>{locationName}</color></u>. ";
                            }
                            else
                            {
                                scrTextbox.instance.conversationLocalized[0] =
                                    $"(This APWorld is pre 0.8.8 so there is no Apple Basket hint here) ";
                            }
                            _answerFix2 = true;
                        }
                        _answerFix2 = true;
                    }
                }
                else
                {
                    _answerFix = false;
                    _answerFix2 = false;
                    _answerFix3 = false;
                    _answerFix4 = false;
                    _answerFix5 = false;
                }
            }
            return false;
        }
    }
}