using OrquestaVirtual;
class Program
{
    static void Main(string[] args)
    {
        List<Instrumento> instrumentos = new List<Instrumento>();

        instrumentos.Add(new Guitarra("Acustica", 6));
        instrumentos.Add(new Piano("Piano de cola", 88));
        instrumentos.Add(new Guitarra("Electrica", 12));
        instrumentos.Add(new Piano("Digital", 61));

        foreach (Instrumento instrumento in instrumentos)
        {
            Console.WriteLine(instrumento.TocarNota());
        }
    }
}