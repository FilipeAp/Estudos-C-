using AutoMapper;
using FilmesApi.Data;
using FilmesApi.Data.Dtos;
using FilmesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FilmesApi.Controllers;

[ApiController]
[Route("[controller]")]
public class FilmeController : ControllerBase
{
    private readonly FilmeContext _context;
    private readonly IMapper _mapper;

    public FilmeController(FilmeContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public IActionResult AdicionaFilme([FromBody]CreateFilmeDto filmeDto)
    {//Com o [FromBody] deixamos explicito que as informações são enviadas através do corpo da requisição.
        Filme filme = _mapper.Map<Filme>(filmeDto);
        _context.Filmes.Add(filme);
        _context.SaveChanges();
        return CreatedAtAction(nameof(RecuperarFilmePorId), new { id = filme.Id }, filme); //O primeiro parâmetro será o método utilizado para retornar o elemento que acabamos de criar. O segundo parâmetro são os parâmetros que o método que passamos como primeiro parametro precisa para retornar o elemento que acabamos de criar. O terceiro parâmetro é o objeto que foi criado.
    }

    [HttpGet]
    public IEnumerable<Filme> RecuperarFilme([FromQuery] int skip = 0, [FromQuery] int take = 50) //No metodo passamos a receber parametros do que queremos. O [FromQuery] explicita que o próprio usuário informará esses dados, por meio da consulta (query).
    {
        return _context.Filmes.Skip(skip).Take(take); //skip - quantos elementos vão ser pulados, take - quantos serão selecionados.
    }

    [HttpGet("{id}")] //Ele faz um bind (Ligar ou associar dois elementos). Quando passarmos um id no get uma informação adicional ele executa o segundo se não ele executa o primeiro.
    public IActionResult RecuperarFilmePorId(int id) //IActionResult — resultado de uma ação da interface.
    {
        var filme = _context.Filmes.FirstOrDefault(f => f.Id == id);
        if (filme == null) return NotFound();
        return Ok(filme);
    }
}
