using Academico.Models;

namespace Academico.Repositories;

public class InMemoryAlunoRepository : IAlunoRepository
{
    private readonly List<Aluno> _alunos = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public InMemoryAlunoRepository()
    {
        _alunos.Add(new Aluno
        {
            AlunoID = _nextId++,
            Nome = "Aluno Teste",
            Email = "aluno@teste.com",
            Telefone = "(24) 99999-9999",
            Endereco = "Rua X, número 1000",
            Complemento = "apto 101",
            Bairro = "Bairro do Aluno",
            Municipio = "Cidade do Aluno",
            Uf = "RJ",
            Cep = "27210-080"
        });
    }

    public Task<IEnumerable<Aluno>> GetAll(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_alunos.Select(a => a).AsEnumerable());
        }
    }

    public Task<Aluno?> GetById(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_alunos.FirstOrDefault(a => a.AlunoID == id));
        }
    }

    public Task Create(Aluno aluno, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            aluno.AlunoID = _nextId++;
            _alunos.Add(aluno);
        }
        return Task.CompletedTask;
    }

    public Task Edit(Aluno aluno, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var existing = _alunos.FirstOrDefault(a => a.AlunoID == aluno.AlunoID);
            if (existing != null)
            {
                existing.Nome = aluno.Nome;
                existing.Email = aluno.Email;
                existing.Telefone = aluno.Telefone;
                existing.Endereco = aluno.Endereco;
                existing.Complemento = aluno.Complemento;
                existing.Bairro = aluno.Bairro;
                existing.Municipio = aluno.Municipio;
                existing.Uf = aluno.Uf;
                existing.Cep = aluno.Cep;
            }
        }
        return Task.CompletedTask;
    }

    public Task Delete(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var existing = _alunos.FirstOrDefault(a => a.AlunoID == id);
            if (existing != null)
            {
                _alunos.Remove(existing);
            }
        }
        return Task.CompletedTask;
    }

    public Task<bool> Exists(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_alunos.Any(a => a.AlunoID == id));
        }
    }
}
