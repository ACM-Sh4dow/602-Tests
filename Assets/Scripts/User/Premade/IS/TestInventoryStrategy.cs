using UnityEngine;

public interface TestInventoryStrategy
{
    public (uint itemID, uint remainder) Store(uint slot, uint itemID, uint quantity);
    public (uint itemID, uint quantity) Retrieve(uint slot, uint quantity);
    public (uint itemID, uint quantity) View(uint slot);
    public void Discard(uint slot, uint quantity);
}
