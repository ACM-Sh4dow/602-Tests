using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CSTests
{
    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        ScriptLogger.CreateLog(new string[] { "Assets/Scripts/User/CS/Change/CombatStrategy.cs", "Assets/Scripts/User/CS/Change/Health.cs" });
    }
    
    private IEnumerator LoadLevel()
    {
        yield return SceneManager.LoadSceneAsync("CombatSystem");
        yield return null;
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator SpawnAt100Health()
    {
        yield return LoadLevel();

        var enemyScript = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        var playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        
        Assert.AreEqual(100, enemyScript.GetHealth(), "Enemies Should Spawn At 100 Health");
        Assert.AreEqual(100, playerScript.GetHealth(), "Players Should Spawn At 100 Health");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanDamage()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        
        player.transform.position = new Vector3(-9, 1.5f, 8);
        
        yield return new WaitForSeconds(1f);
        
        var playerScript = player.GetComponent<Player>();
        var enemyScript = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        
        Assert.Greater(100, playerScript.GetHealth(), "Players Should Take Damage From Enemies");
        Assert.Greater(100, enemyScript.GetHealth(), "Enemies Should Take Damage From Players");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantAttackDuringCooldown()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        
        player.transform.position = new Vector3(-9, 1.5f, 8);
        
        yield return new WaitForSeconds(1f);
        
        var playerScript = player.GetComponent<Player>();
        var enemyScript = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();

        var playerPostHitHealth = playerScript.GetHealth();
        var enemyPostHitHealth = enemyScript.GetHealth();
        
        Assert.Greater(100, playerPostHitHealth, "Players Should Take Damage From Enemies");
        Assert.Greater(100, enemyPostHitHealth, "Enemies Should Take Damage From Players");
        
        yield return new WaitForSeconds(3.5f);
        
        Assert.AreEqual(playerPostHitHealth, playerScript.GetHealth(), "Enemies Should Not Attack During Attack Cooldown");
        Assert.AreEqual(enemyPostHitHealth, enemyScript.GetHealth(), "Players Should Not Attack During Attack Cooldown");
        
        yield return new WaitForSeconds(1f);
        
        Assert.Less(playerScript.GetHealth(), playerPostHitHealth, "Players Should Take Damage From Enemies After Attack Cooldown");
        Assert.Less(enemyScript.GetHealth(), enemyPostHitHealth, "Enemies Should Take Damage From Players After Attack Cooldown");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantAttackInvulnerable()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var playerScript = player.GetComponent<Player>();
        var enemyScript = enemy.GetComponent<Enemy>();
        
        player.transform.position = new Vector3(-9, 1.5f, 8);
        
        yield return new WaitForSeconds(1f);

        var playerPostHitHealth = playerScript.GetHealth();
        var enemyPostHitHealth = enemyScript.GetHealth();
        
        var necromancer = GameObject.FindGameObjectWithTag("Necromancer");
        var healthPack = GameObject.FindGameObjectWithTag("HealthPack");
        
        necromancer.GetComponent<Necromancer>().enabled = false;
        healthPack.GetComponent<HealthPack>().enabled = false;
        healthPack.GetComponent<HealthPack>().healValue = 0;
        
        necromancer.AddComponent<Enemy>();
        healthPack.AddComponent<Player>();
        
        necromancer.transform.position = new Vector3(-9, 1.5f, 7);
        healthPack.transform.position = new Vector3(-9, 1.5f, 10);

        yield return new WaitForSeconds(1f);
        
        Assert.AreEqual(playerPostHitHealth, playerScript.GetHealth(), "Players Should Not Take Damage While Invulnerable");
        Assert.AreEqual(enemyPostHitHealth, enemyScript.GetHealth(), "Enemies Should Not Take Damage While Invulnerable");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantAttackThroughWalls()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var playerScript = player.GetComponent<Player>();
        var enemyScript = enemy.GetComponent<Enemy>();
        
        player.transform.position = new Vector3(-1.5f, 1.5f, 0);
        enemy.transform.position = new Vector3(1.5f, 1.5f, 0);
        
        yield return new WaitForSeconds(1f);
        
        var playerPostHitHealth = playerScript.GetHealth();
        var enemyPostHitHealth = enemyScript.GetHealth();
        
        Assert.AreEqual(100, playerPostHitHealth, "Players Should Not Take Damage Through Walls");
        Assert.AreEqual(100, enemyPostHitHealth, "Enemies Should Not Take Damage Through Walls");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantAttackAllies()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var necromancer = GameObject.FindGameObjectWithTag("Necromancer");
        var healthPack = GameObject.FindGameObjectWithTag("HealthPack");
        var playerScript = player.GetComponent<Player>();
        var enemyScript = enemy.GetComponent<Enemy>();
        var secondPlayerScript =healthPack.AddComponent<Player>();
        var secondEnemyScript = necromancer.AddComponent<Enemy>();
        
        necromancer.GetComponent<Necromancer>().enabled = false;
        healthPack.GetComponent<HealthPack>().enabled = false;
        necromancer.AddComponent<Enemy>();
        healthPack.AddComponent<Player>();
        
        necromancer.transform.position = new Vector3(-9, 1.5f, 8);
        healthPack.transform.position = new Vector3(-9, 1.5f, -8);
        
        yield return new WaitForSeconds(1f);
        
        Assert.AreEqual(100, playerScript.GetHealth(), "Players Should Not Take Damage From Allies");
        Assert.AreEqual(100, secondPlayerScript.GetHealth(), "Players Should Not Take Damage From Allies");
        Assert.AreEqual(100, enemyScript.GetHealth(), "Enemies Should Not Take Damage From Allies");
        Assert.AreEqual(100, secondEnemyScript.GetHealth(), "Enemies Should Not Take Damage From Allies");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantAttackDead()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerScript = player.GetComponent<Player>();
        var enemyScript = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        
        player.transform.position = new Vector3(-9, 1.5f, 8);
        
        enemyScript.LoseHealth(100);
        
        yield return new WaitForSeconds(1f);
        
        Assert.AreEqual(100, playerScript.GetHealth(), "Dead Should Not Damage");
        Assert.AreEqual(0, enemyScript.GetHealth(), "Dead Should Not Take Damage");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantOverkill()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerScript = player.GetComponent<Player>();
        var enemyScript = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        
        playerScript.LoseHealth(200);
        enemyScript.LoseHealth(200);
        
        Assert.AreEqual(0, playerScript.GetHealth(), "Should Not Be Able To Overkill");
        Assert.AreEqual(0, enemyScript.GetHealth(), "Should Not Be Able To Overkill");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanHeal()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerScript = player.GetComponent<Player>();
        
        var healthPack = GameObject.FindGameObjectWithTag("HealthPack");
        
        playerScript.LoseHealth(50);
        
        var initialHealth = playerScript.GetHealth();
        
        healthPack.transform.position = new Vector3(-9, 1.5f, -9);

        yield return new WaitForSeconds(1f);
        
        Assert.Greater(playerScript.GetHealth(), initialHealth, "Should Heal From Health Pack");
    }

    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CanReviveEnemies()
    {
        yield return LoadLevel();
        
        var enemy = GameObject.FindGameObjectWithTag("Enemy");
        var enemyScript = enemy.GetComponent<Enemy>();

        var necromancer = GameObject.FindGameObjectWithTag("Necromancer");
        
        enemyScript.LoseHealth(100);
        necromancer.transform.position = new Vector3(-9, 1.5f, 8);
        
        yield return new WaitForSeconds(1f);
        
        Assert.Greater(enemyScript.GetHealth(), 0, "Should Revive From Necromancer");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantRevivePlayers()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerScript = player.GetComponent<Player>();

        var necromancer = GameObject.FindGameObjectWithTag("Necromancer");
        
        playerScript.LoseHealth(100);
        necromancer.transform.position = new Vector3(-9, 1.5f, -8);
        
        yield return new WaitForSeconds(1f);
        
        Assert.AreEqual(0, playerScript.GetHealth(), "Shouldn't Revive From Necromancer");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantReviveLiving()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerScript = player.GetComponent<Player>();

        var necromancer = GameObject.FindGameObjectWithTag("Necromancer");
        
        playerScript.LoseHealth(50);
        necromancer.transform.position = new Vector3(-9, 1.5f, -9);
        
        yield return new WaitForSeconds(1f);
        
        Assert.AreEqual(50, playerScript.GetHealth(), "Shouldn't Revive The Living");
    }
    
    [Test(ExpectedResult = (IEnumerator)null)]
    public IEnumerator CantOverheal()
    {
        yield return LoadLevel();
        
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerScript = player.GetComponent<Player>();
        var enemyScript = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        
        playerScript.GainHealth(200);
        enemyScript.GainHealth(200);
        
        Assert.AreEqual(100, playerScript.GetHealth(), "Should Not Be Able To Overheal");
        Assert.AreEqual(100, enemyScript.GetHealth(), "Should Not Be Able To Overheal");
    }
}
