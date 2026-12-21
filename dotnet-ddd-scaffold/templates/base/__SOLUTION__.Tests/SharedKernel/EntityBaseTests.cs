using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Tests.SharedKernel;
[TestClass]
public class EntityBaseTests
{
    [TestMethod]
    public void Equals_ReturnsTrue_WhenComparedToSelf()
    {
        // Arrange
        var entity = new TestEntity { Id = 1 };

        // Act
        var result = entity.Equals(entity);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Equals_ReturnsFalse_WhenComparedToNull()
    {
        // Arrange
        var entity = new TestEntity { Id = 1 };

        // Act
        var result = entity.Equals(null);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Equals_ReturnsFalse_WhenComparedToDifferentType()
    {
        // Arrange
        var entity = new TestEntity { Id = 1 };
        var otherEntity = new DifferentTypeEntity { Id = "1" };

        // Act
        var result = entity.Equals(otherEntity);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Equals_ReturnsFalse_WhenIdsAreDifferent()
    {
        // Arrange
        var entity = new TestEntity { Id = 1 };
        var otherEntity = new TestEntity { Id = 2 };

        // Act
        var result = entity.Equals(otherEntity);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Equals_ReturnsTrue_WhenIdsAreEqual()
    {
        // Arrange
        var entity = new TestEntity { Id = 1 };
        var otherEntity = new TestEntity { Id = 1 };

        // Act
        var result = entity.Equals(otherEntity);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void GetHashCode_ReturnsExpectedValue()
    {
        // Arrange
        var entity = new TestEntity { Id = 1 };
        var expectedHashCode = (typeof(TestEntity).ToString() + entity.Id).GetHashCode();

        // Act
        var hashCode = entity.GetHashCode();

        // Assert
        Assert.AreEqual(expectedHashCode, hashCode);
    }

    private class TestEntity : EntityBase<int> { }

    private class DifferentTypeEntity : EntityBase<string> { }
}