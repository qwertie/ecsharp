using System;
using System.Collections.Generic;
using Loyc.Collections;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	/// <summary>Parsing service for BLES (Basic LES), a superset of JSON that can express
	/// any Loyc tree. BLES is a near-subset of LESv3: it supports attributes, calls, prefix
	/// operators, literals with type markers, and the infix operators `.`, `::`, `:` and `?`.</summary>
	public class BlesLanguageService : IParsingService
	{
		public static readonly BlesLanguageService Value = new BlesLanguageService();

		public override string ToString()
		{
			return "Basic Loyc Expression Syntax (BLES)";
		}

		static readonly string[] _fileExtensions = new[] { "bles" };
		public IEnumerable<string> FileExtensions { get { return _fileExtensions; } }

		public bool HasTokenizer
		{
			get { return true; }
		}
		public bool CanPreserveComments
		{
			get { return true; }
		}
		public ILexer<Token> Tokenize(ICharSource text, string fileName, IMessageSink msgs, IParsingOptions options)
		{
			return new BlesLexer(text, fileName, msgs) { SpacesPerTab = options.SpacesPerTab };
		}
		public IListSource<LNode> Parse(ICharSource text, string fileName, IMessageSink? msgs, IParsingOptions options)
		{
			var lexer = Tokenize(text, fileName, msgs!, options); // null msgs is tolerated downstream (ErrorSink field is nullable)
			return Parse(lexer, msgs, options);
		}
		public IListSource<LNode> Parse(ILexer<Token> input, IMessageSink? msgs, IParsingOptions options)
		{
			if (options.PreserveComments) {
				var saver = new TriviaSaver(input, (int)TokenType.Newline);
				var results = Parse(saver.Buffered(), input.SourceFile, msgs, options);
				var injector = new StandardTriviaInjector(saver.TriviaList, input.SourceFile, (int)TokenType.Newline, "/*", "*/", "//", options.Mode != ParsingMode.Expressions);
				injector.SLCommentSuffix = @"\\";
				return injector.Run(results.GetEnumerator()).Buffered();
			} else {
				return Parse(new WhitespaceFilter(input).Buffered(), input.SourceFile, msgs, options);
			}
		}
		public IListSource<LNode> Parse(IListSource<Token> input, ISourceFile file, IMessageSink? msgs, IParsingOptions options)
		{
			return new BlesParser(input.AsList(), file, msgs!, options).Start(); // null msgs is tolerated (ErrorSink field is nullable)
		}
	}
}
