using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Xsl;

namespace lab2
{
    public class Transformer
    {
        public void TransformToHtml(string xmlPath, string xslPath, string outputPath)
        {
            var transform = new XslCompiledTransform();
            transform.Load(xslPath);
            using (var writer = XmlWriter.Create(outputPath))
            {
                transform.Transform(xmlPath, writer);
            }
        }
    }
}
