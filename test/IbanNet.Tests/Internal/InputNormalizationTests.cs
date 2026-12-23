namespace IbanNet.Internal;

public class InputNormalizationTests
{
    [Theory]
    [InlineData("no-whitespace", "NO-WHITESPACE")]
    [InlineData(" \ti n-\nst \t r ing\r ", "IN-\nSTRING\r")]
    [InlineData("(&*!S #%t", "(&*!S#%T")]
    [InlineData("UNCHANGED", "UNCHANGED")]
    [InlineData("", "")]
    [InlineData(null, null)]
    public void Given_string_when_normalizing_it_should_return_expected_value(string? input, string? expected)
    {
        // Act
        string? actual = InputNormalization.NormalizeOrNull(input);

        // Assert
        actual.Should().Be(expected);
    }

#if USE_SPANS
    [Theory]
    [InlineData("nl91 ABNA 0417 1643 00", "NL91ABNA0417164300")]
    [InlineData("NL91ABNA0417164300", "NL91ABNA0417164300")]
    public void Normalize_should_return_value_that_remains_stable_after_pool_buffer_is_reused(string input, string expected)
    {
        // Act
        string normalized = InputNormalization.Normalize(input.AsSpan());

        char[] rentedBuffer = System.Buffers.ArrayPool<char>.Shared.Rent(input.Length);
        try
        {
            rentedBuffer.AsSpan().Fill('#');
        }
        finally
        {
            System.Buffers.ArrayPool<char>.Shared.Return(rentedBuffer);
        }

        // Assert
        normalized.Should().Be(expected);
    }

    [Fact]
    public void Given_that_string_exceeds_max_stackalloc_length_when_normalizing_it_should_return_expected_value()
    {
        string spaces = new(' ', 50);
        string input = spaces + " \tin-str ing" + spaces;
        input.Length.Should().BeGreaterThan(Iban.MaxLength * 2);
        const string expected = "IN-STRING";

        // Act
        string? actual = InputNormalization.NormalizeOrNull(input);

        // Assert
        actual.Should().Be(expected);
    }
#endif
}
