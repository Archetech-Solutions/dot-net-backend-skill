using __SOLUTION__.Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;
using Solution = __SOLUTION__;

namespace __SOLUTION__.Tests.Architecture;

[TestClass]
public class ArchitectureTests
{
    [TestMethod]
    public void Domain_Should_Not_HaveDependencyOnOtherProjects()
    {
        var assembly = typeof(Solution.Core.AssemblyReference).Assembly;
        var otherProjects = new[]
        {
                typeof(Solution.Application.AssemblyReference).Assembly.GetName().Name,
                typeof(Solution.Infrastructure.AssemblyReference).Assembly.GetName().Name,
                typeof(Api.AssemblyReference).Assembly.GetName().Name,
            };

        var testResult = Types
                        .InAssembly(assembly)
                        .ShouldNot()
                        .HaveDependencyOnAll(otherProjects)
                        .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }
    [TestMethod]
    public void Application_Should_Not_HaveDependencyOnOtherProjects()
    {
        var assembly = typeof(Solution.Application.AssemblyReference).Assembly;
        var otherProjects = new[]
        {
                typeof(Api.AssemblyReference).Assembly.GetName().Name,
                typeof(Solution.Infrastructure.AssemblyReference).Assembly.GetName().Name,
            };

        var testResult = Types
                        .InAssembly(assembly)
                        .ShouldNot()
                        .HaveDependencyOnAll(otherProjects)
                        .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }
    [TestMethod]
    public void Handlers_Should_HaveDependencyOnDomain()
    {
        var assembly = typeof(Solution.Application.AssemblyReference).Assembly;

        var testResult = Types
                        .InAssembly(assembly)
                        .That()
                        .HaveNameEndingWith("CommandHandler")
                        .Should()
                        .HaveDependencyOn(typeof(Solution.Core.AssemblyReference).Assembly.GetName().Name)
                        .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }
    [TestMethod]
    public void Controllers_Should_HaveDependencyOnMediatR()
    {
        var assembly = typeof(Api.AssemblyReference).Assembly;

        var testResult = Types
                        .InAssembly(assembly)
                        .That()
                        .Inherit(typeof(ControllerBase))
                        .Should()
                        .HaveDependencyOn("MediatR")
                        .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }

    [TestMethod]
    public void Controllers_Should_NotHaveDirectReferenceToRepositories()
    {
        var assembly = typeof(Api.AssemblyReference).Assembly;

        var testResult = Types
                    .InAssembly(assembly)
                    .That()
                    .Inherit(typeof(EndpointBase))
                    .ShouldNot()
                    .HaveDependencyOn(typeof(Solution.Infrastructure.AssemblyReference).Assembly.GetName().Name)
                    .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }
    [TestMethod]
    public void Application_Should_OnlyHaveSealedClasses()
    {
        var assembly = typeof(Solution.Application.AssemblyReference).Assembly;

        var testResult = Types
                        .InAssembly(assembly)
                        .Should()
                        .BeSealed()
                        .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }

    [TestMethod]
    public void Infrastructure_Should_Not_HaveDependencyOnOtherProjects()
    {
        var assembly = typeof(Solution.Infrastructure.AssemblyReference).Assembly;
        var otherProjects = new[]
        {
                typeof(Api.AssemblyReference).Assembly.GetName().Name
            };

        var testResult = Types
                        .InAssembly(assembly)
                        .ShouldNot()
                        .HaveDependencyOnAll(otherProjects)
                        .GetResult();

        Assert.IsTrue(testResult.IsSuccessful);
    }

    // TODO: Add more Architecture tests to prevent developers from breaking architecture rules
    // https://www.ben-morris.com/writing-archunit-style-tests-for-net-and-c-for-self-testing-architectures/
}
