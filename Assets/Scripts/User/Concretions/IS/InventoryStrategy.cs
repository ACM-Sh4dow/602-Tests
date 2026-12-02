using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryStrategy : MonoBehaviour, TestInventoryStrategy
{
    private const int InventorySize = 8;
    private const uint MaxStackSize = 64;
    
    private List<(uint, uint)> data = new List<(uint, uint)>(InventorySize)
    {
        (0, 0),
        (0, 0),
        (0, 0),
        (0, 0),
        (0, 0),
        (0, 0),
        (0, 0),
        (0, 0)
    };
    
    public (uint itemID, uint remainder) Store(uint slot, uint itemID, uint quantity)
    {
        if (slot >= InventorySize)
        {
            throw new InvalidOperationException("Invalid slot");
        }

        if (itemID == 0 || quantity == 0)
        {
            throw new InvalidOperationException("Invalid item or quantity");
        }
        
        if (data[(int)slot].Item1 != 0 && itemID != data[(int)slot].Item1)
        {
            return (itemID, quantity);
        }
        
        uint totalQuantity = quantity + data[(int)slot].Item2;
        uint remainder = 0;

        if (totalQuantity > MaxStackSize)
        {
            remainder = totalQuantity - MaxStackSize;
            totalQuantity = MaxStackSize;
        }

        if (data[(int)slot].Item1 == 0)
        {
            data[(int)slot] = (itemID, totalQuantity);
        }
        else
        {
            data[(int)slot] = (data[(int)slot].Item1, totalQuantity);
        }
        
        if (remainder != 0)
        {
            return (itemID, remainder);
        }
        return (0, 0);
    }

    public (uint itemID, uint quantity) Retrieve(uint slot, uint quantity)
    {
        if (slot >= InventorySize)
        {
            throw new InvalidOperationException("Invalid slot");
        }

        if (data[(int)slot].Item1 == 0 || quantity == 0)
        {
            return (0, 0);
        }

        if (quantity > data[(int)slot].Item2)
        {
            quantity = data[(int)slot].Item2;
        }

        (uint, uint) retrieved = (data[(int)slot].Item1, quantity);

        if (data[(int)slot].Item2 == quantity)
        {
            data[(int)slot] = (0, 0);
        }
        else
        {
            data[(int)slot] = (data[(int)slot].Item1, data[(int)slot].Item2 - quantity);
        }
        
        return retrieved;
    }

    public (uint itemID, uint quantity) View(uint slot)
    {
        if (slot >= InventorySize)
        {
            throw new InvalidOperationException("Invalid slot");
        }
        
        return (data[(int)slot]);
    }

    public void Discard(uint slot, uint quantity)
    {
        if (slot >= InventorySize)
        {
            throw new InvalidOperationException("Invalid slot");
        }
        
        if (data[(int)slot].Item1 == 0 || data[(int)slot].Item2 == 0 || quantity == 0)
        {
            return;
        }

        if (quantity > data[(int)slot].Item2)
        {
            quantity = data[(int)slot].Item2;
        }

        if (data[(int)slot].Item2 - quantity <= 0)
        {
            data[(int)slot] = (0, 0);
        }
        else
        {
            data[(int)slot] = (data[(int)slot].Item1, data[(int)slot].Item2 - quantity);
        }
    }
}
