using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryStrategy : MonoBehaviour, IInventoryStrategy
{
    public (uint itemID, uint remainder) Store(uint slot, uint itemID, uint quantity)
    {
        throw new NotImplementedException();
    }

    public (uint itemID, uint quantity) Retrieve(uint slot, uint quantity)
    {
        throw new NotImplementedException();
    }

    public (uint itemID, uint quantity) View(uint slot)
    {
        throw new NotImplementedException();
    }

    public void Discard(uint slot, uint quantity)
    {
        throw new NotImplementedException();
    }
}
