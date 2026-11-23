using System;
using System.Collections.Generic;
using Loyc.Collections;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	/// <summary>Parsing service for BLES (Basic LES), a superset of JSON that can express
	/// any Loyc tree. BLES is a near-subset of LESv3: it supports attributes, calls, prefix
	/// operators, literals with type markers, and the infix operators `.`, `::`, `:` and `?`.</summary>
	/// <remarks>BLES has no tokenizer: <see cref="BlesParser"/> reads characters directly.</remarks>
	public class BlesLanguageService : IParsingService
	{
		public static readonly BlesLanguageService Value = new BlesLanguageService();

		public override string ToString()
		{
			return "Basic Loyc Expression Syntax (BLES)";
		}

		static readonly string[] _fileExtensions = new[] { "bles" };
		public IEnumerable<string> FileExtensions { get { return _fileExtensions; } }

		public bool HasTokenizer => false;
		public bool CanPreserveComments => false;

		public IListSource<LNode> Parse(ICharSource text, string fileName, IMessageSink? msgs, IParsingOptions options)
		{
			return new BlesParser(text, fileName, msgs!, options).Start(); // null msgs is tolerated (ErrorSink is nullable)
		}

		public ILexer<Token> Tokenize(ICharSource text, string fileName, IMessageSink msgs, IParsingOptions options)
			=> throw new NotSupportedException();
		public IListSource<LNode> Parse(ILexer<Token> input, IMessageSink? msgs, IParsingOptions options)
			=> throw new NotSupportedException();
		public IListSource<LNode> Parse(IListSource<Token> tokens, ISourceFile file, IMessageSink? msgs, IParsingOptions options)
			=> throw new NotSupportedException();
	}
}
