using FluentAssertions;
using Rail.Indexing.Services;

namespace Rail.Indexing.Tests
{
    public class TrainIndexServiceTests
    {
        [Fact]
        public void Normalize_ShouldReturnExpectedResult()
        {
            // Arrange
            var normalizer = new DefaultTrainIndexNormalizer();
            var service = new TrainIndexService(normalizer);

            // Act
            var result = service.Normalize("74785/35-69803");

            // Assert
            result.Normalized.Should().Be("7478 035 6980");
        }

        [Fact]
        public void Normalize_ShouldThrow_WhenInputIsInvalid()
        {
            // Arrange
            var normalizer = new DefaultTrainIndexNormalizer();
            var service = new TrainIndexService(normalizer);

            // Act
            Action act = () => service.Normalize("BADINDEX");

            // Assert
            act.Should().Throw<Exception>();
        }
    }
}
