using ExitGames.Client.Photon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Unity.VisualScripting;
using UnityEngine;
using static EventGameHandler;

public static class CommonFunction
{
    public static string getNewId()
    {
        Guid myuuid = Guid.NewGuid();
        return myuuid.ToString();
    }

    public static int FindClosestNumber(int[] numbers, int target)
    {
        int min = 0;
        int max = numbers.Length - 1;
        int closest = 0;

        while (min <= max)
        {
            int mid = (min + max) / 2;

            if (numbers[mid] == target)
            {
                return numbers[mid];
            }
            else if (numbers[mid] > target)
            {
                max = mid - 1;
            }
            else
            {
                min = mid + 1;
            }

            if (Math.Abs(numbers[mid] - target) < Math.Abs(numbers[closest] - target))
            {
                closest = mid;
            }
        }

        return numbers[closest];
    }

    public static int FindIndexClosestNumber(int[] numbers, int target)
    {
        int min = 0;
        int max = numbers.Length - 1;
        int closest = 0;

        while (min <= max)
        {
            int mid = (min + max) / 2;

            if (numbers[mid] == target)
            {
                return numbers[mid];
            }
            else if (numbers[mid] > target)
            {
                max = mid - 1;
            }
            else
            {
                min = mid + 1;
            }

            if (Math.Abs(numbers[mid] - target) < Math.Abs(numbers[closest] - target))
            {
                closest = mid;
            }
        }

        return closest;
    }
}
public static class ListExtensions
{
    // Shuffle the list using Fisher-Yates algorithm
    public static void Shuffle<T>(this List<T> list)
    {
        // Get a random number generator
        System.Random random = new System.Random();
        // Loop from the last element to the second one
        for (int i = list.Count - 1; i > 0; i--)
        {
            // Pick a random index from 0 to i
            int j = random.Next(i + 1);
            // Swap the elements at i and j
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
    //c# extension
    public static dynamic GetData(this EventData obj)
    {
        object[] datas = obj.CustomData as object[];
        int zoneID;
        int cardID;
        string playerSide;
        int fightZoneID;
        int summonZoneID;
        switch (obj.Code)
        {
            case RaiseEvent.DRAW_CARD_EVENT:
                Console.WriteLine("Draw a card");
                return new { };
            case RaiseEvent.SET_DATA_MONSTER_EVENT:
                Console.WriteLine("Set data monster");
                return new { };

            case RaiseEvent.SUMMON_MONSTER:
                Console.WriteLine("Summon monster");
                zoneID = (int)datas[0];
                cardID = (int)datas[1];
                playerSide = (string)datas[2];
                return new { zoneID, cardID, playerSide };
            case RaiseEvent.SKIP_ROUND:
                Console.WriteLine("Skip round");
                playerSide = (string)datas[0];

                return new { playerSide };

            case RaiseEvent.SWITCH_TURN:
                Console.WriteLine("Switch turn");
                return new { };

            case RaiseEvent.MOVE_FIGHTZONE:
                Console.WriteLine("Move fight zone");
                return new { };

            case RaiseEvent.MOVE_SUMMONZONE:
                fightZoneID = (int)datas[0];
                summonZoneID = (int)datas[1];
                cardID = (int)datas[2];
                playerSide = (string)datas[3];
                Console.WriteLine("Move summon zone");
                return new { fightZoneID, summonZoneID, cardID, playerSide };

            case RaiseEvent.ATTACK:
                Console.WriteLine("Attack");
                playerSide = (string)datas[0];
                return new { playerSide };

            case RaiseEvent.DEFENSE:
                Console.WriteLine("Defense");
                playerSide = (string)datas[0];
                return new { playerSide };

            default:
                Console.WriteLine("Invalid event");
                return new { };

        }
    }
}