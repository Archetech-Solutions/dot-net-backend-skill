#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8604 // Possible null reference argument.

using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Tests.SharedKernel;
[TestClass]
public class ValueObjectTests
{
    private class TestValueObject : ValueObject
    {
        public int IntegerValue { get; set; }
        public string StringValue { get; set; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return IntegerValue;
            yield return StringValue;
        }
    }

    [TestMethod]
    public void EqualsReturnsTrueForEqualObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = obj1.Equals(obj2);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void EqualsReturnsFalseForDifferentObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 2, StringValue = "world" };

        // Act
        var result = obj1.Equals(obj2);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetHashCodeReturnsSameValueForEqualObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var hash1 = obj1.GetHashCode();
        var hash2 = obj2.GetHashCode();

        // Assert
        Assert.AreEqual(hash1, hash2);
    }

    [TestMethod]
    public void CompareToReturnsZeroForEqualObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = obj1.CompareTo(obj2);

        // Assert
        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CompareToReturnsNegativeValueForLesserObject()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 2, StringValue = "world" };

        // Act
        var result = obj1.CompareTo(obj2);

        // Assert
        Assert.IsTrue(result < 0);
    }

    [TestMethod]
    public void CompareToReturnsPositiveValueForGreaterObject()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 2, StringValue = "world" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = obj1.CompareTo(obj2);

        // Assert
        Assert.IsTrue(result > 0);
    }

    [TestMethod]
    public void CompareComponentsReturnsOneForNullObject()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        TestValueObject? obj2 = null;

        // Act
        var result = TestValueObject.CompareComponents(obj1, obj2);

        // Assert
        Assert.AreEqual(1, result);
    }
    [TestMethod]
    public void CompareComponentsReturnsMinusOneForNullObject()
    {
        // Arrange
        TestValueObject? obj1 = null;
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = TestValueObject.CompareComponents(obj1, obj2);

        // Assert
        Assert.AreEqual(-1, result);
    }
    [TestMethod]
    public void CompareComponentsReturnsZeroForNullObjects()
    {
        // Arrange
        TestValueObject? obj1 = null;
        TestValueObject? obj2 = null;

        // Act
        var result = TestValueObject.CompareComponents(obj1, obj2);

        // Assert
        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CompareComponentsUsesEqualForNonComparable()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = TestValueObject.CompareComponents(obj1, new object());

        // Assert
        Assert.AreEqual(-1, result);
    }

    [TestMethod]
    public void EqualsOperatorReturnsTrueForEqualObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = obj1 == obj2;

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void EqualsOperatorReturnsFalseForDifferentObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "world" };

        // Act
        var result = obj1 == obj2;

        // Assert
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void EqualsOperatorReturnsFalseForOneNullObject()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };

        // Act
        var result = obj1 == null;

        // Assert
        Assert.IsFalse(result);

        // Act
        result = obj1 == null;

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void EqualsOperatorReturnsTrueForBothNullObject()
    {
        // Arrange
        TestValueObject? obj1 = null;
        TestValueObject? obj2 = null;

        // Act
        var result = obj1 == obj2;

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void NotEqualsOperatorReturnsTrueForDifferentObjects()
    {
        // Arrange
        var obj1 = new TestValueObject { IntegerValue = 1, StringValue = "hello" };
        var obj2 = new TestValueObject { IntegerValue = 1, StringValue = "world" };

        // Act
        var result = obj1 != obj2;

        // Assert
        Assert.IsTrue(result);
    }
}
