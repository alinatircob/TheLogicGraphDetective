using System.Collections.Generic;
using The_Detective.Model;

namespace The_Detective.ProceduralText
{
    public class DocumentNode : BaseNode
    {
        public string DocumentContent { get; private set; }
        public string Category { get; private set; }

        public DocumentNode(string id, string name, string category, string content) 
            : base(id, name, NodeType.Document)
        {
            Category = category;
            DocumentContent = content;
        }
    }

    public class DocumentGenerator
    {
        private readonly TextResolver _resolver;

        public DocumentGenerator()
        {
            _resolver = new TextResolver();
        }

        public DocumentNode GenerateDocument(string documentId, string documentTitle, string category, Dictionary<string, BaseNode> context)
        {
            string rawTemplate = GrammarDictionary.GetRandomTemplate(category);
            string finalContent = _resolver.ResolveText(rawTemplate, context);
            return new DocumentNode(documentId, documentTitle, category, finalContent);
        }
    }
}