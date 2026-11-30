using System.Text;

namespace ByteBankIO;

partial class Program
{
    static void CriarArquivo()
    {
        var caminhoNovoArquivo = "contasExportadas.csv";
        using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
        {
            var contaComoString = "456, 7895, 4785.40, Gustavo Santos";

            var encoding = Encoding.UTF8;

            var bytes = encoding.GetBytes(contaComoString);
            fluxoDeArquivo.Write(bytes, 0, bytes.Length);
        }
    }

    static void CriarArquivoComWriter()
    {
        var caminhoNovoArquivo = "contasExportadas.csv";

        using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
        using (var escritor = new StreamWriter(fluxoDeArquivo))
        {
            escritor.Write("456,65465,456.0,Pedro");
        }
    }
    static void TestaEscrita()
    {
        var caminhoNovoArquivo = "teste.csv";

        using (var fluxoDeArquivo = new FileStream(caminhoNovoArquivo, FileMode.Create))
        using (var escritor = new StreamWriter(fluxoDeArquivo))
        {
            for(int i = 0; i < 10000; i++)
            {
                escritor.WriteLine($"Linha {i}");//perdemos certo tempo na escrita desse arquivo, até porque essa ação para ser escreta no HD/SSD ela passa pelo SO. Outra questão é que o StreaWriter possui um buffer e quando usamos esse WriteLine não estamos de fato escrevendo no arquivo, estamos enviando um informação pro buffer do StreaWriter, enqauanto não encerramos esse buffer a informação não é despejada pro FileStream.
                //Em resumo, há cenários em que é interessante evitar o uso do buffer para não ocorrer essa demora na escrita. Nesses casos, podemos usar o método Flush, responsável por despejar o buffer para a stream. Ou seja, ele evita o processo de guardar o buffer para, depois, mandar para o FileStream.
                escritor.Flush();
                Console.WriteLine($"Linha {i} foi escrita no arquivo. Tecle enter.");
                Console.ReadLine();
            }

        }
    }
}
