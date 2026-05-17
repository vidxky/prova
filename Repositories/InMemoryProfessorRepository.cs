using Academico.Models;

namespace Academico.Repositories;

public class InMemoryProfessorRepository : IProfessorRepository
{
    private readonly List<Professor> _professores = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public InMemoryProfessorRepository()
    {
        _professores.Add(new Professor
        {
            ProfessorID = _nextId++,
            Nome = "Professor Teste",
            DataNascimento = new DateTime(1980, 1, 1),
            Titulacao = "Mestre",
            Endereco = "Rua Principal",
            Complemento = "Sala 101",
            Bairro = "Centro",
            Municipio = "Volta Redonda",
            Uf = "RJ",
            Cep = "27210-080"
        });
    }

    public Task<IEnumerable<Professor>> GetAll(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_professores.Select(p => p).AsEnumerable());
        }
    }

    public Task<Professor?> GetById(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_professores.FirstOrDefault(p => p.ProfessorID == id));
        }
    }

    public Task Create(Professor professor, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            professor.ProfessorID = _nextId++;
            _professores.Add(professor);
        }

        return Task.CompletedTask;
    }

    public Task Edit(Professor professor, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var professorExistente = _professores.FirstOrDefault(p => p.ProfessorID == professor.ProfessorID);

            if (professorExistente is not null)
            {
                professorExistente.Nome = professor.Nome;
                professorExistente.DataNascimento = professor.DataNascimento;
                professorExistente.Titulacao = professor.Titulacao;
                professorExistente.Endereco = professor.Endereco;
                professorExistente.Complemento = professor.Complemento;
                professorExistente.Bairro = professor.Bairro;
                professorExistente.Municipio = professor.Municipio;
                professorExistente.Uf = professor.Uf;
                professorExistente.Cep = professor.Cep;
            }
        }

        return Task.CompletedTask;
    }

    public Task Delete(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var professor = _professores.FirstOrDefault(p => p.ProfessorID == id);

            if (professor is not null)
            {
                _professores.Remove(professor);
            }
        }

        return Task.CompletedTask;
    }

    public Task<bool> Exists(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_professores.Any(p => p.ProfessorID == id));
        }
    }
}
