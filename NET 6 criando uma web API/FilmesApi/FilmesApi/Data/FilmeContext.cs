using FilmesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmesApi.Data;

public class FilmeContext : DbContext
{
    public FilmeContext(DbContextOptions<FilmeContext> opts) : base(opts)//Esse construtor vai receber uma configuração, as opções de acesso ao banco desse contexto. Mas não faremos a utilização dele especificamente dentro desse construtor, faremos a passagem dessas opções para o construtor da classe que estamos estendendo, que é o próprio DbContext.
    {
        
    }

    public DbSet<Filme> Filmes { get; set; }
    //propriedade que vai dar acesso aos filmes da nossa base de dados. Conjunto de dados do nosso banco e o nome da propriedade será Filmes.

}
