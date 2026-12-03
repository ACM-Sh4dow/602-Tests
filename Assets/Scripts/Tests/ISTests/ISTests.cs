using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ISTests
{
    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        ScriptLogger.CreateLog(new string[] { "Assets/Scripts/User/IS/Change/InventoryStrategy.cs" });
    }
    
    private IEnumerator LoadLevel()
    {
        yield return SceneManager.LoadSceneAsync("InventorySystem");
        yield return null;
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanLeaveCorrectValueWhenDiscarding()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(1, 1, 41);
        inventory.Discard(1, 32);
        
        Assert.AreEqual(inventory.View(1).itemID, 1, "Should keep the originally stored item id unchanged when it has remaining quantity");
        Assert.AreEqual(inventory.View(1).quantity, 9, "Should keep the undiscarded quantity in storage when discarding");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanLeaveCorrectValueWhenDiscardingToNothing()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(2, 2, 32);
        var value = inventory.Retrieve(2, 41);
        
        Assert.AreEqual(inventory.View(2).itemID, 0, "Should clear the item slot when their is no remaining quantity when discarding");
        Assert.AreEqual(inventory.View(2).quantity, 0, "Should clear the item slot when their is no remaining quantity when discarding");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReceiveCorrectReturnValueFromRetrieving()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(1, 1, 41);
        var value = inventory.Retrieve(1, 32);
        
        Assert.AreEqual(value.itemID, 1, "Should receive the item ID when retrieving");
        Assert.AreEqual(value.quantity, 32, "Should receive the amount able to be retrieved when retrieving");
        
        Assert.AreEqual(inventory.View(1).itemID, 1, "Should keep the originally stored item id unchanged when it has remaining quantity");
        Assert.AreEqual(inventory.View(1).quantity, 9, "Should keep the unretrieved quantity in storage when retrieving");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReceiveCorrectReturnValueFromRetrievingFromEmpty()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        var value = inventory.Retrieve(0, 1);
        
        Assert.AreEqual(value.itemID, 0, "Should receive an empty item ID when retrieving from empty slots");
        Assert.AreEqual(value.quantity, 0, "Should receive an empty quantity when retrieving from empty slots");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReceiveCorrectReturnValueFromRetrievingNoAmount()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(0, 1, 1);
        var value = inventory.Retrieve(0, 0);
        
        Assert.AreEqual(value.itemID, 0, "Should receive an empty item ID when retrieving no amount");
        Assert.AreEqual(value.quantity, 0, "Should receive an empty quantity when retrieving no amount");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReceiveCorrectReturnValueFromRetrievingWhichEmpties()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(2, 2, 32);
        var value = inventory.Retrieve(2, 41);
        
        Assert.AreEqual(value.itemID, 2, "Should receive the item ID when retrieving");
        Assert.AreEqual(value.quantity, 32, "Should receive the amount able to be retrieved when retrieving");
        
        Assert.AreEqual(inventory.View(2).itemID, 0, "Should clear the item slot when their is no remaining quantity when retrieving");
        Assert.AreEqual(inventory.View(2).quantity, 0, "Should clear the item slot when their is no remaining quantity when retrieving");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReceiveCorrectReturnValueFromStore()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        var value = inventory.Store(0, 1, 1);
        
        Assert.AreEqual(value.itemID, 0, "Should receive an empty item ID when there is no remainder from storing");
        Assert.AreEqual(value.remainder, 0, "Should receive an empty quantity when there is no remainder from storing");
        
        value =  inventory.Store(1, 2, 70);
        
        Assert.AreEqual(value.itemID, 2, "Should receive the item ID when there is a remainder from storing");
        Assert.AreEqual(value.remainder, 6, "Should receive the correct remaining quantity when there is a remainder from storing");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanStackInSlot()
    {
        yield return LoadLevel();

        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(0, 1, 1);
        inventory.Store(0, 1, 1);
        
        Assert.AreEqual(inventory.View(0).itemID, 1, "Should store the correct item ID");
        Assert.AreEqual(inventory.View(0).quantity, 2, "Should store the correct quantity");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanStoreInEmptySlot()
    {
        yield return LoadLevel();

        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();

        inventory.Store(0, 1, 1);
        
        Assert.AreEqual(inventory.View(0).itemID, 1, "Should store the correct item ID");
        Assert.AreEqual(inventory.View(0).quantity, 1, "Should store the correct quantity");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanStoreTheSameItemInMultipleSlots()
    {
        yield return LoadLevel();

        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(0, 1, 1);
        inventory.Store(1, 1, 2);
        
        Assert.AreEqual(inventory.View(0).itemID, 1, "Should store the correct item ID");
        Assert.AreEqual(inventory.View(0).quantity, 1, "Should store the correct quantity");
        
        Assert.AreEqual(inventory.View(1).itemID, 1, "Should store the correct item ID");
        Assert.AreEqual(inventory.View(1).quantity, 2, "Should store the correct quantity");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantDiscardNothing()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Discard(0, 1);
        
        Assert.That(inventory.View(0), Is.EqualTo(default((uint, uint))), "Discarding from empty slots should keep them unchanged");
        
        inventory.Store(0, 1, 1);
        inventory.Discard(0, 0);
        
        Assert.AreEqual(inventory.View(0).itemID, 1, "Discarding no amount should keep the slot unchanged");
        Assert.AreEqual(inventory.View(0).quantity, 1, "Discarding no amount should keep the slot unchanged");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantInteractWithInvalidSlots()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        Assert.That(() => inventory.View(8), Throws.Exception.TypeOf<InvalidOperationException>(), "Should throw an invalid operation exception when accessing nonexistent slots");
        Assert.That(() => inventory.Store(8, 1, 1), Throws.Exception.TypeOf<InvalidOperationException>(), "Should throw an invalid operation exception when accessing nonexistent slots");
        Assert.That(() => inventory.Retrieve(8, 1), Throws.Exception.TypeOf<InvalidOperationException>(),  "Should throw an invalid operation exception when accessing invalid slots");
        Assert.That(() => inventory.Discard(8, 1), Throws.Exception.TypeOf<InvalidOperationException>(), "Should throw an invalid operation exception when accessing nonexistent slots");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantStoreDifferentItemsInTheSameSlot()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        inventory.Store(0, 1, 1);
        var value = inventory.Store(0, 2, 2);
        
        Assert.AreEqual(value.itemID, 2, "Should return the item ID of the item attempting to be stacked on the other item");
        Assert.AreEqual(value.remainder, 2, "Should return the quantity of the item attempting to be stacked on the other item");
        
        Assert.AreEqual(inventory.View(0).itemID, 1, "Should keep the originally stored item unchanged");
        Assert.AreEqual(inventory.View(0).quantity, 1, "Should keep the originally stored item unchanged");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantStoreNothing()
    {
        yield return LoadLevel();
        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();
        
        Assert.That(() => inventory.Store(0, 0, 1), Throws.Exception.TypeOf<InvalidOperationException>(),  "Should throw an invalid operation exception when storing itemID 0");
        Assert.That(() => inventory.Store(1, 1, 0), Throws.Exception.TypeOf<InvalidOperationException>(),  "Should throw an invalid operation exception when storing a quantity of 0");
        Assert.That(() => inventory.Store(8, 1, 1), Throws.Exception.TypeOf<InvalidOperationException>(),  "Should throw an invalid operation exception when storing to invalid slots");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator StartsWith8EmptySlots()
    {
        yield return LoadLevel();

        var inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<IInventoryStrategy>();

        Assert.That(inventory.View(0), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 0 empty");
        Assert.That(inventory.View(1), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 1 empty");
        Assert.That(inventory.View(2), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 2 empty");
        Assert.That(inventory.View(3), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 3 empty");
        Assert.That(inventory.View(4), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 4 empty");
        Assert.That(inventory.View(5), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 5 empty");
        Assert.That(inventory.View(6), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 6 empty");
        Assert.That(inventory.View(7), Is.EqualTo(default((uint, uint))), "Inventory should start with slot 7 empty");
    }
}
