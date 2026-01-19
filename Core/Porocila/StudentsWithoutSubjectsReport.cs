using System.Xml.Serialization;

namespace Core.Porocila;

// TODO (ŠTUDENT): dodaj [XmlRoot], [XmlElement], [XmlAttribute] po potrebi
[XmlRoot("StudentsWithoutSubjectsReport")]
public class StudentsWithoutSubjectsReport
{
    // TODO: XML atribut "generatedAt"

    // TODO: XML atribut "count"

    // TODO: pravilno mapiranje
    // - Students naj bo XmlArray z imenom "Students"
    // - elementi naj bodo XmlArrayItem z imenom "Student"
}

public class StudentBasicXml
{
    // TODO: XML atribut "vpisna"

    // TODO: XML element "Ime"

    // TODO: XML element "Priimek"
}