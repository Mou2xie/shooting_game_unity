using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CoreGameTests
{
    private GameObject testObject;

    [SetUp]
    public void Setup()
    {
        // Ignore the internal Unity Editor error regarding TMP package meta files
        UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        
        testObject = new GameObject("TestObject");
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(testObject);
    }

    // TEST: Verify Health Healing Logic
    [Test]
    public void Health_Heal_RestoresHealthAndClampsToMax()
    {
        // Arrange
        var health = testObject.AddComponent<Health>();
        health.maxHealth = 10;
        health.currentHealth = 5; 
        
        // Act
        health.Heal(3);

        // Assert
        Assert.AreEqual(8, health.currentHealth, "Health should be 8 after healing 3 from 5.");

        // Act - Overheal
        health.Heal(10);

        // Assert
        Assert.AreEqual(10, health.currentHealth, "Health should not exceed maxHealth (10).");
    }
}