using Microsoft.Extensions.DependencyInjection;
using ProjetoFinalDev1.Application.DTOs;
using ProjetoFinalDev1.Application.Enums;
using ProjetoFinalDev1.Application.Interfaces;

namespace ProjetoFinalDev1.Application.Tests;

public class TarefaItemApplicationTests
{
    [Fact(Timeout = 60000)]
    public async Task TarefaItemService_Integracao_Adicionar_Obter_Atualizar_Remover()
    {
        var services = DependencyInjection.ConfigureServices();

        var provider = DependencyInjection.BuildServiceProvider(services);

        var tarefaItemService = provider.GetRequiredService<ITarefaService>();

        var dtoTarefa = new TarefaItemDTO
        {
            Titulo = "Tarefa de teste via aplicação",
            Descricao = "Nova tarefa de teste via camada de aplicação",
            DataCriacao = DateTime.Now,
            DataLimite = DateTime.Now.AddDays(7),
            Status = EAppTarefaStatus.Pendente,
            Tipo = EAppTarefaTipo.Pessoal
        };

        var criado = await tarefaItemService.AdicionarService(dtoTarefa);

        Assert.NotNull(criado);
        Assert.True(criado.Id > 0);

        var todos = await tarefaItemService.ObterTodosService();

        Assert.NotNull(todos);

        var obtido = await tarefaItemService.ObterPorIdService(criado.Id);

        Assert.NotNull(obtido);
        Assert.Equal(criado.Id, obtido!.Id);

        var atualizar = new TarefaItemDTO
        {
            Id = criado.Id,
            Titulo = "Tarefa de teste via aplicação - Atualizada",
            Descricao = criado.Descricao,
            DataCriacao = criado.DataCriacao,
            DataLimite = criado.DataLimite,
            Status = criado.Status,
            Tipo = criado.Tipo
        };

        var atualizado = await tarefaItemService.AtualizarService(atualizar);

        Assert.NotNull(atualizado);
        Assert.Equal("TAREFA DE TESTE VIA APLICAÇÃO - ATUALIZADA", atualizado.Titulo);

        var removido = await tarefaItemService.ExcluirService(criado.Id);

        Assert.True(removido);

        var aposRemocao = await tarefaItemService.ObterPorIdService(criado.Id);

        Assert.Null(aposRemocao);
    }
}