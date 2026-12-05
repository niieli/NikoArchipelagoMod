using System;
using System.Collections.Generic;
using Archipelago.MultiClient.Net.Enums;
using HarmonyLib;
using KinematicCharacterController.Core;
using Newtonsoft.Json.Linq;
using NikoArchipelago.Archipelago;
using UnityEngine;

namespace NikoArchipelago.Patches;

public class BlessleyPatch
{
    private static scrWorldSaveDataContainer worldData;
    private static scrTextbox textbox;
    private static scrUIhider UIbugs;
    private static bool _answerFix, _answerFix2, isOldApworld;
    public static readonly Dictionary<string, string> BlessleyConversation = new();
    private static JToken hintInfo;

    [HarmonyPatch(typeof(scrBugCatchingMaster), "Start")]
    public static class BlessleyStartPatch
    {
        private static void Postfix(scrBugCatchingMaster __instance)
        {
          textbox = GameObject.FindGameObjectWithTag("Textbox").GetComponent<scrTextbox>();
          worldData = GameObject.FindGameObjectWithTag("WorldMaster").GetComponent<scrWorldSaveDataContainer>();
          UIbugs = GameObject.FindGameObjectWithTag("UIbugs").GetComponent<scrUIhider>();
          BlessleyConversation.Clear();
          BlessleyConversation
              .Add("BugNoBugNet", $"##nameBlessley;##talkerimg1;Oh sweety.. I SMELL you got 30 bugs with ya!! Oh.. but you don't have a Bug Net. ##newbox;##nameDeveloper;If you see this, then either you are playing a pre 0.8.8 apworld or something went very wrong!! ##newbox;(Do you want to get this check out of logic?) ##addinput:Nope;skip0; ##addinput:Yep Yep;skip1; ##newbox;##nameBlessley;Alright, see ya! ##end; ##newbox;##nameBlessley;Okay, talk to me again to get it! ##end;");
          BlessleyConversation
              .Add("BugWhereBugNet", $"##nameBlessley;##talkerimg1;Hiya, SWEETIEE! I am starving, I need my bugs. ##newbox;Oh you don't have a Bug Net... ##newbox;Don't worry I smell that (playername) has it at (locationname)! yepppi ##end;");

          if (ArchipelagoData.slotData["hint_net"] is JArray hint && hint.Count > 0)
          {
              hintInfo = hint[0];
              isOldApworld = false;
          }
          else
          {
              isOldApworld = true;
          }
        }
    }
    
    [HarmonyPatch(typeof(scrBugCatchingMaster), "Update")]
    public static class BlessleyUpdatePatch
    {
        private static bool Prefix(scrBugCatchingMaster __instance)
        {
            //textbox = GameObject.FindGameObjectWithTag("Textbox").GetComponent<scrTextbox>();
            //worldData = GameObject.FindGameObjectWithTag("WorldMaster").GetComponent<scrWorldSaveDataContainer>();
            var currentBoxField = AccessTools.Field(typeof(scrTextbox), "currentBox");
            int currentBox = (int)currentBoxField.GetValue(scrTextbox.instance);
            if (!__instance.NPCQuest.activeSelf)
                return false;
            __instance.NPCQuestTrigger.ChangeIcon(scrTextboxTrigger.IconType.quest, true);
            if (__instance.NPCQuestTrigger.conversationStarted)
            {
                if (textbox.isOn)
                {
                    UIbugs.visible = true;
                }
                else
                {
                    __instance.NPCQuestTrigger.conversationStarted = false;
                    UIbugs.visible = false;
                }
            }

            if (!ArchipelagoClient.BugnetAcquired && ArchipelagoData.Options.BugNet)
            {
                if (worldData.bugAmount < __instance.bugRequestedAmount)
                {
                    __instance.NPCQuestTrigger.conversation = "BugWhereBugNet";
                    if (textbox.isOn && textbox.conversation == "BugWhereBugNet")
                    {
                        textbox.canWaklaway = true;
                        if (currentBox == 2 && !_answerFix && !isOldApworld)
                        {
                            var player = (int)hintInfo["player"];
                            var location = (long)hintInfo["location"];
                            Plugin.BepinLogger.LogInfo($"Player: {player}, Location: {location}");
                            if (ArchipelagoClient._session.RoomState.Version >= Version.Parse("0.6.3") && SavedData.Instance.Hint)
                                ArchipelagoClient._session.Hints.CreateHints(player, HintStatus.Priority, location);
                                
                            var playerName = ArchipelagoClient._session.Players.GetPlayerInfo(player).Name;
                            var playerGame = ArchipelagoClient._session.Players.GetPlayerInfo(player).Game;

                            var locationName = ArchipelagoClient._session.Locations.GetLocationNameFromId(location, playerGame);
                            textbox.conversationLocalized[2] =
                                $"Don't worry, I smell that <b><color=#f4ff2b>{playerName}</color></b> can find it at <u><color=#91b7ff>{locationName}</color></u>! ";
                            _answerFix = true;
                        } 
                    }
                    else
                    {
                        _answerFix = false;
                    }
                }
                else
                {
                    __instance.NPCQuestTrigger.conversation = "BugNoBugNet";
                    if (textbox.isOn && textbox.conversation == "BugNoBugNet")
                    {
                        textbox.canWaklaway = true;
                        switch (currentBox)
                        {
                            case 1 when !_answerFix && !isOldApworld:
                            {
                                var player = (int)hintInfo["player"];
                                var location = (long)hintInfo["location"];
                                Plugin.BepinLogger.LogInfo($"Player: {player}, Location: {location}");
                                if (ArchipelagoClient._session.RoomState.Version >= Version.Parse("0.6.3") && SavedData.Instance.Hint)
                                    ArchipelagoClient._session.Hints.CreateHints(player, HintStatus.Priority, location);
                            
                                var playerName = ArchipelagoClient._session.Players.GetPlayerInfo(player).Name;
                                var playerGame = ArchipelagoClient._session.Players.GetPlayerInfo(player).Game;

                                var locationName = ArchipelagoClient._session.Locations.GetLocationNameFromId(location, playerGame);
                                textbox.conversationLocalized[1] =
                                    $"I smell that <b><color=#f4ff2b>{playerName}</color></b> can find it at <u><color=#91b7ff>{locationName}</color></u>!";
                                _answerFix = true;
                                break;
                            }
                            case 4:
                                Plugin.BepinLogger.LogInfo("Enabling Reward");
                                __instance.NPCQuest.SetActive(false);
                                __instance.NPCReward.SetActive(true);
                                break;
                        }
                    }
                    else
                    {
                        _answerFix = false;
                    }
                }
            }
            else
            {
                if (worldData.bugAmount < __instance.bugRequestedAmount) return false;
                __instance.NPCQuest.SetActive(false);
                __instance.NPCReward.SetActive(true);
            }
            return false;
        }
    }
}