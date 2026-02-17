using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "OrdersData", menuName = "SO/OrdersData")]
public class OrdersData : ScriptableObject
{
    [SerializeField] private OrdersGroup[] orderGroups;

    public int[] GetRandomPotion(int reputation, out int index)
    {
        Debug.Log("reputation - " + reputation);

        index = 0;
        int ri = 0;

        for (int i = 0; i < orderGroups.Length; i++)
        {
            if (i == orderGroups.Length - 1)
            {
                ri = UnityEngine.Random.Range(0, orderGroups[i].orders.Length);
                index += ri;
                return orderGroups[i].orders[ri].potion;
            }

            if (orderGroups[i].minReputation > reputation)
            {
                ri = UnityEngine.Random.Range(0, orderGroups[i - 1].orders.Length);
                index += ri;
                return orderGroups[i - 1].orders[ri].potion;
            }
            else
            {
                if (i != 0)
                    index += orderGroups[i - 1].orders.Length;
            }
        }

        index = 0;
        return orderGroups[0].orders[0].potion;
    }
    public int[] GetPotionByIndex(int index)
    {
        int left = index;

        for (int i = 0; i < orderGroups.Length; i++)
        {
            if (left > orderGroups[i].orders.Length)
            {
                left -= orderGroups[i].orders.Length;
            }
            else
            {
                return orderGroups[i].orders[left].potion;
            }
        }

        return orderGroups[0].orders[0].potion;
    }
    public int GetPricePerIndex(int index)
    {
        int left = index;

        for (int i = 0; i < orderGroups.Length; i++)
        {
            if (left > orderGroups[i].orders.Length)
            {
                left -= orderGroups[i].orders.Length;
            }
            else
            {
                return orderGroups[i].orders[left].price;
            }
        }

        return orderGroups[0].orders[0].price;
    }

    [System.Serializable]
    private class OrdersGroup
    {
        [field: SerializeField] public int minReputation { get; private set; }
        [field: SerializeField] public Order[] orders { get; private set; }
    }

    [System.Serializable]
    public class Order
    {
        [field: SerializeField] public int price { get; private set; }
        [field: SerializeField] public int[] potion { get; private set; }
    }
}
