using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

public class PKCTests : InputTestFixture
{
    private Keyboard keyboard;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        ScriptLogger.CreateLog(new string[] { "Assets/Scripts/User/PKC/Change/MovementStrategy.cs" });
    }
    
    private IEnumerator LoadLevel()
    {
        keyboard = InputSystem.AddDevice<Keyboard>();
        yield return SceneManager.LoadSceneAsync("PlayerKinematicController");
        yield return null;
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanFall()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = new Vector3(0, 5, 0);
        
        yield return new WaitForSeconds(1);
        
        var currentPosition = player.transform.position;
        
        Assert.Less(currentPosition.y, 5, "Player should fall off ledges");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanJump()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        
        PressAndRelease(keyboard.spaceKey);
        
        yield return new WaitForSeconds(0.1f);
        
        var currentPosition =  player.transform.position;
        Assert.Greater(currentPosition.y, 1.5, "Player should be able to jump");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanMove()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var positionA =  player.transform.position;
        
        Press(keyboard.wKey);
        
        yield return new WaitForSeconds(0.2f);
        
        Release(keyboard.wKey);
        
        var positionB = player.transform.position;
        
        Assert.AreNotEqual(positionA, positionB, "Player should move when W is pressed");
        
        Press(keyboard.sKey);
        
        yield return new WaitForSeconds(0.2f);
        
        Release(keyboard.sKey);
        
        var positionC = player.transform.position;
        
        Assert.AreNotEqual(positionB, positionC, "Player should move when S is pressed");
        
        Press(keyboard.aKey);
        
        yield return new WaitForSeconds(0.2f);
        
        Release(keyboard.aKey);
        
        var positionD = player.transform.position;
        
        Assert.AreNotEqual(positionC, positionD, "Player should move when A is pressed");
        
        Press(keyboard.dKey);
        
        yield return new WaitForSeconds(0.2f);
        
        Release(keyboard.dKey);
        
        var positionE = player.transform.position;

        Assert.AreNotEqual(positionD, positionE, "Player should move when D is pressed");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanRotateMovement()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        player.transform.rotation = Quaternion.Euler(0, 180, 0);
        
        Press(keyboard.wKey);
        
        yield return new WaitForSeconds(1f);
        
        Release(keyboard.wKey);
        
        var currentPosition = player.transform.position;
        
        Assert.Less(currentPosition.z, 0, "Player movement should rotate alongside the player rotating");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanMoveThroughNonEnvironmentObjects()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        
        Press(keyboard.dKey);
        
        yield return new WaitForSeconds(1f);
        
        Release(keyboard.dKey);
        
        var currentPosition = player.transform.position;
        
        Assert.Greater(currentPosition.x, 2.5, "Player should only be blocked by Environment objects");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanMoveUpValidSlopes()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var initialPosition = player.transform.position;
        
        Press(keyboard.aKey);
        
        yield return new WaitForSeconds(1);
        
        Release(keyboard.aKey);
        
        var currentPosition = player.transform.position;
        
        Assert.Greater(currentPosition.y, initialPosition.y, "Player should move up slopes of 45 degrees or less");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantJumpWhileFalling()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = new Vector3(0, 2, 0);
        
        PressAndRelease(keyboard.spaceKey);
        
        yield return new WaitForSeconds(0.2f);
        
        var currentPosition = player.transform.position;
        Assert.LessOrEqual(currentPosition.y, 1.501, "Player should not be able to jump while jumping");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantJumpWhileJumping()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        
        PressAndRelease(keyboard.spaceKey);
        
        yield return new WaitForSeconds(0.2f);
        
        PressAndRelease(keyboard.spaceKey);
        
        yield return new WaitForSeconds(0.35f);
        
        var currentPosition =  player.transform.position;
        Assert.LessOrEqual(currentPosition.y, 1.501, "Player should not be able to jump while jumping");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantMoveThroughEnvironmentObjects()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        
        Press(keyboard.wKey);
        
        yield return new WaitForSeconds(1f);
        
        Release(keyboard.wKey);
        
        var initialPosition = player.transform.position;
        
        Assert.LessOrEqual(initialPosition.z, 1.025, "Player should be blocked by Environment objects");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantMoveUpInvalidSlopes()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");

        Press(keyboard.aKey);
        
        yield return new WaitForSeconds(1);
        
        Release(keyboard.aKey);
        
        var currentPosition = player.transform.position;
        
        Assert.GreaterOrEqual(currentPosition.y, 2, "Player should not move up slopes of greater than 45 degrees");
        Assert.LessOrEqual(currentPosition.y, 2.1, "Player should not move up slopes of greater than 45 degrees");
        Assert.GreaterOrEqual(currentPosition.x, -2.75, "Player should not move up slopes of greater than 45 degrees");
        Assert.LessOrEqual(currentPosition.x, -2.7, "Player should not move up slopes of greater than 45 degrees");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantMoveWithoutInput()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var initialPosition = player.transform.position;
        
        yield return new WaitForSeconds(1f);

        var currentPosition = player.transform.position;
        
        Assert.AreEqual(initialPosition, currentPosition, "Player should not move without input");
    }
    
    [TearDown]
    public override void TearDown()
    {
        foreach (var gameObject in SceneManager.GetActiveScene().GetRootGameObjects())
            Object.DestroyImmediate(gameObject);

        base.TearDown();
    }
}
