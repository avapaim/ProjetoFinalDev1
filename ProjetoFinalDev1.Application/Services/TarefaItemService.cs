using ProjetoFinalDev1.Application.DTOs;
using ProjetoFinalDev1.Application.Interfaces;
using ProjetoFinalDev1.Application.Mappings;
using ProjetoFinalDev1.Domain.Interfaces;

namespace ProjetoFinalDev1.Application.Services;

public class TarefaItemService : ITarefaService
{
    private readonly Func<ITarefaRepository> _repoFactory;

    public TarefaItemService(Func<ITarefaRepository> repoFactory)
    {
        _repoFactory = repoFactory ?? throw new ArgumentNullException(nameof(repoFactory));
    }

    public async Task<TarefaItemDTO> AdicionarService(TarefaItemDTO tarefaItemDto)
    {
        var tarefa = tarefaItemDto.ToEntity();

        await _repoFactory().Adicionar(tarefa);

        return tarefa.ToDto();
    }

    public async Task<TarefaItemDTO> AtualizarService(TarefaItemDTO tarefaItemDto)
    {
        var tarefaExistente = await _repoFactory().ObterPorId(tarefaItemDto.Id)
            ?? throw new KeyNotFoundException($"TarefaItem ID {tarefaItemDto.Id} não encontrado.");

        var tarefaAtualizada = tarefaExistente.UpdateFromDto(tarefaItemDto);

        await _repoFactory().Atualizar(tarefaAtualizada);

        return tarefaAtualizada.ToDto();
    }

    public async Task<bool> ExcluirService(int id)
    {
        var tarefa = await _repoFactory().ObterPorId(id);

        if (tarefa == null)
        {
            return false;
        }

        await _repoFactory().Excluir(id);

        return true;
    }

    public async Task<TarefaItemDTO?> ObterPorIdService(int id)
    {
        var tarefa = await _repoFactory().ObterPorId(id);

        return tarefa != null ? tarefa.ToDto() : null;
    }

    public async Task<IEnumerable<TarefaItemDTO>> ObterTodosService()
    {
        var tarefas = await _repoFactory().ObterTodos();

        return tarefas.Select(t => t.ToDto()).ToList();
    }
}