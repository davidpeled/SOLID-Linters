using System;
using System.Collections.Generic;
using Xunit;

namespace SolidPrinciples.Analyzers.Tests;

public class JsonTests
{
    [Fact]
    public void Reads_every_kind_of_value()
    {
        var value = Json.Parse(" { \"a\": [1, -2.5e1, true, false, null, \"x\\\"\\n\\t\\r\\b\\f\\u0041\\/\"], \"b\": {}, \"c\": [] } ");
        var root = Assert.IsType<Dictionary<string, object?>>(value);
        Assert.Equal(new List<object?> { 1d, -25d, true, false, null, "x\"\n\t\r\b\fA/" }, root["a"]);
        Assert.Empty(Assert.IsType<Dictionary<string, object?>>(root["b"]));
        Assert.Empty(Assert.IsType<List<object?>>(root["c"]));
    }

    [Theory]
    [InlineData("", "unexpected end at character 1")]
    [InlineData("{} x", "unexpected text after the value at character 4")]
    [InlineData("{ 1: 2 }", "expected a property name")]
    [InlineData("{ \"a\" 2 }", "expected ':'")]
    [InlineData("{ \"a\": 2 ", "expected '}'")]
    [InlineData("[1 2]", "expected ']'")]
    [InlineData("\"abc", "unterminated string")]
    [InlineData("\"abc\\", "unterminated string")]
    [InlineData("\"\\u12\"", "invalid \\u escape")]
    [InlineData("tru", "unexpected 't'")]
    [InlineData("@", "unexpected '@'")]
    [InlineData("1-2", "invalid number 1-2")]
    public void Rejects_invalid_text(string text, string message)
    {
        var error = Assert.Throws<FormatException>(() => Json.Parse(text));
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
