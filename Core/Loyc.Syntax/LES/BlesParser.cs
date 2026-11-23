using System;
using System.Collections.Generic;
using Loyc.Collections;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	using S = CodeSymbols;

	/// <summary>Parser for BLES (Basic LES), a superset of JSON and a near-subset of LESv3.
	/// There is no lexer: this class reads characters and produces Loyc trees directly.
	/// The grammar is in BlesParserGrammar.les.</summary>
	/// <remarks>Normally you would use <see cref="BlesLanguageService"/> instead.</remarks>
	public partial class BlesParser : BaseLexer<ICharSource>
	{
		protected LNodeFactory F;
		protected ILiteralParser _literalParser;
		protected Les3PrecedenceMap _precMap = Les3PrecedenceMap.Default;
		Dictionary<UString, LNode>? _sharedTrees; // trees defined with @.treeDef

		static readonly Symbol _c = (Symbol)"c";

		public BlesParser(ICharSource text, string fileName, IMessageSink sink, IParsingOptions? options = null)
			: base(text, fileName)
		{
			ErrorSink = sink;
			_literalParser = options?.LiteralParser ?? StandardLiteralHandlers.Value;
			F = new LNodeFactory(SourceFile) { ErrorSink = ErrorSink };
		}

		public new LexerSourceFile<ICharSource> SourceFile => base.SourceFile!; // created by the base constructor

		/// <summary>Parses the entire input as a list of expressions.</summary>
		public LNodeList Start()
		{
			WS();
			var separator = '\0';
			var list = ExprList(ref separator);
			if (LA0 != -1)
				Error(0, "Expected ',', ';' or end of input");
			_sharedTrees = null;
			return list;
		}

		// Gets the text of the current element starting at startPosition
		protected UString Text(int startPosition) => CharSource.Slice(startPosition, InputPosition - startPosition);

		// Matches a closing bracket and the whitespace after it, and returns the index after
		// the bracket. If the bracket is missing, reports an error and skips to it (or to EOF).
		int MatchCloser(char closer)
		{
			if (LA0 != closer) {
				Error(0, "Expected '{0}'", closer);
				for (int depth = 0; LA0 != -1 && !(depth == 0 && IsCloser(LA0)); ) {
					if (LA0 == '(' || LA0 == '[' || LA0 == '{')
						depth++;
					else if (IsCloser(LA0))
						depth--;
					if (LA0 == '\r' || LA0 == '\n')
						Newline();
					else
						Skip();
				}
			}
			if (LA0 == closer)
				Skip();
			int end = InputPosition;
			WS();
			return end;
		}

		static bool IsCloser(int c) => c == ')' || c == ']' || c == '}';

		// This is virtual so that a syntax highlighter can easily override and colorize it
		protected virtual LNode MarkCall(LNode n)
		{
			return n.SetBaseStyle(NodeStyle.PrefixNotation);
		}

		LNode MissingExpr(int start, string error)
		{
			Error(start - InputPosition, error);
			return F.Id(S.Missing, start, start);
		}

		void ErrorAt(IndexRange range, string format, params object[] args)
		{
			ErrorSink.Write(Severity.Error, new SourceRange(SourceFile, range.StartIndex, range.Length), format, args);
		}

		static bool IsListEnd(int c) => c == ',' || c == ';' || c == ')' || c == ']' || c == '}' || c == -1;

		static bool IsOpChar(int c) => c > 0 && "~!%^&*-+=|<>/?:.".IndexOf((char)c) > -1;

		static bool IsDigit(int c) => c >= '0' && c <= '9';

		// Checks whether a node is an identifier that was written as an operator, like `+`
		bool IsBareOperator(LNode node)
		{
			int c = CharSource.TryGet(node.Range.StartIndex, '\0');
			return node.IsId && (IsOpChar(c) || c == '$');
		}

		// In LESv3, an attribute is an expression without spaces, so a call, indexer or operator
		// directly after `@attr` would be part of the attribute (see Les3Parser.Expr).
		static bool ContinuesAttributeInLes3(int c) => c == '(' || c == '[' || c == '`' || IsOpChar(c);

		void CheckSeparator(ref char separator, char sep, int sepIndex)
		{
			if (separator == '\0')
				separator = sep;
			else if (separator != sep)
				Error(sepIndex - InputPosition, "Unexpected separator: '{0}' should be '{1}'", sep, separator);
		}

		// Called when a separator is not followed by an expression
		void CheckForMissingItem(char sep, int sepIndex)
		{
			if (LA0 == ',' || LA0 == ';' || !IsListEnd(LA0))
				Error(0, "Expected an expression");
			else if (sep == ',')
				Error(sepIndex - InputPosition, "A trailing comma is not allowed");
		}

		#region Identifiers and literals

		// Creates a literal from its type marker and text, e.g. "123" with type marker "_px"
		LNode Literal(int start, Symbol typeMarker, UString textValue)
		{
			var token = new Token((int)TokenType.Literal, start, Text(start), default(NodeStyle), typeMarker, textValue);
			return F.Literal(token, _literalParser);
		}

		// Creates an identifier, or a literal if the identifier is true, false or null
		LNode IdOrNamedLiteral(UString idText, int start, bool isBackquoted)
		{
			if (!isBackquoted) {
				if (idText == "true")
					return NamedLiteral(G.BoxedTrue);
				if (idText == "false")
					return NamedLiteral(G.BoxedFalse);
				if (idText == "null")
					return NamedLiteral(null);
			}
			return F.Id(IdToSymbol(idText), start, InputPosition);

			LNode NamedLiteral(object? value) => F.LiteralFromValueOf(
				new Token((int)TokenType.Literal, start, InputPosition - start, default(NodeStyle), value));
		}

		// Gets the value of a quoted string that starts at `start` and ends at InputPosition
		UString GetUnescapedString(int start, bool hasEscapes)
		{
			UString text = Text(start);
			if (!hasEscapes)
				return text.Slice(1, text.Length - 2);
			int offset = start - text.InternalStart; // converts index in `text` to index in CharSource
			return Les3Lexer.UnescapeQuotedString(ref text, (index, msg) => Error(index + offset - InputPosition, msg),
				allowSlashEscape: true, allowLineContinuation: true);
		}

		// LESv3 supports hex and binary numbers and digit separators, as in 0x1F, 0b101 and
		// 1_000. BLES doesn't, and must not interpret them differently (e.g. as 0 with type
		// marker `_x1F`), so this reports an error if the type marker of a number looks like
		// the rest of one of those numbers. `0bytes` is still 0 with type marker `_bytes`.
		void CheckNumberSuffix(int start, int suffixStart)
		{
			int s0 = CharSource[suffixStart], s1 = CharSource.TryGet(suffixStart + 1, '\0');
			bool isHexOrBinary = suffixStart - start == 1 && CharSource[start] == '0' &&
				((s0 | 0x20) == 'x' && (IsDigit(s1) || (s1 | 0x20) >= 'a' && (s1 | 0x20) <= 'f') ||
				 (s0 | 0x20) == 'b' && (s1 == '0' || s1 == '1'));
			if (isHexOrBinary || s0 == '_' && IsDigit(s1))
				Error(suffixStart - InputPosition, "BLES does not support hexadecimal or binary numbers, or '_' digit separators");
		}

		Dictionary<UString, Symbol> _idCache = new Dictionary<UString, Symbol>();
		Symbol IdToSymbol(UString text)
		{
			if (!_idCache.TryGetValue(text, out Symbol? sym))
				_idCache[text] = sym = (Symbol)text.ToString()!; // UString.ToString() never returns null here
			return sym;
		}

		Dictionary<Pair<UString, bool>, Symbol> _typeMarkers = new Dictionary<Pair<UString, bool>, Symbol>();
		Symbol GetTypeMarkerSymbol(UString typeMarker, bool isNumericLiteral)
		{
			var pair = Pair.Create(typeMarker, isNumericLiteral);
			if (!_typeMarkers.TryGetValue(pair, out Symbol? sym))
				_typeMarkers[pair] = sym = (Symbol)(isNumericLiteral ? "_" + (string)typeMarker : typeMarker)!;
			return sym;
		}

		#endregion

		#region Operators

		Dictionary<UString, Symbol> _opCache = new Dictionary<UString, Symbol>();

		// Gets the name of the operator that starts at `start` and ends at InputPosition
		Symbol OperatorName(int start)
		{
			UString opText = Text(start);
			if (!_opCache.TryGetValue(opText, out Symbol? name))
				_opCache[opText] = name = Les3Lexer.GetOperatorNameAndType(opText).A;
			return name;
		}

		// Gets the name of the operator at InputPosition without consuming it
		Symbol PeekOperator()
		{
			int start = InputPosition;
			Operator();
			var op = OperatorName(start);
			InputPosition = start;
			return op;
		}

		static readonly HashSet<Symbol> InfixOperators = new HashSet<Symbol> { S.Dot, S.ColonColon, S.Colon, S.QuestionMark };

		void CheckInfixOperator(Symbol op, IndexRange range)
		{
			if (!InfixOperators.Contains(op))
				ErrorAt(range, "BLES does not support the infix operator `{0}`", op);
		}

		// An operator by itself, as in `[+]`, is an identifier
		LNode BareOperator(Symbol op, IndexRange range)
		{
			// In LESv3, `[. a b]` is a list in "compact mode"
			if (op == S.Dot)
				ErrorAt(range, "'.' cannot be used by itself in BLES; use `'.` instead");
			return F.Id(op, range.StartIndex, range.EndIndex);
		}

		Precedence InfixPrecedenceOf(Symbol op) => _precMap.Find(OperatorShape.Infix, op);

		Precedence PrefixPrecedenceOf(Symbol op, IndexRange range)
		{
			var prec = _precMap.Find(OperatorShape.Prefix, op);
			if (prec == LesPrecedence.Illegal)
				ErrorAt(range, "Operator `{0}` cannot be used as a prefix operator", op);
			return prec;
		}

		#endregion

		#region Tree definitions and back-references

		void AddSharedTree(UString id, LNode tree)
		{
			_sharedTrees ??= new Dictionary<UString, LNode>();
			if (_sharedTrees.TryGetValue(id, out LNode? prev))
				ErrorSink.Error(tree.Range, "'@.{0}' was already defined at {1}", id, prev.Range.Start);
			else
				_sharedTrees[id] = tree;
		}

		LNode GetSharedTree(UString id, int start)
		{
			if (_sharedTrees != null && _sharedTrees.TryGetValue(id, out LNode? tree))
				return tree;
			return MissingExpr(start, "There is no previous definition for '@.{0}'".Localized(id));
		}

		#endregion
	}
}
