using System;
using System.Collections.Generic;
using FluentAssertions;
using Infrastructure.Scripting.Core.Tests.Doubles;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core;
using StorIA.Core.Infrastructure.Scripting.Core.Proxies;
using Xunit;

namespace Infrastructure.Scripting.Core.Tests.Factories
{
    public class ScriptingFactoryTests
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ISafeHttpClient> _httpClientMock;
        private readonly Mock<ILoggerFactory> _loggerFactoryMock;
        private readonly Mock<ILogger> _loggerMock;

        public ScriptingFactoryTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _httpClientMock = new Mock<ISafeHttpClient>();
            _loggerFactoryMock = new Mock<ILoggerFactory>();
            _loggerMock = new Mock<ILogger>();
            _loggerFactoryMock.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(_loggerMock.Object);

            var services = new ServiceCollection();
            services.AddSingleton(_mediatorMock.Object);
            services.AddSingleton(_httpClientMock.Object);
            services.AddSingleton(_loggerFactoryMock.Object);
            _serviceProvider = services.BuildServiceProvider();
        }

        [Fact]
        public void GetEngine_WithUnregisteredLanguage_ShouldThrowNotSupportedException()
        {
            // Arrange
            var engines = new List<IScriptingEngine>();
            var factory = new ScriptingFactory(_serviceProvider, engines);

            // Act
            Action act = () => factory.GetEngine(ScriptLanguage.JavaScript);

            // Assert
            act.Should().Throw<NotSupportedException>().WithMessage("Script language 'JavaScript' is not supported.");
        }

        [Fact]
        public void GetEngine_WithManifestAndUnregisteredLanguage_ShouldThrowNotSupportedException()
        {
            // Arrange
            var engines = new List<IScriptingEngine>();
            var factory = new ScriptingFactory(_serviceProvider, engines);
            var manifest = ManifestBuilder.Create();

            // Act
            Action act = () => factory.GetEngine(ScriptLanguage.JavaScript, manifest);

            // Assert
            act.Should().Throw<NotSupportedException>().WithMessage("Script language 'JavaScript' is not supported.");
        }

        [Fact]
        public void GetEngine_WithManifest_And_MissingMediator_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_httpClientMock.Object);
            services.AddSingleton(_loggerFactoryMock.Object);
            var provider = services.BuildServiceProvider();
            var engines = new List<IScriptingEngine> { new MockScriptingEngine(ScriptLanguage.JavaScript) };
            var factory = new ScriptingFactory(provider, engines);
            var manifest = ManifestBuilder.Create();

            // Act
            Action act = () => factory.GetEngine(ScriptLanguage.JavaScript, manifest);

            // Assert
            act.Should().Throw<InvalidOperationException>().WithMessage("IMediator is not registered in the service provider.");
        }

        [Fact]
        public void GetEngine_WithManifest_And_MissingHttpClient_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mediatorMock.Object);
            services.AddSingleton(_loggerFactoryMock.Object);
            var provider = services.BuildServiceProvider();
            var engines = new List<IScriptingEngine> { new MockScriptingEngine(ScriptLanguage.JavaScript) };
            var factory = new ScriptingFactory(provider, engines);
            var manifest = ManifestBuilder.Create();

            // Act
            Action act = () => factory.GetEngine(ScriptLanguage.JavaScript, manifest);

            // Assert
            act.Should().Throw<InvalidOperationException>().WithMessage("ISafeHttpClient is not registered in the service provider.");
        }

        [Fact]
        public void GetEngine_WithManifest_And_MissingLoggerFactory_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mediatorMock.Object);
            services.AddSingleton(_httpClientMock.Object);
            var provider = services.BuildServiceProvider();
            var engines = new List<IScriptingEngine> { new MockScriptingEngine(ScriptLanguage.JavaScript) };
            var factory = new ScriptingFactory(provider, engines);
            var manifest = ManifestBuilder.Create();

            // Act
            Action act = () => factory.GetEngine(ScriptLanguage.JavaScript, manifest);

            // Assert
            act.Should().Throw<InvalidOperationException>().WithMessage("ILoggerFactory is not registered in the service provider.");
        }

        [Fact]
        public void GetEngine_WithoutManifest_ShouldReturnEngine_WithoutProxy()
        {
            // Arrange
            var engines = new List<IScriptingEngine> { new MockScriptingEngine(ScriptLanguage.Python) };
            var factory = new ScriptingFactory(_serviceProvider, engines);

            // Act
            var engine = factory.GetEngine(ScriptLanguage.Python);

            // Assert
            engine.Should().NotBeNull();
            engine.Should().BeOfType<MockScriptingEngine>();
            (engine as MockScriptingEngine)!.HasGlobal("storia").Should().BeFalse();
        }

        [Fact]
        public void GetEngine_WithManifest_ShouldReturnEngine_WithSecureProxy()
        {
            // Arrange
            var engines = new List<IScriptingEngine> { new MockScriptingEngine(ScriptLanguage.JavaScript) };
            var factory = new ScriptingFactory(_serviceProvider, engines);
            var manifest = ManifestBuilder.Create();

            // Act
            var engine = factory.GetEngine(ScriptLanguage.JavaScript, manifest);

            // Assert
            engine.Should().NotBeNull();
            engine.Should().BeOfType<MockScriptingEngine>();

            var mockEngine = engine as MockScriptingEngine;
            mockEngine!.HasGlobal("storia").Should().BeTrue();
            mockEngine.GetGlobal("storia").Should().NotBeNull();
            mockEngine.GetGlobal("storia").Should().BeOfType<SecureSdkProxy>();
        }

        [Fact]
        public void GetEngine_MultipleCalls_ShouldReturnNewInstances()
        {
            // Arrange
            var engines = new List<IScriptingEngine> { new MockScriptingEngine(ScriptLanguage.JavaScript) };
            var factory = new ScriptingFactory(_serviceProvider, engines);
            var manifest = ManifestBuilder.Create();

            // Act
            var engine1 = factory.GetEngine(ScriptLanguage.JavaScript, manifest);
            var engine2 = factory.GetEngine(ScriptLanguage.JavaScript, manifest);

            // Assert
            engine1.Should().NotBeNull();
            engine2.Should().NotBeNull();
            engine1.Should().NotBeSameAs(engine2, "because each call to GetEngine should create a new, isolated instance.");
        }
    }
}
