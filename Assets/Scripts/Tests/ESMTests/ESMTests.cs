using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ESMTests
{
    private const float FloatingPointThreshold = 0.01f;
    
    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        ScriptLogger.CreateLog(new string[] { "Assets/Scripts/User/ESM/Change/EnemyStrategy.cs" });
    }
    
    private IEnumerator LoadLevel()
    {
        yield return SceneManager.LoadSceneAsync("EnemyStateManagement");
        yield return null;
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanChase()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var player = GameObject.FindGameObjectWithTag("Player");

        var playerPosition = new Vector3(-1.9f, 1.5f, 0);
        player.transform.position = playerPosition;

        yield return new WaitForSeconds(2f);
        
        var enemyPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(playerPosition, enemyPosition), FloatingPointThreshold, "Enemy should chase the player");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanChaseInWiderArea()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var player = GameObject.FindGameObjectWithTag("Player");

        var chaseStartPosition = new Vector3(-1.9f, 1.5f, 0);
        var playerPosition = new Vector3(-2.9f, 1.5f, 0);
        
        player.transform.position = chaseStartPosition;

        yield return null;
        
        player.transform.position = playerPosition;

        yield return new WaitForSeconds(3f);
        
        var enemyPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(playerPosition, enemyPosition), FloatingPointThreshold, "Enemy should chase the player");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReturnToStationAfterChase()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var player = GameObject.FindGameObjectWithTag("Player");

        var stationPosition = new Vector3(-3f, 1.5f, 0);
        var chasePosition = new Vector3(-3f, 1.5f, 1.9f);
        var removedPosition = new Vector3(0f, 50f, 0);
        
        enemy.GetComponent<IEnemyStrategy>().Station(stationPosition);
        
        enemy.transform.position = stationPosition;
        player.transform.position = chasePosition;

        yield return new WaitForSeconds(5f);
        
        var enemyPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(chasePosition, enemyPosition), FloatingPointThreshold, "Enemy should chase the player");

        player.transform.position = removedPosition;
        
        yield return new WaitForSeconds(5f);
        
        enemyPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(stationPosition, enemyPosition), FloatingPointThreshold, "Enemy should return to station");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReturnToPatrolAfterChase()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var player = GameObject.FindGameObjectWithTag("Player");

        var position1 = new Vector3(0, 1.5f, 0);
        var position2 = new Vector3(-2.5f, 1.5f, 0);
        
        var chasePosition = new Vector3(-1.5f, 1.5f, 1.9f);
        var removedPosition = new Vector3(0f, 50f, 0);
        
        enemy.GetComponent<IEnemyStrategy>().Patrol(new List<Vector3>() { position1, position2 });
        
        player.transform.position = chasePosition;

        yield return new WaitForSeconds(3f);
        
        var enemyPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(chasePosition, enemyPosition), FloatingPointThreshold, "Enemy should chase the player");

        player.transform.position = removedPosition;
        
        yield return new WaitForSeconds(2f);
        
        enemyPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position2, enemyPosition), FloatingPointThreshold, "Enemy should return to station");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanMoveBetweenPatrolPoints()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var enemyScript = enemy.GetComponent<IEnemyStrategy>();
        
        var position1 = new Vector3(0, 1.5f, 3.75f);
        var position2 = new Vector3(3.75f, 1.5f, 3.75f);
        var position3 = new Vector3(3.75f, 1.5f, -3.75f);
        var position4 = new Vector3(0, 1.5f, -3.75f);
        
        enemyScript.Patrol(new List<Vector3>() { position1, position2, position3, position4 });
        
        yield return new WaitForSeconds(2.25f);
        
        var firstPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position1, firstPosition), FloatingPointThreshold, "Enemy should go to the first patrol position");
        
        yield return new WaitForSeconds(2.25f);
        
        var secondPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position2, secondPosition), FloatingPointThreshold, "Enemy should go to the second patrol position");

        yield return new WaitForSeconds(4.25f);
        
        var thirdPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position3, thirdPosition), FloatingPointThreshold, "Enemy should go to the third patrol position");
        
        yield return new WaitForSeconds(2.25f);
        
        var fourthPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position4, fourthPosition), FloatingPointThreshold, "Enemy should go to the fourth patrol position");
        
        yield return new WaitForSeconds(3.75f);
        
        var finalPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position1, finalPosition), FloatingPointThreshold, "Enemy should repeat the patrol");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanMoveBetweenPatrolPointsStartingAtInitial()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var enemyScript = enemy.GetComponent<IEnemyStrategy>();
        
        var position1 = new Vector3(0, 1.5f, 0);
        var position2 = new Vector3(-2.5f, 1.5f, 0);
        
        enemyScript.Patrol(new List<Vector3>() { position1, position2 });
        
        yield return new WaitForSeconds(1f);
        
        var stallPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position1, stallPosition), FloatingPointThreshold, "Enemy should stall at the initial position");
        
        yield return new WaitForSeconds(2.25f);
        
        var postMovePosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position2, postMovePosition), FloatingPointThreshold, "Enemy should go to the second patrol position");

        yield return new WaitForSeconds(2f);
        
        var postReturnPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(position1, postReturnPosition), FloatingPointThreshold, "Enemy should return to the first patrol position");
        
        yield return new WaitForSeconds(2.25f);
        
        var finalPosition = enemy.transform.position;
        Assert.LessOrEqual(Vector3.Distance(position2, finalPosition), FloatingPointThreshold, "Enemy should repeat the patrol");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanStationAroundWall()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var enemyScript = enemy.GetComponent<IEnemyStrategy>();
        
        var stationPosition = new Vector3(3.75f, 1.5f, 0);
        
        enemyScript.Station(stationPosition);
        
        yield return new WaitForSeconds(7.5f);
        
        var postMovePosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(stationPosition, postMovePosition), FloatingPointThreshold, "Enemy should go to the station position");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantMoveWithoutCommand()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var player = GameObject.FindGameObjectWithTag("Player");
        
        player.transform.position = new Vector3(2.5f, 1.5f, 0);
        
        var initialPosition = enemy.transform.position;
        
        yield return new WaitForSeconds(1f);

        var currentPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(initialPosition, currentPosition), FloatingPointThreshold, "Enemy should not move without command or chase");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantMoveAfterStationed()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var enemyScript = enemy.GetComponent<IEnemyStrategy>();
        
        var stationPosition = new Vector3(-2.5f, 1.5f, 0);
        
        enemyScript.Station(stationPosition);
        
        yield return new WaitForSeconds(1.5f);
        
        var postMovePosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(stationPosition, postMovePosition), FloatingPointThreshold, "Enemy should go to the station position");

        yield return new WaitForSeconds(1f);
        
        var currentPosition = enemy.transform.position;
        Assert.LessOrEqual(Vector3.Distance(postMovePosition, currentPosition), FloatingPointThreshold, "Enemy should not move after reaching the station position");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantMoveWhenStationedToCurrentPosition()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var enemyScript = enemy.GetComponent<IEnemyStrategy>();
        
        var initialPosition = enemy.transform.position;
        enemyScript.Station(initialPosition);
        
        yield return new WaitForSeconds(1f);

        var currentPosition = enemy.transform.position;
        
        Assert.LessOrEqual(Vector3.Distance(initialPosition, currentPosition), FloatingPointThreshold, "Enemy should not move without command or chase");
    }
}
