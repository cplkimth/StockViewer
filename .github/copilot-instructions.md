# 공통지침
- 지시문이 영어일지라도 응답은 한국어로 합니다.
- 응답 후에는 비주얼 스튜디오의 '변경 사항 적용' 워크플로우를 트리거합니다.

# 파일 인코딩
- 모든 파일은 UTF-8 인코딩을 사용합니다.

# GitHub Copilot Instructions for .NET Unit Testing

## 1. Framework & Libraries
- **Test Framework**: Always use **MSTest v3**.
- **Assertion Library**: Always use **Shouldly**. 
  - Do NOT use `Microsoft.VisualStudio.TestTools.UnitTesting.Assert`.
  - Use `.Should().Be()`, `.Should().NotBeNull()`, `.Should().ThrowAsync<T>()`, etc.
- **Mocking**: Use **Moq** (or NSubstitute - change if needed) for dependency injection.

## 2. Test Structure & Naming
- **Pattern**: Follow the **AAA (Arrange, Act, Assert)** pattern strictly.
- **Naming**: Use the format `MethodName_Scenario_ExpectedResult`.
- **Class Decorators**: Every test class must have `[TestClass]`.
- **Method Decorators**: Every test method must have `[TestMethod]`.

## 3. Specific Coding Styles
- Use `var` for object creation in the **Arrange** phase for brevity.
- For asynchronous methods, always use `public async Task` and `await`.
- When asserting collections, use FluentAssertions' collection-specific methods like `.Should().HaveCount()`, `.Should().ContainSingle()`, or `.Should().BeEquivalentTo()`.

## 4. Unit Test Code Example (for classes which does not derived from EntityDao<T>)
```csharp
#region
using Kope.Data.Models;
#endregion

namespace Kope.UnitTest.Models;

[TestClass]
public class InvoiceMakerTest
{
    [TestMethod]
    public void MakeInvoices_ShouldCallSetAuditInfoOnEachInvoice()
    {
        var _sut = InvoiceMaker.Instance;

        // Arrange
        var consultId = 4;
        var source = new InvoiceSource
        {
            TotalFee = 300000,
            Count = 3,
            StartDate = new DateTime(2024, 5, 1)
        };

        // Act
        var result = _sut.MakeInvoices(consultId, source);

        // Assert
        result.Count.ShouldBe(3);
        foreach (var invoice in result)
        {
            invoice.ShouldNotBeNull();
            invoice.ModifiedAt.ShouldBeGreaterThan(DateTime.Today);
            invoice.ModifiedBy.ShouldNotBe(0);
        }
    }
}
```

## 5. Unit Test Code Example (for classes which derived from EntityDao<T>)
```csharp
using Kope.Data.Utilities;

namespace Kope.UnitTest;

[TestClass]
public class ConsultDaoTests
{
    [TestMethod]
    public void SearchForMyCase_()
    {
        // Arrange
        
        // Act
        var list = Dao.Consult.SearchForMyCase(2);

        // Assert
        list.ShouldContain(c => c.ConsultId == 7);
    }
}
```