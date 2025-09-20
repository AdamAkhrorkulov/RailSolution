using FluentAssertions;
using Rail.Indexing.Exceptions;
using Rail.Indexing.Services;

namespace Rail.Indexing.Tests
{
    public class DefaultTrainIndexNormalizerTests
    {
        private readonly DefaultTrainIndexNormalizer _normalizer = new();

        [Fact]
        public void Normalize_ValidInputWithSlash_ShouldReturnNormalizedResult()
        {
            var result = _normalizer.Normalize("74785/35-69803");

            result.Normalized.Should().Be("7478 035 6980");
        }

        [Fact]
        public void Normalize_ValidInputWithDashes_ShouldReturnNormalizedResult()
        {
            var result = _normalizer.Normalize("74785-69803-35");

            result.Normalized.Should().Be("7478 035 6980");
        }

        [Fact]
        public void Normalize_EmptyInput_ShouldThrowException()
        {
            Action act = () => _normalizer.Normalize("");

            act.Should().Throw<InvalidTrainIndexException>();
        }

        [Fact]
        public void Normalize_InvalidFormat_ShouldThrowException()
        {
            Action act = () => _normalizer.Normalize("INVALID123");

            act.Should().Throw<InvalidTrainIndexException>();
        }
    }

}
