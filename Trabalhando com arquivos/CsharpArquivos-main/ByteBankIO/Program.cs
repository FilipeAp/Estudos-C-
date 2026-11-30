using ByteBankIO;
using System.Text;
using System.Xml;
namespace ByteBankIO;

partial class Program
{
    //Quando compilarmos e executarmos a aplicação, o programa entenderá que a classe Program está em vários arquivos e pode ser trabalhada de uma forma única. Ela está separada apenas por questões de organização.
    static void Main(string[] args)
    {
        //var caminhoNovoArquivo = "TestaEscrita.txt";

        //using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
        //using (var escritor = new StreamWriter(fluxoDeArquivo))
        //{
        //    escritor.WriteLine(true);
        //    escritor.WriteLine(false);
        //    escritor.WriteLine(1233489009876542);

        //}

        //Console.WriteLine("Aplicação Finalizada...");

        EscritaBinaria();
        LeituraBinaria();

        Console.WriteLine("Aplicação Finalizada ...");

        Console.ReadLine();
    }

}