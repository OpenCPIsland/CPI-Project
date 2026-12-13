namespace PlayMaker.ConditionalExpression.Lexer
{
	public enum TokenType
	{
		Whitespace,
		Symbol,
		KeywordAnd,
		KeywordOr,
		CompareEqual,
		CompareNotEqual,
		CompareGreater,
		CompareLess,
		CompareGreaterOrEqual,
		CompareLessOrEqual,
		Operator,
		KeywordTrue,
		KeywordFalse,
		Identifier,
		Literal,
		NumericFloat,
		NumericInteger
	}
}
