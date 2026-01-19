using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Core.Services;

public class SerializationService
{
    public void SerializeToXml<T>(T obj, string path)
    {
        // TODO: uporabite XmlSerializer
        
        throw new NotImplementedException();
    }

    public T DeserializeFromXml<T>(string path)
    {
        // TODO: uporabite XmlSerializer
        throw new NotImplementedException();
    }
}