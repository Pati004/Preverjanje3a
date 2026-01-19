using System.Xml.Serialization;

namespace Core.Porocila;

[XmlRoot("PredmetiStatsReport")]
public class PredmetiStatsReport
{
    // TODO: XML atribut "generatedAt"

    // TODO:
    // - Subjects naj bo XmlArray z imenom "Predmeti"
    // - elementi naj bodo XmlArrayItem z imenom "Predmet"
}

public class PredmetStatXml
{
    // TODO: XML atribut "code"

    // TODO: XML element "Name"

    // TODO: XML element "StVpisov"

    // TODO: XML element "PovprecnaOcena"

    // TODO: XML element "TotalECTS"
}
